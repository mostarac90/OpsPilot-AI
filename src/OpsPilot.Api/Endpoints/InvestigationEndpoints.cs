using MediatR;
using OpsPilot.Application.Investigations.Commands;
using OpsPilot.Application.Investigations.DTOs;
using OpsPilot.Application.Investigations.Queries;

namespace OpsPilot.Api.Endpoints;

public static class InvestigationEndpoints
{
    public static IEndpointRouteBuilder MapInvestigationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/investigations", async (
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetAllInvestigationsQuery(), cancellationToken);
            return Results.Ok(result);
        });

        app.MapPost("/investigations", async (
            CreateInvestigationDto investigation,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateInvestigationCommand(
                investigation.IncidentId);

            var result = await mediator.Send(command, cancellationToken);

            return Results.Ok(result);
        });

        app.MapPost("/api/investigations/complete", async (
            CompleteInvestigationDto investigation,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new CompleteInvestigationCommand(
                investigation.InvestigationId,
                investigation.Summary);

            var result = await mediator.Send(command, cancellationToken);

            return Results.Ok(result);
        });

        return app;
    }
}
