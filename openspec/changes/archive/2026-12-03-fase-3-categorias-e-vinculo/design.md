# Design

## Context

A Fase 2 entregou o CRUD de notas, a lixeira e a primeira composição de Application/Infrastructure/Web. O que já existe e molda esta fase:

- `Categoria` tem `Criar`, `Renomear`, `TamanhoMaximoTitulo = 60` e a coleção `Notas`; `Nota` tem `AdicionarCategoria`/`RemoverCategoria` e a coleção `Categorias`.
- O relacionamento N:N e a tabela `NotasCategorias` já estão configurados em `ConfiguracaoNota`, com cascata restrita à junção.
- `ConfiguracaoCategoria` tem índice não único em `Titulo`; a unicidade é validada na Application (DTA-04).
- O filtro global `Excluida == false` de `Nota` já existe; a lixeira usa `IgnoreQueryFilters()` explicitamente.
- `IUnidadeDeTrabalho` é resolvida para `RepositorioNota`, que compartilha o `ContextoNoteKeeper` scoped com os demais repositórios.
- `DadosNota` e `NotaDto` não transportam categorias, e `RepositorioNota` não faz `Include` das categorias.
- Não há projeto de testes de Infrastructure; os testes vivem em Domain e Application (DTA-07).
- A migration inicial já criou `Categorias` e `NotasCategorias`; nenhuma mudança de schema é necessária.

Motivação e escopo: ver [proposal.md](proposal.md). Comportamento esperado: ver [specs/categorias/spec.md](specs/categorias/spec.md) e [specs/notas/spec.md](specs/notas/spec.md).

## Goals / Non-Goals

**Goals:**

- CRUD de categorias com normalização, unicidade case-insensitive e mensagens em pt-BR.
- Seleção múltipla de categorias na criação/edição de notas, com persistência N:N e exibição na listagem.
- Exclusão de categoria transacional que envia as notas vinculadas para a lixeira (RN-07) sem apagar notas.
- Manter a Clean Architecture, os padrões da Fase 2 e a ausência de migration.

**Non-Goals:**

- Filtro da listagem por categoria e sidebar de categorias (Fase 4, RN-08).
- Criação de categoria dentro do formulário de nota.
- Exclusão lógica de categorias; a categoria é removida definitivamente após confirmação.
- Busca, fixação, arquivamento, cores e lembretes na interface.
- Índice único no banco, paginação, seed e testes de integração.

## Decisions

### D1 — Contratos da Application para categorias

A Application passa a ter os seguintes contratos, sem referência a EF Core:

```csharp
namespace NoteKeeper.Application.Categorias;

public interface IRepositorioCategoria
{
    Task<Categoria?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<Categoria?> ObterComNotasAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Categoria>> ListarAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Categoria>> ListarPorIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct = default);
    Task<bool> ExisteComTituloAsync(
        string titulo,
        Guid? ignorarId,
        CancellationToken ct = default);
    Task AdicionarAsync(Categoria categoria, CancellationToken ct = default);
    void Remover(Categoria categoria);
}
```

```csharp
public sealed record DadosCategoria(string Titulo);

public sealed record CategoriaDto(
    Guid Id,
    string Titulo,
    int QuantidadeDeNotas,
    DateTime CriadaEm);

public sealed record CategoriaResumoDto(Guid Id, string Titulo);
```

`ServicoCategoria` orquestra o repositório e a unidade de trabalho:

| Método | Retorno | Regra |
|---|---|---|
| `ListarAsync()` | `IReadOnlyList<CategoriaDto>` | Ordena por título e conta as notas não excluídas |
| `ObterParaEdicaoAsync(Guid)` | `CategoriaDto?` | `null` se não existir |
| `ObterParaExclusaoAsync(Guid)` | `CategoriaDto?` | `null` se não existir; inclui a quantidade de notas afetadas |
| `CriarAsync(DadosCategoria)` | `Guid` | Normaliza, valida unicidade, adiciona e salva |
| `AtualizarAsync(Guid, DadosCategoria)` | `bool` | `false` se não existir; valida unicidade ignorando a própria categoria |
| `ExcluirAsync(Guid)` | `bool` | `false` se não existir; envia as notas para a lixeira e remove a categoria |

Convenções iguais às da Fase 2: não encontrado é `null`/`false`; violação de regra lança `ExcecaoDeDominio`; a confirmação de exclusão usa dois métodos (um de leitura, um de escrita) para separar GET e POST.

