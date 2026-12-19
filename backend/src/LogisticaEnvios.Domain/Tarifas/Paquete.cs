using LogisticaEnvios.Domain.Excepciones;

namespace LogisticaEnvios.Domain.Tarifas;

/// <summary>Medidas y valor del paquete. Los topes no se validan aquí: dependen del tarifario vigente.</summary>
public sealed record Paquete
{
    /// <summary>Decimales que se conservan. Más precisión se rechaza en vez de redondearla al guardar.</summary>
    public const int DecimalesDimension = 4;
    public const int DecimalesPeso = 3;

    /// <summary>Cota técnica de captura y almacenamiento; no es una regla tarifaria.</summary>
    public const decimal MedidaMaxima = 99_999m;

    public decimal LargoM { get; }
    public decimal AnchoM { get; }
    public decimal AltoM { get; }
    public decimal PesoKg { get; }
    public decimal ValorDeclarado { get; }

    /// <summary>Sin redondear, para que el límite se compare con el valor exacto.</summary>
    public decimal VolumenM3 => LargoM * AnchoM * AltoM;

    public Paquete(decimal largoM, decimal anchoM, decimal altoM, decimal pesoKg, decimal valorDeclarado)
    {
        LargoM = Medida(largoM, nameof(LargoM), "El largo", DecimalesDimension);
        AnchoM = Medida(anchoM, nameof(AnchoM), "El ancho", DecimalesDimension);
        AltoM = Medida(altoM, nameof(AltoM), "El alto", DecimalesDimension);
        PesoKg = Medida(pesoKg, nameof(PesoKg), "El peso", DecimalesPeso);
        ValorDeclarado = Positivo(valorDeclarado, nameof(ValorDeclarado), "El valor declarado");

        if (decimal.Truncate(valorDeclarado) != valorDeclarado)
            throw new DatoInvalidoException(nameof(ValorDeclarado), "El valor declarado debe ser en pesos enteros.");
    }

    private static decimal Medida(decimal valor, string campo, string etiqueta, int decimales)
    {
        Positivo(valor, campo, etiqueta);

        return valor <= MedidaMaxima && decimal.Round(valor, decimales) == valor
            ? valor
            : throw new DatoInvalidoException(campo,
                $"{etiqueta} admite máximo {decimales} decimales y no puede superar {MedidaMaxima}.");
    }

    private static decimal Positivo(decimal valor, string campo, string etiqueta) =>
        valor > 0 ? valor : throw new DatoInvalidoException(campo, $"{etiqueta} debe ser mayor a cero.");
}
