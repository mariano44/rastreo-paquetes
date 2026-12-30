using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Rastreo.Api.Data;
using Rastreo.Api.Dtos;

namespace Rastreo.Api.Controllers;

/// <summary>Consulta pública: no lleva [Authorize] y solo devuelve datos no personales.</summary>
[ApiController]
[Route("api/rastreo")]
public class RastreoController(RastreoDbContext db) : ControllerBase
{
    [HttpGet("{guia}")]
    [EnableRateLimiting("rastreo")]
    public async Task<ActionResult<RastreoPublico>> Consultar(string guia)
    {
        guia = guia.Trim().ToUpperInvariant();
        var envio = await db.Envios.AsNoTracking()
            .Where(e => e.NumeroGuia == guia)
            .Select(e => new RastreoPublico(
                e.NumeroGuia, e.Estado, e.SucursalOrigen.Ciudad, e.SucursalDestino.Ciudad,
                e.FechaEntregaEstimada, e.FechaEntrega,
                e.Eventos.OrderByDescending(ev => ev.Fecha).ThenByDescending(ev => ev.Id)
                    .Select(ev => new RastreoEvento(ev.Estado, ev.Fecha, ev.Sucursal.Ciudad)).ToList()))
            .SingleOrDefaultAsync();

        return envio is null
            ? Problem(statusCode: 404, detail: "No encontramos esa guía. Revisa el número.")
            : envio;
    }
}
