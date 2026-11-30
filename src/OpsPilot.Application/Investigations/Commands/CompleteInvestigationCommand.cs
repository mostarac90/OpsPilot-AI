using MediatR;
using OpsPilot.Application.Investigations.DTOs;

namespace OpsPilot.Application.Investigations.Commands;

public sealed record CompleteInvestigationCommand(
    Guid InvestigationId,
    string Summary) : IRequest<InvestigationDto>;
