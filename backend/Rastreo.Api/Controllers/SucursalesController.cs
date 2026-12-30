using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastreo.Api.Data;
using Rastreo.Api.Dtos;
using Rastreo.Api.Models;

namespace Rastreo.Api.Controllers;

[ApiController]
[Route("api/sucursales")]
[Authorize]
public class SucursalesController(RastreoDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<List<SucursalRespuesta>> Listar() => db.Sucursales
        .OrderBy(s => s.Nombre)
        .Select(s => new SucursalRespuesta(s.Id, s.Nombre, s.Ciudad))
        .ToListAsync();

    [HttpPost]
    [Authorize(Roles = nameof(Rol.Administrador))]
    public async Task<ActionResult<SucursalRespuesta>> Crear(NuevaSucursal datos)
    {
        var nombre = datos.Nombre.Trim();
        if (await db.Sucursales.AnyAsync(s => s.Nombre == nombre))
            return Problem(statusCode: 409, detail: "Ya existe una sucursal con ese nombre.");

        var sucursal = new Sucursal { Nombre = nombre, Ciudad = datos.Ciudad.Trim() };
        db.Sucursales.Add(sucursal);
        await db.SaveChangesAsync();
        return StatusCode(201, new SucursalRespuesta(sucursal.Id, sucursal.Nombre, sucursal.Ciudad));
    }
}
