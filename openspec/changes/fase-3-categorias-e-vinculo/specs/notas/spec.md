# Spec Delta

## ADDED Requirements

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
