# notas Specification

## Purpose

Permite criar, editar e listar notas com título, descrição e prioridade, oferecendo os modos de listagem que separam notas ativas, arquivadas e da lixeira.

## Requirements

### Requirement: Criação de nota

O sistema SHALL permitir criar uma nota informando título e prioridade, com descrição opcional. A nota criada SHALL receber um identificador único, os valores padrão das flags de organização e o instante de criação em UTC.

#### Scenario: Criar nota apenas com título e prioridade

- **WHEN** o usuário envia o formulário com título "Comprar pão" e prioridade "Média"
- **THEN** o sistema persiste a nota e ela aparece na listagem de notas ativas

#### Scenario: Criar nota com descrição opcional

- **WHEN** o usuário informa título, descrição e prioridade
- **THEN** a nota é criada com a descrição informada e prioridade escolhida

#### Scenario: Nota criada inicia fora da lixeira e não arquivada

- **WHEN** uma nota é criada
- **THEN** ela não está excluída, não está arquivada e não possui data de exclusão

### Requirement: Validação dos campos da nota

O sistema SHALL rejeitar a criação ou edição de nota com título vazio ou com mais de 120 caracteres, e com descrição acima de 4.000 caracteres. Espaços nas extremidades SHALL ser removidos. A prioridade SHALL ser um dos quatro valores válidos e, quando omitida, assumir "Média".

#### Scenario: Título vazio é rejeitado

- **WHEN** o usuário envia o formulário sem título
- **THEN** o sistema não persiste a nota e exibe a mensagem de que o título é obrigatório

#### Scenario: Título acima do limite é rejeitado

- **WHEN** o usuário informa um título com 121 caracteres
- **THEN** o sistema não persiste a nota e informa o limite de 120 caracteres

#### Scenario: Descrição acima do limite é rejeitada

- **WHEN** o usuário informa uma descrição com 4.001 caracteres
- **THEN** o sistema não persiste a nota e informa o limite de 4.000 caracteres

#### Scenario: Espaços nas extremidades são removidos

- **WHEN** o usuário informa "  Minha nota  " como título
- **THEN** a nota é persistida com o título "Minha nota"

### Requirement: Edição de nota

O sistema SHALL permitir editar título, descrição e prioridade de uma nota existente, preservando seu identificador, data de criação e demais atributos não editáveis nesta fase.

#### Scenario: Editar nota existente

- **WHEN** o usuário altera o título e a prioridade de uma nota e salva
- **THEN** a nota é atualizada e a nova versão aparece na listagem

#### Scenario: Edição com dados inválidos

- **WHEN** o usuário tenta salvar uma edição com título vazio
- **THEN** o sistema mantém os dados anteriores e exibe a mensagem de validação

#### Scenario: Editar nota inexistente

- **WHEN** o usuário acessa a edição de um identificador que não existe
- **THEN** o sistema responde com "não encontrado"

### Requirement: Listagem de notas ativas

A listagem principal SHALL exibir somente notas não excluídas e não arquivadas. As notas SHALL ser ordenadas por data de atualização decrescente, usando a data de criação quando nunca tiverem sido atualizadas.

#### Scenario: Notas na lixeira não aparecem na listagem principal

- **WHEN** uma nota é enviada para a lixeira
- **THEN** ela deixa de aparecer na listagem de notas ativas

#### Scenario: Notas arquivadas não aparecem na listagem principal

- **WHEN** existem notas arquivadas
- **THEN** a listagem de notas ativas não as exibe

#### Scenario: Ordenação por atualização

- **WHEN** a listagem de notas ativas é exibida
- **THEN** as notas mais recentemente atualizadas aparecem primeiro

### Requirement: Modos de listagem

O sistema SHALL oferecer os modos **ativas**, **arquivadas** e **lixeira**, selecionados pela query string `modo`. Um modo ausente ou inválido SHALL ser tratado como **ativas**.

#### Scenario: Selecionar o modo arquivadas