**Alternativa descartada:** expor `ContextoNoteKeeper` ou consultas LINQ na Application. Isso inverteria a dependência e contrariaria a Clean Architecture.

### D2 — Unicidade e normalização do título (DTA-04)

`Categoria` ganha um método público de normalização reutilizado por `Criar` e `Renomear`:

```csharp
public static string NormalizarTitulo(string titulo) =>
    ValidacaoDeTexto.NormalizarObrigatorio(
        titulo, "título da categoria", TamanhoMaximoTitulo);
```

A Application normaliza antes de consultar e só altera a entidade depois de validar:

```csharp
string titulo = Categoria.NormalizarTitulo(dados.Titulo);

if (await _repositorio.ExisteComTituloAsync(titulo, categoria?.Id, ct))
{
    throw new ExcecaoDeDominio("Já existe uma categoria com este título.");
}
```

- Na criação, `ignorarId` é `null`.
- Na edição, `ignorarId` é o `Id` da própria categoria, permitindo alterar apenas a caixa do título.
- O repositório compara `Titulo == titulo`; a coluna usa `Latin1_General_CI_AS`, então a comparação é case-insensitive no SQL Server. Nos fakes de teste, a comparação usa `StringComparison.OrdinalIgnoreCase`.
- Não há índice único. A validação na Application segue a DTA-04; uma corrida entre duas requisições concorrentes pode gerar duplicatas e é um risco aceito nesta fase.

**Alternativa descartada:** criar índice único em `Titulo`. Contraria a DTA-04 e exigiria migration; a decisão já foi fechada na Fase 1.

### D3 — Vínculo N:N na nota

`Nota` ganha uma transição que substitui a coleção de categorias:

```csharp
public void DefinirCategorias(IEnumerable<Categoria> categorias)
{
    ArgumentNullException.ThrowIfNull(categorias);

    Categorias.Clear();

    foreach (Categoria categoria in categorias)
    {
        AdicionarCategoria(categoria);
    }
}
```

`AdicionarCategoria` já ignora duplicatas por `Id`. `DadosNota` e `NotaDto` são estendidos:

```csharp
public sealed record DadosNota(
    string Titulo,
    string? Descricao,
    Prioridade Prioridade,
    IReadOnlyCollection<Guid>? CategoriaIds = null);

public sealed record NotaDto(
    Guid Id,
    string Titulo,
    string? Descricao,
    Prioridade Prioridade,
    CorNota Cor,
    bool Fixada,
    bool Arquivada,
    bool Excluida,
    DateTime? ExcluidaEm,
    DateTime? LembreteEm,
    DateTime CriadaEm,
    DateTime? AtualizadaEm,
    IReadOnlyList<CategoriaResumoDto> Categorias);
```

`ServicoNota` passa a receber `IRepositorioCategoria` e resolve a seleção antes de criar/atualizar:

1. IDs vazios ou nulos viram uma lista vazia.
2. IDs são distintos e carregados por `ListarPorIdsAsync`.
3. Se a quantidade encontrada for menor que a solicitada, lança `ExcecaoDeDominio("Uma ou mais categorias selecionadas não existem.")`.
4. `CriarAsync` e `AtualizarAsync` chamam `nota.DefinirCategorias(categorias)` antes de salvar.

`RepositorioNota` passa a incluir as categorias em `ObterPorIdAsync` e `ListarAsync`. A listagem continua com `AsNoTracking`; a edição continua rastreando a entidade. O mapeamento para `NotaDto` ordena as categorias por título com `StringComparer.OrdinalIgnoreCase`.

**Por quê substituir a coleção em vez de calcular diferenças:** o N:N é pequeno e o EF Core resolve as linhas da junção ao comparar as coleções rastreadas. O código fica simples e testável, sem lógica de diff propensa a erro.

**Alternativa descartada:** ignorar IDs inexistentes. Isso perderia silenciosamente a seleção do usuário; rejeitar com mensagem é mais previsível.

**Alternativa descartada:** fazer o vínculo no controller ou em um serviço separado. A nota é a dona do relacionamento; a orquestração pertence ao `ServicoNota`.

### D4 — Exclusão de categoria com envio das notas para a lixeira (RN-07)

`ServicoCategoria.ExcluirAsync` executa em uma única transação lógica:

1. Carrega a categoria com `ObterComNotasAsync`, que faz `Include(c => c.Notas)` rastreando as entidades. O filtro global de `Nota` limita o include às notas não excluídas.
2. Para cada nota carregada, chama `nota.EnviarParaLixeira(DateTime.UtcNow)`; a transição é idempotente e preserva a data original se a nota já estiver excluída.
3. Remove a categoria com `_repositorioCategoria.Remover(categoria)`.
4. Salva uma única vez com `IUnidadeDeTrabalho.SalvarAlteracoesAsync`.

