using MediatR;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Application.Incidents.DTOs;

namespace OpsPilot.Application.Incidents.Queries;

public sealed class GetAllIncidentsQueryHandler(IIncidentRepository incidents)
    : IRequestHandler<GetAllIncidentsQuery, IReadOnlyList<IncidentDto>>
{
    public async Task<IReadOnlyList<IncidentDto>> Handle(
        GetAllIncidentsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await incidents.GetAllAsync(cancellationToken);

        return result
            .Select(i => new IncidentDto(i.Id, i.Title, i.Description, i.Severity, i.Status, i.CreatedAt))
            .ToList();
    }
}
