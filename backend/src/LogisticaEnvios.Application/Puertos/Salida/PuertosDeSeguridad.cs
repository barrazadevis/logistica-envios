namespace LogisticaEnvios.Application.Puertos.Salida;

public sealed record Usuario(int Id, string NombreUsuario, string NombreCompleto, string Rol, string ContrasenaHash);

public sealed record TokenAcceso(string Valor, DateTimeOffset ExpiraEn);

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerAsync(string nombreUsuario, CancellationToken ct);
}

public interface IVerificadorContrasena
{
    /// <summary>Con un hash nulo devuelve false tardando lo mismo que una verificación real.</summary>
    bool Verificar(string? hash, string contrasena);
}

public interface IGeneradorToken
{
    TokenAcceso Generar(Usuario usuario);
}
