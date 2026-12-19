using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Infrastructure.Persistencia;
using LogisticaEnvios.Infrastructure.Persistencia.Entidades;
using LogisticaEnvios.Infrastructure.Persistencia.Repositorios;
using LogisticaEnvios.Infrastructure.Persistencia.Semilla;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LogisticaEnvios.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfraestructura(this IServiceCollection services, string cadenaConexion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cadenaConexion);

        services.AddDbContext<LogisticaDbContext>(o => o.UseSqlServer(cadenaConexion));

        // Scoped: comparten el DbContext, y con él la transacción, durante una petición.
        services.AddScoped<ITarifarioRepository, TarifarioRepository>();
        services.AddScoped<ICiudadRepository, CiudadRepository>();
        services.AddScoped<IEnvioRepository, EnvioRepository>();
        services.AddScoped<IConsecutivoRemesa, ConsecutivoRemesa>();
        services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        services.AddScoped<IInicializadorBaseDatos, InicializadorBaseDatos>();

        // Singleton: no guardan estado.
        services.AddSingleton<IPasswordHasher<UsuarioEntity>, PasswordHasher<UsuarioEntity>>();
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
