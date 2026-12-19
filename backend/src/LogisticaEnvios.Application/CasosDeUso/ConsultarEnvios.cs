using LogisticaEnvios.Application.Puertos.Entrada;
using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Domain.Envios;

namespace LogisticaEnvios.Application.CasosDeUso;

internal sealed class ConsultarEnvios(IEnvioRepository envios) : IConsultarEnvios
{
    public async Task<Envio> ObtenerAsync(long numeroRemesa, CancellationToken ct) =>
        await envios.ObtenerAsync(numeroRemesa, ct)
        ?? throw new RecursoNoEncontradoException($"No existe la remesa {numeroRemesa}.");

    public Task<Pagina<Envio>> ListarAsync(int pagina, int tamano, CancellationToken ct)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pagina, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(tamano, 1);
        return envios.ListarAsync(pagina, tamano, ct);
    }
}
