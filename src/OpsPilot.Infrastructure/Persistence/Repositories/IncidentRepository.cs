using Microsoft.EntityFrameworkCore;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Infrastructure.Persistence.Repositories;

public class IncidentRepository(OpsPilotDbContext context) : IIncidentRepository
{
    public async Task<IReadOnlyList<Incident>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Incidents
            .AsNoTracking()
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<Incident?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return context.Incidents
            .Include(i => i.Investigations)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task AddAsync(Incident incident, CancellationToken cancellationToken)
    {
        await context.Incidents.AddAsync(incident, cancellationToken);
    }
}
