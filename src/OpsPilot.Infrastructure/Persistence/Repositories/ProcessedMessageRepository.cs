using Microsoft.EntityFrameworkCore;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Infrastructure.Persistence.Repositories;

public class ProcessedMessageRepository(OpsPilotDbContext context) : IProcessedMessageRepository
{
    public async Task<IReadOnlyList<ProcessedMessage>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.ProcessedMessages.ToListAsync(cancellationToken);
    }

    public async Task<ProcessedMessage?> GetByMessageIdAsync(string messageId, CancellationToken cancellationToken)
    {
        return await context.ProcessedMessages
            .FirstOrDefaultAsync(m => m.MessageId == messageId, cancellationToken);
    }
}
