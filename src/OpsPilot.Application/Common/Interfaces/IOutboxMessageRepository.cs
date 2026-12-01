using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Common.Interfaces;

public interface IOutboxMessageRepository
{
    Task AddAsync(OutboxMessage message, CancellationToken cancellationToken);
    Task<List<OutboxMessage>> GetUnprocessedMessages(CancellationToken cancellationToken);
}
