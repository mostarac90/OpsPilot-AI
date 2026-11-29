using MediatR;
using OpsPilot.Application.Incidents.DTOs;
using OpsPilot.Domain.Enums;

namespace OpsPilot.Application.Incidents.Commands;

public sealed record CreateIncidentCommand(
    string Title,
    string Description,
    IncidentSeverity Severity) : IRequest<IncidentDto>;
