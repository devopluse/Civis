using Civis.Domain.Entities;

namespace Civis.Domain.Interfaces
{
    public interface IUsuarioRepository
    {
            // Lectura
            Task<Usuario?> GetByIdAsync(int id, CancellationToken ct = default);
            Task<Usuario?> GetByEmailAsync(string email, CancellationToken ct = default);
            Task<bool> EmailExisteAsync(string email, CancellationToken ct = default);

            // Escritura
            Task<int> AddAsync(Usuario usuario, CancellationToken ct = default); // devuelve ID generado
            Task UpdateAsync(Usuario usuario, CancellationToken ct = default);
    }
}
