using System.Security.Claims;
using LogisticaEnvios.Application.Puertos.Salida;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace LogisticaEnvios.Infrastructure.Seguridad;

internal sealed class GeneradorTokenJwt(IOptions<JwtOpciones> opciones, TimeProvider reloj) : IGeneradorToken
{
    public TokenAcceso Generar(Usuario usuario)
    {
        var jwt = opciones.Value;
        var ahora = reloj.GetUtcNow();
        var expira = ahora.AddMinutes(jwt.MinutosExpiracion);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            IssuedAt = ahora.UtcDateTime,
            NotBefore = ahora.UtcDateTime,
            Expires = expira.UtcDateTime,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, usuario.NombreUsuario),
                new Claim(JwtRegisteredClaimNames.Name, usuario.NombreCompleto),
                new Claim(ClaimsPropios.Rol, usuario.Rol),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ]),
            SigningCredentials = new SigningCredentials(jwt.ObtenerClaveFirma(), SecurityAlgorithms.HmacSha256)
        });

        return new TokenAcceso(token, expira);
    }
}
