using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace LogisticaEnvios.Api.Configuracion;

internal static class SwaggerExtensions
{
    internal const string Esquema = "Bearer";

    public static IServiceCollection AddDocumentacionSwagger(this IServiceCollection services) =>
        services.AddSwaggerGen(o =>
        {
            o.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Logística de Envíos",
                Version = "v1",
                Description = "Inicia sesión en /api/auth/login, copia el token y pégalo en Authorize."
            });
            o.AddSecurityDefinition(Esquema, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Solo el token, sin la palabra Bearer."
            });
            o.OperationFilter<SeguridadYErroresFilter>();
            o.IncludeXmlComments(typeof(SwaggerExtensions).Assembly);
        });
}

/// <summary>Marca con candado las operaciones protegidas y añade un ejemplo a cada respuesta de error.</summary>
internal sealed class SeguridadYErroresFilter : IOperationFilter
{
    private static readonly Dictionary<string, string> Ejemplos = new()
    {
        ["400"] = """{"title":"Datos de entrada inválidos","status":400,"errors":{"remitente.telefono":["Debe tener entre 7 y 10 dígitos, sin espacios."]}}""",
        ["401"] = """{"title":"Unauthorized","status":401}""",
        ["403"] = """{"title":"Forbidden","status":403}""",
        ["404"] = """{"title":"Recurso no encontrado","status":404,"detail":"No existe la remesa 1000099.","codigo":"NO_ENCONTRADO"}""",
        ["422"] = """{"title":"Venta rechazada","status":422,"detail":"El volumen del paquete (1.35 m³) supera el límite permitido (1.2 m³).","codigo":"VOLUMEN_EXCEDIDO"}""",
        ["500"] = """{"title":"Error de configuración","status":500,"detail":"Los parámetros de negocio no son válidos. Avise al administrador.","codigo":"PARAMETRIZACION_INVALIDA"}"""
    };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (!context.ApiDescription.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
        {
            operation.Security =
            [
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(SwaggerExtensions.Esquema, context.Document)] = []
                }
            ];
        }

        foreach (var (codigo, respuesta) in operation.Responses ?? [])
        {
            if (!Ejemplos.TryGetValue(codigo, out var ejemplo) || respuesta.Content is null) continue;

            foreach (var contenido in respuesta.Content.Values.OfType<OpenApiMediaType>())
                contenido.Example = JsonNode.Parse(ejemplo);
        }
    }
}
