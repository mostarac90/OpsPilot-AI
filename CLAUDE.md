# OpsPilot AI

## Project Overview
AI-powered incident investigation platform for Azure resources.

## Technology Stack
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- MediatR
- Azure Service Bus
- Azure Monitor
- Microsoft Agent Framework
- Model Context Protocol (MCP)

## Architecture
- Clean Architecture
- Domain-Driven Design
- CQRS
- Repository Pattern
- Transactional Outbox
- Event-Driven Architecture

## Coding Rules
- Use async/await for I/O operations.
- Pass CancellationToken to asynchronous methods.
- Keep business logic inside domain entities.
- Keep command handlers small.
- Avoid unnecessary abstractions.
- Avoid overengineering.
- Follow existing project conventions.
- Dont add more code than I request
- Dont overdo it

## Agent Workflow
1. Receive Azure Monitor alert.
2. Register an incident.
3. Publish an incident event.
4. Start an investigation.
5. Delegate investigation to specialized agents.
6. Aggregate findings.
7. Generate recommendations.

## Development Instructions
- Explain architectural decisions.
- Do not introduce dependencies without justification.
- Do not modify unrelated code.
- Build and run tests after implementation.
- Never hardcode secrets.
- Never do anything on your own
