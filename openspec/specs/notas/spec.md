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
