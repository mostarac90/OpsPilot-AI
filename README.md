# OpsPilot AI

AI-powered incident investigation platform for Azure resources. OpsPilot receives Azure Monitor alerts, registers an incident, runs an investigation with specialized AI agents, and produces findings and recommendations.

> Work in progress.

## Workflow

1. Receive an Azure Monitor alert
2. Register an incident
3. Publish an incident event
4. Start an investigation
5. Delegate to specialized agents
6. Aggregate findings
7. Generate recommendations

## Tech stack

.NET 10, ASP.NET Core Web API, Entity Framework Core (PostgreSQL), MediatR, Azure Service Bus, Azure Monitor, Microsoft Agent Framework, Model Context Protocol (MCP)

## Architecture

Clean Architecture with DDD, CQRS, the repository pattern, a transactional outbox and event-driven communication.

| Project | Responsibility |
|---|---|
| `OpsPilot.Domain` | Entities, state machines, domain rules |
| `OpsPilot.Application` | Commands, queries, handlers, interfaces |
| `OpsPilot.Infrastructure` | EF Core, repositories, migrations |
| `OpsPilot.Api` | HTTP API |
| `OpsPilot.Worker.Outbox` | Background processing (outbox) |
| `OpsPilot.Worker.Investigations` | Background processing (investigations) |

## Running locally

Requires the .NET SDK and Docker.

```bash
# Start PostgreSQL
docker compose up -d

# Set the connection string (stored in user-secrets, not in the repo)
dotnet user-secrets init --project src/OpsPilot.Api
dotnet user-secrets set "ConnectionStrings:Postgres" "Host=localhost;Port=5434;Database=opspilot;Username=postgres;Password=postgres" --project src/OpsPilot.Api

# Apply migrations
dotnet ef database update --project src/OpsPilot.Infrastructure --startup-project src/OpsPilot.Api

# Run the API
dotnet run --project src/OpsPilot.Api
```

Without a `ConnectionStrings:Postgres` value, the API falls back to an in-memory database.
