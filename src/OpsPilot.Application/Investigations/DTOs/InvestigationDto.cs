using OpsPilot.Domain.Enums;

namespace OpsPilot.Application.Investigations.DTOs;

public sealed record InvestigationDto(
    Guid Id,
    Guid IncidentId,
    InvestigationStatus Status,
    DateTime StartedAt);

public sealed record CreateInvestigationDto(
    Guid IncidentId);