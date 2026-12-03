using MediatR;
using OpsPilot.Application.Common.Exceptions;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Application.Investigations.DTOs;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Investigations.Commands;

public sealed class StartInvestigationCommandHandler(
    IInvestigationRepository investigations,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<StartInvestigationCommand, InvestigationDto>
{
    public async Task<InvestigationDto> Handle(
        StartInvestigationCommand request,
        CancellationToken cancellationToken)
    {
        var investigation = await investigations.GetByIdAsync(request.InvestigationId, cancellationToken)
            ?? throw new NotFoundException(nameof(Investigation), request.InvestigationId);

        investigation.StartInvestigation(timeProvider.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new InvestigationDto(
            investigation.Id,
            investigation.IncidentId,
            investigation.Status,
            investigation.StartedAt);
    }
}
