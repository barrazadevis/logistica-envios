using LogisticaEnvios.Application.Puertos.Salida;
using Microsoft.EntityFrameworkCore;

namespace LogisticaEnvios.Infrastructure.Persistencia.Repositorios;

internal sealed class UsuarioRepository(LogisticaDbContext db) : IUsuarioRepository
{
    public Task<Usuario?> ObtenerAsync(string nombreUsuario, CancellationToken ct) =>
        db.Usuarios.AsNoTracking()
            .Where(u => u.NombreUsuario == nombreUsuario)
            .Select(u => new Usuario(u.Id, u.NombreUsuario, u.NombreCompleto, u.Rol, u.ContrasenaHash))
            .FirstOrDefaultAsync(ct);
}
