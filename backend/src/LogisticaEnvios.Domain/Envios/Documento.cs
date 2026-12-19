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
        if (ObtenerError(tipo, numero) is { } error)
            throw new DatoInvalidoException(nameof(Numero), error);

        Tipo = tipo;
        Numero = Limpiar(numero);
    }

    /// <summary>Regla incumplida, o null si el número es válido para el tipo.</summary>
    public static string? ObtenerError(TipoDocumento tipo, string? numero)
    {
        var (patron, regla) = tipo switch
        {
            TipoDocumento.CC => (Cedula(), "La CC debe tener entre 5 y 10 dígitos."),
            TipoDocumento.CE => (Extranjeria(), "La CE debe tener entre 6 y 10 dígitos."),
            TipoDocumento.NIT => (Nit(), "El NIT debe tener 9 dígitos, con dígito de verificación opcional (900123456-7)."),
            TipoDocumento.Pasaporte => (Pasaporte(), "El pasaporte debe tener entre 5 y 15 letras o números."),
            _ => (null, "El tipo de documento no es válido.")
        };

        return patron is not null && patron.IsMatch(Limpiar(numero)) ? null : regla;
    }

    private static string Limpiar(string? numero) => (numero ?? string.Empty).Trim().ToUpperInvariant();

    [GeneratedRegex(@"\A[0-9]{5,10}\z")] private static partial Regex Cedula();
    [GeneratedRegex(@"\A[0-9]{6,10}\z")] private static partial Regex Extranjeria();
    [GeneratedRegex(@"\A[0-9]{9}(-?[0-9])?\z")] private static partial Regex Nit();
    [GeneratedRegex(@"\A[A-Z0-9]{5,15}\z")] private static partial Regex Pasaporte();
}
