using MediatR;
using OpsPilot.Application.Investigations.DTOs;

namespace OpsPilot.Application.Investigations.Commands;

public sealed record CancelInvestigationCommand(Guid InvestigationId) : IRequest<InvestigationDto>;
