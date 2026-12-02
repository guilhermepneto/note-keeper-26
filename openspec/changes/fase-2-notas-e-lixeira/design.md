# Design

## Context

A Fase 1 entregou `Nota`, `Categoria`, `ContextoNoteKeeper`, as configurações de EF Core e a migration inicial. Não existe código em `NoteKeeper.Application`, nenhum repositório, controller de notas ou view de negócio — o projeto Web ainda é o template MVC.

Restrições que moldam esta fase:

- `Nota` já possui `Excluida`, `ExcluidaEm`, `Cor`, `LembreteEm`, `Fixada` e `Arquivada`, mas não expõe transições de lixeira.
- `Nota.Atualizar` exige cor e lembrete; como a UI desses campos só chega na Fase 6, a edição precisa preservar os valores atuais.
- O filtro global `Excluida == false` já existe em `ConfiguracaoNota`.
- Não há projeto de testes de Infrastructure; os testes vivem em Domain e Application (DTA-07 adia testes de integração).
- Nenhuma alteração de schema é necessária.

Motivação e escopo: ver [proposal.md](proposal.md). Comportamento esperado: ver [specs/notas/spec.md](specs/notas/spec.md) e [specs/lixeira/spec.md](specs/lixeira/spec.md).

## Goals / Non-Goals

**Goals:**

- Casos de uso de notas com contratos que não vazam EF para a Application.
- Regras de visibilidade por modo (RN-05) e transições de lixeira (RN-06) testáveis sem banco.
- Formulários de criação/edição com validação em pt-BR e mensagens consistentes.
- Primeira fatia vertical navegável: listar → criar → editar → excluir → restaurar → excluir definitivamente.

**Non-Goals:**

- Categorias, vínculo N:N e exclusão em cascata (Fase 3, RN-07).
- Filtro por categoria, busca, fixação e arquivamento efetivo (Fases 4 e 5).
- UI de cores e lembretes (Fase 6); apenas preservar os valores existentes.
- Paginação (DTA-03), seed (DTA-05), autenticação e testes de integração (DTA-07).

## Decisions

### D1 — Contratos da Application

A Application define as interfaces que o serviço consome, sem referência a EF Core:

```csharp
namespace NoteKeeper.Application.Notas;

public interface IRepositorioNota
{
    Task<Nota?> ObterPorIdAsync(Guid id, bool incluirExcluidas, CancellationToken ct = default);
    Task<IReadOnlyList<Nota>> ListarAsync(FiltroNota filtro, CancellationToken ct = default);
    Task AdicionarAsync(Nota nota, CancellationToken ct = default);
    void Remover(Nota nota);
}
```

```csharp
namespace NoteKeeper.Application.Comum;

public interface IUnidadeDeTrabalho
{
    Task<int> SalvarAlteracoesAsync(CancellationToken ct = default);
}
```

`IUnidadeDeTrabalho` é o contrato citado na seção 4 do TDD e permite que `ServicoNota` controle quando a transação é confirmada, sem conhecer `DbContext`.

**Alternativa descartada:** injetar `ContextoNoteKeeper` no serviço. Isso inverteria a dependência (Application → Infrastructure) e contrariaria a Clean Architecture.

### D2 — Filtro explícito e reutilizável

`FiltroNota` nasce mínimo e extensível para as próximas fases:

```csharp
public sealed record FiltroNota
{
    public ModoListagem Modo { get; init; } = ModoListagem.Ativas;
}

public enum ModoListagem
{
    Ativas = 0,
    Arquivadas = 1,
    Lixeira = 2
}
```

As regras de visibilidade e ordenação ficam em extensões de `IQueryable<Nota>` na Application:

```csharp
public static IQueryable<Nota> AplicarModo(this IQueryable<Nota> consulta, ModoListagem modo) =>
    modo switch
    {
        ModoListagem.Ativas => consulta.Where(n => !n.Excluida && !n.Arquivada),
        ModoListagem.Arquivadas => consulta.Where(n => !n.Excluida && n.Arquivada),
        ModoListagem.Lixeira => consulta.Where(n => n.Excluida),
        _ => throw new ArgumentOutOfRangeException(nameof(modo))
    };

public static IQueryable<Nota> OrdenarParaListagem(this IQueryable<Nota> consulta, ModoListagem modo) =>
    modo == ModoListagem.Lixeira
        ? consulta.OrderByDescending(n => n.ExcluidaEm)
        : consulta.OrderByDescending(n => n.AtualizadaEm ?? n.CriadaEm);
```

