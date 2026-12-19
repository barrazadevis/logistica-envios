using System.Text;
using System.Text.RegularExpressions;
using LogisticaEnvios.Domain.Excepciones;

namespace LogisticaEnvios.Domain.Envios;

/// <summary>Remitente o destinatario, con los datos de su extremo del envío.</summary>
public sealed partial record Persona
{
    public const int LongitudMaximaNombre = 50;
    public const int LongitudMaximaDireccion = 150;

    // Públicos para que los contratos de entrada validen con las mismas reglas.
    // El patrón de nombre admite un espacio entre palabras por los apellidos compuestos ("De la Hoz").
    public const string PatronNombre = @"\A[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+( [A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+)*\z";
    public const string PatronDireccion = @"\A(?=.*[A-Za-z0-9])[A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ #\-.,]+\z";
    public const string PatronTelefono = @"\A[0-9]{7,10}\z";

    public Documento Documento { get; }
    public string PrimerNombre { get; }
    public string? SegundoNombre { get; }
    public string PrimerApellido { get; }
    public string? SegundoApellido { get; }
    public Ciudad Ciudad { get; }
    public string Direccion { get; }
    public string Telefono { get; }

    public string NombreCompleto => string.Join(' ',
        new[] { PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido }.Where(p => p is not null));

    public Persona(
        Documento documento,
        string? primerNombre,
        string? segundoNombre,
        string? primerApellido,
        string? segundoApellido,
        Ciudad ciudad,
        string? direccion,
        string? telefono)
    {
        ArgumentNullException.ThrowIfNull(documento);
        ArgumentNullException.ThrowIfNull(ciudad);

        Documento = documento;
        PrimerNombre = NombreObligatorio(primerNombre, nameof(PrimerNombre), "El primer nombre");
        SegundoNombre = NombreOpcional(segundoNombre, nameof(SegundoNombre), "El segundo nombre");
        PrimerApellido = NombreObligatorio(primerApellido, nameof(PrimerApellido), "El primer apellido");
        SegundoApellido = NombreOpcional(segundoApellido, nameof(SegundoApellido), "El segundo apellido");
        Ciudad = ciudad;

        Direccion = Limpiar(direccion);
        if (Direccion.Length > LongitudMaximaDireccion || !RegexDireccion().IsMatch(Direccion))
            throw new DatoInvalidoException(nameof(Direccion),
                $"La dirección es obligatoria, de máximo {LongitudMaximaDireccion} caracteres, y solo admite letras, números, espacios y los signos # - . ,");

        // Sin Trim: la regla pide dígitos sin espacios.
        Telefono = telefono ?? string.Empty;
        if (!RegexTelefono().IsMatch(Telefono))
            throw new DatoInvalidoException(nameof(Telefono), "El teléfono debe tener entre 7 y 10 dígitos, sin espacios.");
    }

    private static string NombreObligatorio(string? valor, string campo, string etiqueta) =>
        NombreOpcional(valor, campo, etiqueta)
        ?? throw new DatoInvalidoException(campo, $"{etiqueta} es obligatorio.");

    private static string? NombreOpcional(string? valor, string campo, string etiqueta)
    {
        var limpio = Limpiar(valor);
        if (limpio.Length == 0) return null;

        return limpio.Length <= LongitudMaximaNombre && RegexNombre().IsMatch(limpio)
            ? limpio
            : throw new DatoInvalidoException(campo,
                $"{etiqueta} solo admite letras y máximo {LongitudMaximaNombre} caracteres.");
    }

    // FormC une letra y tilde cuando llegan como dos caracteres separados (habitual en macOS).
    private static string Limpiar(string? valor) =>
        (valor ?? string.Empty).Trim().Normalize(NormalizationForm.FormC);

    [GeneratedRegex(PatronNombre)] private static partial Regex RegexNombre();
    [GeneratedRegex(PatronDireccion)] private static partial Regex RegexDireccion();
    [GeneratedRegex(PatronTelefono)] private static partial Regex RegexTelefono();
}
