using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Domain.Tarifas;
using LogisticaEnvios.Infrastructure.Persistencia;
using LogisticaEnvios.Infrastructure.Persistencia.Entidades;
using LogisticaEnvios.Infrastructure.Persistencia.Semilla;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LogisticaEnvios.Infrastructure.Tests;

public class SemillaTests : PruebaConBaseDatos
{
    [Fact]
    public async Task Reiniciar_ConservaLosValoresModificados_YReponeSoloLoQueFalta()
    {
        await VenderAsync();
        var hash = await HashAsync();
        await EnAmbitoAsync<LogisticaDbContext, int>(db => db.Database.ExecuteSqlRawAsync(
            """
            UPDATE ParametrosNegocio SET Valor = 50000 WHERE Codigo = 'TARIFA_BASE';
            UPDATE RangosValorDeclarado SET Hasta = 120000, Porcentaje = 2 WHERE Codigo = 'RANGO_1';
            DELETE FROM ParametrosNegocio WHERE Codigo = 'PORCENTAJE_IVA';
            """));

        await SembrarAsync();

        var tarifario = await EnAmbitoAsync<ITarifarioRepository, Tarifario>(r => r.ObtenerVigenteAsync(default));
        Assert.Equal(50_000m, tarifario.TarifaBase);
        Assert.Equal(19m, tarifario.PorcentajeIva);
        Assert.Equal(5, tarifario.Rangos.Count);
        Assert.Equal(new RangoValorDeclarado(120_000m, 2m), tarifario.Rangos[0]);
        Assert.Equal(hash, await HashAsync());
        Assert.Equal(1_000_002, (await VenderAsync()).NumeroRemesa);
    }

    [Fact]
    public async Task Usuario_SeGuardaConHashVerificable()
    {
        var hash = await HashAsync();

        Assert.DoesNotContain(DatosIniciales.ContrasenaUsuarioPrueba, hash);
        Assert.Equal(PasswordVerificationResult.Success,
            new PasswordHasher<UsuarioEntity>().VerifyHashedPassword(
                DatosIniciales.UsuarioPrueba(), hash, DatosIniciales.ContrasenaUsuarioPrueba));
    }

    [Fact]
    public async Task Catalogo_TieneLas32Capitales() =>
        Assert.Equal(32, await EnAmbitoAsync<LogisticaDbContext, int>(db => db.Ciudades.CountAsync()));

    private Task<string> HashAsync() =>
        EnAmbitoAsync<LogisticaDbContext, string>(db => db.Usuarios.Select(u => u.ContrasenaHash).SingleAsync());
}
