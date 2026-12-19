using LogisticaEnvios.Application.Puertos.Salida;
using Microsoft.EntityFrameworkCore;

namespace LogisticaEnvios.Infrastructure.Persistencia.Repositorios;

/// <summary>
/// Contador en una fila en vez de IDENTITY o SEQUENCE: estos no devuelven el número
/// si la transacción falla y dejarían saltos en la numeración.
/// </summary>
internal sealed class ConsecutivoRemesa(LogisticaDbContext db) : IConsecutivoRemesa
{
    public async Task<long> SiguienteAsync(CancellationToken ct)
    {
        if (db.Database.CurrentTransaction is null)
            throw new InvalidOperationException("El consecutivo debe pedirse dentro de una transacción.");

        // Incrementa y lee en una sola sentencia. El bloqueo de la fila dura hasta el commit,
        // así que dos ventas simultáneas nunca obtienen el mismo número.
        var valores = await db.Database.SqlQuery<long>(
            $"""
             UPDATE Consecutivos
             SET UltimoValor = UltimoValor + 1
             OUTPUT inserted.UltimoValor AS Value
             WHERE Codigo = {Codigos.ConsecutivoRemesa}
             """).ToListAsync(ct);

        return valores.Count == 1
            ? valores[0]
            : throw new InvalidOperationException("No está inicializado el consecutivo de remesas.");
    }
}