As linhas de `NotasCategorias` da categoria são removidas pela cascata já configurada. As notas não são removidas. Vínculos com outras categorias permanecem, porque somente a categoria excluída e suas linhas de junção são afetadas.

Notas já na lixeira não são carregadas pelo filtro global; suas linhas de junção ainda são removidas pela cascata do banco e sua `ExcluidaEm` original é preservada. Notas arquivadas são enviadas para a lixeira e mantêm a flag `Arquivada`, seguindo o comportamento já existente de `EnviarParaLixeira`; ao serem restauradas, voltam ao modo arquivadas.

**Alternativa descartada:** executar um `UPDATE` em massa nas notas. Isso ignoraria as invariantes do domínio, dificultaria os testes e duplicaria a transição de lixeira.

**Alternativa descartada:** deixar a cascata do banco apagar as notas. A RN-07 exige exclusão lógica e recuperação pela lixeira.

**Trade-off:** a operação carrega e atualiza as notas uma a uma. Para o uso individual e o volume previsto do MVP, isso é aceitável e mantém a regra no domínio.

### D5 — Rotas e controller de categorias

`CategoriasController` usa roteamento por atributo, no mesmo padrão de `NotasController`:

| Verbo e rota | Action | Comportamento |
|---|---|---|
| `GET /categorias` | `Index()` | Lista categorias com a quantidade de notas |
| `GET /categorias/criar` | `Criar()` | Formulário vazio |
| `POST /categorias/criar` | `Criar(CategoriaFormularioViewModel)` | Valida, cria e redireciona |
| `GET /categorias/{id:guid}/editar` | `Editar(Guid id)` | Formulário preenchido ou 404 |
| `POST /categorias/{id:guid}/editar` | `Editar(Guid id, CategoriaFormularioViewModel)` | Valida, atualiza e redireciona |
| `GET /categorias/{id:guid}/excluir` | `Excluir(Guid id)` | Página de confirmação ou 404 |
| `POST /categorias/{id:guid}/excluir` | `ConfirmarExclusao(Guid id)` | Remove a categoria e envia as notas para a lixeira |

- Todas as escritas usam POST/Redirect/Get e gravam mensagens em `TempData`.
- `ExcecaoDeDominio` vira `ModelState` nos formulários e `TempData["Erro"]` nas ações destrutivas.
- Não há endpoints de restauração ou exclusão definitiva de categoria: a exclusão é definitiva e só ocorre após confirmação.
- A listagem não tem filtro por categoria; isso é Fase 4.

### D6 — ViewModels, Views e formulário de nota

- `CategoriaFormularioViewModel`: `Id`, `Titulo` com `[Required]` e `[StringLength(60)]`, mensagens em pt-BR.
- `CategoriasIndexViewModel`: `IReadOnlyList<CategoriaDto> Categorias`.
- `ExclusaoCategoriaViewModel`: `Id`, `Titulo`, `QuantidadeDeNotas`.
- `NotaFormularioViewModel` ganha `List<Guid> CategoriaIds` (ligado aos checkboxes) e `IReadOnlyList<CategoriaResumoDto> CategoriasDisponiveis` (apresentação).
- `NotasController` passa a receber `ServicoCategoria` para carregar as opções. Um helper privado preenche `CategoriasDisponiveis` no GET e quando o POST falha na validação.
- O partial `_FormularioNota.cshtml` renderiza um grupo de checkboxes `name="CategoriaIds"` com o título de cada categoria. Sem categorias cadastradas, mostra uma mensagem com link para `/categorias/criar`; não há criação inline.
- O card da nota em `Views/Notas/Index.cshtml` exibe badges com os títulos das categorias, inclusive nos modos arquivadas e lixeira.
- `_Layout.cshtml` ganha o link "Categorias"; o destaque de modo continua restrito aos links de notas.
- `Views/Categorias/Index.cshtml` usa uma tabela simples com título, quantidade de notas e ações Editar/Excluir; `Criar.cshtml`/`Editar.cshtml` compartilham `_FormularioCategoria.cshtml`; `Excluir.cshtml` mostra o título, a quantidade de notas afetadas e o aviso de que elas irão para a lixeira, com botões Confirmar/Cancelar.

### D7 — Infrastructure e composição

`RepositorioCategoria` implementa `IRepositorioCategoria`:

