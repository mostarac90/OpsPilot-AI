using MediatR;
using OpsPilot.Application.Common.Exceptions;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Application.Investigations.DTOs;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Investigations.Commands;

public sealed class FailInvestigationCommandHandler(
    IInvestigationRepository investigations,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<FailInvestigationCommand, InvestigationDto>
{
    public async Task<InvestigationDto> Handle(
        FailInvestigationCommand request,
        CancellationToken cancellationToken)
    {
        var investigation = await investigations.GetByIdAsync(request.InvestigationId, cancellationToken)
            ?? throw new NotFoundException(nameof(Investigation), request.InvestigationId);

        investigation.FailInvestigation(request.FailureReason, timeProvider.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new InvestigationDto(
            investigation.Id,
            investigation.IncidentId,
            investigation.Status,
            investigation.StartedAt);
    }
}
