# Spec Delta

## ADDED Requirements

### Requirement: Filtro por categoria na listagem

A listagem de notas SHALL aceitar o parâmetro opcional `categoriaId` na query string. Quando o identificador corresponder a uma categoria existente, o sistema SHALL exibir somente as notas vinculadas a ela no modo selecionado, combinando o filtro com os modos Ativas, Arquivadas e Lixeira. Um `categoriaId` ausente, malformado ou que não corresponda a uma categoria existente SHALL ser tratado como ausência de filtro.

#### Scenario: Filtrar notas ativas por categoria

- **WHEN** o usuário acessa a listagem de notas ativas com o identificador de uma categoria
- **THEN** o sistema exibe apenas as notas ativas vinculadas a essa categoria

#### Scenario: Filtrar notas arquivadas por categoria

- **WHEN** o usuário acessa o modo Arquivadas com o identificador de uma categoria
- **THEN** o sistema exibe apenas as notas arquivadas vinculadas a essa categoria

#### Scenario: Filtrar notas da lixeira por categoria

- **WHEN** o usuário acessa o modo Lixeira com o identificador de uma categoria
- **THEN** o sistema exibe apenas as notas excluídas que ainda possuem vínculo com essa categoria

#### Scenario: Nota com várias categorias aparece em cada filtro

- **WHEN** uma nota está vinculada a duas categorias e o usuário filtra por qualquer uma delas
- **THEN** a nota aparece na listagem correspondente ao filtro selecionado

#### Scenario: Nota sem a categoria não aparece no filtro

- **WHEN** uma nota não está vinculada à categoria selecionada
- **THEN** a nota não aparece na listagem desse filtro

#### Scenario: Ausência de categoria não restringe a listagem

- **WHEN** o usuário acessa a listagem sem informar `categoriaId`
- **THEN** o sistema exibe todas as notas do modo selecionado, como antes do filtro

#### Scenario: Categoria inexistente não restringe a listagem

- **WHEN** o usuário acessa a listagem com um `categoriaId` malformado ou que não corresponde a nenhuma categoria existente
- **THEN** o sistema exibe todas as notas do modo selecionado, sem mensagem de erro

### Requirement: Filtro por notas sem categoria

A listagem SHALL oferecer um filtro especial para notas sem categoria, ativado pelo parâmetro `semCategoria=true` na query string. Nesse filtro, o sistema SHALL exibir somente as notas que não possuem nenhum vínculo de categoria no modo selecionado. Quando `categoriaId` e `semCategoria` forem informados juntos, o filtro por categoria SHALL prevalecer.

#### Scenario: Filtrar notas ativas sem categoria

- **WHEN** o usuário seleciona "Sem categoria" no modo Ativas
- **THEN** o sistema exibe apenas as notas ativas que não possuem nenhuma categoria

#### Scenario: Filtrar notas arquivadas sem categoria

- **WHEN** o usuário seleciona "Sem categoria" no modo Arquivadas
- **THEN** o sistema exibe apenas as notas arquivadas que não possuem nenhuma categoria

#### Scenario: Filtrar notas da lixeira sem categoria

- **WHEN** o usuário seleciona "Sem categoria" no modo Lixeira
- **THEN** o sistema exibe apenas as notas excluídas que não possuem nenhuma categoria

#### Scenario: Nota com categoria não aparece no filtro sem categoria

- **WHEN** uma nota possui ao menos uma categoria vinculada
- **THEN** ela não aparece na listagem do filtro "Sem categoria"

#### Scenario: Filtro por categoria prevalece sobre sem categoria

- **WHEN** a listagem recebe simultaneamente um `categoriaId` válido e `semCategoria=true`
- **THEN** o sistema aplica o filtro pela categoria informada e ignora o filtro "Sem categoria"

### Requirement: Sidebar de categorias na listagem

A listagem SHALL exibir uma sidebar com os itens **Todas**, **Sem categoria** e as categorias cadastradas em ordem alfabética de título. A sidebar SHALL estar disponível nos modos Ativas, Arquivadas e Lixeira, e o item correspondente ao filtro ativo SHALL receber destaque visual. Selecionar um item SHALL aplicar o filtro mantendo o modo atual, e selecionar **Todas** SHALL remover o filtro de categoria.

#### Scenario: Sidebar lista as categorias em ordem alfabética

- **WHEN** existem as categorias "Pessoal", "Estudos" e "Trabalho"
- **THEN** a sidebar as exibe na ordem "Estudos", "Pessoal" e "Trabalho", depois de "Todas" e "Sem categoria"

#### Scenario: Selecionar uma categoria na sidebar

- **WHEN** o usuário clica no título de uma categoria na sidebar
- **THEN** a listagem passa a exibir somente as notas daquela categoria no modo atual e o item clicado fica destacado

#### Scenario: Selecionar "Sem categoria" na sidebar

- **WHEN** o usuário clica em "Sem categoria" na sidebar
- **THEN** a listagem passa a exibir somente as notas sem categoria no modo atual e o item fica destacado

#### Scenario: Selecionar "Todas" remove o filtro

- **WHEN** o usuário clica em "Todas" na sidebar
- **THEN** a listagem volta a exibir todas as notas do modo atual e o item "Todas" fica destacado

#### Scenario: Sidebar permanece disponível em todos os modos

- **WHEN** o usuário alterna entre Ativas, Arquivadas e Lixeira
- **THEN** a sidebar continua visível e os links de categoria preservam o modo selecionado

#### Scenario: Sidebar sem categorias cadastradas

- **WHEN** não existe nenhuma categoria cadastrada
- **THEN** a sidebar exibe apenas os itens "Todas" e "Sem categoria"

### Requirement: Preservação do modo e do filtro nas ações

Os links e formulários de criação, edição, exclusão, restauração e exclusão definitiva SHALL carregar o modo e o filtro ativos, e o sistema SHALL retornar à mesma combinação de modo e categoria após a conclusão ou o cancelamento da ação. O formulário de criação SHALL registrar o modo e o filtro de origem mesmo que a categoria não seja pré-selecionada.

#### Scenario: Criar nota a partir de uma listagem filtrada

- **WHEN** o usuário abre o formulário de nova nota a partir de uma listagem filtrada e salva
- **THEN** o sistema retorna à mesma combinação de modo e categoria

#### Scenario: Editar nota a partir de uma listagem filtrada

- **WHEN** o usuário abre a edição de uma nota a partir de uma listagem filtrada e salva
- **THEN** o sistema retorna à mesma combinação de modo e categoria

#### Scenario: Cancelar uma exclusão em listagem filtrada

- **WHEN** o usuário abre a confirmação de exclusão a partir de uma listagem filtrada e cancela
- **THEN** o sistema retorna à mesma combinação de modo e categoria sem alterar a nota

#### Scenario: Restaurar nota em listagem filtrada

- **WHEN** o usuário restaura uma nota a partir da lixeira filtrada
- **THEN** o sistema retorna à mesma combinação de modo e categoria da lixeira

#### Scenario: Excluir definitivamente em listagem filtrada

- **WHEN** o usuário confirma a exclusão definitiva de uma nota na lixeira filtrada
- **THEN** o sistema retorna à mesma combinação de modo e categoria da lixeira
