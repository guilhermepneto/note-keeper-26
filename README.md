# NoteKeeper

Aplicação web de anotações inspirada no Google Keep, de uso individual e sem autenticação. O usuário cria notas com título, descrição e prioridade, organiza tudo em categorias e filtra a listagem por categoria.

## Status do projeto

| Fase | Nome | Status |
|---|---|---|
| 0 | Fundação | Concluída |
| 1 | Domínio e persistência | Concluída |
| 2 | Notas e lixeira | Concluída |
| 3 | Categorias e vínculo N:N | Concluída |
| 4 | Filtro por categoria | Concluída |
| 5 | Busca, fixação e arquivamento | Planejada |
| 6 | Cores e lembretes | Planejada |
| 7 | Consolidação | Planejada |

A Fase 4 entrega o filtro da listagem por categoria, com sidebar de navegação e o filtro "Sem categoria", combinado com os modos Ativas, Arquivadas e Lixeira. A busca, a fixação, o arquivamento pela interface, as cores e os lembretes continuam fora desta fase.

## Stack

- .NET 10 (LTS) + ASP.NET Core MVC
- EF Core 10 + SQL Server (LocalDB no desenvolvimento)
- MSTest nos projetos de domínio e aplicação
- Bootstrap do template MVC

## Arquitetura

Clean Architecture com dependências apontando para dentro:

```text
Web ──> Application ──> Domain
 │            ▲
 └──> Infrastructure ──┘   (apenas composição/DI)
```

```text
src/
  NoteKeeper.Domain/          Entidades, enums e invariantes
    Comum/                    ExcecaoDeDominio e validações de texto
    Categorias/               Categoria
    Notas/                    Nota, Prioridade e CorNota
  NoteKeeper.Application/     Casos de uso, DTOs e interfaces
    Comum/                    IUnidadeDeTrabalho
    Categorias/               ServicoCategoria, IRepositorioCategoria, DTOs e mapeamento
    Notas/                    ServicoNota, IRepositorioNota, DTOs e filtros
  NoteKeeper.Infrastructure/  EF Core, configurações, migrations e repositórios
    Persistencia/             ContextoNoteKeeper e configurações
    Persistencia/Repositorios/ RepositorioNota e RepositorioCategoria
  NoteKeeper.Web/             Controllers, ViewModels e Views Razor
    Controllers/              NotasController, CategoriasController e HomeController
    Models/                   ViewModels e helpers de apresentação
    Views/Notas/              Index, Criar, Editar, Excluir, ExcluirDefinitivamente e partials
    Views/Categorias/         Index, Criar, Editar, Excluir e partial
tests/
  NoteKeeper.Domain.Tests/
  NoteKeeper.Application.Tests/
```

## O que já está implementado

### Domínio

- `Nota` com título, descrição, prioridade, cor, flags de fixação/arquivamento/exclusão, lembrete e categorias.
- `Categoria` com título e relacionamento N:N com notas.
- Enums `Prioridade` (Baixa, Media, Alta, Urgente) e `CorNota` (Padrao, Vermelho, ..., Cinza).
- Invariantes de criação e atualização:
  - Título da nota obrigatório, com `Trim`, entre 1 e 120 caracteres.
  - Descrição opcional, com `Trim`, até 4.000 caracteres.
  - Prioridade e cor obrigatórias, com valores padrão `Media` e `Padrao`.
  - Título da categoria obrigatório, com `Trim`, entre 1 e 60 caracteres.
  - Lembrete normalizado para UTC.
- Vínculo e desvínculo de categorias em uma nota, sem duplicidade, incluindo a substituição da seleção completa em uma edição.

### Persistência

- `ContextoNoteKeeper` com `Notas`, `Categorias` e a tabela de junção `NotasCategorias`.
- Configurações por entidade em `Persistencia/Configuracoes`.
- Enums persistidos como texto legível (decisão DTA-01).
- Índices:
  - `IX_Notas_Excluida_Arquivada`
  - `IX_Notas_LembreteEm`
  - `IX_Categorias_Titulo` (não único; a unicidade será validada na Application na Fase 3, conforme DTA-04)
