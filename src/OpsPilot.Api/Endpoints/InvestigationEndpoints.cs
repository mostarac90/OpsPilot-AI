using MediatR;
using OpsPilot.Application.Investigations.Commands;
using OpsPilot.Application.Investigations.DTO;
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

        app.MapPost("/api/investigations/start", async (
            StartInvestigationDto investigation,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new StartInvestigationCommand(
                investigation.InvestigationId);
            var result = await mediator.Send(command, cancellationToken);
            return Results.Ok(result);
        });

        app.MapPost("/api/investigations/fail", async (
            FailInvestigationDto investigation,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new FailInvestigationCommand(
                investigation.InvestigationId,
                investigation.FailureReason);
            var result = await mediator.Send(command, cancellationToken);
            return Results.Ok(result);
        });

        app.MapPost("/api/investigations/cancel", async (
            CancelInvestigationDto investigation,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new CancelInvestigationCommand(
                investigation.InvestigationId);
            var result = await mediator.Send(command, cancellationToken);
            return Results.Ok(result);
        });

        return app;
    }
}
