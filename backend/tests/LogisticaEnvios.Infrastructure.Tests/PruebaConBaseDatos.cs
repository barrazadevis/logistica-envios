using LogisticaEnvios.Application;
using LogisticaEnvios.Application.Puertos.Entrada;
using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Infrastructure.Persistencia;
using LogisticaEnvios.Infrastructure.Persistencia.Semilla;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LogisticaEnvios.Infrastructure.Tests;

/// <summary>
/// Cada prueba usa una base temporal propia, que se elimina al terminar.
/// Usa LocalDB salvo que LOGISTICA_TEST_SERVIDOR indique otra cadena de conexión.
/// </summary>
public abstract class PruebaConBaseDatos : IAsyncLifetime
{
    private readonly ServiceProvider _servicios;

    protected PruebaConBaseDatos()
    {
        var servidor = Environment.GetEnvironmentVariable("LOGISTICA_TEST_SERVIDOR")
            ?? @"Server=(localdb)\MSSQLLocalDB;Trusted_Connection=True;TrustServerCertificate=True";
        var conexion = new SqlConnectionStringBuilder(servidor)
        {
            InitialCatalog = $"LogisticaEnvios_Test_{Guid.NewGuid():N}"
        };

        var configuracion = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Logistica"] = conexion.ConnectionString
        }).Build();

        _servicios = new ServiceCollection()
            .AddAplicacion()
            .AddInfraestructura(configuracion)
            .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    }

    public Task InitializeAsync() => SembrarAsync();

    public async Task DisposeAsync()
    {
        await EnAmbitoAsync<LogisticaDbContext, bool>(db => db.Database.EnsureDeletedAsync());
        await _servicios.DisposeAsync();
    }

    protected Task SembrarAsync() => EnAmbitoAsync<IInicializadorBaseDatos, bool>(async i =>
    {
        await i.InicializarAsync();
        return true;
    });

    /// <summary>Ejecuta en un ámbito nuevo, como haría una petición HTTP.</summary>
    protected async Task<TResultado> EnAmbitoAsync<TServicio, TResultado>(Func<TServicio, Task<TResultado>> accion)
        where TServicio : notnull
    {
        await using var ambito = _servicios.CreateAsyncScope();
        return await accion(ambito.ServiceProvider.GetRequiredService<TServicio>());
    }

    protected Task<Envio> VenderAsync(RegistrarEnvioCommand? comando = null) =>
        EnAmbitoAsync<IRegistrarEnvio, Envio>(r => r.EjecutarAsync(comando ?? Comando(), default));

    protected static RegistrarEnvioCommand Comando(decimal largo = 0.4m, string ciudadDestino = "05001") => new(
        new DatosPersona(TipoDocumento.CC, "1020304050", "José", null, "Muñoz", "Peña", "11001", "Calle 10 # 20-30", "3001234567"),
        new DatosPersona(TipoDocumento.Pasaporte, "AB12345", "Ana", "María", "Ruiz", null, ciudadDestino, "Carrera 5 # 6-7", "6041234567"),
        new DatosPaquete(largo, 0.3m, 0.2m, 4m, 80_000m));
}