O repositório EF aplica `IgnoreQueryFilters()` e reutiliza essas extensões, inclusive no modo ativas:

```csharp
return await _contexto.Notas
    .IgnoreQueryFilters()
    .AsNoTracking()
    .AplicarModo(filtro.Modo)
    .OrdenarParaListagem(filtro.Modo)
    .ToListAsync(ct);
```

**Por quê:** os predicados ficam em um único lugar, são cobertos por testes de Application com LINQ to Objects e não dependem de banco. O `switch` é exaustivo e lança em modo desconhecido, evitando que um novo modo caia silenciosamente na lixeira ou em notas excluídas.

**Alternativa descartada:** filtrar só com o filtro global e usar `IgnoreQueryFilters()` apenas na lixeira. Duplicaria predicados por modo, deixaria a RN-05 sem teste automatizado e criaria dois caminhos de consulta diferentes.

**Trade-off:** usar `IgnoreQueryFilters()` em todas as listagens exige que o predicado de exclusão esteja sempre presente em `AplicarModo`. Isso é mitigado pelo teste unitário de `AplicarModo` e pelo `switch` fechado.

### D3 — Transições de lixeira e arquivamento no domínio

`Nota` ganha transições idempotentes para exclusão lógica:

```csharp
public void EnviarParaLixeira(DateTime agora)
{
    if (Excluida)
    {
        return; // preserva a data original
    }

    Excluida = true;
    ExcluidaEm = NormalizarUtc(agora);
}

public void Restaurar()
{
    Excluida = false;
    ExcluidaEm = null;
}
```

`NormalizarUtc` segue a mesma regra já usada por `NormalizarLembrete`: `Unspecified` é tratado como UTC; `Local` é convertido. O serviço passa `DateTime.UtcNow`, mas a API recebe a data por parâmetro para manter o domínio determinístico nos testes.

Também são adicionados `Arquivar()` e `Desarquivar()` (flags simples, sem data). Eles não têm UI nesta fase, mas são necessários para representar e testar o modo **arquivadas** e preparam a Fase 5 sem duplicar a transição depois.

**Alternativa descartada:** expor `set` público em `Excluida`/`ExcluidaEm`/`Arquivada` e deixar o serviço mutar. Quebraria as invariantes que a Fase 1 centralizou no domínio.

### D4 — Serviço de aplicação e resultados

`ServicoNota` orquestra repositório, unidade de trabalho e domínio:

| Método | Retorno | Regra |
|---|---|---|
| `ListarAsync(FiltroNota)` | `IReadOnlyList<NotaDto>` | Delega ao repositório e mapeia |
| `ObterParaEdicaoAsync(Guid)` | `NotaDto?` | `null` se não existir ou estiver excluída |
| `ObterDaLixeiraAsync(Guid)` | `NotaDto?` | `null` se não existir ou não estiver excluída |
| `CriarAsync(DadosNota)` | `Guid` | Cria, adiciona e salva |
| `AtualizarAsync(Guid, DadosNota)` | `bool` | `false` se não existir/estiver excluída; preserva `Cor` e `LembreteEm` |
| `EnviarParaLixeiraAsync(Guid)` | `bool` | `false` se não existir; idempotente se já excluída |
| `RestaurarAsync(Guid)` | `bool` | `false` se não existir; idempotente se já ativa |
| `ExcluirDefinitivamenteAsync(Guid)` | `bool` | `false` se não existir; lança `ExcecaoDeDominio` se não estiver na lixeira |

Convenções:

- **Não encontrado** é um resultado normal (`null`/`false`), não exceção.
- **Transição inválida** (exclusão definitiva fora da lixeira) é violação de regra e lança `ExcecaoDeDominio`.
- O controller traduz `false` em `NotFound()` e `ExcecaoDeDominio` em mensagem de erro.

### D5 — DTOs de entrada e saída

```csharp
public sealed record DadosNota(string Titulo, string? Descricao, Prioridade Prioridade);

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
    DateTime? AtualizadaEm);
```

`DadosNota` contém apenas o que a Fase 2 edita. Na atualização, o serviço chama `nota.Atualizar(dados.Titulo, dados.Descricao, dados.Prioridade, nota.Cor, nota.LembreteEm)`, preservando os atributos das fases seguintes. `NotaDto` evita que as Views dependam da entidade e dá liberdade para a UI evoluir.

