# Spec Delta

## Purpose

Permite descartar notas de forma reversível, mantendo-as recuperáveis na lixeira até que sejam restauradas ou excluídas definitivamente.

## ADDED Requirements

### Requirement: Envio de nota para a lixeira

O sistema SHALL excluir notas de forma lógica: ao excluir, a nota SHALL ser marcada como excluída e receber a data/hora da exclusão em UTC, sem remover seus dados. A nota excluída SHALL sair da listagem de notas ativas e passar a aparecer na lixeira.

#### Scenario: Excluir uma nota ativa

- **WHEN** o usuário exclui uma nota da listagem de notas ativas
- **THEN** a nota deixa de aparecer nas listas de ativas e de arquivadas e aparece na lixeira

#### Scenario: A exclusão preserva o conteúdo

- **WHEN** uma nota com título, descrição e prioridade é enviada para a lixeira
- **THEN** esses dados continuam disponíveis na lixeira

#### Scenario: A exclusão registra a data

- **WHEN** uma nota é enviada para a lixeira
- **THEN** ela passa a ter uma data de exclusão preenchida

#### Scenario: Lixeira ordenada pela exclusão mais recente

- **WHEN** a lixeira é exibida com mais de uma nota
- **THEN** as notas excluídas mais recentemente aparecem primeiro

### Requirement: Restauração de nota

O sistema SHALL permitir restaurar uma nota que está na lixeira, limpando a marcação e a data de exclusão. A nota restaurada SHALL voltar a aparecer na listagem de notas ativas com seu conteúdo preservado.

#### Scenario: Restaurar uma nota da lixeira

- **WHEN** o usuário restaura uma nota da lixeira
- **THEN** a nota volta a aparecer na listagem de notas ativas

#### Scenario: Restauração limpa a data de exclusão

- **WHEN** uma nota é restaurada
- **THEN** ela deixa de estar marcada como excluída e não possui mais data de exclusão

#### Scenario: Restaurar nota que não está na lixeira

- **WHEN** o usuário tenta restaurar uma nota ativa
- **THEN** o estado da nota não muda e a operação não gera erro para o usuário

### Requirement: Exclusão definitiva

O sistema SHALL permitir excluir definitivamente apenas notas que estão na lixeira. A exclusão definitiva SHALL remover o registro da nota e seus vínculos, sem possibilidade de recuperação.

#### Scenario: Excluir definitivamente uma nota da lixeira

- **WHEN** o usuário confirma a exclusão definitiva de uma nota na lixeira
- **THEN** a nota é removida e não aparece mais em nenhum modo de listagem

#### Scenario: Exclusão definitiva fora da lixeira é bloqueada

- **WHEN** é solicitada a exclusão definitiva de uma nota que não está na lixeira
- **THEN** o sistema rejeita a operação e a nota permanece intacta

#### Scenario: Exclusão definitiva remove os vínculos

- **WHEN** uma nota com vínculos é excluída definitivamente
- **THEN** os vínculos associados a ela também são removidos

### Requirement: Nota na lixeira não é editável

O sistema SHALL impedir a edição de notas que estão na lixeira. Tentativas de acessar ou salvar a edição de uma nota excluída SHALL ser tratadas como "não encontrado" e SHALL NOT alterar a nota.

#### Scenario: Acessar a edição de nota excluída

- **WHEN** o usuário acessa a edição de uma nota que está na lixeira
- **THEN** o sistema responde com "não encontrado"

#### Scenario: Salvar edição de nota excluída

- **WHEN** é enviado um formulário de edição para uma nota que está na lixeira
- **THEN** o sistema não altera a nota e responde com "não encontrado"

### Requirement: Exclusões repetidas são idempotentes

Excluir uma nota já excluída SHALL NOT alterar a data de exclusão original. Restaurar uma nota já ativa SHALL NOT alterar seus dados.

#### Scenario: Excluir duas vezes a mesma nota

- **WHEN** a exclusão de uma nota já na lixeira é solicitada novamente
- **THEN** a data de exclusão original é mantida

### Requirement: Confirmação das ações destrutivas

A interface SHALL solicitar confirmação explícita antes de enviar uma nota para a lixeira e antes de excluir uma nota definitivamente.

#### Scenario: Confirmar envio para a lixeira

- **WHEN** o usuário aciona a exclusão de uma nota
- **THEN** a interface pede confirmação antes de executar a ação

#### Scenario: Confirmar exclusão definitiva

- **WHEN** o usuário aciona a exclusão definitiva de uma nota na lixeira
- **THEN** a interface pede confirmação, deixando claro que a ação não pode ser desfeita
