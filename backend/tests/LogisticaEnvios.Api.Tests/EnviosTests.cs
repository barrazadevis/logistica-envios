using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace LogisticaEnvios.Api.Tests;

public class EnviosTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Registrar_CalculaEnElServidor_YPermiteConsultarRemesaFacturaYReporte()
    {
        var cliente = await api.CrearClienteAutenticadoAsync();
        var solicitud = Solicitud();
        // Importe manipulado por el cliente: debe ignorarse.
        solicitud["liquidacion"] = new JsonObject { ["total"] = 1 };

        var respuesta = await cliente.PostAsJsonAsync("/api/envios", solicitud);
        var envio = await LeerAsync(respuesta);
        var numero = envio.GetProperty("numeroRemesa").GetInt64();

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        Assert.True(numero >= 1_000_001);
        Assert.EndsWith($"/api/envios/{numero}", respuesta.Headers.Location!.ToString());
        Assert.Equal(54_085.50m, Total(envio));

        var remesa = await LeerAsync(await cliente.GetAsync($"/api/envios/{numero}"));
        Assert.Equal(0.024m, remesa.GetProperty("paquete").GetProperty("volumenM3").GetDecimal());

        var factura = await LeerAsync(await cliente.GetAsync($"/api/envios/{numero}/factura"));
        Assert.Equal("José Muñoz", factura.GetProperty("titular").GetProperty("nombreCompleto").GetString());
        Assert.Equal(54_085.50m, Total(factura));

        var reporte = await LeerAsync(await cliente.GetAsync("/api/envios"));
        Assert.Contains(reporte.GetProperty("elementos").EnumerateArray(),
            e => e.GetProperty("numeroRemesa").GetInt64() == numero);
    }

    [Theory]
    [InlineData("valorDeclarado", 1_500_001, "VALOR_DECLARADO_EXCEDIDO")]
    [InlineData("largoM", 50, "VOLUMEN_EXCEDIDO")]
    public async Task Registrar_FueraDeLimites_Responde422(string campo, int valor, string codigo)
    {
        var solicitud = Solicitud();
        solicitud["paquete"]![campo] = valor;

        await VerificarProblemaAsync(solicitud, HttpStatusCode.UnprocessableEntity,
            p => Assert.Equal(codigo, p.GetProperty("codigo").GetString()));
    }

    [Theory]
    [InlineData("remitente", "primerNombre", "\"Ana1\"")]
    [InlineData("remitente", "primerApellido", "\"\"")]
    [InlineData("remitente", "segundoNombre", "\"L@uis\"")]
    [InlineData("destinatario", "telefono", "\"300 123\"")]
    [InlineData("destinatario", "direccion", "\"<script>\"")]
    [InlineData("destinatario", "numeroDocumento", "\"12A\"")]
    [InlineData("destinatario", "codigoCiudad", "\"00000\"")]
    [InlineData("paquete", "pesoKg", "0")]
    [InlineData("paquete", "largoM", "0.12345")]
    [InlineData("paquete", "valorDeclarado", "100.5")]
    [InlineData("paquete", "altoM", "null")]
    public async Task Registrar_ConDatoInvalido_Responde400SenalandoElCampo(string seccion, string campo, string json)
    {
        var solicitud = Solicitud();
        solicitud[seccion]![campo] = JsonNode.Parse(json);

        await VerificarProblemaAsync(solicitud, HttpStatusCode.BadRequest,
            p => Assert.True(p.GetProperty("errors").TryGetProperty($"{seccion}.{campo}", out _), p.GetRawText()));
    }

    [Theory]
    [InlineData("remitente", "tipoDocumento", "\"TI\"")]
    [InlineData("remitente", "tipoDocumento", "1")]
    [InlineData("paquete", "pesoKg", "\"4\"")]
    public async Task Registrar_ConTipoDeDatoErroneo_Responde400(string seccion, string campo, string json)
    {
        var solicitud = Solicitud();
        solicitud[seccion]![campo] = JsonNode.Parse(json);
        await VerificarProblemaAsync(solicitud, HttpStatusCode.BadRequest, _ => { });
    }

    [Fact]
    public async Task Registrar_ConJsonMalformado_Responde400()
    {
        var cliente = await api.CrearClienteAutenticadoAsync();
        var respuesta = await cliente.PostAsync("/api/envios", new StringContent("{", Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task RemesaInexistente_Responde404()
    {
        var cliente = await api.CrearClienteAutenticadoAsync();
        var respuesta = await cliente.GetAsync("/api/envios/1");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.Equal("NO_ENCONTRADO", (await LeerAsync(respuesta)).GetProperty("codigo").GetString());
    }

    [Theory]
    [InlineData("pagina=0")]
    [InlineData("tamano=101")]
    public async Task Reporte_ConPaginacionInvalida_Responde400(string consulta)
    {
        var cliente = await api.CrearClienteAutenticadoAsync();
        Assert.Equal(HttpStatusCode.BadRequest, (await cliente.GetAsync($"/api/envios?{consulta}")).StatusCode);
    }

    [Fact]
    public async Task Ciudades_DevuelveLas32Capitales()
    {
        var cliente = await api.CrearClienteAutenticadoAsync();
        Assert.Equal(32, (await LeerAsync(await cliente.GetAsync("/api/configuracion/ciudades"))).GetArrayLength());
    }

    private async Task VerificarProblemaAsync(
        JsonObject solicitud, HttpStatusCode esperado, Action<JsonElement> verificar)
    {
        var cliente = await api.CrearClienteAutenticadoAsync();
        var respuesta = await cliente.PostAsJsonAsync("/api/envios", solicitud);

        Assert.Equal(esperado, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        verificar(await LeerAsync(respuesta));
    }

    internal static Task<JsonElement> LeerAsync(HttpResponseMessage r) => r.Content.ReadFromJsonAsync<JsonElement>();

    private static decimal Total(JsonElement e) => e.GetProperty("liquidacion").GetProperty("total").GetDecimal();

    private static JsonObject Solicitud() => JsonNode.Parse(
        """
        {
          "remitente": { "tipoDocumento": "CC", "numeroDocumento": "1020304050", "primerNombre": "José",
            "segundoNombre": "", "primerApellido": "Muñoz", "codigoCiudad": "11001",
            "direccion": "Calle 10 # 20-30", "telefono": "3001234567" },
          "destinatario": { "tipoDocumento": "Pasaporte", "numeroDocumento": "AB12345", "primerNombre": "Ana",
            "primerApellido": "Ruiz", "codigoCiudad": "05001",
            "direccion": "Carrera 5 # 6-7", "telefono": "6041234567" },
          "paquete": { "largoM": 0.4, "anchoM": 0.3, "altoM": 0.2, "pesoKg": 4, "valorDeclarado": 80000 }
        }
        """)!.AsObject();
}

/// <summary>Con base propia porque altera los parámetros.</summary>
public class ParametrosEnVivoTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task CambiosEnLaBaseDeDatos_SeReflejanSinReiniciar_YLosIncoherentesDan500SinDetalles()
    {
        var cliente = await api.CrearClienteAutenticadoAsync();

        await api.EjecutarSqlAsync("UPDATE ParametrosNegocio SET Valor = 50000 WHERE Codigo = 'TARIFA_BASE'");
        var tarifario = await EnviosTests.LeerAsync(await cliente.GetAsync("/api/configuracion/tarifario"));
        Assert.Equal(50_000m, tarifario.GetProperty("tarifaBase").GetDecimal());

        await api.EjecutarSqlAsync("DELETE FROM RangosValorDeclarado");
        var respuesta = await cliente.GetAsync("/api/configuracion/tarifario");
        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Contains("PARAMETRIZACION_INVALIDA", cuerpo);
        Assert.DoesNotContain("Exception", cuerpo);
    }
}
