using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastreo.Api.Data;
using Rastreo.Api.Dtos;
using Rastreo.Api.Models;
using Rastreo.Api.Services;

namespace Rastreo.Api.Controllers;

[ApiController]
[Route("api/envios")]
[Authorize]
public class EnviosController(RastreoDbContext db, Calendario calendario) : ControllerBase
{
    private const int TamanoPagina = 20;

    private int UsuarioId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpGet]
    public async Task<Pagina<EnvioResumen>> Listar(string? buscar, EstadoEnvio? estado, int pagina = 1)
    {
        pagina = Math.Clamp(pagina, 1, 1_000_000);
        var consulta = db.Envios.AsNoTracking();

        // La consulta se arma por partes; llega a PostgreSQL hasta CountAsync y ToListAsync.
        if (estado is not null)
            consulta = consulta.Where(e => e.Estado == estado);
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim().ToLower();
            consulta = consulta.Where(e =>
                e.NumeroGuia.ToLower().Contains(texto) ||
                e.DestinatarioNombre.ToLower().Contains(texto) ||
                e.Cliente.Nombre.ToLower().Contains(texto));
        }

        var hoy = calendario.Hoy();
        var total = await consulta.CountAsync();
        var elementos = await consulta
            .OrderByDescending(e => e.FechaRegistro).ThenByDescending(e => e.Id)
            .Skip((pagina - 1) * TamanoPagina).Take(TamanoPagina)
            .Select(e => new EnvioResumen(
                e.Id, e.NumeroGuia, e.Cliente.Nombre, e.DestinatarioNombre,
                e.SucursalOrigen.Ciudad, e.SucursalDestino.Ciudad, e.Estado, e.FechaEntregaEstimada,
                e.Estado != EstadoEnvio.Entregado && e.FechaEntregaEstimada < hoy))
            .ToListAsync();
        return new Pagina<EnvioResumen>(elementos, total, pagina, TamanoPagina);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EnvioDetalle>> Obtener(int id)
    {
        var e = await db.Envios.AsNoTracking()
            .Include(x => x.Cliente)
            .Include(x => x.SucursalOrigen)
            .Include(x => x.SucursalDestino)
            .Include(x => x.Eventos).ThenInclude(ev => ev.Sucursal)
            .Include(x => x.Eventos).ThenInclude(ev => ev.Usuario)
            .SingleOrDefaultAsync(x => x.Id == id);
        if (e is null)
            return Problem(statusCode: 404, detail: "El envío no existe.");

        return new EnvioDetalle(
            e.Id, e.NumeroGuia, e.Cliente.Nombre, e.DestinatarioNombre, e.DestinatarioTelefono,
            e.DireccionEntrega, e.SucursalOrigen.Nombre, e.SucursalDestino.Nombre, e.PesoKg, e.Estado,
            e.FechaRegistro, e.FechaEntregaEstimada, e.FechaEntrega,
            e.Eventos.OrderByDescending(ev => ev.Fecha).ThenByDescending(ev => ev.Id)
                .Select(ev => new EventoRespuesta(ev.Estado, ev.Fecha, ev.Sucursal.Nombre, ev.Usuario.Nombre, ev.Nota))
                .ToList(),
            ReglasEstado.Siguientes(e.Estado));
    }

    [HttpPost]
    public async Task<ActionResult<EnvioDetalle>> Crear(NuevoEnvio datos)
    {
        if (!await db.Clientes.AnyAsync(c => c.Id == datos.ClienteId))
            ModelState.AddModelError(nameof(datos.ClienteId), "Elige un cliente existente.");
        if (!await db.Sucursales.AnyAsync(s => s.Id == datos.SucursalOrigenId))
            ModelState.AddModelError(nameof(datos.SucursalOrigenId), "Elige una sucursal de origen existente.");
        if (!await db.Sucursales.AnyAsync(s => s.Id == datos.SucursalDestinoId))
            ModelState.AddModelError(nameof(datos.SucursalDestinoId), "Elige una sucursal de destino existente.");
        if (datos.FechaEntregaEstimada < calendario.Hoy())
            ModelState.AddModelError(nameof(datos.FechaEntregaEstimada), "La fecha estimada no puede estar en el pasado.");
        if (!ModelState.IsValid)
            return ValidationProblem();

        var ahora = DateTimeOffset.UtcNow;
        var envio = new Envio
        {
            NumeroGuia = GeneradorGuia.Nueva(),
            ClienteId = datos.ClienteId,
            DestinatarioNombre = datos.DestinatarioNombre.Trim(),
            DestinatarioTelefono = datos.DestinatarioTelefono.Trim(),
            DireccionEntrega = datos.DireccionEntrega.Trim(),
            SucursalOrigenId = datos.SucursalOrigenId,
            SucursalDestinoId = datos.SucursalDestinoId,
            PesoKg = datos.PesoKg,
            Estado = EstadoEnvio.Recibido,
            FechaRegistro = ahora,
            FechaEntregaEstimada = datos.FechaEntregaEstimada,
            Eventos =
            [
                new EventoEnvio
                {
                    Estado = EstadoEnvio.Recibido, Fecha = ahora,
                    SucursalId = datos.SucursalOrigenId, UsuarioId = UsuarioId
                }
            ]
        };
        db.Envios.Add(envio);
        await db.SaveChangesAsync(); // Envío y primer evento se guardan en una sola transacción.

        var detalle = await Obtener(envio.Id);
        return CreatedAtAction(nameof(Obtener), new { id = envio.Id }, detalle.Value);
    }

    [HttpPost("{id:int}/estado")]
    public async Task<ActionResult<EnvioDetalle>> CambiarEstado(int id, CambioEstado datos)
    {
        var envio = await db.Envios.SingleOrDefaultAsync(e => e.Id == id);
        if (envio is null)
            return Problem(statusCode: 404, detail: "El envío no existe.");
        if (!ReglasEstado.PuedeCambiar(envio.Estado, datos.Estado))
            return Problem(statusCode: 409, detail: $"Un envío en estado {envio.Estado} no puede pasar a {datos.Estado}.");
        if (!await db.Sucursales.AnyAsync(s => s.Id == datos.SucursalId))
            ModelState.AddModelError(nameof(datos.SucursalId), "Elige una sucursal existente.");
        if (datos.Estado == EstadoEnvio.Incidencia && string.IsNullOrWhiteSpace(datos.Nota))
            ModelState.AddModelError(nameof(datos.Nota), "Describe la incidencia en la nota.");
        if (!ModelState.IsValid)
            return ValidationProblem();

        var ahora = DateTimeOffset.UtcNow;
        envio.Estado = datos.Estado;
        if (datos.Estado == EstadoEnvio.Entregado)
            envio.FechaEntrega = ahora;
        db.EventosEnvio.Add(new EventoEnvio
        {
            EnvioId = id, Estado = datos.Estado, Fecha = ahora, SucursalId = datos.SucursalId,
            UsuarioId = UsuarioId, Nota = string.IsNullOrWhiteSpace(datos.Nota) ? null : datos.Nota.Trim()
        });

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Problem(statusCode: 409, detail: "Otra persona actualizó este envío. Recarga e intenta de nuevo.");
        }
        return await Obtener(id);
    }
}
