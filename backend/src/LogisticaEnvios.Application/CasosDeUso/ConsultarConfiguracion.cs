using LogisticaEnvios.Application.Puertos.Entrada;
using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Tarifas;

namespace LogisticaEnvios.Application.CasosDeUso;

internal sealed class ConsultarConfiguracion(ITarifarioRepository tarifarios, ICiudadRepository ciudades)
    : IConsultarConfiguracion
{
    public Task<Tarifario> ObtenerTarifarioAsync(CancellationToken ct) => tarifarios.ObtenerVigenteAsync(ct);

    public Task<IReadOnlyList<Ciudad>> ListarCiudadesAsync(CancellationToken ct) => ciudades.ListarAsync(ct);
}