- `ListarAsync`: `AsNoTracking()`, `Include(c => c.Notas)`, `OrderBy(c => c.Titulo)`.
- `ObterPorIdAsync`: rastreado, sem include, para edição.
- `ObterComNotasAsync`: rastreado, `Include(c => c.Notas)`, para a exclusão.
- `ListarPorIdsAsync`: rastreado, `Where(c => ids.Contains(c.Id))`, para anexar as categorias à nota.
- `ExisteComTituloAsync`: `AnyAsync` com `Titulo == titulo` e exclusão opcional do próprio `Id`.
- `AdicionarAsync` e `Remover`: delegam ao `DbSet<Categoria>`.

Composição:

```csharp
servicos.AddScoped<RepositorioCategoria>();
servicos.AddScoped<IRepositorioCategoria>(
    provedor => provedor.GetRequiredService<RepositorioCategoria>());
```

`IUnidadeDeTrabalho` continua resolvida para `RepositorioNota`. Como os dois repositórios recebem o mesmo `ContextoNoteKeeper` scoped, o `SaveChangesAsync` chamado por `ServicoCategoria` persiste as alterações rastreadas pelo `RepositorioCategoria`. Não é criada uma nova unidade de trabalho nem um segundo contexto. `ServicoCategoria` é registrado como `Scoped` no `Program.cs`.

**Alternativa descartada:** registrar um `DbContext` separado para categorias. Criaria dois contextos e quebraria a atomicidade da exclusão de categoria com o envio das notas para a lixeira.

### D8 — Testes

- **Domain** (`NotaTestes`): `DefinirCategorias` substitui a coleção, limpa com lista vazia, ignora duplicatas e rejeita `null`. `CategoriaTestes` já cobre criação, normalização, limites e renomeação.
- **Application** (`ServicoCategoriaTestes` e `RepositorioCategoriaFake`): criação com normalização; duplicidade na criação e na edição sem diferenciar caixa; renomear a própria categoria com variação de caixa; listagem ordenada e com contagem de notas não excluídas; exclusão de categoria com notas marcando-as para a lixeira e removendo a categoria; exclusão sem notas; categoria inexistente; preservação da data de uma nota já excluída.
- **Application** (`ServicoNotaTestes`): atualizar o construtor para receber `IRepositorioCategoria`; criar nota com várias categorias; editar substituindo a seleção; desmarcar todas; rejeitar categoria inexistente; `NotaDto` com as categorias mapeadas.
- Os testes de `ConsultasDeNota` não mudam: a regra de modos da Fase 2 permanece igual.
- A tradução das consultas EF (Include, ordenação, contagem) é verificada no fluxo manual com LocalDB, já que testes de integração ficam fora do MVP (DTA-07).

## Risks / Trade-offs

- **Duplicidade concorrente de categoria** → a unicidade é só da Application (DTA-04); duas requisições simultâneas podem criar títulos iguais. Risco aceito; o índice continua não único.
- **Custo do `Include` de notas na listagem de categorias** → carrega as notas apenas para contar. O volume do MVP é pequeno e a consulta é `AsNoTracking`; se crescer, a contagem pode virar projeção no repositório.
- **Categoria com muitas notas na exclusão** → as notas são atualizadas uma a uma. A operação é transacional e mantém a RN-07 no domínio; volume pequeno no MVP.
- **Nota em várias categorias** → excluir uma categoria envia a nota para a lixeira mesmo que ela ainda tenha outras categorias, conforme a RN-07. A confirmação deixa claro que as notas irão para a lixeira; ao restaurar, os outros vínculos permanecem.
- **Categoria removida com formulário de nota aberto** → o POST seguinte falha com "categoria inexistente". O formulário é reexibido com as opções atualizadas; nenhum dado é perdido silenciosamente.
- **Sem teste de integração** → a comparação case-insensitive depende da collation `Latin1_General_CI_AS` e não é coberta automaticamente; o comportamento é validado no fluxo manual.

## Migration Plan

Nenhuma migration. As tabelas `Categorias`, `NotasCategorias` e o índice `IX_Categorias_Titulo` já existem desde a Fase 1. A entrega é apenas de código; rollback consiste em reverter o commit, sem alterar o schema nem os dados existentes.

## Open Questions

Nenhuma pendência que altere specs, abordagem ou tarefas. DTA-03 (paginação), DTA-05 (seed) e DTA-07 (testes de integração) continuam em aberto para a Fase 7 ou o pós-MVP e não bloqueiam esta fase.
