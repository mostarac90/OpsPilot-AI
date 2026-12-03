using MediatR;
using Microsoft.AspNetCore.Mvc;
using OpsPilot.Application.Incidents.Commands;
using OpsPilot.Application.Incidents.DTOs;
using OpsPilot.Application.Incidents.Queries;

namespace OpsPilot.Api.Endpoints;

public static class IncidentEndpoints
{
    public static IEndpointRouteBuilder MapIncidentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/incidents");

        group.MapPost("/", async (
            [FromBody] CreateIncidentDto incident,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateIncidentCommand(
                incident.Title,
                incident.Description,
                incident.Severity);

            var result = await mediator.Send(command, cancellationToken);

            return Results.Ok(result);
        });

        group.MapGet("/", async (
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetAllIncidentsQuery(), cancellationToken);
            return Results.Ok(result);
        });

        return app;
    }
}
