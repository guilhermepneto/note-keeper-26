# Tasks

## 1. Domínio — normalização e vínculo N:N

- [x] 1.1 Adicionar `Categoria.NormalizarTitulo(string)` em `src/NoteKeeper.Domain/Categorias/Categoria.cs` e reutilizá-lo em `Criar` e `Renomear`, preservando `Trim`, obrigatoriedade e limite de 60 caracteres; verificar com `dotnet build`.
- [x] 1.2 Adicionar `Nota.DefinirCategorias(IEnumerable<Categoria>)` em `src/NoteKeeper.Domain/Notas/Nota.cs`, limpando a coleção atual e reutilizando `AdicionarCategoria` para evitar duplicatas e rejeitar `null`; verificar com `dotnet build`.
- [x] 1.3 Adicionar testes em `tests/NoteKeeper.Domain.Tests/Notas/NotaTestes.cs` cobrindo substituição da coleção, limpeza com lista vazia, ignorância de duplicatas e rejeição de `null`; confirmar também que `CategoriaTestes` continua verde com `dotnet test tests/NoteKeeper.Domain.Tests`.

## 2. Application — contratos e serviço de categorias

- [x] 2.1 Criar em `src/NoteKeeper.Application/Categorias` os records `DadosCategoria`, `CategoriaDto` e `CategoriaResumoDto`, a interface `IRepositorioCategoria`, o mapeamento para DTO e o `ServicoCategoria` com listar, obter para edição, obter para exclusão, criar, atualizar e excluir; verificar com `dotnet build`.
- [x] 2.2 Criar `tests/NoteKeeper.Application.Tests/Categorias/RepositorioCategoriaFake.cs` e `ServicoCategoriaTestes.cs` cobrindo normalização na criação, duplicidade case-insensitive na criação e na edição, renomear a própria categoria, listagem ordenada com contagem de notas não excluídas, exclusão com envio das notas para a lixeira, exclusão sem notas, categoria inexistente e preservação da data de nota já excluída; verificar com `dotnet test tests/NoteKeeper.Application.Tests`.

## 3. Application — notas com categorias

- [x] 3.1 Estender `DadosNota` com `CategoriaIds` opcional, `NotaDto` com a lista de categorias e o mapeamento correspondente; injetar `IRepositorioCategoria` em `ServicoNota` para resolver os IDs distintos, rejeitar IDs inexistentes com `ExcecaoDeDominio` e chamar `DefinirCategorias` na criação e na atualização; verificar com `dotnet build`.
- [x] 3.2 Atualizar `tests/NoteKeeper.Application.Tests/Notas/ServicoNotaTestes.cs` e os fakes para o novo construtor, cobrindo criação com várias categorias, edição substituindo a seleção, remoção de todas as categorias, categoria inexistente e mapeamento de `NotaDto` com categorias; verificar com `dotnet test tests/NoteKeeper.Application.Tests`.

## 4. Infrastructure — repositório e composição

- [x] 4.1 Implementar `RepositorioCategoria` em `src/NoteKeeper.Infrastructure/Persistencia/Repositorios` com `ObterPorIdAsync`, `ObterComNotasAsync`, `ListarAsync` (ordenada e com notas para contagem), `ListarPorIdsAsync`, `ExisteComTituloAsync`, `AdicionarAsync` e `Remover`, usando rastreamento apenas nas consultas de escrita; verificar com `dotnet build`.
- [x] 4.2 Incluir as categorias em `RepositorioNota.ObterPorIdAsync` e `RepositorioNota.ListarAsync` com `Include(n => n.Categorias)`, mantendo `AsNoTracking` na listagem e o rastreamento na edição; verificar com `dotnet build`.
- [x] 4.3 Registrar `RepositorioCategoria`/`IRepositorioCategoria` em `src/NoteKeeper.Infrastructure/InjecaoDeDependencia.cs` e `ServicoCategoria` em `src/NoteKeeper.Web/Program.cs`, mantendo `IUnidadeDeTrabalho` sobre o mesmo `ContextoNoteKeeper` scoped; verificar com `dotnet build` e, com o LocalDB disponível, abrir a listagem de categorias e de notas sem erro de tradução SQL.

## 5. Web — gestão de categorias

- [x] 5.1 Criar `CategoriaFormularioViewModel`, `CategoriasIndexViewModel` e `ExclusaoCategoriaViewModel` em `src/NoteKeeper.Web/Models`, com DataAnnotations e mensagens em pt-BR; adicionar `@using NoteKeeper.Application.Categorias` ao `_ViewImports.cshtml`; verificar com `dotnet build`.
- [x] 5.2 Criar `CategoriasController` com as actions de listagem, criação, edição e confirmação de exclusão (GET/POST), usando `NotFound()`, `TempData` e tratamento de `ExcecaoDeDominio`; verificar com `dotnet build`.
- [x] 5.3 Criar `Views/Categorias/Index.cshtml`, `Criar.cshtml`, `Editar.cshtml`, `_FormularioCategoria.cshtml` e `Excluir.cshtml`, incluindo a quantidade de notas afetadas e o aviso de envio para a lixeira; verificar navegando por `/categorias`, criando, editando e abrindo a confirmação de exclusão.
- [x] 5.4 Adicionar o link "Categorias" em `src/NoteKeeper.Web/Views/Shared/_Layout.cshtml`, sem interferir no destaque dos modos de notas; verificar acessando a nova seção pela navegação.

## 6. Web — notas com seleção e exibição de categorias

- [x] 6.1 Adicionar `CategoriaIds` e `CategoriasDisponiveis` ao `NotaFormularioViewModel` e renderizar os checkboxes `name="CategoriaIds"` no partial `Views/Notas/_FormularioNota.cshtml`, com estado vazio e link para criar categoria; verificar com `dotnet build`.
- [x] 6.2 Atualizar `NotasController` para receber `ServicoCategoria`, carregar as opções no GET e no POST inválido e enviar os `CategoriaIds` em `DadosNota` na criação e na edição; verificar com `dotnet build`.
- [x] 6.3 Atualizar `Views/Notas/Index.cshtml` para exibir badges com os títulos das categorias em todos os modos; verificar criando uma nota com duas categorias, editando a seleção e conferindo os badges nas listas de ativas, arquivadas e lixeira.

## 7. Integração, verificação manual e documentação

- [x] 7.1 Executar `dotnet test` na solução e confirmar todos os testes de Domain e Application verdes, sem testes de fundação remanescentes e sem migration nova.
- [x] 7.2 Executar o fluxo manual com LocalDB: criar categorias, rejeitar título duplicado, renomear, criar nota sem categoria e com duas categorias, editar a seleção, excluir categoria com notas, confirmar que as notas foram para a lixeira e que os vínculos com outras categorias foram preservados, restaurar uma nota e conferir que o vínculo com a categoria removida não voltou.
- [x] 7.3 Atualizar `README.md` com o status da Fase 3, as rotas de categorias, a seleção múltipla no formulário de nota, a RN-07 e a cobertura de testes, conferindo que o texto corresponde ao comportamento implementado.

## Workflow follow-up

- Arquivar a mudança após a revisão do plano e a implementação aprovada.
- Verificar o resultado arquivado em `openspec/specs/categorias` e no delta aplicado de `openspec/specs/notas`.
