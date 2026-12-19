using LogisticaEnvios.Domain.Excepciones;

namespace LogisticaEnvios.Domain.Tarifas;

/// <summary>Medidas y valor del paquete. Los topes no se validan aquí: dependen del tarifario vigente.</summary>
public sealed record Paquete
{
    public decimal LargoM { get; }
    public decimal AnchoM { get; }
    public decimal AltoM { get; }
    public decimal PesoKg { get; }
    public decimal ValorDeclarado { get; }

    /// <summary>Sin redondear, para que el límite se compare con el valor exacto.</summary>
    public decimal VolumenM3 => LargoM * AnchoM * AltoM;

    public Paquete(decimal largoM, decimal anchoM, decimal altoM, decimal pesoKg, decimal valorDeclarado)
    {
        LargoM = Positivo(largoM, nameof(LargoM), "El largo");
        AnchoM = Positivo(anchoM, nameof(AnchoM), "El ancho");
        AltoM = Positivo(altoM, nameof(AltoM), "El alto");
        PesoKg = Positivo(pesoKg, nameof(PesoKg), "El peso");
        ValorDeclarado = Positivo(valorDeclarado, nameof(ValorDeclarado), "El valor declarado");

        if (decimal.Truncate(valorDeclarado) != valorDeclarado)
            throw new DatoInvalidoException(nameof(ValorDeclarado), "El valor declarado debe ser en pesos enteros.");
    }

    private static decimal Positivo(decimal valor, string campo, string etiqueta) =>
        valor > 0 ? valor : throw new DatoInvalidoException(campo, $"{etiqueta} debe ser mayor a cero.");
}
