namespace Rastreo.Api.Models;

public enum Rol
{
    Administrador,
    Operador
}

public class Usuario
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Correo { get; set; }

    // Nunca se guarda la contraseña, solo su hash.
    public string ContrasenaHash { get; set; } = "";
    public Rol Rol { get; set; }
}
