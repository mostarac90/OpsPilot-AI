namespace OpsPilot.Application.Investigations.DTOs;

public sealed record CancelInvestigationDto
{
    public Guid InvestigationId { get; init; }
}
