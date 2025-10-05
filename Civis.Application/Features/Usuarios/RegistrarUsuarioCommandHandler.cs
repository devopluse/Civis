using Civis.Application.Common;
using Civis.Domain.Entities;
using Civis.Domain.Interfaces;
using MediatR;

namespace Civis.Application.Features.Usuarios;

public class RegistrarUsuarioCommandHandler
    : IRequestHandler<RegistrarUsuarioCommand, Result<int>>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public RegistrarUsuarioCommandHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Result<int>> Handle(RegistrarUsuarioCommand request, CancellationToken cancellationToken)
    {
        // Validaciones de negocio (ejemplo)
        if (string.IsNullOrWhiteSpace(request.Nombre) ||
            string.IsNullOrWhiteSpace(request.Email))
        {
            return Result<int>.Failure("Nombre y Email son obligatorios.");
        }

        var usuario = new Usuario
        {
            Nombre = request.Nombre,
            Email = request.Email,
            Password = request.Password
        };

        var id = await _usuarioRepository.AddAsync(usuario);

        if (id <= 0)
            return Result<int>.Failure("No se pudo registrar el usuario.");

        return Result<int>.Success(id);
    }
}
