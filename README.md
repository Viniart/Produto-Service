# ProdutoService

Microsserviço responsável pelo gerenciamento de produtos do sistema Tech Challenge.

## Tecnologias

- .NET 8.0
- SQL Server
- Entity Framework Core
- RabbitMQ (MassTransit)
- Docker

## Estrutura

```
ProdutoService/
├── Api/                 # Controllers, DTOs, Program.cs
├── Core/                # Entidades, Interfaces, UseCases
├── Infrastructure/      # Repositórios, EF Core, Migrations
├── Compartilhado/       # Enums e Events compartilhados
├── Tests.Unit/          # Testes unitários
└── .github/workflows/   # CI/CD
```

## Execução

### Subir SQL Server

```
docker run -d --name sqlserver -p 1433:1433 -e ACCEPT_EULA=Y -e SA_PASSWORD=SenhaBanco!123 mcr.microsoft.com/mssql/server:2022-latest
```

### Executar serviço

```
dotnet run --project Api
```

### Executar com Docker

```
docker build -t produto-service . && docker run -p 5002:8080 -e ConnectionStrings__ProdutosDb="Server=host.docker.internal;Database=ProdutosDb;User ID=sa;Password=SenhaBanco!123;TrustServerCertificate=True;" produto-service
```

## Testes

### Executar testes

```
dotnet test Tests.Unit/Tests.Unit.csproj
```

### Testes com cobertura (relatório HTML)

```
dotnet test Tests.Unit/Tests.Unit.csproj --collect:"XPlat Code Coverage" --results-directory ./TestResults -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=cobertura && reportgenerator -reports:"./TestResults/**/coverage.cobertura.xml" -targetdir:"./TestResults/CoverageReport" -reporttypes:Html && start ./TestResults/CoverageReport/index.html
```

### Testes com cobertura (resumo no terminal)

```
dotnet test Tests.Unit/Tests.Unit.csproj --collect:"XPlat Code Coverage" --results-directory ./TestResults -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=cobertura && reportgenerator -reports:"./TestResults/**/coverage.cobertura.xml" -targetdir:"./TestResults/CoverageReport" -reporttypes:TextSummary && cat ./TestResults/CoverageReport/Summary.txt
```

## Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /api/produtos | Listar produtos |
| GET | /api/produtos/{id} | Obter produto por ID |
| GET | /api/produtos/categoria/{categoria} | Listar por categoria |
| POST | /api/produtos | Criar produto |
| PUT | /api/produtos/{id} | Atualizar produto |
| DELETE | /api/produtos/{id} | Remover produto |
| GET | /health | Health check |

## Eventos

**Publica:**
- `ProdutoAtualizadoEvent` - Quando um produto é criado ou atualizado

## Variáveis de Ambiente

| Variável | Descrição |
|----------|-----------|
| ConnectionStrings__ProdutosDb | String de conexão SQL Server |
| RabbitMQ__Host | Host do RabbitMQ |
| RabbitMQ__Username | Usuário RabbitMQ |
| RabbitMQ__Password | Senha RabbitMQ |
