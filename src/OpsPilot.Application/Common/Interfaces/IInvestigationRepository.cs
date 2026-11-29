using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Common.Interfaces;

public interface IInvestigationRepository
{
    Task<IReadOnlyList<Investigation>> GetAllAsync(CancellationToken cancellationToken);
}
