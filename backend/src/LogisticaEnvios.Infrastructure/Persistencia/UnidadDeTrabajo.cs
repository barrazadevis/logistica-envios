using LogisticaEnvios.Application.Puertos.Salida;
using Microsoft.EntityFrameworkCore;

namespace LogisticaEnvios.Infrastructure.Persistencia;

internal sealed class UnidadDeTrabajo(LogisticaDbContext db) : IUnidadDeTrabajo
{
    public async Task<T> EjecutarEnTransaccionAsync<T>(
        Func<CancellationToken, Task<T>> operacion, CancellationToken ct)
    {
        // Si la operación lanza, la transacción se revierte al liberarse.
        await using var transaccion = await db.Database.BeginTransactionAsync(ct);
        var resultado = await operacion(ct);
        await transaccion.CommitAsync(ct);
        return resultado;
    }
}
