using MediatR;
using OpsPilot.Application.Investigations.DTOs;

namespace OpsPilot.Application.Investigations.Queries;

public sealed record GetAllInvestigationsQuery : IRequest<IReadOnlyList<InvestigationDto>>;
