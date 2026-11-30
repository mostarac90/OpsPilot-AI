using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Common.Interfaces;

public interface IIncidentRepository
{
    Task<IReadOnlyList<Incident>> GetAllAsync(CancellationToken cancellationToken);

    Task<Incident?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task AddAsync(Incident incident, CancellationToken cancellationToken);
}
