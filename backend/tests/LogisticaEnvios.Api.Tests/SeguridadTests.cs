using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.IdentityModel.JsonWebTokens;

namespace LogisticaEnvios.Api.Tests;

public class SeguridadTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    public static TheoryData<string, string> Endpoints => new()
    {
        { "GET", "/api/envios" },
        { "POST", "/api/envios" },
        { "GET", "/api/envios/1000001" },
        { "GET", "/api/envios/1000001/factura" },
        { "GET", "/api/configuracion/tarifario" },
        { "GET", "/api/configuracion/ciudades" }
    };

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task SinToken_Responde401ConProblemDetails(string metodo, string ruta)
    {
        var respuesta = await api.CreateClient().SendAsync(new HttpRequestMessage(new HttpMethod(metodo), ruta));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
    }

    public static TheoryData<string, string> TokensInvalidos => new()
    {
        { "expirado", ApiFactory.FirmarToken(expiraEnSegundos: -5) },
        { "otra clave", ApiFactory.FirmarToken(clave: "otra-clave-distinta-de-mas-de-32-caracteres") },
        { "otro issuer", ApiFactory.FirmarToken(issuer: "otro") },
        { "otra audience", ApiFactory.FirmarToken(audience: "otra") },
        { "malformado", "no-es-un-jwt" }
    };

    [Theory]
    [MemberData(nameof(TokensInvalidos))]
    public async Task TokenInvalido_Responde401(string caso, string token)
    {
        var respuesta = await api.CrearClienteConToken(token).GetAsync("/api/envios");
        Assert.True(respuesta.StatusCode == HttpStatusCode.Unauthorized, $"{caso}: {respuesta.StatusCode}");
    }

    [Fact]
    public async Task TokenFabricadoValido_EsAceptado() =>
        // Control: demuestra que los 401 anteriores se deben al defecto de cada token.
        Assert.Equal(HttpStatusCode.OK,
            (await api.CrearClienteConToken(ApiFactory.FirmarToken()).GetAsync("/api/envios")).StatusCode);

    [Fact]
    public async Task RolSinPermiso_Responde403ConProblemDetails()
    {
        var respuesta = await api.CrearClienteConToken(ApiFactory.FirmarToken(rol: "Invitado")).GetAsync("/api/envios");

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Login_EmiteTokenConClaimsYExpiracion()
    {
        var respuesta = await api.CreateClient().PostAsJsonAsync("/api/auth/login",
            new { nombreUsuario = "operador", contrasena = "Operador2026*" });
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        var token = new JsonWebToken(cuerpo.GetProperty("token").GetString());

        Assert.Equal("operador", token.GetClaim("unique_name").Value);
        Assert.Equal("Operador", token.GetClaim("role").Value);
        Assert.InRange(token.ValidTo, DateTime.UtcNow.AddMinutes(58), DateTime.UtcNow.AddMinutes(61));
    }

    [Theory]
    [InlineData("operador", "incorrecta")]
    [InlineData("inexistente", "Operador2026*")]
    public async Task Login_ConCredencialesInvalidas_Responde401ConElMismoMensaje(string usuario, string contrasena)
    {
        var respuesta = await api.CreateClient().PostAsJsonAsync("/api/auth/login",
            new { nombreUsuario = usuario, contrasena });
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal("Usuario o contraseña incorrectos.", cuerpo.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Swagger_DeclaraBearer_YSoloElLoginEsPublico()
    {
        var doc = await api.CreateClient().GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        var rutas = doc.GetProperty("paths");

        Assert.Equal("bearer", doc.GetProperty("components").GetProperty("securitySchemes")
            .GetProperty("Bearer").GetProperty("scheme").GetString());
        Assert.True(rutas.GetProperty("/api/envios").GetProperty("post").GetProperty("security")[0]
            .TryGetProperty("Bearer", out _));
        Assert.False(rutas.GetProperty("/api/auth/login").GetProperty("post").TryGetProperty("security", out _));
        Assert.Contains("VOLUMEN_EXCEDIDO", rutas.GetProperty("/api/envios").GetProperty("post")
            .GetProperty("responses").GetProperty("422").GetRawText());
    }
}
