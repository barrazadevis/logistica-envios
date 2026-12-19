using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Infrastructure.Persistencia;
using LogisticaEnvios.Infrastructure.Persistencia.Entidades;
using LogisticaEnvios.Infrastructure.Persistencia.Repositorios;
using LogisticaEnvios.Infrastructure.Persistencia.Semilla;
using LogisticaEnvios.Infrastructure.Seguridad;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LogisticaEnvios.Infrastructure;

public static class DependencyInjection
{
    public const string CadenaConexion = "Logistica";

    public static IServiceCollection AddInfraestructura(
        this IServiceCollection services, IConfiguration configuracion)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services.AddPersistencia(configuracion).AddSeguridad(configuracion);
    }

    private static IServiceCollection AddPersistencia(this IServiceCollection services, IConfiguration configuracion)
    {
        var conexion = configuracion.GetConnectionString(CadenaConexion);
        if (string.IsNullOrWhiteSpace(conexion))
            throw new InvalidOperationException($"Falta la cadena de conexión '{CadenaConexion}'.");

        services.AddDbContext<LogisticaDbContext>(o => o.UseSqlServer(conexion));

        // Scoped: comparten el DbContext, y con él la transacción, durante una petición.
        services.AddScoped<ITarifarioRepository, TarifarioRepository>();
        services.AddScoped<ICiudadRepository, CiudadRepository>();
        services.AddScoped<IEnvioRepository, EnvioRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IConsecutivoRemesa, ConsecutivoRemesa>();
        services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        services.AddScoped<IInicializadorBaseDatos, InicializadorBaseDatos>();
        return services;
    }

    private static IServiceCollection AddSeguridad(this IServiceCollection services, IConfiguration configuracion)
    {
        // Sin una configuración válida la aplicación no arranca.
        services.AddOptions<JwtOpciones>()
            .Bind(configuracion.GetSection(JwtOpciones.Seccion))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Singleton: no guardan estado por petición.
        services.AddSingleton<IPasswordHasher<UsuarioEntity>, PasswordHasher<UsuarioEntity>>();
        services.AddSingleton<IVerificadorContrasena, VerificadorContrasena>();
        services.AddSingleton<IGeneradorToken, GeneradorTokenJwt>();
        return services;
    }
}
