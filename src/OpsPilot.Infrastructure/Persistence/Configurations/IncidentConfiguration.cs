using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Infrastructure.Persistence.Configurations;

internal sealed class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.HasKey(i => i.Id);

        // Ids are generated in the domain (Guid.NewGuid()). Without this, EF treats new
        // entities with a non-empty key added to a tracked aggregate as already existing.
        builder.Property(i => i.Id).ValueGeneratedNever();

        builder.Property(i => i.Title).IsRequired().HasMaxLength(200);

        builder.HasMany(i => i.Investigations)
            .WithOne()
            .HasForeignKey(i => i.IncidentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Use the private _investigations list so the aggregate stays encapsulated.
        builder.Navigation(i => i.Investigations)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
