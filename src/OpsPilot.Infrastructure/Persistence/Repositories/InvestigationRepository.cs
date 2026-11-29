using Microsoft.EntityFrameworkCore;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Infrastructure.Persistence.Repositories;

public class InvestigationRepository(OpsPilotDbContext context) : IInvestigationRepository
{
    public async Task<IReadOnlyList<Investigation>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Investigations
            .AsNoTracking()
            .OrderByDescending(i => i.StartedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<Investigation?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        if(id == Guid.Empty)
        {
            throw new ArgumentException("Id cannot be empty.", nameof(id));
        }

        return context.Investigations
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }
}