- **WHEN** o usuário acessa `/notas?modo=arquivadas`
- **THEN** o sistema exibe apenas notas não excluídas e arquivadas

#### Scenario: Modo inválido cai no padrão

- **WHEN** o usuário acessa `/notas?modo=invalido`
- **THEN** o sistema exibe a listagem de notas ativas

#### Scenario: Lista vazia mostra estado vazio

- **WHEN** o modo selecionado não possui notas
- **THEN** o sistema exibe uma mensagem de lista vazia em vez de uma grade sem conteúdo

### Requirement: Navegação entre modos

O layout base SHALL oferecer navegação para Notas, Arquivadas e Lixeira, indicando o modo atual. A raiz da aplicação SHALL direcionar para a listagem de notas.

#### Scenario: Acessar a raiz da aplicação

- **WHEN** o usuário acessa `/`
- **THEN** o sistema o direciona para `/notas`

#### Scenario: Alternar entre modos

- **WHEN** o usuário clica em "Lixeira" na navegação
- **THEN** o sistema exibe o modo de lixeira com o link correspondente destacado

### Requirement: Exibição de erros de validação

Quando a entrada for inválida, o sistema SHALL exibir as mensagens de validação em português do Brasil junto aos campos e SHALL preservar os valores já digitados no formulário.

#### Scenario: Reexibir formulário com os dados informados

- **WHEN** o usuário envia uma nota com título vazio e descrição preenchida
- **THEN** o formulário é exibido novamente com a descrição preservada e a mensagem de título obrigatório

### Requirement: Seleção de categorias na nota

O sistema SHALL permitir criar e editar uma nota com zero, uma ou várias categorias. As categorias selecionadas SHALL ser persistidas como vínculos da nota, e as não selecionadas SHALL ser desvinculadas sem excluir a categoria. Identificadores de categoria inexistentes SHALL ser rejeitados.

#### Scenario: Criar nota sem categoria

- **WHEN** o usuário cria uma nota sem marcar nenhuma categoria
- **THEN** a nota é persistida sem vínculos com categorias

#### Scenario: Criar nota com várias categorias

- **WHEN** o usuário cria uma nota marcando duas ou mais categorias
- **THEN** a nota é persistida com vínculo a todas as categorias marcadas

#### Scenario: Editar nota alterando as categorias

- **WHEN** o usuário altera as categorias marcadas de uma nota existente e salva
- **THEN** os vínculos da nota passam a refletir exatamente a nova seleção

#### Scenario: Abrir a edição de nota com categorias

- **WHEN** o usuário abre a edição de uma nota que possui categorias
- **THEN** as categorias vinculadas aparecem marcadas no formulário

#### Scenario: Desmarcar todas as categorias

- **WHEN** o usuário desmarca todas as categorias de uma nota e salva
- **THEN** a nota fica sem categorias e as categorias continuam existindo na listagem de categorias

#### Scenario: Categoria inexistente é rejeitada

- **WHEN** é enviado um formulário de nota com o identificador de uma categoria que não existe
- **THEN** o sistema não persiste a nota e exibe uma mensagem de que uma ou mais categorias selecionadas não existem

### Requirement: Exibição das categorias na listagem de notas

A listagem de notas SHALL exibir os títulos das categorias vinculadas a cada nota. Notas sem categoria SHALL ser exibidas normalmente, sem indicação de categoria.

#### Scenario: Nota com categorias exibe os títulos

- **WHEN** a listagem exibe uma nota vinculada a uma ou mais categorias
- **THEN** os títulos dessas categorias aparecem no card da nota

#### Scenario: Nota sem categoria é exibida normalmente

- **WHEN** a listagem exibe uma nota sem categorias
- **THEN** a nota aparece sem nenhuma indicação de categoria

#### Scenario: Nota na lixeira mantém as categorias

- **WHEN** uma nota com categorias é enviada para a lixeira
- **THEN** a listagem da lixeira continua exibindo os títulos das categorias vinculadas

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
