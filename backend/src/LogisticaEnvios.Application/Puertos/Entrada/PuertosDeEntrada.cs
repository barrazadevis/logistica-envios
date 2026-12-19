using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Tarifas;

namespace LogisticaEnvios.Application.Puertos.Entrada;

public interface IRegistrarEnvio
{
    Task<Envio> EjecutarAsync(RegistrarEnvioCommand comando, CancellationToken ct);
}

public interface IConsultarEnvios
{
    /// <exception cref="RecursoNoEncontradoException"/>
    Task<Envio> ObtenerAsync(long numeroRemesa, CancellationToken ct);
    Task<Pagina<Envio>> ListarAsync(int pagina, int tamano, CancellationToken ct);
}

public interface IConsultarConfiguracion
{
    Task<Tarifario> ObtenerTarifarioAsync(CancellationToken ct);
    Task<IReadOnlyList<Ciudad>> ListarCiudadesAsync(CancellationToken ct);
}
