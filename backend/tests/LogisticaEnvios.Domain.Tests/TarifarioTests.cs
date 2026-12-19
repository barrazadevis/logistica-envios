using LogisticaEnvios.Domain.Excepciones;

namespace LogisticaEnvios.Domain.Tests;

public class TarifarioTests
{
    [Fact]
    public void Rangos_SeOrdenanAunqueLleguenDesordenados() =>
        Assert.Equal(1.0m, Datos.Tarifario(rangos: Datos.Rangos.Reverse())
            .Liquidar(Datos.Paquete(valorDeclarado: 80_000m)).PorcentajeRecargo);

    [Fact]
    public void Rangos_QueNoCubrenElTope_SonInvalidos() =>
        Assert.Throws<ParametrizacionInvalidaException>(() => Datos.Tarifario(tope: 2_000_000m));

    [Fact]
    public void Rangos_Vacios_SonInvalidos() =>
        Assert.Throws<ParametrizacionInvalidaException>(() => Datos.Tarifario(rangos: []));

    [Fact]
    public void Rangos_ConLimiteRepetido_SonInvalidos() =>
        Assert.Throws<ParametrizacionInvalidaException>(
            () => Datos.Tarifario(rangos: [new(1_500_000m, 1m), new(1_500_000m, 2m)]));

    [Fact]
    public void TarifaBase_NoPositiva_EsInvalida() =>
        Assert.Throws<ParametrizacionInvalidaException>(() => Datos.Tarifario(tarifaBase: 0m));
}
