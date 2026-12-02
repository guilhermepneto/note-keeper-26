# NoteKeeper

Aplicação web de anotações inspirada no Google Keep, de uso individual e sem autenticação. O usuário cria notas com título, descrição e prioridade, organiza tudo em categorias e filtra a listagem por categoria.

## Status do projeto

| Fase | Nome | Status |
|---|---|---|
| 0 | Fundação | Concluída |
| 1 | Domínio e persistência | Concluída |
| 2 | Notas e lixeira | Concluída |
| 3 | Categorias e vínculo N:N | Planejada |
| 4 | Filtro por categoria | Planejada |
| 5 | Busca, fixação e arquivamento | Planejada |
| 6 | Cores e lembretes | Planejada |
| 7 | Consolidação | Planejada |

A Fase 2 entrega o CRUD de notas com título, descrição e prioridade, além da lixeira reversível (excluir, restaurar e excluir definitivamente). As categorias, o filtro por categoria, a busca, a fixação, o arquivamento pela interface, as cores e os lembretes continuam fora desta fase.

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
    Notas/                    ServicoNota, IRepositorioNota, DTOs e filtros
  NoteKeeper.Infrastructure/  EF Core, configurações, migrations e repositórios
    Persistencia/             ContextoNoteKeeper e configurações
    Persistencia/Repositorios/ RepositorioNota
  NoteKeeper.Web/             Controllers, ViewModels e Views Razor
    Controllers/              NotasController e HomeController
    Models/                   ViewModels e helpers de apresentação
    Views/Notas/              Index, Criar, Editar, Excluir, ExcluirDefinitivamente e partials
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
- Vínculo e desvínculo de categorias em uma nota, sem duplicidade.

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
- `RepositorioNota` com `IgnoreQueryFilters` nos modos que precisam de notas excluídas/arquivadas, projeção de listagem ordenada e implementação de `IUnidadeDeTrabalho` na mesma instância `Scoped`.

### Aplicação

- `ServicoNota` com os casos de uso de listar, obter para edição, criar, atualizar, enviar para lixeira, restaurar e excluir definitivamente.
- `ModoListagem` (Ativas, Arquivadas, Lixeira), `FiltroNota`, `DadosNota` e `NotaDto`.
- Extensões `AplicarModo` e `OrdenarParaListagem` sobre `IQueryable<Nota>`, reutilizadas pelo repositório.
- `IRepositorioNota` e `IUnidadeDeTrabalho` como portas da camada de aplicação.

### Web

- `NotasController` em `/notas` com listagem por modo, criação, edição, exclusão, restauração e exclusão definitiva (POST/Redirect/Get e `TempData`).
- Exclusões em páginas de confirmação dedicadas (`Excluir` e `ExcluirDefinitivamente`), no mesmo padrão de criação e edição: o GET mostra os dados da nota e o POST confirma a ação.
- `HomeController.Index` redireciona para `/notas`; a rota padrão continua no `Home`.
- Telas `Index`, `Criar` e `Editar` em pt-BR, com partial `_FormularioNota`, validação client/server e confirmação nas ações destrutivas.
- Navegação Notas/Arquivadas/Lixeira no layout.

### Testes

- 35 testes de domínio cobrindo RN-01, RN-02, RN-03, o formato do título de categoria (RN-04) e as transições de lixeira/arquivamento.
- 19 testes de aplicação cobrindo filtros de listagem (RN-05), criação, atualização preservando cor/lembrete, exclusão lógica idempotente, restauração, consulta para a lixeira e exclusão definitiva (RN-06).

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
| `/notas/criar` | GET/POST | Formulário e criação de nota |
| `/notas/{id}/editar` | GET/POST | Formulário e atualização de nota |
| `/notas/{id}/excluir` | GET/POST | Página de confirmação e envio da nota para a lixeira |
| `/notas/{id}/restaurar` | POST | Restaura a nota da lixeira |
| `/notas/{id}/excluir-definitivamente` | GET/POST | Página de confirmação e remoção definitiva da nota |

Modo ausente ou inválido na query string cai em `Ativas`. As ações de escrita usam POST/Redirect/Get com `TempData` para as mensagens.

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
