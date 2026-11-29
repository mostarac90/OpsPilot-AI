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
}