using LogisticaEnvios.Api.Configuracion;
using LogisticaEnvios.Api.Contratos;
using LogisticaEnvios.Application.Puertos.Entrada;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticaEnvios.Api.Controllers;

[ApiController]
[Authorize(Politicas.OperacionLogistica)]
[Route("api/configuracion")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
public sealed class ConfiguracionController(IConsultarConfiguracion configuracion) : ControllerBase
{
    /// <summary>Tarifas, rangos, límites e IVA vigentes, leídos de la base de datos en cada petición.</summary>
    [HttpGet("tarifario")]
    [ProducesResponseType<TarifarioResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<TarifarioResponse> Tarifario(CancellationToken ct) =>
        TarifarioResponse.Desde(await configuracion.ObtenerTarifarioAsync(ct));

    /// <summary>Catálogo de ciudades para origen y destino.</summary>
    [HttpGet("ciudades")]
    [ProducesResponseType<IEnumerable<CiudadResponse>>(StatusCodes.Status200OK)]
    public async Task<IEnumerable<CiudadResponse>> Ciudades(CancellationToken ct) =>
        (await configuracion.ListarCiudadesAsync(ct)).Select(CiudadResponse.Desde);
}