**Alternativa descartada:** devolver `Nota` diretamente às Views. Acoplaria a apresentação ao modelo de domínio e exporia detalhes que a UI ainda não deve editar.

### D6 — Rotas e controller

`NotasController` usa roteamento por atributo para conviver com a rota padrão:

| Verbo e rota | Action | Comportamento |
|---|---|---|
| `GET /notas` | `Index(string? modo)` | Lista conforme o modo (padrão `Ativas`) |
| `GET /notas/criar` | `Criar()` | Formulário vazio |
| `POST /notas/criar` | `Criar(NotaFormularioViewModel)` | Valida, cria e redireciona |
| `GET /notas/{id:guid}/editar` | `Editar(Guid id)` | Formulário preenchido ou 404 |
| `POST /notas/{id:guid}/editar` | `Editar(Guid id, NotaFormularioViewModel)` | Valida, atualiza e redireciona |
| `GET /notas/{id:guid}/excluir` | `Excluir(Guid id)` | Página de confirmação do envio para a lixeira, ou 404 |
| `POST /notas/{id:guid}/excluir` | `Excluir(Guid id)` | Confirma e envia para a lixeira |
| `POST /notas/{id:guid}/restaurar` | `Restaurar(Guid id)` | Restaura |
| `GET /notas/{id:guid}/excluir-definitivamente` | `ExcluirDefinitivamente(Guid id)` | Página de confirmação da exclusão definitiva, ou 404 |
| `POST /notas/{id:guid}/excluir-definitivamente` | `ExcluirDefinitivamente(Guid id)` | Confirma e remove em definitivo |

- Todas as actions de escrita usam POST/Redirect/Get e gravam uma mensagem em `TempData`.
- As exclusões usam GET para exibir a confirmação e POST para executar; a página de confirmação carrega o `modo` apenas para o link de cancelar.
- O formulário carrega `modo` em campo oculto para o redirect voltar ao modo de origem.
- `modo` é analisado comparando os nomes dos valores do enum sem diferenciar maiúsculas de minúsculas; valor ausente ou inválido vira `Ativas`.
- Erros de `ExcecaoDeDominio` capturados no controller viram `ModelState` (formulários) ou `TempData` (ações destrutivas).

### D7 — ViewModels e validação

`NotaFormularioViewModel` (Web/Models) usa DataAnnotations com mensagens em pt-BR:

```csharp
public sealed class NotaFormularioViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(Nota.TamanhoMaximoTitulo,
        ErrorMessage = "O título deve ter no máximo 120 caracteres.")]
    public string? Titulo { get; set; }

    [StringLength(Nota.TamanhoMaximoDescricao,
        ErrorMessage = "A descrição deve ter no máximo 4.000 caracteres.")]
    public string? Descricao { get; set; }

    [EnumDataType(typeof(Prioridade), ErrorMessage = "Selecione uma prioridade válida.")]
    public Prioridade Prioridade { get; set; } = Prioridade.Media;

    public ModoListagem Modo { get; set; } = ModoListagem.Ativas;
}
```

- `NotasIndexViewModel` agrupa `ModoListagem Modo` e `IReadOnlyList<NotaDto> Notas`.
- `ExclusaoNotaViewModel` agrupa `Id`, `Titulo`, `Descricao`, `Prioridade`, `ExcluidaEm` e `Modo`, servindo às páginas `Excluir` e `ExcluirDefinitivamente`.
- Os rótulos acentuados das prioridades (`Média`, `Urgente` etc.) ficam em um helper de apresentação (`RotulosDePrioridade`), sem alterar os valores do enum.
- A validação de domínio continua sendo a última linha de defesa: mesmo que a ViewModel passe, `Nota.Criar`/`Atualizar` revalidam.

### D8 — Views e layout

- `Views/Notas/Index.cshtml`: abas de modo, botão "Nova nota" no modo ativas, grade de cards Bootstrap e estado vazio por modo.
  - Ativas: "Editar" e "Excluir".
  - Lixeira: "Restaurar" e "Excluir definitivamente", com data de exclusão.
  - Arquivadas: estado vazio nesta fase, sem ações.
