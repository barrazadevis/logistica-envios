using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Tarifas;

namespace LogisticaEnvios.Application.Puertos.Salida;

public interface ITarifarioRepository
{
    /// <summary>Lee siempre los valores vigentes: pueden cambiar en la base de datos en cualquier momento.</summary>
    Task<Tarifario> ObtenerVigenteAsync(CancellationToken ct);
}

public interface ICiudadRepository
{
    Task<IReadOnlyList<Ciudad>> ListarAsync(CancellationToken ct);
    Task<Ciudad?> ObtenerAsync(string codigo, CancellationToken ct);
}

public interface IEnvioRepository
{
    Task AgregarAsync(Envio envio, CancellationToken ct);
    Task<Envio?> ObtenerAsync(long numeroRemesa, CancellationToken ct);

    /// <summary>Ventas de la más reciente a la más antigua.</summary>
    Task<Pagina<Envio>> ListarAsync(int pagina, int tamano, CancellationToken ct);
}

public interface IConsecutivoRemesa
{
    /// <summary>
    /// Reserva el siguiente número. Debe llamarse dentro de <see cref="IUnidadDeTrabajo"/>:
    /// si la venta falla, el número se libera y no quedan saltos.
    /// </summary>
    Task<long> SiguienteAsync(CancellationToken ct);
}

public interface IUnidadDeTrabajo
{
    Task<T> EjecutarEnTransaccionAsync<T>(Func<CancellationToken, Task<T>> operacion, CancellationToken ct);
}
