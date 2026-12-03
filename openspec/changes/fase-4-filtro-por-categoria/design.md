# Design

## Context

A Fase 3 deixou a listagem de notas funcional por modo, mas sem filtro por categoria. O que já existe e molda esta fase:

- `FiltroNota` transporta apenas `Modo`; `ConsultasDeNota` expõe `AplicarModo` e `OrdenarParaListagem` sobre `IQueryable<Nota>`.
- `RepositorioNota.ListarAsync` usa `IgnoreQueryFilters()`, `AsNoTracking()`, `Include(n => n.Categorias)` e aplica modo e ordenação.
- `ServicoNota.ListarAsync` recebe `FiltroNota` e devolve `NotaDto`; a listagem não conhece categorias fora dos vínculos das notas.
- `ServicoCategoria.ListarAsync` devolve `CategoriaDto` ordenado por título, com contagem de notas não excluídas.
- `NotasController.Index` lê somente `modo`, monta `NotasIndexViewModel` e a View não tem sidebar.
- Links de criação, edição, exclusão, restauração e exclusão definitiva carregam apenas `modo`; não há estado de filtro a preservar.
- Não há projeto de testes Web; a cobertura vive em Domain e Application (DTA-07).
- Nenhuma migration é necessária: o relacionamento N:N já está no schema.

Motivação e escopo: ver [proposal.md](proposal.md). Comportamento esperado: ver [specs/notas/spec.md](specs/notas/spec.md). Decisões do produto para esta fase: o filtro vale em **todos os modos** e a sidebar inclui **Sem categoria**.

## Goals / Non-Goals

**Goals:**

- Normalizar `modo`, `categoriaId` e `semCategoria` em um único ponto, com fallback silencioso para ausência de filtro quando o identificador for inválido ou inexistente.
- Aplicar o filtro no `IQueryable` antes da ordenação, preservando a ordenação atual de cada modo.
- Exibir sidebar com "Todas", "Sem categoria" e categorias em ordem alfabética, com o item ativo destacado.
- Preservar modo e filtro em todas as ações existentes de nota.
- Manter a RN-08: no modo Ativas, o filtro nunca mostra notas arquivadas nem na lixeira.

**Non-Goals:**

- Busca textual (F6), fixação e arquivamento pela interface (F5 e F7).
- Filtro por várias categorias simultâneas, hierarquia de categorias ou filtro persistido em sessão/cookie.
- Contagem de notas por categoria na sidebar; a contagem de `CategoriaDto` não reflete o modo atual e poderia enganar.
- Paginação, seed, testes de integração e mudanças de schema.
- Filtro por categoria na tela de gestão `/categorias`.

## Decisions

### D1 — Contrato da query string e normalização

A listagem aceita três parâmetros:

| Parâmetro | Valores | Comportamento |
|---|---|---|
| `modo` | `ativas`, `arquivadas`, `lixeira` | Mantém a regra atual; ausente ou inválido cai em `ativas`. |
| `categoriaId` | GUID de uma categoria existente | Filtra notas vinculadas à categoria. |
| `semCategoria` | `true` | Filtra notas sem nenhum vínculo, somente quando não houver `categoriaId` válido. |

Regras de normalização:

1. `categoriaId` só é aceito se for um GUID e existir na lista de categorias carregada para a sidebar; caso contrário, vira `null`.
2. `semCategoria` só é `true` quando não houver `categoriaId` válido. Se ambos vierem, a categoria prevalece.
3. `modo` continua sendo normalizado por `ModoListagemDaQuery`.

O controller já precisa carregar as categorias para a sidebar; reutiliza essa lista para validar o identificador, sem consulta extra. A normalização fica em um helper Web (`FiltroDeNotasDaQuery`) para que `Index`, formulários e confirmações usem a mesma regra.

`FiltroNota` passa a ser:

```csharp
public sealed record FiltroNota
{
    public ModoListagem Modo { get; init; } = ModoListagem.Ativas;
    public Guid? CategoriaId { get; init; }
    public bool SemCategoria { get; init; }
}
```

**Alternativa descartada:** devolver 404 ou mensagem de erro para categoria inexistente. A categoria pode ter sido excluída enquanto o link estava aberto; cair para "Todas" é consistente com o modo inválido e não quebra a navegação.

**Alternativa descartada:** usar `categoriaId=sem-categoria` como sentinela. Misturar um valor especial em um campo de GUID dificulta a validação e o model binding; `semCategoria=true` é explícito.

### D2 — Aplicação do filtro na consulta

