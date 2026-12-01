using OpsPilot.Application.Common.Interfaces;

public sealed class OutboxWorker(IServiceScopeFactory scopeFactory, 
                                 IMessagePublisher serviceBusPublisher,
                                 TimeProvider timeProvider) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
          
            await using (var scope = scopeFactory.CreateAsyncScope())
            {
                var repository = scope.ServiceProvider
                        .GetRequiredService<IOutboxMessageRepository>();
                var unitOfWork = scope.ServiceProvider
                        .GetRequiredService<IUnitOfWork>();


                // Get all messages where ProcessedAt is null
                var unprocessedMessages = await repository.GetUnprocessedMessages(
                    stoppingToken);

                foreach (var message in unprocessedMessages)
                {
                    await serviceBusPublisher.PublishAsync(
                        message.Id.ToString(),
                        message.Type,
                        message.Payload,
                        stoppingToken);

                    message.MarkAsProcessed(timeProvider.GetUtcNow());

                    await unitOfWork.SaveChangesAsync(stoppingToken);
                }
            }

            await Task.Delay(
                TimeSpan.FromSeconds(5),
                stoppingToken);
        }
    }
}