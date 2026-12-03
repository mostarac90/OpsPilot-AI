namespace OpsPilot.Application.Investigations.DTOs;

public sealed record CompleteInvestigationDto
{
    public Guid InvestigationId { get; init; }
    public string Summary { get; init; } = null!;
}
