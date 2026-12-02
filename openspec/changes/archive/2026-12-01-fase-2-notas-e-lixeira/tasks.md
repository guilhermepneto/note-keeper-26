# Tasks

## 1. Domínio — transições de estado

- [x] 1.1 Adicionar `EnviarParaLixeira(DateTime agora)`, `Restaurar()`, `Arquivar()` e `Desarquivar()` em `src/NoteKeeper.Domain/Notas/Nota.cs`, com normalização UTC e comportamento idempotente nas transições de lixeira; verificar com `dotnet build`.
- [x] 1.2 Adicionar testes em `tests/NoteKeeper.Domain.Tests/Notas/NotaTestes.cs` cobrindo marcação, data em UTC, preservação da data na segunda exclusão, limpeza na restauração e alternância da flag de arquivamento; verificar com `dotnet test tests/NoteKeeper.Domain.Tests`.

## 2. Application — filtro, DTOs e serviço

- [x] 2.1 Criar `ModoListagem`, `FiltroNota`, `DadosNota`, `NotaDto` e o mapeamento para DTO em `src/NoteKeeper.Application/Notas`; verificar com `dotnet build`.
- [x] 2.2 Criar as extensões `AplicarModo` e `OrdenarParaListagem` sobre `IQueryable<Nota>` e os testes `ConsultasDeNotaTestes` cobrindo RN-05 (ativas sem excluídas/arquivadas, arquivadas e lixeira); verificar com `dotnet test tests/NoteKeeper.Application.Tests`.
- [x] 2.3 Criar `IRepositorioNota`, `IUnidadeDeTrabalho` (em `Comum`) e `ServicoNota` com os casos de uso de listar, obter para edição, criar, atualizar, enviar para lixeira, restaurar e excluir definitivamente; verificar com `dotnet build`.
- [x] 2.4 Criar `ServicoNotaTestes` com repositório e unidade de trabalho fake, cobrindo criação, atualização preservando cor/lembrete, exclusão lógica, restauração, exclusão definitiva bloqueada fora da lixeira e idempotência (RN-06); remover `TesteDeFundacao.cs`; verificar com `dotnet test tests/NoteKeeper.Application.Tests`.

## 3. Infrastructure — repositório EF e composição

- [x] 3.1 Implementar `RepositorioNota` em `src/NoteKeeper.Infrastructure/Persistencia/Repositorios` usando `IgnoreQueryFilters`, `AsNoTracking`, `AplicarModo` e `OrdenarParaListagem`; `ObterPorIdAsync` deve respeitar o filtro global por padrão e ignorá-lo quando `incluirExcluidas` for `true`; a mesma classe implementa `IUnidadeDeTrabalho`; verificar com `dotnet build`.
- [x] 3.2 Registrar `IRepositorioNota`/`IUnidadeDeTrabalho` em `AdicionarInfraestrutura` como `Scoped`; verificar com `dotnet build` e, com o banco local disponível, executar a listagem real sem erro de tradução SQL.

## 4. Web — ViewModels e controller

- [x] 4.1 Criar `NotaFormularioViewModel` e `NotasIndexViewModel` com DataAnnotations em pt-BR, o helper `RotulosDePrioridade` e a análise de `modo` (ausente/inválido → `Ativas`); verificar com `dotnet build`.
- [x] 4.2 Criar `NotasController` com as actions de listagem, criação, edição, exclusão, restauração e exclusão definitiva, usando POST/Redirect/Get, `NotFound()` para identificadores inexistentes e `TempData` para mensagens; registrar `ServicoNota` no `Program.cs`; verificar com `dotnet build`.

## 5. Web — Views e layout

- [x] 5.1 Atualizar `_Layout.cshtml` para pt-BR com navegação Notas/Arquivadas/Lixeira, remover os links Home/Privacy, manter a rota padrão e fazer `HomeController.Index` redirecionar para `/notas` (mantendo `Error`), além de remover `Views/Home/Index.cshtml` e `Privacy.cshtml`; verificar com `dotnet build` e acesso a `/`.
- [x] 5.2 Criar `Views/Notas/Index.cshtml` com abas de modo, botão "Nova nota", grade de cards, ações por modo, confirmação nas ações destrutivas e estado vazio, ajustando `_ViewImports.cshtml` para os namespaces usados; verificar navegando por `/notas`, `/notas?modo=arquivadas`, `/notas?modo=lixeira` e `/notas?modo=invalido`.
- [x] 5.3 Criar `Views/Notas/Criar.cshtml`, `Views/Notas/Editar.cshtml` e o partial `_FormularioNota.cshtml` com validação, seleção de prioridade e preservação dos valores digitados; verificar enviando um formulário com título vazio e conferindo a mensagem em pt-BR e os demais campos preservados.

## 6. Verificação de integração e documentação

- [x] 6.1 Executar `dotnet test` na solução e confirmar todos os testes de Domain e Application verdes, sem `TesteDeFundacao` remanescente.
- [x] 6.2 Executar o fluxo manual completo com LocalDB: criar nota só com título e prioridade, editar, excluir, restaurar, excluir definitivamente e conferir que a nota some de todos os modos, que o registro foi removido do banco e que a listagem ordena pelas mais recentemente atualizadas.
- [x] 6.3 Atualizar `README.md` (status da Fase 2, funcionalidades entregues, rotas e testes) e verificar que o conteúdo corresponde ao comportamento implementado.

## 7. Confirmação de exclusão em página dedicada

- [x] 7.1 Atualizar `proposal.md`, `specs/lixeira/spec.md` e `design.md` para descrever a confirmação de exclusão em página dedicada (GET/POST), no padrão de criação e edição; validar com `openspec validate "fase-2-notas-e-lixeira" --type change --strict`.
- [x] 7.2 Adicionar `ObterDaLixeiraAsync` em `ServicoNota` e testes em `ServicoNotaTestes` cobrindo nota excluída, ativa e inexistente; verificar com `dotnet test tests/NoteKeeper.Application.Tests`.
- [x] 7.3 Criar `ExclusaoNotaViewModel` e as actions GET/POST de `Excluir` e `ExcluirDefinitivamente` no `NotasController`, retornando `NotFound()` quando a nota não puder ser confirmada; verificar com `dotnet build`.
- [x] 7.4 Criar `Views/Notas/Excluir.cshtml`, `ExcluirDefinitivamente.cshtml` e o partial `_ResumoNota.cshtml`, substituindo os formulários com `confirm()` na `Index` por links para as páginas de confirmação; verificar com `dotnet build` e pelo fluxo HTTP.
- [x] 7.5 Atualizar `README.md` (rotas e telas de confirmação) e executar `dotnet test` na solução.

## Workflow follow-up

- Arquivar a mudança após a revisão do plano e a implementação aprovada.
- Verificar o resultado arquivado em `openspec/specs/notas` e `openspec/specs/lixeira`.
