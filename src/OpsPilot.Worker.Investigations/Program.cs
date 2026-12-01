using Azure.Monitor.OpenTelemetry.Exporter;
var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOpenTelemetry().UseAzureMonitorExporter();

var host = builder.Build();
host.Run();