- Filtro global `Excluida == false` para notas.
- `CriadaEm`/`AtualizadaEm` preenchidas em UTC no `SaveChanges`.
- Migration inicial versionada em `src/NoteKeeper.Infrastructure/Persistencia/Migrations`.
- `RepositorioNota` com `IgnoreQueryFilters` nos modos que precisam de notas excluídas/arquivadas, projeção de listagem ordenada, `Include` das categorias, filtro por categoria ou por ausência de categorias e implementação de `IUnidadeDeTrabalho` na mesma instância `Scoped`.
- `RepositorioCategoria` com listagem ordenada e contagem de notas não excluídas, consultas para edição e exclusão, validação de título e remoção.

### Aplicação

- `ServicoNota` com os casos de uso de listar, obter para edição, criar, atualizar, enviar para lixeira, restaurar e excluir definitivamente.
- `ModoListagem` (Ativas, Arquivadas, Lixeira), `FiltroNota` (modo, categoria e "Sem categoria"), `DadosNota` e `NotaDto`.
- `DadosNota` e `NotaDto` transportam as categorias; IDs inexistentes são rejeitados com `ExcecaoDeDominio`.
- `ServicoCategoria` com listar, obter para edição, obter para exclusão, criar, atualizar e excluir, com unicidade case-insensitive do título validada na Application (DTA-04).
- Exclusão de categoria (RN-07): a categoria é removida definitivamente e as notas não excluídas vinculadas são enviadas para a lixeira, preservando os vínculos com outras categorias.
- Extensões `AplicarModo`, `AplicarCategoria` e `OrdenarParaListagem` sobre `IQueryable<Nota>`, reutilizadas pelo repositório.
- `IRepositorioNota`, `IRepositorioCategoria` e `IUnidadeDeTrabalho` como portas da camada de aplicação.

### Web

- `NotasController` em `/notas` com listagem por modo e por categoria, criação, edição, exclusão, restauração e exclusão definitiva (POST/Redirect/Get e `TempData`).
- Exclusões em páginas de confirmação dedicadas (`Excluir` e `ExcluirDefinitivamente`), no mesmo padrão de criação e edição: o GET mostra os dados da nota e o POST confirma a ação.
- `HomeController.Index` redireciona para `/notas`; a rota padrão continua no `Home`.
- `CategoriasController` em `/categorias` com listagem, criação, edição e exclusão em página de confirmação (POST/Redirect/Get e `TempData`).
- Telas `Index`, `Criar` e `Editar` em pt-BR, com partials `_FormularioNota` e `_FormularioCategoria`, validação client/server e confirmação nas ações destrutivas.
- O formulário de nota permite marcar zero, uma ou várias categorias; os cards exibem badges com as categorias em todos os modos.
- A listagem exibe uma sidebar com "Todas", "Sem categoria" e as categorias cadastradas, em ordem alfabética e com o filtro ativo destacado, em todos os modos.
- Criar, editar, excluir, restaurar e excluir definitivamente preservam o modo e o filtro de origem ao voltar para a listagem. Se a nota criada ou editada não pertencer mais ao filtro ativo, ela deixa de aparecer na lista, mas o filtro permanece.
- Navegação Notas/Arquivadas/Lixeira/Categorias no layout.

### Testes

- 39 testes de domínio cobrindo RN-01, RN-02, RN-03, o formato do título de categoria (RN-04), a substituição de categorias na nota e as transições de lixeira/arquivamento.
- 49 testes de aplicação cobrindo filtros de listagem (RN-05 e RN-08), criação, atualização preservando cor/lembrete, exclusão lógica idempotente, restauração, consulta para a lixeira, exclusão definitiva (RN-06), CRUD de categorias e exclusão com envio das notas para a lixeira (RN-07).

## Pré-requisitos

- .NET SDK 10.0 ou superior
- SQL Server Express LocalDB (desenvolvimento)
- `dotnet-ef` (restaurado pelo manifesto `dotnet-tools.json`)

## Configuração

A connection string de desenvolvimento fica fora do controle de versão. Use uma das opções:

