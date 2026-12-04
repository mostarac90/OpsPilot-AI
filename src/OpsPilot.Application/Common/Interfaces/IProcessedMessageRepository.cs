using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Common.Interfaces;

public interface IProcessedMessageRepository
{
    Task<IReadOnlyList<ProcessedMessage>> GetAllAsync(CancellationToken cancellationToken);
    Task<ProcessedMessage?> GetByMessageIdAsync(string messageId, CancellationToken cancellationToken);
}
