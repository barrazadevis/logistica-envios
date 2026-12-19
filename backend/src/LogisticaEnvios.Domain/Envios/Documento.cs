using System.Text.RegularExpressions;
using LogisticaEnvios.Domain.Excepciones;

namespace LogisticaEnvios.Domain.Envios;

public enum TipoDocumento
{
    CC = 1,
    CE = 2,
    NIT = 3,
    Pasaporte = 4
}

public sealed partial record Documento
{
    public TipoDocumento Tipo { get; }
    public string Numero { get; }

    public Documento(TipoDocumento tipo, string? numero)
    {
        var limpio = (numero ?? string.Empty).Trim().ToUpperInvariant();

        var (patron, regla) = tipo switch
        {
            TipoDocumento.CC => (Cedula(), "La CC debe tener entre 5 y 10 dígitos."),
            TipoDocumento.CE => (Extranjeria(), "La CE debe tener entre 6 y 10 dígitos."),
            TipoDocumento.NIT => (Nit(), "El NIT debe tener 9 dígitos, con dígito de verificación opcional (900123456-7)."),
            TipoDocumento.Pasaporte => (Pasaporte(), "El pasaporte debe tener entre 5 y 15 letras o números."),
            _ => throw new DatoInvalidoException(nameof(Tipo), "El tipo de documento no es válido.")
        };

        if (!patron.IsMatch(limpio))
            throw new DatoInvalidoException(nameof(Numero), regla);

        Tipo = tipo;
        Numero = limpio;
    }

    [GeneratedRegex(@"\A[0-9]{5,10}\z")] private static partial Regex Cedula();
    [GeneratedRegex(@"\A[0-9]{6,10}\z")] private static partial Regex Extranjeria();
    [GeneratedRegex(@"\A[0-9]{9}(-?[0-9])?\z")] private static partial Regex Nit();
    [GeneratedRegex(@"\A[A-Z0-9]{5,15}\z")] private static partial Regex Pasaporte();
}
