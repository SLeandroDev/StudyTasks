# StudyTasks

API base para estudos de .NET — estrutura em camadas, EF Core, SQL Server e JWT. O foco é **base inicial** e **evolução incremental**; testes automatizados e validações avançadas entram em cards posteriores do plano.

## Visão geral

Fluxo mínimo suportado:

- Registrar usuário e fazer login (JWT)
- Criar trilha de estudo (`StudyTrack`)
- Criar card de estudo (`StudyCard`) vinculado à trilha
- CRUD de categorias (opcional ao usar `CategoryId` no card)
- Swagger em modo desenvolvimento

Entidades como `ChecklistItem` permanecem no **modelo de dados** e no EF para evolução futura; **não há endpoints de checklist** nesta base.

## Arquitetura

| Camada | Conteúdo |
|--------|-----------|
| **Domain** | Entidades e enums |
| **Application** | DTOs, contratos, serviços |
| **Infrastructure** | EF Core, repositórios, JWT, hash de senha |
| **Api** | Controllers, middleware de erros, Swagger, health |

## Stack

- .NET 8, ASP.NET Core Web API
- Entity Framework Core + SQL Server
- JWT (configuração via `appsettings`)
- Swagger / OpenAPI com Bearer

## Estrutura de pastas

```
StudyTasks/
├── StudyTasks.sln
├── README.md
├── .gitignore
└── src/
    ├── StudyTasks.Api/
    ├── StudyTasks.Application/
    ├── StudyTasks.Domain/
    └── StudyTasks.Infrastructure/
```

## Como rodar

```bash
dotnet restore
dotnet build
dotnet run --project src/StudyTasks.Api
```

Em **Development**, o Swagger fica em `/swagger` (veja `launchSettings.json` para URLs).

## Connection string

Ajuste em `src/StudyTasks.Api/appsettings.Development.json` (ou User Secrets / variáveis de ambiente):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=StudyTasksDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

## JWT

Configure a seção `Jwt` em `appsettings` (incluindo `SigningKey` com pelo menos 32 caracteres para HS256).

## Migrations

As migrations ficam em `src/StudyTasks.Infrastructure/Persistence/Migrations/`. Para criar/atualizar o banco (quando precisar):

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/StudyTasks.Infrastructure --startup-project src/StudyTasks.Api
```

## Endpoints principais

| Método | Rota | Autenticação |
|--------|------|----------------|
| POST | `/auth/register` | Não |
| POST | `/auth/login` | Não |
| GET/POST | `/tracks` | Sim |
| GET/PUT | `/tracks/{id}` | Sim |
| GET/POST/PUT/DELETE | `/categories` e `/categories/{id}` | Sim |
| GET/POST/PUT/PATCH | `/cards` (e sub-rotas) | Sim |
| GET | `/health` | Não |

No Swagger, use **Authorize** com `Bearer {token}` após login ou registro.

## Próximos passos (exemplos)

- Testes unitários e de integração
- Validações mais ricas (FluentValidation, etc.)
- Observabilidade, CI/CD, paginação

## Licença

Uso educacional / laboratório pessoal.