`ConsultasDeNota` ganha uma extensão independente de modo:

```csharp
public static IQueryable<Nota> AplicarCategoria(
    this IQueryable<Nota> consulta,
    Guid? categoriaId,
    bool semCategoria)
{
    if (categoriaId is Guid id)
    {
        return consulta.Where(n => n.Categorias.Any(c => c.Id == id));
    }

    if (semCategoria)
    {
        return consulta.Where(n => !n.Categorias.Any());
    }

    return consulta;
}
```

`RepositorioNota.ListarAsync` passa a compor:

```csharp
.AplicarModo(filtro.Modo)
.AplicarCategoria(filtro.CategoriaId, filtro.SemCategoria)
.OrdenarParaListagem(filtro.Modo)
```

- O filtro acontece depois do modo: em Ativas, a consulta já exclui arquivadas e lixeira, então a RN-08 continua garantida; em Arquivadas e Lixeira, o modo é a porta de entrada e a categoria apenas restringe dentro dele.
- `Any()` e `!Any()` são traduzidos para `EXISTS`/`NOT EXISTS` no SQL Server e usam a tabela de junção já existente.
- `AplicarModo` e `OrdenarParaListagem` permanecem intactas; os testes existentes de modos não mudam.
- A validação de existência fica no Web porque ele já carrega a lista de categorias. A Application não faz consulta adicional nem conhece regras de navegação.

**Alternativa descartada:** filtrar em memória depois de carregar todas as notas. Desperdiça dados e não escala, além de contrariar o padrão atual de consultas traduzidas pelo EF Core.

**Alternativa descartada:** fazer `Include` condicional das categorias. A listagem já precisa das categorias para exibir os badges em todos os modos; manter o `Include` é mais simples e o volume do MVP é pequeno.

### D3 — Sidebar, view model e estado vazio

`NotasIndexViewModel` passa a expor o filtro completo e as categorias da sidebar:

```csharp
public sealed class NotasIndexViewModel
{
    public FiltroNota Filtro { get; init; } = new();
    public IReadOnlyList<CategoriaResumoDto> Categorias { get; init; }
        = Array.Empty<CategoriaResumoDto>();
    public IReadOnlyList<NotaDto> Notas { get; init; }
        = Array.Empty<NotaDto>();
}
```

`NotasController.Index`:

1. Normaliza `modo`, `categoriaId` e `semCategoria`.
2. Carrega `ServicoCategoria.ListarAsync` e projeta para `CategoriaResumoDto` (reutilizando o helper privado que já alimenta o formulário de nota).
3. Valida `categoriaId` contra essa lista e monta o `FiltroNota`.
4. Chama `ServicoNota.ListarAsync(filtro)`.
5. Devolve a View com notas, categorias e filtro.

A sidebar é um partial `Views/Notas/_SidebarCategorias.cshtml`, renderizado apenas em `Views/Notas/Index.cshtml`:

- "Todas": link para `Index` com o modo atual e sem filtro.
- "Sem categoria": link com o modo atual e `semCategoria=true`.
- Categorias: um link por categoria com `categoriaId` e o modo atual.
- O item ativo recebe a classe `active` quando `Filtro.CategoriaId` ou `Filtro.SemCategoria` corresponde; "Todas" fica ativo quando não há filtro.
- A lista de categorias usa a ordem alfabética de `ServicoCategoria.ListarAsync`.
- A sidebar aparece em Ativas, Arquivadas e Lixeira. O layout da página usa uma coluna lateral e uma coluna de conteúdo, empilhando no mobile.
- Não há contagem por categoria na sidebar. A contagem existente em `CategoriaDto` inclui notas de todos os estados e não corresponde ao modo atual.

O estado vazio passa a considerar o filtro:

- Sem filtro: mantém as mensagens atuais por modo.
- Com categoria: "Nenhuma nota nesta categoria." (ou "Nenhuma nota arquivada nesta categoria." / "Nenhuma nota na lixeira desta categoria.").
- Com "Sem categoria": "Nenhuma nota sem categoria." no modo correspondente.

### D4 — Preservação do modo e do filtro

Os ViewModels de formulário e confirmação ganham o estado de origem:

```csharp
// NotaFormularioViewModel
public Guid? CategoriaIdFiltro { get; set; }
public bool SemCategoria { get; set; }

// ExclusaoNotaViewModel
public Guid? CategoriaIdFiltro { get; init; }
public bool SemCategoria { get; init; }
```

`Modo` já existe nos dois ViewModels e é mantido. As Views incluem campos ocultos para os três valores:

