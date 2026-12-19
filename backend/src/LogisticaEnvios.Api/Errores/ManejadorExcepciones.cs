using System.Text.Json;
using LogisticaEnvios.Application;
using LogisticaEnvios.Domain.Excepciones;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LogisticaEnvios.Api.Errores;

/// <summary>Traduce cualquier excepción a ProblemDetails. Los fallos internos se registran y no se exponen.</summary>
internal sealed class ManejadorExcepciones(
    IProblemDetailsService problemas, ILogger<ManejadorExcepciones> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext contexto, Exception excepcion, CancellationToken ct)
    {
        var problema = Traducir(excepcion);

        if (problema.Status >= StatusCodes.Status500InternalServerError)
            logger.LogError(excepcion, "Error no controlado en {Metodo} {Ruta}",
                contexto.Request.Method, contexto.Request.Path);

        contexto.Response.StatusCode = problema.Status!.Value;
        return await problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            ProblemDetails = problema,
            Exception = excepcion
        });
    }

    private static ProblemDetails Traducir(Exception excepcion) => excepcion switch
    {
        DatoInvalidoException e => new ValidationProblemDetails(
            new Dictionary<string, string[]> { [ACamelCase(e.Campo)] = [e.Message] })
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Datos de entrada inválidos",
            Extensions = { ["codigo"] = e.Codigo }
        },
        DomainException e => Crear(StatusCodes.Status422UnprocessableEntity, "Venta rechazada", e.Message, e.Codigo),
        CredencialesInvalidasException e => Crear(
            StatusCodes.Status401Unauthorized, "No autenticado", e.Message, "CREDENCIALES_INVALIDAS"),
        RecursoNoEncontradoException e => Crear(
            StatusCodes.Status404NotFound, "Recurso no encontrado", e.Message, "NO_ENCONTRADO"),
        BadHttpRequestException e => Crear(
            e.StatusCode, "Petición inválida", "La petición no se pudo interpretar.", "PETICION_INVALIDA"),
        ParametrizacionInvalidaException => Crear(
            StatusCodes.Status500InternalServerError, "Error de configuración",
            "Los parámetros de negocio no son válidos. Avise al administrador.", "PARAMETRIZACION_INVALIDA"),
        _ => Crear(StatusCodes.Status500InternalServerError, "Error interno",
            "Ocurrió un error inesperado.", "ERROR_INTERNO")
    };

    private static ProblemDetails Crear(int estado, string titulo, string detalle, string codigo) => new()
    {
        Status = estado,
        Title = titulo,
        Detail = detalle,
        Extensions = { ["codigo"] = codigo }
    };

    private static string ACamelCase(string campo) =>
        string.Join('.', campo.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
