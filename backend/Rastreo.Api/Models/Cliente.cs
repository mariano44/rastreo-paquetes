namespace Rastreo.Api.Models;

public class Cliente
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Telefono { get; set; }
    public string? Correo { get; set; }
    public List<Envio> Envios { get; set; } = [];
}
