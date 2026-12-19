using LogisticaEnvios.Application;
using LogisticaEnvios.Application.Puertos.Entrada;
using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Excepciones;
using LogisticaEnvios.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace LogisticaEnvios.Infrastructure.Tests;

public class RegistroEnvioTests : PruebaConBaseDatos
{
    [Fact]
    public async Task PrimeraVenta_Es1000001_YSeRecuperaIdentica()
    {
        var vendido = await VenderAsync();
        var leido = await EnAmbitoAsync<IConsultarEnvios, Envio>(c => c.ObtenerAsync(1_000_001, default));

        Assert.Equal(1_000_001, vendido.NumeroRemesa);
        Assert.Equal(54_085.50m, leido.Liquidacion.Total);
        Assert.Equal(vendido.Remitente, leido.Remitente);
        Assert.Equal(vendido.Destinatario, leido.Destinatario);
        Assert.Equal(vendido.Paquete, leido.Paquete);
        Assert.Equal(vendido.Liquidacion, leido.Liquidacion);
        Assert.Equal(vendido.FechaVenta, leido.FechaVenta);
    }

    [Fact]
    public async Task VentasSimultaneas_RecibenNumerosSeguidosSinRepetir()
    {
        var ventas = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => VenderAsync()));

        Assert.Equal(
            Enumerable.Range(1_000_001, 20).Select(n => (long)n),
            ventas.Select(v => v.NumeroRemesa).Order());
    }

    [Fact]
    public async Task VentaRechazada_NoConsumeNumero()
    {
        await VenderAsync();
        // El volumen se rechaza con el número ya reservado: comprueba la reversión.
        await Assert.ThrowsAsync<VolumenExcedidoException>(() => VenderAsync(Comando(largo: 50m)));
        await Assert.ThrowsAsync<DatoInvalidoException>(() => VenderAsync(Comando(ciudadDestino: "00000")));

        Assert.Equal(1_000_002, (await VenderAsync()).NumeroRemesa);
    }

    [Fact]
    public Task Consecutivo_FueraDeTransaccion_SeRechaza() =>
        Assert.ThrowsAsync<InvalidOperationException>(
            () => EnAmbitoAsync<IConsecutivoRemesa, long>(c => c.SiguienteAsync(default)));

    [Fact]
    public async Task CambioDeTarifa_AplicaAVentasNuevas_YNoAlteraLasAnteriores()
    {
        await VenderAsync();
        await EnAmbitoAsync<LogisticaDbContext, int>(db => db.Database.ExecuteSqlRawAsync(
            """
            UPDATE ParametrosNegocio SET Valor = 50000 WHERE Codigo = 'TARIFA_BASE';
            UPDATE RangosValorDeclarado SET Porcentaje = 2 WHERE Codigo = 'RANGO_1';
            """));

        var nueva = await VenderAsync();
        var anterior = await EnAmbitoAsync<IConsultarEnvios, Envio>(c => c.ObtenerAsync(1_000_001, default));

        Assert.Equal(60_690m, nueva.Liquidacion.Total);
        Assert.Equal(54_085.50m, anterior.Liquidacion.Total);
    }

    [Fact]
    public async Task Listado_PaginaDesdeLaVentaMasReciente()
    {
        for (var i = 0; i < 3; i++) await VenderAsync();

        var pagina = await EnAmbitoAsync<IConsultarEnvios, Pagina<Envio>>(c => c.ListarAsync(2, 2, default));

        Assert.Equal(3, pagina.Total);
        Assert.Equal(1_000_001, Assert.Single(pagina.Elementos).NumeroRemesa);
    }

    [Fact]
    public Task RemesaInexistente_LanzaNoEncontrado() =>
        Assert.ThrowsAsync<RecursoNoEncontradoException>(
            () => EnAmbitoAsync<IConsultarEnvios, Envio>(c => c.ObtenerAsync(1, default)));
}
