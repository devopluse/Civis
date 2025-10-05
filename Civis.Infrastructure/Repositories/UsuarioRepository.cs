using Civis.Domain.Interfaces;
using Civis.Domain.Entities;
using Dapper;
using Civis.Infrastructure.Interfaces;

namespace Civis.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IMySqlConnectionFactory _factory;

        public UsuarioRepository(IMySqlConnectionFactory factory) => _factory = factory;

        public async Task<Usuario?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            const string sql = @"
            SELECT
                IDUsuario       AS UsuarioId,
                Nombre,
                Email,
                Pass,
                CAST(EmailConfirmado AS UNSIGNED) AS EmailConfirmado,
                EmailConfirmadoToken,
                EmailConfirmadoTokenExpira,
                Telefono,
                FechaCambioPass,
                IntentosFallidos,
                CAST(Activo AS UNSIGNED) AS Activo,
                IDPerfil        AS PerfilId
            FROM usuario
            WHERE IDUsuario = @Id;";

            using var cn = _factory.Create();
            return await cn.QueryFirstOrDefaultAsync<Usuario>(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
        }

        public async Task<Usuario?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            var norm = (email ?? string.Empty).Trim().ToLowerInvariant();

            const string sql = @"
            SELECT
                IDUsuario       AS UsuarioId,
                Nombre,
                Email,
                Pass,
                CAST(EmailConfirmado AS UNSIGNED) AS EmailConfirmado,
                EmailConfirmadoToken,
                EmailConfirmadoTokenExpira,
                Telefono,
                FechaCambioPass,
                IntentosFallidos,
                CAST(Activo AS UNSIGNED) AS Activo,
                IDPerfil        AS PerfilId
            FROM usuario
            WHERE LOWER(TRIM(Email)) = @Email;";

            using var cn = _factory.Create();
            return await cn.QueryFirstOrDefaultAsync<Usuario>(new CommandDefinition(sql, new { Email = norm }, cancellationToken: ct));
        }

        public async Task<bool> EmailExisteAsync(string email, CancellationToken ct = default)
        {
            var norm = (email ?? string.Empty).Trim().ToLowerInvariant();

            const string sql = @"
            SELECT EXISTS(
                SELECT 1 FROM usuario WHERE LOWER(TRIM(Email)) = @Email
            );";

            using var cn = _factory.Create();
            var exists = await cn.ExecuteScalarAsync<long>(new CommandDefinition(sql, new { Email = norm }, cancellationToken: ct));
            return exists == 1;
        }

        public async Task<int> AddAsync(Usuario u, CancellationToken ct = default)
        {
            const string sql = @"
            INSERT INTO usuario
            (   Nombre, Email, Pass, EmailConfirmado, EmailConfirmadoToken, EmailConfirmadoTokenExpira,
                Telefono, FechaCambioPass, IntentosFallidos, Activo, IDPerfil )
            VALUES
            (   @Nombre, @Email, @Pass, @EmailConfirmado, @EmailConfirmadoToken, @EmailConfirmadoTokenExpira,
                @Telefono, @FechaCambioPass, @IntentosFallidos, @Activo, @PerfilId );

            SELECT CAST(LAST_INSERT_ID() AS SIGNED);";

            var args = new
            {
                u.Nombre,
                Email = (u.Email ?? string.Empty).Trim().ToLowerInvariant(),
                u.Password,
                EmailConfirmado = u.EmailConfirmado ? 1 : 0,          // TINYINT(1)
                u.EmailConfirmadoToken,
                u.EmailConfirmadoTokenExpira,
                u.Telefono,
                u.FechaCambioPass,
                u.IntentosFallidos,
                Activo = u.Activo ? 1 : 0,                            // TINYINT(1)
                PerfilId = u.PerfilId
            };

            using var cn = _factory.Create();
            var id = await cn.ExecuteScalarAsync<int>(new CommandDefinition(sql, args, cancellationToken: ct));
            return id;
        }

        public async Task UpdateAsync(Usuario u, CancellationToken ct = default)
        {
            const string sql = @"
            UPDATE usuario
            SET
                Nombre                      = @Nombre,
                Email                       = @Email,
                Pass                        = @Pass,
                EmailConfirmado             = @EmailConfirmado,
                EmailConfirmadoToken        = @EmailConfirmadoToken,
                EmailConfirmadoTokenExpira  = @EmailConfirmadoTokenExpira,
                Telefono                    = @Telefono,
                FechaCambioPass             = @FechaCambioPass,
                IntentosFallidos            = @IntentosFallidos,
                Activo                      = @Activo,
                IDPerfil                    = @PerfilId
            WHERE IDUsuario = @UsuarioId;";

            var args = new
            {
                u.UsuarioId,
                u.Nombre,
                Email = (u.Email ?? string.Empty).Trim().ToLowerInvariant(),
                u.Password,
                EmailConfirmado = u.EmailConfirmado ? 1 : 0,
                u.EmailConfirmadoToken,
                u.EmailConfirmadoTokenExpira,
                u.Telefono,
                u.FechaCambioPass,
                u.IntentosFallidos,
                Activo = u.Activo ? 1 : 0,
                PerfilId = u.PerfilId
            };

            using var cn = _factory.Create();
            await cn.ExecuteAsync(new CommandDefinition(sql, args, cancellationToken: ct));
        }
    }
}

