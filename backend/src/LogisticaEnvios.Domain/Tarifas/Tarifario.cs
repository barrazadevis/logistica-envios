using LogisticaEnvios.Domain.Excepciones;

namespace LogisticaEnvios.Domain.Tarifas;

/// <summary>Parámetros vigentes de liquidación. No tiene valores por defecto: siempre llegan de fuera.</summary>
public sealed class Tarifario
{
    public decimal TarifaBase { get; }
    public decimal PesoBaseKg { get; }
    public decimal ValorKgAdicional { get; }
    public decimal TopeValorDeclarado { get; }
    public decimal LimiteVolumenM3 { get; }

    /// <summary>En puntos porcentuales: 19 equivale a 19 %.</summary>
    public decimal PorcentajeIva { get; }

    public IReadOnlyList<RangoValorDeclarado> Rangos { get; }

    public Tarifario(
        decimal tarifaBase,
        decimal pesoBaseKg,
        decimal valorKgAdicional,
        decimal topeValorDeclarado,
        decimal limiteVolumenM3,
        decimal porcentajeIva,
        IEnumerable<RangoValorDeclarado> rangos)
    {
        ArgumentNullException.ThrowIfNull(rangos);

        Exigir(tarifaBase > 0, "La tarifa base debe ser mayor a cero.");
        Exigir(pesoBaseKg > 0, "El peso base debe ser mayor a cero.");
        Exigir(valorKgAdicional >= 0, "El valor por kilo adicional no puede ser negativo.");
        Exigir(topeValorDeclarado > 0, "El tope de valor declarado debe ser mayor a cero.");
        Exigir(limiteVolumenM3 > 0, "El límite volumétrico debe ser mayor a cero.");
        Exigir(porcentajeIva >= 0, "El IVA no puede ser negativo.");

        var ordenados = rangos.OrderBy(r => r.Hasta).ToArray();
        Exigir(ordenados.Length > 0, "Debe existir al menos un rango de valor declarado.");
        Exigir(ordenados.All(r => r.Hasta > 0 && r.Porcentaje >= 0),
            "Los rangos deben tener límite positivo y porcentaje no negativo.");
        Exigir(ordenados.DistinctBy(r => r.Hasta).Count() == ordenados.Length,
            "Hay rangos de valor declarado con el mismo límite.");
        Exigir(ordenados[^1].Hasta >= topeValorDeclarado,
            "Los rangos no cubren el tope de valor declarado.");

        TarifaBase = tarifaBase;
        PesoBaseKg = pesoBaseKg;
        ValorKgAdicional = valorKgAdicional;
        TopeValorDeclarado = topeValorDeclarado;
        LimiteVolumenM3 = limiteVolumenM3;
        PorcentajeIva = porcentajeIva;
        Rangos = Array.AsReadOnly(ordenados);
    }

    /// <exception cref="VolumenExcedidoException"/>
    /// <exception cref="ValorDeclaradoExcedidoException"/>
    public Liquidacion Liquidar(Paquete paquete)
    {
        ArgumentNullException.ThrowIfNull(paquete);

        if (paquete.VolumenM3 > LimiteVolumenM3)
            throw new VolumenExcedidoException(paquete.VolumenM3, LimiteVolumenM3);

        if (paquete.ValorDeclarado > TopeValorDeclarado)
            throw new ValorDeclaradoExcedidoException(paquete.ValorDeclarado, TopeValorDeclarado);

        // El kilo adicional se cobra en proporción: 5,5 kg paga medio kilo adicional.
        var kgAdicionales = Math.Max(0m, paquete.PesoKg - PesoBaseKg);
        var valorBruto = Redondear(TarifaBase + kgAdicionales * ValorKgAdicional);

        // El constructor garantiza que algún rango cubre cualquier valor hasta el tope.
        var porcentaje = Rangos.First(r => paquete.ValorDeclarado <= r.Hasta).Porcentaje;
        var cargo = Redondear(valorBruto * porcentaje / 100m);
        var iva = Redondear((valorBruto + cargo) * PorcentajeIva / 100m);

        return new Liquidacion(valorBruto, porcentaje, cargo, PorcentajeIva, iva);
    }

    private static decimal Redondear(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);

    private static void Exigir(bool condicion, string mensaje)
    {
        if (!condicion) throw new ParametrizacionInvalidaException(mensaje);
    }
}
