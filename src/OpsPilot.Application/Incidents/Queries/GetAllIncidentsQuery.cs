using MediatR;
using OpsPilot.Application.Incidents.DTOs;

namespace OpsPilot.Application.Incidents.Queries;

public sealed record GetAllIncidentsQuery : IRequest<IReadOnlyList<IncidentDto>>;
