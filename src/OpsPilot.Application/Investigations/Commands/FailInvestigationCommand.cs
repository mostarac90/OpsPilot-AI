using MediatR;
using OpsPilot.Application.Investigations.DTOs;

namespace OpsPilot.Application.Investigations.Commands;

public sealed record FailInvestigationCommand(
    Guid InvestigationId,
    string FailureReason) : IRequest<InvestigationDto>;