- `Views/Notas/Criar.cshtml` e `Editar.cshtml` compartilham o partial `_FormularioNota.cshtml`.
- `Views/Notas/Excluir.cshtml` e `ExcluirDefinitivamente.cshtml` são páginas de confirmação dedicadas, com o partial `_ResumoNota.cshtml` (título, descrição e prioridade) e botões Confirmar/Cancelar. A `Index` aponta para essas páginas com links GET; a ação só executa no POST da confirmação, sem `confirm()` em JavaScript.
- `_Layout.cshtml` passa a ter marca "NoteKeeper", navegação Notas/Arquivadas/Lixeira e idioma `pt-BR`. Os links Home/Privacy do template são removidos.
- A rota padrão continua `{controller=Home}/{action=Index}/{id?}`; `HomeController.Index` apenas redireciona para `/notas`, e `Views/Home/Index.cshtml`/`Privacy.cshtml` são removidas. Manter a rota padrão evita conflito com o roteamento por atributo de `NotasController` (ações com atributo não são alcançáveis pela rota convencional). `HomeController.Error` permanece para o `UseExceptionHandler`.

### D9 — Composição de dependências

- `Infrastructure/InjecaoDeDependencia.cs`: registra `RepositorioNota` como `Scoped` e resolve `IRepositorioNota` e `IUnidadeDeTrabalho` para a mesma instância (`sp.GetRequiredService<RepositorioNota>()`), reaproveitando o `ContextoNoteKeeper` já registrado.
- `RepositorioNota` implementa as duas interfaces (`RepositorioNota : IRepositorioNota, IUnidadeDeTrabalho`) para evitar dois objetos sobre o mesmo contexto na mesma requisição.
- `ServicoNota` é registrado no `Program.cs` do Web como `Scoped`. Não é criada uma extensão `AdicionarAplicacao` nesta fase para não adicionar o pacote de DI à Application.

### D10 — Testes

- **Domain** (`NotaTestes`): `EnviarParaLixeira` marca a nota e preenche a data em UTC; segunda chamada preserva a data; `Restaurar` limpa os dois campos; `Restaurar` em nota ativa é inofensivo; `Arquivar`/`Desarquivar` alternam a flag.
- **Application** (`ConsultasDeNotaTestes`): `AplicarModo` cobre RN-05 (ativas excluem excluídas e arquivadas; arquivadas; lixeira) usando listas em memória com `AsQueryable()`. A ordenação não é testada aqui porque `CriadaEm`/`AtualizadaEm` são preenchidas pelo `SaveChanges`; ela é verificada no fluxo manual da tarefa 6.2.
- **Application** (`ServicoNotaTestes`): com repositório e unidade de trabalho fake, cobre criação, atualização preservando cor/lembrete, exclusão lógica, restauração, exclusão definitiva bloqueada fora da lixeira e idempotência (RN-06). `ObterDaLixeiraAsync` retorna o DTO apenas para nota excluída e `null` para nota ativa ou inexistente.
- `TesteDeFundacao.cs` é removido.

## Risks / Trade-offs

- **Expressão de ordenação no SQL** → `AtualizadaEm ?? CriadaEm` vira `COALESCE` e é suportado pelo SQL Server; validar na execução local da listagem.
- **Bypass do filtro global** → todo acesso de listagem passa por `AplicarModo`, que sempre inclui o predicado de `Excluida`; `ObterPorIdAsync` usa o filtro global por padrão e só o ignora quando `incluirExcluidas` é `true`.
- **Validação pt-BR apenas no servidor** → a validação client-side do jQuery pode exibir mensagens padrão em inglês até a Fase 7; o servidor é a fonte de verdade e bloqueia qualquer entrada inválida.
- **Sem testes de integração** → a tradução EF das consultas não é coberta automaticamente (DTA-07); o teste das extensões cobre a semântica, e a verificação manual cobre a listagem real.
- **POST duplicado** → transições de lixeira são idempotentes, evitando sobrescrever `ExcluidaEm` ou falhar em duplo clique.
- **Exclusão definitiva com vínculos** → a cascata do banco na tabela `NotasCategorias` já está configurada na Fase 1; não há UI de categorias nesta fase, mas registros existentes continuam íntegros.

## Migration Plan

Nenhuma migration. O schema já contém `Excluida` e `ExcluidaEm`, e a aplicação continua sem aplicar migrations no start (DTA-06). A entrega é apenas de código; rollback consiste em reverter o commit, sem impacto nos dados existentes.

## Open Questions

Nenhuma pendência que altere specs, abordagem ou tarefas. DTA-03 (paginação) e DTA-05 (seed) continuam em aberto para a Fase 7 e não bloqueiam esta fase.
