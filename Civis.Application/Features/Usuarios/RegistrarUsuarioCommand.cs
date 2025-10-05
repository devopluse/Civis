using Civis.Application.Common;
using MediatR;

namespace Civis.Application.Features.Usuarios
{
    public record RegistrarUsuarioCommand(string Nombre, string Email, string Password) : IRequest<Result<int>>;
}
