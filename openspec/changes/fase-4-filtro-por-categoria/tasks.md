# Tasks

## 1. Application — filtro de notas

- [ ] 1.1 Estender `FiltroNota` com `CategoriaId` e `SemCategoria`, adicionar `AplicarCategoria` em `src/NoteKeeper.Application/Notas/ConsultasDeNota.cs` e compor o filtro entre `AplicarModo` e `OrdenarParaListagem` em `RepositorioNota.ListarAsync`; verificar com `dotnet build`.
- [ ] 1.2 Atualizar `tests/NoteKeeper.Application.Tests/Notas/RepositorioNotaFake.cs` para aplicar `AplicarCategoria` e adicionar casos em `ConsultasDeNotaTestes.cs` cobrindo categoria em cada modo, nota com várias categorias, filtro "Sem categoria", precedência de `categoriaId` sobre `semCategoria` e ausência de filtro; verificar com `dotnet test tests/NoteKeeper.Application.Tests`.

## 2. Web — listagem, sidebar e estado vazio

- [ ] 2.1 Criar o helper `FiltroDeNotasDaQuery` em `src/NoteKeeper.Web/Models` para normalizar `modo`, `categoriaId` e `semCategoria`, com fallback para ausência de filtro e precedência da categoria; estender `NotasIndexViewModel` com `Filtro` e `Categorias`; verificar com `dotnet build`.
- [ ] 2.2 Atualizar `NotasController.Index` para carregar as categorias da sidebar, validar o `categoriaId` contra elas, montar o `FiltroNota` e passar os dados para a View; verificar com `dotnet build`.
- [ ] 2.3 Criar `Views/Notas/_SidebarCategorias.cshtml` com "Todas", "Sem categoria" e as categorias em ordem alfabética, com destaque do item ativo, e integrá-la ao layout de `Views/Notas/Index.cshtml` em todos os modos; ajustar as mensagens de estado vazio para o filtro ativo; verificar navegando com LocalDB em Ativas, Arquivadas e Lixeira.
- [ ] 2.4 Atualizar `README.md` e a seção 8 de `docs/tdd.md` com os parâmetros `categoriaId` e `semCategoria`, a sidebar, o comportamento em cada modo e o status da Fase 4; conferir que os exemplos de rota documentados funcionam na aplicação.

## 3. Web — preservação do modo e do filtro

- [ ] 3.1 Estender `NotaFormularioViewModel` e `ExclusaoNotaViewModel` com `CategoriaIdFiltro` e `SemCategoria` e adicionar os campos ocultos correspondentes em `_FormularioNota.cshtml`, `Excluir.cshtml` e `ExcluirDefinitivamente.cshtml`; verificar com `dotnet build`.
- [ ] 3.2 Atualizar as actions de `NotasController` (`Index`, `Criar`, `Editar`, `Excluir`, `ConfirmarExclusao`, `Restaurar`, `ExcluirDefinitivamente` e `ConfirmarExclusaoDefinitiva`) para receber e preservar modo, categoria e "Sem categoria", usando o helper de normalização e um redirecionamento comum para a listagem; verificar com `dotnet build`.
- [ ] 3.3 Atualizar os links dos cards, os botões de cancelar e os formulários das ações destrutivas para carregar o modo e o filtro atuais; verificar no fluxo manual que criar, editar, excluir, restaurar e excluir definitivamente retornam à combinação de modo e filtro de origem.
- [ ] 3.4 Complementar `README.md` com o comportamento de preservação do filtro nas ações de nota e com o caso de nota criada fora do filtro ativo; conferir que o texto corresponde ao fluxo manual.

## 4. Verificação final

- [ ] 4.1 Executar `dotnet test` na solução e confirmar todos os testes de Domain e Application verdes, incluindo os novos casos de filtro.
- [ ] 4.2 Executar o fluxo manual com LocalDB: sidebar com "Todas", "Sem categoria" e categorias; filtro em Ativas, Arquivadas e Lixeira; nota com duas categorias aparecendo nos dois filtros; nota sem categoria aparecendo em "Sem categoria"; categoria excluída caindo para "Todas" em link antigo; preservação do estado após criar, editar, excluir, restaurar e excluir definitivamente.
- [ ] 4.3 Confirmar que nenhuma migration foi criada e que `git status` mostra apenas os arquivos de código, views, testes e documentação previstos nesta fase.

## Workflow follow-up

- Arquivar a mudança após a revisão do plano e a implementação aprovada.
- Verificar o delta arquivado em `openspec/specs/notas` e o histórico da Fase 4 no README.
