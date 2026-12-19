using LogisticaEnvios.Application.Puertos.Entrada;
using LogisticaEnvios.Application.Puertos.Salida;

namespace LogisticaEnvios.Application.CasosDeUso;

internal sealed class IniciarSesion(
    IUsuarioRepository usuarios,
    IVerificadorContrasena verificador,
    IGeneradorToken generador) : IIniciarSesion
{
    public async Task<SesionIniciada> EjecutarAsync(string nombreUsuario, string contrasena, CancellationToken ct)
    {
        var usuario = await usuarios.ObtenerAsync(nombreUsuario, ct);

        // Se verifica aunque el usuario no exista: así el tiempo de respuesta no lo delata.
        var valida = verificador.Verificar(usuario?.ContrasenaHash, contrasena);
        if (usuario is null || !valida)
            throw new CredencialesInvalidasException();

        var token = generador.Generar(usuario);
        return new SesionIniciada(
            token.Valor, token.ExpiraEn, usuario.NombreUsuario, usuario.NombreCompleto, usuario.Rol);
    }
}
