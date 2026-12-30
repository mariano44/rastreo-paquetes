using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastreo.Api.Data;
using Rastreo.Api.Dtos;
using Rastreo.Api.Models;

namespace Rastreo.Api.Controllers;

[ApiController]
[Route("api/clientes")]
[Authorize]
public class ClientesController(RastreoDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<List<ClienteRespuesta>> Listar() => db.Clientes
        .OrderBy(c => c.Nombre)
        .Select(c => new ClienteRespuesta(c.Id, c.Nombre, c.Telefono, c.Correo, c.Envios.Count))
        .ToListAsync();

    [HttpPost]
    public async Task<ActionResult<ClienteRespuesta>> Crear(NuevoCliente datos)
    {
        var cliente = new Cliente
        {
            Nombre = datos.Nombre.Trim(),
            Telefono = datos.Telefono.Trim(),
            Correo = datos.Correo?.Trim()
        };
        db.Clientes.Add(cliente);
        await db.SaveChangesAsync();
        return StatusCode(201, new ClienteRespuesta(cliente.Id, cliente.Nombre, cliente.Telefono, cliente.Correo, 0));
    }
}
