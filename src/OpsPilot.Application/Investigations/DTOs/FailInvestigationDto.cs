namespace OpsPilot.Application.Investigations.DTO;

public record FailInvestigationDto(
    Guid InvestigationId,
    string FailureReason);