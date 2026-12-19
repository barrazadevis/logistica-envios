namespace LogisticaEnvios.Application.Puertos.Entrada;

public sealed record SesionIniciada(
    string Token, DateTimeOffset ExpiraEn, string NombreUsuario, string NombreCompleto, string Rol);

public interface IIniciarSesion
{
    /// <exception cref="CredencialesInvalidasException"/>
    Task<SesionIniciada> EjecutarAsync(string nombreUsuario, string contrasena, CancellationToken ct);
}
