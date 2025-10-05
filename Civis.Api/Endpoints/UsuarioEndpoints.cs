using Civis.Application.Features.Usuarios;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Civis.Api.Endpoints;

public static class UsuarioEndpoints
{
    public static IEndpointRouteBuilder MapUsuarioEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/usuarios").WithTags("Usuarios");

        group.MapPost("/registrar", async (
            RegistrarUsuarioRequest req,
            IMediator mediator,
            CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(req.Nombre) ||
                string.IsNullOrWhiteSpace(req.Email) ||
                string.IsNullOrWhiteSpace(req.Password))
            {
                return Results.BadRequest(new { error = "Nombre, Email y Password son obligatorios." });
            }

            var result = await mediator.Send(
                new RegistrarUsuarioCommand(req.Nombre, req.Email, req.Password), ct);

            return result.IsSuccess
                ? Results.Created($"/usuarios/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .Produces(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest);

        return app;
    }
}

public record RegistrarUsuarioRequest(string Nombre, string Email, string Password);

