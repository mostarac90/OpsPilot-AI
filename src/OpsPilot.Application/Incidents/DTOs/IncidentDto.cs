using OpsPilot.Domain.Enums;

namespace OpsPilot.Application.Incidents.DTOs;

public sealed record IncidentDto(
    Guid Id,
    string Title,
    string Description,
    IncidentSeverity Severity,
    IncidentStatus Status,
    DateTimeOffset CreatedAt);

public sealed record CreateIncidentDto(
    string Title,
    string Description,
    IncidentSeverity Severity);