using MediatR;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Application.Incidents.DTOs;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Incidents.Commands;

public sealed class CreateIncidentCommandHandler(
    IIncidentRepository incidents,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateIncidentCommand, IncidentDto>
{
    public async Task<IncidentDto> Handle(
        CreateIncidentCommand request,
        CancellationToken cancellationToken)
    {
        var incident = new Incident(request.Title, request.Description, request.Severity);

        await incidents.AddAsync(incident, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new IncidentDto(
            incident.Id,
            incident.Title,
            incident.Description,
            incident.Severity,
            incident.Status,
            incident.CreatedAt);
    }
}
