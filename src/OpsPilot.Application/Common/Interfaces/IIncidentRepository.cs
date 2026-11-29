using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Common.Interfaces;

public interface IIncidentRepository
{
    /// <summary>Gets an incident including its investigations, or null if it does not exist.</summary>
    Task<Incident?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
