using MediatR;
using OpsPilot.Application.Common.Exceptions;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Application.Investigations.DTOs;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Investigations.Commands;

public sealed class CancelInvestigationCommandHandler(
    IInvestigationRepository investigations,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<CancelInvestigationCommand, InvestigationDto>
{
    public async Task<InvestigationDto> Handle(
        CancelInvestigationCommand request,
        CancellationToken cancellationToken)
    {
        var investigation = await investigations.GetByIdAsync(request.InvestigationId, cancellationToken)
            ?? throw new NotFoundException(nameof(Investigation), request.InvestigationId);

        investigation.CancelInvestigation(timeProvider.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new InvestigationDto(
            investigation.Id,
            investigation.IncidentId,
            investigation.Status,
            investigation.StartedAt);
    }
}
