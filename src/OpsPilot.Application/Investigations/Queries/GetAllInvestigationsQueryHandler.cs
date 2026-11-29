using MediatR;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Application.Investigations.DTOs;

namespace OpsPilot.Application.Investigations.Queries;

public sealed class GetAllInvestigationsQueryHandler(IInvestigationRepository investigations)
    : IRequestHandler<GetAllInvestigationsQuery, IReadOnlyList<InvestigationDto>>
{
    public async Task<IReadOnlyList<InvestigationDto>> Handle(
        GetAllInvestigationsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await investigations.GetAllAsync(cancellationToken);

        return result
            .Select(i => new InvestigationDto(i.Id, i.IncidentId, i.Status, i.StartedAt))
            .ToList();
    }
}
