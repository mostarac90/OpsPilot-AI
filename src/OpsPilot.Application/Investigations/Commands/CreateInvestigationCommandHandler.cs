using MediatR;
using OpsPilot.Application.Common.Exceptions;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Application.Investigations.DTOs;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Investigations.Commands;

public sealed class CreateInvestigationCommandHandler(
    IIncidentRepository incidents,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<CreateInvestigationCommand, InvestigationDto>
{
    public async Task<InvestigationDto> Handle(
        CreateInvestigationCommand request,
        CancellationToken cancellationToken)
    {
        var incident = await incidents.GetByIdAsync(request.IncidentId, cancellationToken)
            ?? throw new NotFoundException(nameof(Incident), request.IncidentId);

        var investigation = incident.StartInvestigation(timeProvider.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new InvestigationDto(
            investigation.Id,
            investigation.IncidentId,
            investigation.Status,
            investigation.StartedAt);
    }
}
