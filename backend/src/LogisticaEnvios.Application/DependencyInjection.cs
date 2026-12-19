using LogisticaEnvios.Application.CasosDeUso;
using LogisticaEnvios.Application.Puertos.Entrada;
using Microsoft.Extensions.DependencyInjection;

namespace LogisticaEnvios.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAplicacion(this IServiceCollection services) => services
        .AddScoped<IIniciarSesion, IniciarSesion>()
        .AddScoped<IRegistrarEnvio, RegistrarEnvio>()
        .AddScoped<IConsultarEnvios, ConsultarEnvios>()
        .AddScoped<IConsultarConfiguracion, ConsultarConfiguracion>();
}
