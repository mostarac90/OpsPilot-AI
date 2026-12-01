using Azure.Messaging.ServiceBus;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Infrastructure.Messaging;
using OpsPilot.Infrastructure.Persistence.Repositories;

using OpsPilot.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IOutboxMessageRepository,
    OutboxMessageRepository>();

builder.Services.AddSingleton(sp =>
    new ServiceBusClient(
        builder.Configuration["ServiceBus:ConnectionString"]!));

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<ServiceBusClient>()
        .CreateSender(
            builder.Configuration["ServiceBus:QueueName"]!));

builder.Services.AddSingleton<
    IMessagePublisher, ServiceBusPublisher>();

builder.Services.AddHostedService<OutboxWorker>();

var host = builder.Build();
host.Run();