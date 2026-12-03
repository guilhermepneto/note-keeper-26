# Proposal

## Why

A Fase 2 entregou o CRUD de notas e a lixeira, mas ainda não existe nenhuma forma de organizar as notas: não há categorias nem vínculo entre notas e categorias. A Fase 3 (F2 e F3 do PRD) fecha essa lacuna e é pré-requisito para o filtro por categoria da Fase 4. Sem ela, o produto não cumpre a proposta de valor de organização por categorias.

## What Changes

- Adiciona a camada Application de categorias: `IRepositorioCategoria`, `ServicoCategoria`, `DadosCategoria`, `CategoriaDto` e `CategoriaResumoDto`, com a unicidade do título validada na Application (DTA-04).
- Adiciona `CategoriasController` e Views Razor de listagem, criação, edição e confirmação de exclusão, com rotas em pt-BR (`/categorias`, `/categorias/criar`, `/categorias/{id}/editar`, `/categorias/{id}/excluir`).
- Permite selecionar zero, uma ou várias categorias no formulário de nota, tanto na criação quanto na edição, e exibe as categorias de cada nota na listagem.
- Adiciona `Nota.DefinirCategorias` e estende `DadosNota`/`NotaDto` para transportar os vínculos; o repositório de notas passa a carregar as categorias nas consultas de listagem e edição.
- Implementa a RN-07: excluir uma categoria remove a categoria e envia para a lixeira todas as notas não excluídas vinculadas a ela, preservando os vínculos com outras categorias. A confirmação é uma página dedicada (GET exibe, POST executa), no padrão das exclusões da Fase 2.
- Atualiza o layout com navegação para Categorias e acrescenta testes de Domain e Application para RN-03, RN-04 e RN-07.

Fora desta fase: filtro da listagem por categoria (F4, Fase 4), busca, fixação, arquivamento, cores e lembretes na interface. Nenhuma alteração de schema ou migration é necessária: as tabelas `Categorias` e `NotasCategorias` já existem desde a Fase 1.

## Capabilities

### New Capabilities

- `categorias`: CRUD de categorias com título obrigatório, único sem diferenciar maiúsculas/minúsculas e limitado a 60 caracteres; exclusão de categoria com envio das notas vinculadas para a lixeira.

### Modified Capabilities

- `notas`: criação e edição passam a aceitar zero, uma ou várias categorias, e a listagem exibe as categorias de cada nota.

## Impact

- **Domínio:** `src/NoteKeeper.Domain/Notas/Nota.cs` ganha `DefinirCategorias`; o relacionamento N:N e as transições de lixeira já existem.
- **Application:** novos contratos, DTOs e serviço em `src/NoteKeeper.Application/Categorias`; `ServicoNota`, `DadosNota`, `NotaDto` e o mapeamento são estendidos; os testes existentes de `ServicoNota` passam a receber um repositório de categorias fake.
- **Infrastructure:** novo `RepositorioCategoria` e ajuste de `RepositorioNota` para incluir categorias; registro na composição de DI. Nenhuma migration nova.
- **Web:** `CategoriasController`, ViewModels, Views e partials; `NotasController` e o formulário de nota recebem a seleção de categorias; `_Layout.cshtml` ganha o link Categorias.
- **Testes:** `tests/NoteKeeper.Domain.Tests` cobre `DefinirCategorias`; `tests/NoteKeeper.Application.Tests` cobre RN-03, RN-04 e RN-07 com repositórios e unidade de trabalho fakes.
- **Dependências:** nenhum pacote novo; reaproveita EF Core, MSTest e Bootstrap já configurados.
