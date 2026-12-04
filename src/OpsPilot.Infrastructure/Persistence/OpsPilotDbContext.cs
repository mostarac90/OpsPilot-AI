using Microsoft.EntityFrameworkCore;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Infrastructure.Persistence;

public class OpsPilotDbContext(DbContextOptions<OpsPilotDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Incident> Incidents => Set<Incident>();

    public DbSet<Investigation> Investigations => Set<Investigation>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OpsPilotDbContext).Assembly);
    }

}
