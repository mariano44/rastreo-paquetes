namespace Rastreo.Api.Models;

public class Envio
{
    public int Id { get; set; }
    public required string NumeroGuia { get; set; }

    // Relación: ClienteId es la llave foránea y Cliente el objeto relacionado.
    // "null!" le dice al compilador que Entity Framework lo llenará al consultar.
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public required string DestinatarioNombre { get; set; }
    public required string DestinatarioTelefono { get; set; }
    public required string DireccionEntrega { get; set; }

    public int SucursalOrigenId { get; set; }
    public Sucursal SucursalOrigen { get; set; } = null!;
    public int SucursalDestinoId { get; set; }
    public Sucursal SucursalDestino { get; set; } = null!;

    public decimal PesoKg { get; set; }
    public EstadoEnvio Estado { get; set; }
    public DateTimeOffset FechaRegistro { get; set; }
    public DateOnly FechaEntregaEstimada { get; set; }
    public DateTimeOffset? FechaEntrega { get; set; }

    public List<EventoEnvio> Eventos { get; set; } = [];

    // PostgreSQL cambia este valor en cada actualización. Sirve para detectar
    // que dos personas intentaron modificar el mismo envío a la vez.
    public uint Version { get; set; }
}