```html
<input type="hidden" asp-for="Modo" />
<input type="hidden" asp-for="CategoriaIdFiltro" />
<input type="hidden" asp-for="SemCategoria" />
```

As actions recebem `string? modo`, `string? categoriaId` e `bool? semCategoria` e usam o mesmo helper de normalização. Os redirecionamentos usam um helper privado que devolve `RedirectToAction(nameof(Index), valores)` com modo e filtro; após criar, editar, excluir, restaurar ou excluir definitivamente, o usuário volta à combinação de origem. Os links "Cancelar" e os links dos cards carregam os mesmos valores.

Comportamentos esperados:

- Criar uma nota a partir de um filtro mantém o filtro no retorno, mesmo que a nota criada não pertença à categoria selecionada; nesse caso ela não aparece na lista filtrada, mas a mensagem de sucesso é exibida e o usuário pode clicar em "Todas".
- Editar uma nota removendo a categoria do filtro faz a nota sumir da listagem filtrada após o retorno.
- Restaurar uma nota na lixeira filtrada mantém o filtro da lixeira; a nota restaurada deixa de aparecer ali por não estar mais excluída.
- Excluir uma categoria continua redirecionando para `/categorias`; a próxima visita a `/notas` com aquele `categoriaId` cai para "Todas" porque o identificador não existe mais.

**Alternativa descartada:** manter o filtro em `TempData`. Isso complicaria links diretos e recarregamentos; a query string é a fonte de verdade, como o `modo` já é hoje.

### D5 — Testes

- `tests/NoteKeeper.Application.Tests/Notas/ConsultasDeNotaTestes.cs` ganha casos de:
  - filtro por categoria no modo Ativas;
  - filtro por categoria no modo Arquivadas;
  - filtro por categoria no modo Lixeira;
  - nota vinculada a duas categorias aparecendo nos dois filtros;
  - filtro "Sem categoria" em cada modo;
  - precedência de `categoriaId` sobre `semCategoria`;
  - ausência de filtro mantendo o comportamento atual.
- `RepositorioNotaFake.ListarAsync` passa a chamar `AplicarCategoria` entre `AplicarModo` e `OrdenarParaListagem`.
- Os testes de `ServicoNota` e `ServicoCategoria` não mudam.
- A normalização de query string e o comportamento dos links são verificados no fluxo manual com LocalDB, já que não há projeto de testes Web (DTA-07).

### D6 — Documentação

- `README.md`: status da Fase 4, parâmetros `categoriaId` e `semCategoria`, sidebar e comportamento do filtro em cada modo.
- `docs/tdd.md`: seção 8 (rotas) ganha os parâmetros de filtro e a seção de status/roadmap passa a marcar a Fase 4 como concluída somente após a implementação.
- Nenhuma decisão em aberto do TDD é fechada por esta fase; DTA-03, DTA-05, DTA-06, DTA-07, DTA-08 e DTA-09 continuam como estão.

## Risks / Trade-offs

- **Link antigo para categoria excluída** → o filtro cai silenciosamente para "Todas". É consistente com modo inválido, mas o usuário pode não entender por que o filtro sumiu; a sidebar deixa claro que "Todas" está ativo.
- **Nota criada fora do filtro ativo** → a mensagem de sucesso aparece, mas a nota não está na lista filtrada. O retorno preserva o contexto de origem e o usuário pode limpar o filtro.
- **Notas de categoria excluída** → ao excluir uma categoria, os vínculos são removidos e as notas passam a aparecer em "Sem categoria" na lixeira. É a consequência esperada da RN-07.
- **Custo de carregar categorias em toda listagem** → uma consulta pequena e ordenada por título. O MVP é individual e o volume é baixo.
- **Duas fontes de verdade para o filtro (query string e campos ocultos)** → os campos ocultos são apenas transporte de estado; qualquer valor inválido é normalizado novamente no POST.
- **Sem testes Web automatizados** → a composição de links e a preservação de estado são validadas no roteiro manual; a regra de consulta fica coberta na Application.

## Migration Plan

Nenhuma migration. O filtro usa a tabela `NotasCategorias` já existente. O rollback consiste em reverter o commit; não há alteração de schema nem de dados.

## Open Questions

Nenhuma pendência que altere specs, abordagem ou tarefas. As decisões de produto desta fase foram fechadas: o filtro vale em todos os modos e "Sem categoria" faz parte da sidebar. Os pontos em aberto do PRD e do TDD continuam inalterados.
