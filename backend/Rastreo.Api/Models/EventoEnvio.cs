namespace Rastreo.Api.Models;

/// <summary>Un renglón del historial. Los eventos se agregan, nunca se editan.</summary>
public class EventoEnvio
{
    public int Id { get; set; }
    public int EnvioId { get; set; }
    public Envio Envio { get; set; } = null!;
    public EstadoEnvio Estado { get; set; }
    public DateTimeOffset Fecha { get; set; }
    public int SucursalId { get; set; }
    public Sucursal Sucursal { get; set; } = null!;
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    // Nota interna: no se muestra en la página pública.
    public string? Nota { get; set; }
}
