namespace OpsPilot.Application.Investigations.DTOs;

public sealed record StartInvestigationDto
{
    public Guid InvestigationId { get; init; }
}
