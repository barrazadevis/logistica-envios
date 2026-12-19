using LogisticaEnvios.Domain.Excepciones;
using LogisticaEnvios.Domain.Tarifas;

namespace LogisticaEnvios.Domain.Tests;

public class LiquidacionTests
{
    [Fact]
    public void Ejemplo1_Estandar()
    {
        var l = Datos.Tarifario().Liquidar(new Paquete(0.4m, 0.3m, 0.2m, 4m, 80_000m));
        Verificar(l, 45_000m, 1.0m, 450m, 45_450m, 8_635.50m, 54_085.50m);
    }

    [Fact]
    public void Ejemplo2_Intermedio()
    {
        var l = Datos.Tarifario().Liquidar(new Paquete(0.5m, 0.5m, 0.4m, 8m, 600_000m));
        Verificar(l, 51_000m, 2.5m, 1_275m, 52_275m, 9_932.25m, 62_207.25m);
    }

    [Fact]
    public void Ejemplo3_Pesado()
    {
        var l = Datos.Tarifario().Liquidar(new Paquete(1m, 1m, 1m, 15m, 1_200_000m));
        Verificar(l, 65_000m, 4.0m, 2_600m, 67_600m, 12_844m, 80_444m);
    }

    [Theory]
    [InlineData("0.01", "45000")]
    [InlineData("5", "45000")]
    [InlineData("5.01", "45020")]
    [InlineData("5.5", "46000")]
    [InlineData("6", "47000")]
    public void ValorBruto_CobraElExcesoEnProporcion(string peso, string esperado) =>
        Assert.Equal(D(esperado), Datos.Tarifario().Liquidar(Datos.Paquete(peso: D(peso))).ValorBruto);

    [Theory]
    [InlineData(1, "1.0")]
    [InlineData(100_000, "1.0")]
    [InlineData(100_001, "1.5")]
    [InlineData(500_000, "1.5")]
    [InlineData(500_001, "2.5")]
    [InlineData(750_000, "2.5")]
    [InlineData(750_001, "3.0")]
    [InlineData(1_000_000, "3.0")]
    [InlineData(1_000_001, "4.0")]
    [InlineData(1_500_000, "4.0")]
    public void Recargo_RespetaLosBordesDeCadaRango(int valorDeclarado, string esperado) =>
        Assert.Equal(D(esperado),
            Datos.Tarifario().Liquidar(Datos.Paquete(valorDeclarado: valorDeclarado)).PorcentajeRecargo);

    [Fact]
    public void ValorDeclarado_SuperiorAlTope_BloqueaLaVenta()
    {
        var ex = Assert.Throws<ValorDeclaradoExcedidoException>(
            () => Datos.Tarifario().Liquidar(Datos.Paquete(valorDeclarado: 1_500_001m)));
        Assert.Equal("VALOR_DECLARADO_EXCEDIDO", ex.Codigo);
    }

    [Fact]
    public void Volumen_IgualAlLimite_SePermite() =>
        Assert.NotNull(Datos.Tarifario().Liquidar(Datos.Paquete(1.2m, 1m, 1m)));

    [Theory]
    [InlineData("1.5", "1.0", "0.9")]
    [InlineData("1.21", "1", "1")]
    [InlineData("1.2001", "1", "1")]
    public void Volumen_SuperiorAlLimite_BloqueaLaVenta(string largo, string ancho, string alto)
    {
        var ex = Assert.Throws<VolumenExcedidoException>(
            () => Datos.Tarifario().Liquidar(Datos.Paquete(D(largo), D(ancho), D(alto))));
        Assert.Equal("VOLUMEN_EXCEDIDO", ex.Codigo);
    }

    [Fact]
    public void Importes_SeRedondeanACentavos_ConMitadHaciaArriba()
    {
        // Bruto 45.000,50: recargo 1 % = 450,005 -> 450,01; IVA 19 % = 8.635,5969 -> 8.635,60
        var l = Datos.Tarifario(tarifaBase: 45_000.50m).Liquidar(Datos.Paquete());
        Assert.Equal(450.01m, l.CargoValorDeclarado);
        Assert.Equal(8_635.60m, l.Iva);
        Assert.Equal(l.ValorBruto + l.CargoValorDeclarado + l.Iva, l.Total);
    }

    [Fact]
    public void CambiarParametros_CambiaElResultado()
    {
        var l = Datos.Tarifario(tarifaBase: 50_000m, iva: 10m, rangos: [new(1_500_000m, 2m)])
            .Liquidar(Datos.Paquete());
        Verificar(l, 50_000m, 2m, 1_000m, 51_000m, 5_100m, 56_100m);
    }

    [Fact]
    public void MensajesDeRechazo_UsanFormatoColombianoSinCerosSobrantes()
    {
        Assert.Equal("El valor declarado ($1.500.001) supera el tope permitido ($1.500.000).",
            new ValorDeclaradoExcedidoException(1_500_001m, 1_500_000.0000m).Message);
        Assert.Equal("El volumen del paquete (1,35 m³) supera el límite permitido (1,2 m³).",
            new VolumenExcedidoException(1.350m, 1.2000m).Message);
    }

    private static decimal D(string valor) =>
        decimal.Parse(valor, System.Globalization.CultureInfo.InvariantCulture);

    private static void Verificar(Liquidacion l, decimal bruto, decimal porcentaje, decimal cargo,
        decimal subtotal, decimal iva, decimal total)
    {
        Assert.Equal(bruto, l.ValorBruto);
        Assert.Equal(porcentaje, l.PorcentajeRecargo);
        Assert.Equal(cargo, l.CargoValorDeclarado);
        Assert.Equal(subtotal, l.Subtotal);
        Assert.Equal(iva, l.Iva);
        Assert.Equal(total, l.Total);
    }
}
