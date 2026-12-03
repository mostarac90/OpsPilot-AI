using Azure.Monitor.OpenTelemetry.AspNetCore;
using OpsPilot.Api.Endpoints;
using OpsPilot.Application;
using OpsPilot.Application.Common.Interfaces;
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


app.MapIncidentEndpoints();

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