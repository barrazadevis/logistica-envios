using LogisticaEnvios.Application.Puertos.Salida;
using LogisticaEnvios.Infrastructure.Persistencia.Entidades;
using Microsoft.AspNetCore.Identity;

namespace LogisticaEnvios.Infrastructure.Seguridad;

internal sealed class VerificadorContrasena(IPasswordHasher<UsuarioEntity> hasher) : IVerificadorContrasena
{
    // PasswordHasher no usa los datos del usuario, pero su firma exige uno.
    private static readonly UsuarioEntity SinUsuario =
        new() { NombreUsuario = string.Empty, NombreCompleto = string.Empty, Rol = string.Empty };

    private readonly string _hashFicticio = hasher.HashPassword(SinUsuario, Guid.NewGuid().ToString());

    public bool Verificar(string? hash, string contrasena)
    {
        var resultado = hasher.VerifyHashedPassword(SinUsuario, hash ?? _hashFicticio, contrasena);
        return hash is not null && resultado != PasswordVerificationResult.Failed;
    }
}
