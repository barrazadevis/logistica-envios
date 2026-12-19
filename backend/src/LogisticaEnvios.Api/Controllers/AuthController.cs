using LogisticaEnvios.Api.Contratos;
using LogisticaEnvios.Application.Puertos.Entrada;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LogisticaEnvios.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
public sealed class AuthController(IIniciarSesion iniciarSesion) : ControllerBase
{
    /// <summary>Valida las credenciales y emite un JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<LoginResponse> Login(LoginRequest solicitud, CancellationToken ct) =>
        LoginResponse.Desde(await iniciarSesion.EjecutarAsync(solicitud.NombreUsuario!, solicitud.Contrasena!, ct));
}
