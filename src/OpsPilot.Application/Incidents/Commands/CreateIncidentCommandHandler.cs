using MediatR;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Application.Incidents.DTOs;
using OpsPilot.Domain.Entities;
using System.Text.Json;

namespace OpsPilot.Application.Incidents.Commands;

public sealed class CreateIncidentCommandHandler(
    IIncidentRepository incidents,
    IOutboxMessageRepository outboxMessages,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<CreateIncidentCommand, IncidentDto>
{
    public async Task<IncidentDto> Handle(
        CreateIncidentCommand request,
        CancellationToken cancellationToken)
    {
        var incident = new Incident(request.Title, request.Description, request.Severity, timeProvider.GetUtcNow());

        var outBoxMessage = new OutboxMessage(
           "IncidentCreated",
           JsonSerializer.Serialize(new
           {
               IncidentId = incident.Id,
           }),
           timeProvider.GetUtcNow().UtcDateTime);

        await outboxMessages.AddAsync(outBoxMessage, cancellationToken);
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
