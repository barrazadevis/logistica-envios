using System.ComponentModel.DataAnnotations;
using LogisticaEnvios.Api.Configuracion;
using LogisticaEnvios.Api.Contratos;
using LogisticaEnvios.Application.Puertos.Entrada;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticaEnvios.Api.Controllers;

[ApiController]
[Authorize(Politicas.OperacionLogistica)]
[Route("api/envios")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
public sealed class EnviosController(IRegistrarEnvio registrar, IConsultarEnvios consultar) : ControllerBase
{
    /// <summary>Registra una venta. El servidor calcula los importes y asigna el número de remesa.</summary>
    [HttpPost]
    [ProducesResponseType<EnvioResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<EnvioResponse>> Registrar(RegistrarEnvioRequest solicitud, CancellationToken ct)
    {
        var envio = EnvioResponse.Desde(await registrar.EjecutarAsync(solicitud.AComando(), ct));
        return CreatedAtAction(nameof(Obtener), new { numeroRemesa = envio.NumeroRemesa }, envio);
    }

    /// <summary>Reporte de ventas, de la más reciente a la más antigua.</summary>
    [HttpGet]
    [ProducesResponseType<PaginaResponse<EnvioResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PaginaResponse<EnvioResponse>> Listar(
        CancellationToken ct,
        [Range(1, 1_000_000)] int pagina = 1,
        [Range(1, 100)] int tamano = 20)
    {
        var resultado = await consultar.ListarAsync(pagina, tamano, ct);
        return new PaginaResponse<EnvioResponse>(
            [.. resultado.Elementos.Select(EnvioResponse.Desde)], resultado.Total, pagina, tamano);
    }

    /// <summary>Datos completos de un envío, para imprimir la remesa.</summary>
    [HttpGet("{numeroRemesa:long}")]
    [ProducesResponseType<EnvioResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<EnvioResponse> Obtener(long numeroRemesa, CancellationToken ct) =>
        EnvioResponse.Desde(await consultar.ObtenerAsync(numeroRemesa, ct));

    /// <summary>Factura del envío, emitida siempre a nombre del remitente.</summary>
    [HttpGet("{numeroRemesa:long}/factura")]
    [ProducesResponseType<FacturaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<FacturaResponse> Factura(long numeroRemesa, CancellationToken ct) =>
        FacturaResponse.Desde(await consultar.ObtenerAsync(numeroRemesa, ct));
}
