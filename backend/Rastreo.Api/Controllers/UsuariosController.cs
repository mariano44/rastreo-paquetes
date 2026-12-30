using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastreo.Api.Data;
using Rastreo.Api.Dtos;
using Rastreo.Api.Models;

namespace Rastreo.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = nameof(Rol.Administrador))]
public class UsuariosController(RastreoDbContext db, IPasswordHasher<Usuario> hasher) : ControllerBase
{
    [HttpGet]
    public Task<List<UsuarioRespuesta>> Listar() => db.Usuarios
        .OrderBy(u => u.Nombre)
        .Select(u => new UsuarioRespuesta(u.Id, u.Nombre, u.Correo, u.Rol))
        .ToListAsync();

    [HttpPost]
    public async Task<ActionResult<UsuarioRespuesta>> Crear(NuevoUsuario datos)
    {
        var correo = datos.Correo.Trim().ToLowerInvariant();
        if (await db.Usuarios.AnyAsync(u => u.Correo == correo))
            return Problem(statusCode: 409, detail: "Ya existe un usuario con ese correo.");

        var usuario = new Usuario { Nombre = datos.Nombre.Trim(), Correo = correo, Rol = datos.Rol };
        usuario.ContrasenaHash = hasher.HashPassword(usuario, datos.Contrasena);
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
        return StatusCode(201, new UsuarioRespuesta(usuario.Id, usuario.Nombre, usuario.Correo, usuario.Rol));
    }
}
