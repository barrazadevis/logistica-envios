using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace LogisticaEnvios.Api.Tests;

/// <summary>Levanta la API completa contra una base temporal, que se elimina al terminar.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string Clave = "clave-de-pruebas-con-mas-de-32-caracteres";
    private const string Issuer = "pruebas-issuer";
    private const string Audience = "pruebas-audience";

    private readonly SqlConnectionStringBuilder _conexion = new(
        Environment.GetEnvironmentVariable("LOGISTICA_TEST_SERVIDOR")
        ?? @"Server=(localdb)\MSSQLLocalDB;Trusted_Connection=True;TrustServerCertificate=True")
    {
        InitialCatalog = $"LogisticaEnvios_Test_{Guid.NewGuid():N}"
    };

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Logistica", _conexion.ConnectionString);
        builder.UseSetting("Jwt:Clave", Clave);
        builder.UseSetting("Jwt:Issuer", Issuer);
        builder.UseSetting("Jwt:Audience", Audience);
    }

    /// <summary>Cliente con el token que entrega el login real.</summary>
    public async Task<HttpClient> CrearClienteAutenticadoAsync()
    {
        var cliente = CreateClient();
        var respuesta = await cliente.PostAsJsonAsync("/api/auth/login",
            new { nombreUsuario = "operador", contrasena = "Operador2026*" });
        respuesta.EnsureSuccessStatusCode();
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        return ConToken(cliente, cuerpo.GetProperty("token").GetString()!);
    }

    public HttpClient CrearClienteConToken(string token) => ConToken(CreateClient(), token);

    /// <summary>Fabrica un token válido salvo por lo que cambie cada prueba.</summary>
    public static string FirmarToken(string clave = Clave, string issuer = Issuer, string audience = Audience,
        string rol = "Operador", int expiraEnSegundos = 300)
    {
        var expira = DateTime.UtcNow.AddSeconds(expiraEnSegundos);
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            NotBefore = expira.AddHours(-1),
            IssuedAt = expira.AddHours(-1),
            Expires = expira,
            Subject = new ClaimsIdentity([new Claim("sub", "1"), new Claim("role", rol)]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)), SecurityAlgorithms.HmacSha256)
        });
    }

    public async Task EjecutarSqlAsync(string sql)
    {
        await using var conexion = new SqlConnection(_conexion.ConnectionString);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(sql, conexion);
        await comando.ExecuteNonQueryAsync();
    }

    Task IAsyncLifetime.InitializeAsync() => Task.CompletedTask;

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        SqlConnection.ClearAllPools();
        var maestra = new SqlConnectionStringBuilder(_conexion.ConnectionString) { InitialCatalog = "master" };
        await using var conexion = new SqlConnection(maestra.ConnectionString);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(
            $"DROP DATABASE IF EXISTS [{_conexion.InitialCatalog}]", conexion);
        await comando.ExecuteNonQueryAsync();
    }

    private static HttpClient ConToken(HttpClient cliente, string token)
    {
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return cliente;
    }
}
