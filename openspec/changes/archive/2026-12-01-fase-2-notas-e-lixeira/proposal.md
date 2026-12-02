# Proposal

## Why

A Fase 1 entregou o modelo de domínio, o `DbContext` e a migration inicial, mas a aplicação ainda não tem nenhuma tela de negócio: não é possível criar, listar, editar nem excluir notas. A Fase 2 entrega a primeira fatia vertical utilizável (F1 e F8 do PRD), com CRUD de notas e lixeira reversível, permitindo validar o fluxo principal antes de introduzir categorias.

## What Changes

- Adiciona a camada Application de notas: `IRepositorioNota`, `IUnidadeDeTrabalho`, `ServicoNota`, DTOs de entrada/saída, `FiltroNota` e `ModoListagem`.
- Adiciona transições de exclusão lógica ao domínio de `Nota` (`EnviarParaLixeira` e `Restaurar`), mantendo `ExcluidaEm` em UTC, além de `Arquivar`/`Desarquivar` (sem UI nesta fase) para representar e testar o modo arquivadas.
- Adiciona `NotasController` e Views Razor de listagem, criação, edição e confirmação de exclusão, com rotas em pt-BR (`/notas`, `/notas/criar`, `/notas/{id}/editar`, `/notas/{id}/excluir`).
- Adiciona os modos de listagem **ativas**, **arquivadas** (ainda sem conteúdo nesta fase) e **lixeira**, selecionados por `?modo=`.
- Adiciona restauração e exclusão definitiva, permitidas apenas para notas que estão na lixeira.
- Trata cada exclusão em uma página de confirmação dedicada (GET exibe os dados da nota, POST executa), no mesmo padrão de criação e edição.
- Atualiza o layout base com navegação entre Notas, Arquivadas e Lixeira; a raiz passa a direcionar para `/notas`.
- Adiciona testes de Application para RN-05 e RN-06 e testes de domínio para as novas transições.
- Remove o teste de fundação da Application e substitui por testes dos casos de uso.

Fora desta fase: categorias, vínculo N:N, filtro por categoria, busca, fixação, arquivamento efetivo, cores e lembretes na interface. Nenhuma alteração de schema ou migration é necessária.

## Capabilities

### New Capabilities

- `notas`: criação, edição, validação e listagem de notas, incluindo os modos de listagem ativas/arquivadas/lixeira.
- `lixeira`: exclusão lógica, restauração e exclusão definitiva de notas, com as regras de acesso por estado.

### Modified Capabilities

Nenhuma — o projeto ainda não possui specs em `openspec/specs/`.

## Impact

- **Domínio:** `src/NoteKeeper.Domain/Notas/Nota.cs` ganha as transições de lixeira, restauração e arquivamento.
- **Application:** novos casos de uso, DTOs e interfaces em `src/NoteKeeper.Application`.
- **Infrastructure:** `RepositorioNota` com EF Core e registro na composição de DI.
- **Web:** `NotasController`, ViewModels com DataAnnotations, Views `Index`/`Criar`/`Editar`/`Excluir`/`ExcluirDefinitivamente`, atualização de `_Layout.cshtml` e da página inicial.
- **Testes:** `tests/NoteKeeper.Application.Tests` passa a cobrir RN-05/RN-06 (a referência a `NoteKeeper.Application` já existe); `tests/NoteKeeper.Domain.Tests` cobre as novas transições.
- **Banco:** nenhuma migration nova; os campos `Excluida` e `ExcluidaEm` já existem.
- **Dependências:** nenhum pacote novo; reaproveita EF Core e MSTest já configurados.