1. Copiar `src/NoteKeeper.Web/appsettings.Development.example.json` para `appsettings.Development.json` e ajustar a conexão.
2. Ou usar user secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:NoteKeeper" "Server=(localdb)\MSSQLLocalDB;Database=NoteKeeper;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True" --project src/NoteKeeper.Web
```

## Como executar

```powershell
dotnet restore
dotnet build
dotnet run --project src/NoteKeeper.Web
```

Perfis disponíveis:

- HTTP: `http://localhost:5251`
- HTTPS: `https://localhost:7132`

## Rotas

| Rota | Método | Descrição |
|---|---|---|
| `/` | GET | Redireciona para `/notas` |
| `/notas` | GET | Notas ativas |
| `/notas?modo=arquivadas` | GET | Notas arquivadas |
| `/notas?modo=lixeira` | GET | Notas na lixeira |
| `/notas?categoriaId={id}` | GET | Notas da categoria no modo atual |
| `/notas?semCategoria=true` | GET | Notas sem categoria no modo atual |
| `/notas/criar` | GET/POST | Formulário e criação de nota |
| `/notas/{id}/editar` | GET/POST | Formulário e atualização de nota |
| `/notas/{id}/excluir` | GET/POST | Página de confirmação e envio da nota para a lixeira |
| `/notas/{id}/restaurar` | POST | Restaura a nota da lixeira |
| `/notas/{id}/excluir-definitivamente` | GET/POST | Página de confirmação e remoção definitiva da nota |
| `/categorias` | GET | Lista categorias com a quantidade de notas |
| `/categorias/criar` | GET/POST | Formulário e criação de categoria |
| `/categorias/{id}/editar` | GET/POST | Formulário e atualização de categoria |
| `/categorias/{id}/excluir` | GET/POST | Página de confirmação e exclusão da categoria, enviando as notas vinculadas para a lixeira |

Modo ausente ou inválido na query string cai em `Ativas`. O filtro por categoria aceita `categoriaId` de uma categoria existente e pode ser combinado com `modo`; `semCategoria=true` filtra notas sem vínculo. `categoriaId` inválido ou inexistente cai para a listagem sem filtro, e a categoria tem precedência quando ambos os filtros são informados. As ações de escrita usam POST/Redirect/Get com `TempData` para as mensagens.

## Como testar

```powershell
dotnet test
```

## Banco de dados

O banco é criado e atualizado com migrations versionadas:

```powershell
dotnet tool restore
$env:ASPNETCORE_ENVIRONMENT = "Development"

# Criar uma nova migration (quando o modelo mudar)
dotnet ef migrations add NomeDaMigration `
  --project src/NoteKeeper.Infrastructure `
  --startup-project src/NoteKeeper.Web `
  --output-dir Persistencia/Migrations

# Aplicar as migrations no banco
dotnet ef database update `
  --project src/NoteKeeper.Infrastructure `
  --startup-project src/NoteKeeper.Web
```

Tabelas criadas pela migration inicial: `Notas`, `Categorias`, `NotasCategorias` e `__EFMigrationsHistory`.

A aplicação não aplica migrations automaticamente no start. A estratégia de migrations em produção continua em aberto (DTA-06).

## Convenções

- Código, nomes de domínio e mensagens em pt-BR.
- Identificadores sem acentos (`Titulo`, `Descricao`, `Media`, `Excluida`).
- PascalCase para tipos/membros, camelCase para parâmetros e `_camelCase` para campos privados.
- Interfaces com prefixo `I`; métodos assíncronos com sufixo `Async`.
- Rotas em português (`/notas`, `/categorias`).

## Decisões técnicas fechadas

| ID | Decisão |
|---|---|
| DTA-01 | `Prioridade` e `CorNota` persistidos como texto legível. |
| DTA-02 | Limites mantidos: 120 (título da nota), 4.000 (descrição) e 60 (título da categoria). |
| DTA-04 | Unicidade do título de categoria validada apenas na Application; sem índice único no banco. |

## Documentação

- [Planejamento de produto](docs/prd.md)
- [Decisões técnicas](docs/tdd.md)

O projeto não possui autenticação por decisão de produto: é individual e deve rodar localmente ou em ambiente privado.

## Roadmap

O roadmap completo, com critérios de saída e dependências, está na seção 13 de [docs/tdd.md](docs/tdd.md).
