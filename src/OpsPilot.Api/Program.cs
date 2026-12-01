using Azure.Monitor.OpenTelemetry.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OpsPilot.Application;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Application.Incidents.Commands;
using OpsPilot.Application.Incidents.DTOs;
using OpsPilot.Application.Incidents.Queries;
using OpsPilot.Infrastructure;
using OpsPilot.Infrastructure.Persistence;
using OpsPilot.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddOpenTelemetry().UseAzureMonitor();


builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IInvestigationRepository, InvestigationRepository>();
builder.Services.AddScoped<IIncidentRepository, IncidentRepository>();
builder.Services.AddScoped<IOutboxMessageRepository, OutboxMessageRepository>();

builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddScoped<IUnitOfWork>(sp =>
    sp.GetRequiredService<OpsPilotDbContext>());

var app = builder.Build();


app.MapPost("/api/incidents", async (
    [FromBody] CreateIncidentDto incident,
    IMediator mediator,
    CancellationToken cancellationToken) =>
{
    var command = new CreateIncidentCommand(
        incident.Title,
        incident.Description,
        incident.Severity);

    var result = await mediator.Send(command, cancellationToken);

    return Results.Ok(result);
});

app.MapGet("/api/incidents", async (
    IMediator mediator,
    CancellationToken cancellationToken) =>
{
    var result = await mediator.Send(new GetAllIncidentsQuery(), cancellationToken);
    return Results.Ok(result);
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "OpsPilot API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// Health check endpoint
app.MapGet("/health", () => Results.Ok("Healthy"));

app.Run();