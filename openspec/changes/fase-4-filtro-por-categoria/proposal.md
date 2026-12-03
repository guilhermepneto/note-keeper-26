# Proposal

## Why

A Fase 3 entregou o CRUD de categorias e o vínculo N:N com as notas, mas as categorias ainda não têm função de navegação: a listagem sempre mostra todas as notas do modo selecionado. A Fase 4 (F4 do PRD) fecha o ciclo de organização ao permitir filtrar a listagem por uma categoria, cumprindo a RN-08 e a proposta de valor de usar categorias como eixo de organização e filtro.

## What Changes

- Adiciona uma sidebar à listagem de notas com os itens **Todas**, **Sem categoria** e as categorias cadastradas em ordem alfabética, destacando o filtro ativo.
- Adiciona o parâmetro `categoriaId` à query string de `/notas`, combinado com o parâmetro `modo` já existente. O filtro passa a valer em **Ativas**, **Arquivadas** e **Lixeira**: cada modo exibe apenas as notas da categoria selecionada naquele estado.
- Adiciona um filtro especial **Sem categoria**, que lista notas sem nenhum vínculo de categoria no modo atual.
- Omite o filtro de categoria quando nenhum `categoriaId` for informado e trata identificadores inválidos ou inexistentes como ausência de filtro, exibindo a listagem do modo sem restrição.
- Preserva o modo e o filtro ativos nos links e formulários de criação, edição, exclusão, restauração e exclusão definitiva, retornando o usuário à combinação de modo e categoria de origem após cada ação.
- Estende a Application e a Infrastructure para filtrar notas por categoria ou por ausência de categorias, mantendo a RN-08 e a ordenação atual de cada modo.
- Acrescenta testes de Application para a combinação de filtro e modo, para o filtro "Sem categoria" e para a ausência de filtro.

Fora desta fase: busca textual (F6), fixação e arquivamento pela interface (F5, F7), cores, lembretes e qualquer alteração de schema. As ações de fixar e arquivar ainda não existem; a preservação do filtro será aplicada a elas na Fase 5, mas o formato de query string já nasce compatível.

## Capabilities

### New Capabilities

Nenhuma.

### Modified Capabilities

- `notas`: a listagem passa a aceitar filtro por uma categoria ou por notas sem categoria, combinado com os modos Ativas, Arquivadas e Lixeira, e a interface de listagem passa a oferecer a sidebar de categorias com o filtro ativo destacado.

## Impact

- **Application:** `FiltroNota` ganha a seleção de categoria; `ConsultasDeNota` ganha a aplicação do filtro; `ServicoNota` e `IRepositorioNota` transportam o novo filtro sem alterar os demais casos de uso.
- **Infrastructure:** `RepositorioNota` aplica o filtro na consulta, incluindo o caso "sem categoria", sem nova migration e mantendo o `Include` atual das categorias.
- **Web:** `NotasController` lê e valida `categoriaId`, carrega as categorias para a sidebar, redireciona preservando modo e filtro e passa o estado para a View; `NotasIndexViewModel`, `Notas/Index.cshtml`, partials de formulário e confirmação e `_Layout.cshtml` passam a carregar e exibir o filtro.
- **Testes:** `ConsultasDeNotaTestes` e `RepositorioNotaFake` passam a cobrir a combinação de categoria com cada modo e o filtro "Sem categoria"; os testes existentes de modos continuam válidos.
- **Dependências:** nenhum pacote novo e nenhuma alteração de banco.
- **Documentação:** `README.md` e a seção 8 de `docs/tdd.md` passam a documentar o parâmetro de filtro e o estado da Fase 4 após a implementação.
