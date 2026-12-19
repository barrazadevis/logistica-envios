using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Domain.Envios;
using Microsoft.EntityFrameworkCore;

namespace LogisticaEnvios.Infrastructure.Persistencia.Repositorios;

internal sealed class CiudadRepository(LogisticaDbContext db) : ICiudadRepository
{
    public async Task<IReadOnlyList<Ciudad>> ListarAsync(CancellationToken ct) =>
        await db.Ciudades.AsNoTracking()
            .OrderBy(c => c.Nombre)
            .Select(c => new Ciudad(c.Codigo, c.Nombre))
            .ToListAsync(ct);

    public Task<Ciudad?> ObtenerAsync(string codigo, CancellationToken ct) =>
        db.Ciudades.AsNoTracking()
            .Where(c => c.Codigo == codigo)
            .Select(c => new Ciudad(c.Codigo, c.Nombre))
            .FirstOrDefaultAsync(ct);
}
