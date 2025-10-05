using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Civis.Application.Mapping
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
