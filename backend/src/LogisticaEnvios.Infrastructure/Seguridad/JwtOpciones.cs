using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace LogisticaEnvios.Infrastructure.Seguridad;

public sealed class JwtOpciones
{
    public const string Seccion = "Jwt";

    [Required] public string Issuer { get; init; } = string.Empty;
    [Required] public string Audience { get; init; } = string.Empty;

    /// <summary>HS256 exige al menos 256 bits: 32 caracteres.</summary>
    [Required, MinLength(32)] public string Clave { get; init; } = string.Empty;

    [Range(1, 1440)] public int MinutosExpiracion { get; init; }

    public SymmetricSecurityKey ObtenerClaveFirma() => new(Encoding.UTF8.GetBytes(Clave));
}
