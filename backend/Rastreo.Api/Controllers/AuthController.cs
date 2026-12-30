using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Rastreo.Api.Data;
using Rastreo.Api.Dtos;
using Rastreo.Api.Models;
using Rastreo.Api.Services;

namespace Rastreo.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(RastreoDbContext db, IPasswordHasher<Usuario> hasher, ServicioTokens tokens) : ControllerBase
{
    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<ActionResult<SesionRespuesta>> Login(LoginPeticion peticion)
    {
        var correo = peticion.Correo.Trim().ToLowerInvariant();
        var usuario = await db.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Correo == correo);

        // El mismo mensaje en ambos casos, para no revelar qué correos existen.
        if (usuario is null ||
            hasher.VerifyHashedPassword(usuario, usuario.ContrasenaHash, peticion.Contrasena) == PasswordVerificationResult.Failed)
            return Problem(statusCode: 401, detail: "Correo o contraseña incorrectos.");

        return new SesionRespuesta(tokens.Crear(usuario), usuario.Nombre, usuario.Rol);
    }
}
