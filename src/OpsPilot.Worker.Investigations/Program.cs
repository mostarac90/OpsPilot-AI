using Azure.Messaging.ServiceBus;
using Azure.Monitor.OpenTelemetry.Exporter;
using OpsPilot.Application;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Infrastructure;
using OpsPilot.Infrastructure.Persistence.Repositories;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOpenTelemetry().UseAzureMonitorExporter();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IInvestigationRepository, InvestigationRepository>();
builder.Services.AddScoped<IOutboxMessageRepository, OutboxMessageRepository>();
builder.Services.AddScoped<IProcessedMessageRepository, ProcessedMessageRepository>();

builder.Services.AddSingleton(sp =>
    new ServiceBusClient(
        builder.Configuration["ServiceBus:ConnectionString"]!));

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<ServiceBusClient>()
        .CreateProcessor(
            builder.Configuration["ServiceBus:QueueName"]!));

builder.Services.AddHostedService<InvestigationWorker>();

var host = builder.Build();
host.Run();
