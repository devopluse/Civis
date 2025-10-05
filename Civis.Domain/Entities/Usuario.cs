namespace Civis.Domain.Entities
{
    public class Usuario
    {
        #region Datos (Propiedades del dominio)
        public int UsuarioId { get; set; }              // IDUsuario (lo setea la BD)
        public string Nombre { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public bool EmailConfirmado { get; set; }
        public string? EmailConfirmadoToken { get; set; }
        public DateTime? EmailConfirmadoTokenExpira { get; set; }
        public string? Telefono { get; set; }
        public DateTime? FechaCambioPass { get; set; }
        public int IntentosFallidos { get; set; }
        public bool Activo { get; set; }
        public int PerfilId { get; set; }
        #endregion

        #region Fábrica (Creación con valores consistentes)
        public static Usuario CrearNuevo(
            string nombre,
            string email,
            string pass,
            string? telefono,
            int perfilId,
            DateTime ahora)
        {
            var u = new Usuario
            {
                PerfilId = perfilId,
                Activo = true,
                EmailConfirmado = false,
                IntentosFallidos = 0
            };

            u.SetNombre(nombre);
            u.SetEmail(email);
            u.SetTelefono(telefono);
            u.CambiarPassword(pass, ahora);

            return u;
        }
        #endregion

        #region Comportamientos básicos (activar/desactivar, intentos)
        public void RegistrarFalloLogin() => IntentosFallidos++;

        /// <summary>
        /// Registra un intento fallido y bloquea si supera el umbral.
        /// Devuelve true si quedó bloqueado tras este intento; false si sigue activo.
        /// </summary>
        public bool RegistrarFalloLogin(int maxIntentosPermitidos)
        {
            if (maxIntentosPermitidos <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxIntentosPermitidos));

            IntentosFallidos++;

            if (IntentosFallidos >= maxIntentosPermitidos)
            {
                Desactivar(); // Activo = false
                return true;  // quedó bloqueado
            }

            return false;     // aún no se bloquea
        }

        public void ReiniciarIntentosFallidos() => IntentosFallidos = 0;

        public void Activar() => Activo = true;

        public void Desactivar() => Activo = false;

        /// <summary>
        /// Llamar en login exitoso: resetea intentos y re-activa si estaba bloqueado.
        /// </summary>
        public void RegistrarLoginExitoso()
        {
            ReiniciarIntentosFallidos();
            if (!Activo) Activar();
        }

        /// <summary>
        /// Desbloqueo administrativo explícito
        /// </summary>
        public void Desbloquear()
        {
            Activar();
            ReiniciarIntentosFallidos();
        }
        #endregion

        #region Confirmación de email (token + expiración)
        public void SetEmail(string email)
        {
            Email = (email ?? string.Empty).Trim().ToLowerInvariant();
        }

        public void SolicitarConfirmacionEmail(string token, DateTime expira)
        {
            if (string.IsNullOrWhiteSpace(token)) throw new ArgumentException("Token inválido");
            EmailConfirmado = false;
            EmailConfirmadoToken = token;
            EmailConfirmadoTokenExpira = expira;
        }

        public bool ConfirmarEmail(string token, DateTime ahora)
        {
            if (EmailConfirmado) return true;
            if (string.IsNullOrEmpty(EmailConfirmadoToken)) return false;
            if (!string.Equals(token, EmailConfirmadoToken, StringComparison.Ordinal)) return false;
            if (EmailConfirmadoTokenExpira.HasValue && ahora > EmailConfirmadoTokenExpira.Value) return false;

            EmailConfirmado = true;
            EmailConfirmadoToken = null;
            EmailConfirmadoTokenExpira = null;
            return true;
        }
        #endregion

        #region Gestión de contraseña
        public void CambiarPassword(string nuevaPass, DateTime ahora)
        {
            var limpia = (nuevaPass ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(limpia))
                throw new ArgumentException("La contraseña no puede estar vacía.");

            // Regla mínima (opcional)
            if (limpia.Length < 6)
                throw new ArgumentException("La contraseña debe tener al menos 6 caracteres.");

            // Evitar cambio redundante
            if (string.Equals(limpia, Password, StringComparison.Ordinal))
                return;

            Password = limpia;
            FechaCambioPass = ahora;
        }
        #endregion

        #region Setters normalizadores (Nombre, Teléfono) y actualización
        public void SetNombre(string nombre)
        {
            Nombre = (nombre ?? string.Empty).Trim();
        }

        public void SetTelefono(string? telefono)
        {
            // Permitimos null; si viene algo, solo trim
            Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim();
        }

        public void ActualizarDatosBasicos(string nombre, string? telefono)
        {
            SetNombre(nombre);
            SetTelefono(telefono);
        }
        #endregion
    }
}
