using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rastreo.Api.Data;
using Rastreo.Api.Dtos;
using Rastreo.Api.Models;
using Rastreo.Api.Services;

namespace Rastreo.Api.Controllers;

[ApiController]
[Route("api/panel")]
[Authorize]
public class PanelController(RastreoDbContext db, Calendario calendario) : ControllerBase
{
    [HttpGet]
    public async Task<PanelRespuesta> Obtener(int dias = 14)
    {
        dias = Math.Clamp(dias, 1, 90);
        var hoy = calendario.Hoy();
        var desde = hoy.AddDays(1 - dias);
        var zona = calendario.ZonaId;

        // Reporte en SQL directo. generate_series crea un renglón por día, así también
        // aparecen los días sin entregas. SqlQuery convierte cada {valor} en un parámetro,
        // no lo pega como texto, por lo que no permite inyección SQL.
        var entregas = await db.Database.SqlQuery<EntregasPorDia>($"""
            SELECT d.dia::date AS "Dia",
                   COUNT(e.id)::int AS "Entregados",
                   (COUNT(e.id) FILTER (
                       WHERE (e.fecha_entrega AT TIME ZONE {zona})::date <= e.fecha_entrega_estimada
                   ))::int AS "ATiempo"
            FROM generate_series({desde}::date, {hoy}::date, interval '1 day') AS d(dia)
            LEFT JOIN envios e ON (e.fecha_entrega AT TIME ZONE {zona})::date = d.dia::date
            GROUP BY d.dia
            ORDER BY d.dia
            """).ToListAsync();

        var activos = db.Envios.AsNoTracking().Where(e => e.Estado != EstadoEnvio.Entregado);
        var consultaAtrasados = activos.Where(e => e.FechaEntregaEstimada < hoy);
        var filas = await consultaAtrasados
            .OrderBy(e => e.FechaEntregaEstimada).ThenBy(e => e.Id)
            .Take(50)
            .Select(e => new { e.Id, e.NumeroGuia, Destino = e.SucursalDestino.Ciudad, e.Estado, e.FechaEntregaEstimada })
            .ToListAsync();
        var atrasados = filas.Select(e => new EnvioAtrasado(
            e.Id, e.NumeroGuia, e.Destino, e.Estado, e.FechaEntregaEstimada,
            hoy.DayNumber - e.FechaEntregaEstimada.DayNumber)).ToList();

        return new PanelRespuesta(entregas, atrasados, await consultaAtrasados.CountAsync(), await activos.CountAsync());
    }
}
