# categorias Specification

## Purpose

Permite organizar as notas em categorias, mantendo títulos únicos e garantindo que as notas de uma categoria excluída sejam preservadas na lixeira.

## Requirements

### Requirement: Criação de categoria

O sistema SHALL permitir criar uma categoria com apenas um título. O título SHALL ser obrigatório, ter no máximo 60 caracteres, ter os espaços das extremidades removidos e ser único sem diferenciar maiúsculas/minúsculas. A categoria criada SHALL receber identificador único e data de criação em UTC.

#### Scenario: Criar categoria com título válido

- **WHEN** o usuário informa o título "  Trabalho  " e confirma a criação
- **THEN** a categoria é persistida com o título "Trabalho" e aparece na listagem de categorias

#### Scenario: Título vazio é rejeitado

- **WHEN** o usuário tenta criar uma categoria sem título
- **THEN** o sistema não persiste a categoria e exibe a mensagem de que o título é obrigatório

#### Scenario: Título acima do limite é rejeitado

- **WHEN** o usuário informa um título com 61 caracteres
- **THEN** o sistema não persiste a categoria e informa o limite de 60 caracteres

#### Scenario: Título duplicado é rejeitado

- **WHEN** o usuário tenta criar uma categoria com título igual ao de outra categoria, diferenciando apenas maiúsculas e minúsculas
- **THEN** o sistema não persiste a categoria e exibe a mensagem de que já existe uma categoria com esse título

### Requirement: Listagem de categorias

A listagem SHALL exibir todas as categorias em ordem alfabética de título, com a quantidade de notas não excluídas vinculadas a cada uma. Categorias sem notas SHALL aparecer normalmente, e a ausência de categorias SHALL exibir um estado vazio.

#### Scenario: Categorias são listadas em ordem alfabética

- **WHEN** existem categorias "Pessoal", "Estudos" e "Trabalho"
- **THEN** a listagem as exibe na ordem "Estudos", "Pessoal" e "Trabalho"

#### Scenario: Quantidade de notas por categoria

- **WHEN** uma categoria possui notas ativas ou arquivadas
- **THEN** a listagem mostra a quantidade de notas não excluídas vinculadas a ela

#### Scenario: Lista vazia mostra estado vazio

- **WHEN** não existe nenhuma categoria cadastrada
- **THEN** o sistema exibe uma mensagem de lista vazia com a opção de criar a primeira categoria

### Requirement: Edição de categoria

O sistema SHALL permitir renomear uma categoria existente, preservando seu identificador, sua data de criação e seus vínculos com notas. O novo título SHALL seguir as regras de obrigatoriedade, tamanho, normalização e unicidade da criação, desconsiderando a própria categoria na verificação de duplicidade.

#### Scenario: Renomear categoria existente

- **WHEN** o usuário altera o título de uma categoria e salva
- **THEN** a categoria é atualizada e continua vinculada às mesmas notas

#### Scenario: Renomear para título de outra categoria

- **WHEN** o usuário tenta renomear uma categoria para um título já usado por outra categoria
- **THEN** o sistema não altera a categoria e exibe a mensagem de título duplicado

#### Scenario: Renomear alterando apenas a caixa

- **WHEN** o usuário altera apenas maiúsculas e minúsculas do título da própria categoria
- **THEN** o sistema aceita a alteração e atualiza o título

#### Scenario: Editar categoria inexistente

- **WHEN** o usuário acessa a edição de um identificador que não existe
- **THEN** o sistema responde com "não encontrado"

### Requirement: Exclusão de categoria

Excluir uma categoria SHALL removê-la definitivamente e enviar para a lixeira todas as notas não excluídas vinculadas a ela, registrando a data de exclusão em UTC. Notas já na lixeira SHALL manter a data de exclusão original.

#### Scenario: Excluir categoria com notas

- **WHEN** o usuário confirma a exclusão de uma categoria que possui notas
- **THEN** a categoria é removida e todas as notas vinculadas que não estavam na lixeira passam a aparecer na lixeira

