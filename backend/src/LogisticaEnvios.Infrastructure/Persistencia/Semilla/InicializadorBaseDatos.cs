using System.Linq.Expressions;
using LogisticaEnvios.Infrastructure.Persistencia.Entidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LogisticaEnvios.Infrastructure.Persistencia.Semilla;

public interface IInicializadorBaseDatos
{
    /// <summary>Aplica las migraciones pendientes e inserta los datos iniciales que falten.</summary>
    Task InicializarAsync(CancellationToken ct = default);
}

internal sealed class InicializadorBaseDatos(LogisticaDbContext db, IPasswordHasher<UsuarioEntity> hasher)
    : IInicializadorBaseDatos
{
    public async Task InicializarAsync(CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);

        await InsertarFaltantesAsync(DatosIniciales.Parametros(), p => p.Codigo, ct);
        await InsertarFaltantesAsync(DatosIniciales.Rangos(), r => r.Codigo, ct);
        await InsertarFaltantesAsync(DatosIniciales.Ciudades(), c => c.Codigo, ct);
        await InsertarFaltantesAsync(DatosIniciales.Consecutivos(), c => c.Codigo, ct);

        var usuario = DatosIniciales.UsuarioPrueba();
        usuario.ContrasenaHash = hasher.HashPassword(usuario, DatosIniciales.ContrasenaUsuarioPrueba);
        await InsertarFaltantesAsync([usuario], u => u.NombreUsuario, ct);

        await db.SaveChangesAsync(ct);
    }

    /// <summary>Compara solo por clave. Nunca actualiza: respeta los valores modificados en la base de datos.</summary>
    private async Task InsertarFaltantesAsync<T>(
        T[] iniciales, Expression<Func<T, string>> clave, CancellationToken ct) where T : class
    {
        var existentes = await db.Set<T>().Select(clave).ToListAsync(ct);
        var obtenerClave = clave.Compile();
        db.AddRange(iniciales.Where(i => !existentes.Contains(obtenerClave(i), StringComparer.OrdinalIgnoreCase)));
    }
}
