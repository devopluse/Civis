namespace Civis.Application.DTOs
{
    public sealed class UsuarioDto
    {
        public int UsuarioId { get; init; }
        public string Nombre { get; init; } = "";
        public string Email { get; init; } = "";
        public bool Activo { get; init; }
        public int PerfilId { get; init; }
    }
}