#### Scenario: Excluir categoria sem notas

- **WHEN** o usuário confirma a exclusão de uma categoria sem notas
- **THEN** somente a categoria é removida e nenhuma nota é alterada

#### Scenario: Nota já na lixeira preserva a data

- **WHEN** uma nota já está na lixeira e sua categoria é excluída
- **THEN** a nota continua na lixeira com a data de exclusão original

#### Scenario: Excluir categoria inexistente

- **WHEN** o usuário tenta excluir uma categoria que não existe
- **THEN** o sistema responde com "não encontrado" e nenhuma nota é alterada

### Requirement: Preservação dos vínculos após exclusão de categoria

A exclusão de uma categoria SHALL remover somente os vínculos entre ela e as notas. Vínculos com outras categorias SHALL ser preservados, e uma nota restaurada depois da exclusão SHALL permanecer sem a categoria removida e com as demais categorias que possuía.

#### Scenario: Nota com várias categorias

- **WHEN** uma nota vinculada a duas categorias tem uma delas excluída
- **THEN** a nota vai para a lixeira e mantém o vínculo com a outra categoria

#### Scenario: Nota restaurada depois da exclusão

- **WHEN** o usuário restaura uma nota cuja categoria foi excluída
- **THEN** a nota não recupera o vínculo com a categoria removida e mantém os vínculos com as demais categorias

#### Scenario: Categoria excluída não aparece mais nas notas

- **WHEN** uma categoria é excluída
- **THEN** ela deixa de aparecer na listagem de categorias e nos vínculos das notas

### Requirement: Confirmação da exclusão de categoria

A interface SHALL tratar cada exclusão em uma página de confirmação dedicada: o GET SHALL exibir o título da categoria e a quantidade de notas que serão enviadas para a lixeira, e somente o POST SHALL executar a exclusão. Cancelar SHALL retornar à listagem sem alterar categorias ou notas.

#### Scenario: Abrir confirmação de categoria com notas

- **WHEN** o usuário aciona "Excluir" em uma categoria com notas
- **THEN** o sistema abre uma página com o título da categoria, a quantidade de notas afetadas e o aviso de que elas irão para a lixeira

#### Scenario: Abrir confirmação de categoria sem notas

- **WHEN** o usuário aciona "Excluir" em uma categoria sem notas
- **THEN** o sistema abre a confirmação informando que nenhuma nota será afetada

#### Scenario: Cancelar a exclusão de categoria

- **WHEN** o usuário cancela a confirmação
- **THEN** a categoria e as notas permanecem inalteradas e o sistema volta para a listagem de categorias

#### Scenario: Confirmar a exclusão de categoria

- **WHEN** o usuário confirma a exclusão na página de confirmação
- **THEN** a categoria é removida, as notas vinculadas são enviadas para a lixeira e o sistema volta para a listagem de categorias

#### Scenario: Confirmação de categoria inexistente

- **WHEN** o usuário acessa a confirmação de exclusão de um identificador que não existe
- **THEN** o sistema responde com "não encontrado"

### Requirement: Acesso à gestão de categorias

O layout base SHALL oferecer acesso à listagem de categorias. A listagem SHALL permitir iniciar a criação, a edição e a exclusão de categorias.

#### Scenario: Acessar categorias pela navegação

- **WHEN** o usuário clica em "Categorias" na navegação principal
- **THEN** o sistema exibe a listagem de categorias

#### Scenario: Iniciar a criação de categoria

- **WHEN** o usuário aciona "Nova categoria" na listagem
- **THEN** o sistema exibe o formulário de criação com o campo de título vazio

#### Scenario: Iniciar a edição de categoria

- **WHEN** o usuário aciona "Editar" em uma categoria
- **THEN** o sistema exibe o formulário preenchido com o título atual

#### Scenario: Iniciar a exclusão de categoria

- **WHEN** o usuário aciona "Excluir" em uma categoria
- **THEN** o sistema exibe a página de confirmação da exclusão
