using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Rastreo.Api.Models;

namespace Rastreo.Api.Services;

/// <summary>Crea el token firmado que el navegador envía en cada petición.</summary>
public class ServicioTokens(IConfiguration configuracion)
{
    public const string Emisor = "rastreo-api";

    public static SymmetricSecurityKey ObtenerLlave(IConfiguration configuracion)
    {
        var llave = configuracion["Jwt:Llave"];
        if (string.IsNullOrWhiteSpace(llave) || Encoding.UTF8.GetByteCount(llave) < 32)
            throw new InvalidOperationException("Configura Jwt:Llave con al menos 32 caracteres.");
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(llave));
    }

    public string Crear(Usuario usuario) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = Emisor,
        Audience = Emisor,
        Expires = DateTime.UtcNow.AddHours(8),
        Subject = new ClaimsIdentity(
        [
            new Claim("sub", usuario.Id.ToString()),
            new Claim("nombre", usuario.Nombre),
            new Claim("rol", usuario.Rol.ToString())
        ]),
        SigningCredentials = new SigningCredentials(ObtenerLlave(configuracion), SecurityAlgorithms.HmacSha256)
    });
}
