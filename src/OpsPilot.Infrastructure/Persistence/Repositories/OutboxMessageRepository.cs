using Microsoft.EntityFrameworkCore;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Infrastructure.Persistence.Repositories;

public class OutboxMessageRepository(OpsPilotDbContext context) : IOutboxMessageRepository
{
    public async Task AddAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        await context.OutboxMessages.AddAsync(message, cancellationToken);
    }

    public async Task<List<OutboxMessage>> GetUnprocessedMessages(CancellationToken cancellationToken)
    {
        return await context.OutboxMessages
            .Where(m => m.ProcessedAt == null)
            .ToListAsync(cancellationToken);
    }
}
