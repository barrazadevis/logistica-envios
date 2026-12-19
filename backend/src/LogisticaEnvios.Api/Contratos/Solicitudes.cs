using System.ComponentModel.DataAnnotations;
using LogisticaEnvios.Application.Puertos.Entrada;
using LogisticaEnvios.Domain.Envios;
using LogisticaEnvios.Domain.Tarifas;

namespace LogisticaEnvios.Api.Contratos;

public sealed record LoginRequest
{
    private const string Obligatorio = "El campo es obligatorio.";

    /// <example>operador</example>
    [Required(ErrorMessage = Obligatorio), MaxLength(50)] public string? NombreUsuario { get; init; }

    /// <example>Operador2026*</example>
    [Required(ErrorMessage = Obligatorio), MaxLength(128)] public string? Contrasena { get; init; }
}

// Los topes de volumen y valor declarado no se validan aquí: viven en la base de datos
// y los aplica el dominio, que responde 422.
public sealed record RegistrarEnvioRequest
{
    [Required(ErrorMessage = "El remitente es obligatorio.")] public PersonaRequest? Remitente { get; init; }
    [Required(ErrorMessage = "El destinatario es obligatorio.")] public PersonaRequest? Destinatario { get; init; }
    [Required(ErrorMessage = "El paquete es obligatorio.")] public PaqueteRequest? Paquete { get; init; }

    // Solo se llama con el modelo ya validado.
    public RegistrarEnvioCommand AComando() =>
        new(Remitente!.ADatos(), Destinatario!.ADatos(), Paquete!.ADatos());
}

public sealed record PersonaRequest : IValidatableObject
{
    private const string Obligatorio = "El campo es obligatorio.";
    private const string SoloLetras = "Solo se permiten letras.";

    /// <example>CC</example>
    [Required(ErrorMessage = Obligatorio)]
    public TipoDocumento? TipoDocumento { get; init; }

    /// <example>1020304050</example>
    [Required(ErrorMessage = Obligatorio)]
    public string? NumeroDocumento { get; init => field = Limpiar(value); }

    /// <example>José</example>
    [Required(ErrorMessage = Obligatorio)]
    [MaxLength(Persona.LongitudMaximaNombre, ErrorMessage = "Máximo {1} caracteres.")]
    [RegularExpression(Persona.PatronNombre, ErrorMessage = SoloLetras)]
    public string? PrimerNombre { get; init => field = Limpiar(value); }

    /// <example>Luis</example>
    [MaxLength(Persona.LongitudMaximaNombre, ErrorMessage = "Máximo {1} caracteres.")]
    [RegularExpression(Persona.PatronNombre, ErrorMessage = SoloLetras)]
    public string? SegundoNombre { get; init => field = Limpiar(value); }

    /// <example>Muñoz</example>
    [Required(ErrorMessage = Obligatorio)]
    [MaxLength(Persona.LongitudMaximaNombre, ErrorMessage = "Máximo {1} caracteres.")]
    [RegularExpression(Persona.PatronNombre, ErrorMessage = SoloLetras)]
    public string? PrimerApellido { get; init => field = Limpiar(value); }

    /// <example>Peña</example>
    [MaxLength(Persona.LongitudMaximaNombre, ErrorMessage = "Máximo {1} caracteres.")]
    [RegularExpression(Persona.PatronNombre, ErrorMessage = SoloLetras)]
    public string? SegundoApellido { get; init => field = Limpiar(value); }

    /// <summary>Código DANE, tomado del catálogo de ciudades.</summary>
    /// <example>11001</example>
    [Required(ErrorMessage = Obligatorio)]
    public string? CodigoCiudad { get; init; }

    /// <example>Calle 10 # 20-30</example>
    [Required(ErrorMessage = Obligatorio)]
    [MaxLength(Persona.LongitudMaximaDireccion, ErrorMessage = "Máximo {1} caracteres.")]
    [RegularExpression(Persona.PatronDireccion, ErrorMessage = "Solo se permiten letras, números, espacios y los signos # - . ,")]
    public string? Direccion { get; init => field = Limpiar(value); }

    /// <example>3001234567</example>
    [Required(ErrorMessage = Obligatorio)]
    [RegularExpression(Persona.PatronTelefono, ErrorMessage = "Debe tener entre 7 y 10 dígitos, sin espacios.")]
    public string? Telefono { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TipoDocumento is { } tipo && Documento.ObtenerError(tipo, NumeroDocumento) is { } error)
            yield return new ValidationResult(error, ["numeroDocumento"]);
    }

    internal DatosPersona ADatos() => new(TipoDocumento!.Value, NumeroDocumento!, PrimerNombre!, SegundoNombre,
        PrimerApellido!, SegundoApellido, CodigoCiudad!, Direccion!, Telefono!);

    private static string? Limpiar(string? valor) => valor?.Trim().Normalize();
}

public sealed record PaqueteRequest
{
    private const string Obligatorio = "El campo es obligatorio.";

    /// <example>0.4</example>
    [Required(ErrorMessage = Obligatorio), Medida(Paquete.DecimalesDimension)] public decimal? LargoM { get; init; }

    /// <example>0.3</example>
    [Required(ErrorMessage = Obligatorio), Medida(Paquete.DecimalesDimension)] public decimal? AnchoM { get; init; }

    /// <example>0.2</example>
    [Required(ErrorMessage = Obligatorio), Medida(Paquete.DecimalesDimension)] public decimal? AltoM { get; init; }

    /// <example>4</example>
    [Required(ErrorMessage = Obligatorio), Medida(Paquete.DecimalesPeso)] public decimal? PesoKg { get; init; }

    /// <example>80000</example>
    [Required(ErrorMessage = Obligatorio), PesosEnteros] public decimal? ValorDeclarado { get; init; }

    internal DatosPaquete ADatos() =>
        new(LargoM!.Value, AnchoM!.Value, AltoM!.Value, PesoKg!.Value, ValorDeclarado!.Value);
}
