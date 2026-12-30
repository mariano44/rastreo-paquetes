using System.ComponentModel.DataAnnotations;
using Rastreo.Api.Models;

namespace Rastreo.Api.Dtos;

// Lo que la API recibe. ASP.NET valida estos atributos antes de entrar al controlador
// y responde 400 con el detalle si algo no cumple.

public record LoginPeticion(
    [Required(ErrorMessage = "Escribe tu correo.")] string Correo,
    [Required(ErrorMessage = "Escribe tu contraseña.")] string Contrasena);

public record NuevoUsuario(
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(120)] string Nombre,
    [Required(ErrorMessage = "El correo es obligatorio."), EmailAddress(ErrorMessage = "El correo no es válido."), StringLength(200)] string Correo,
    [Required(ErrorMessage = "La contraseña es obligatoria."), StringLength(100, MinimumLength = 10, ErrorMessage = "La contraseña debe tener entre 10 y 100 caracteres.")] string Contrasena,
    [EnumDataType(typeof(Rol))] Rol Rol);

public record NuevaSucursal(
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(120)] string Nombre,
    [Required(ErrorMessage = "La ciudad es obligatoria."), StringLength(120)] string Ciudad);

public record NuevoCliente(
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(120)] string Nombre,
    [Required(ErrorMessage = "El teléfono es obligatorio."), RegularExpression(@"^\+?[\d\s\-]{8,20}$", ErrorMessage = "El teléfono no es válido.")] string Telefono,
    [EmailAddress(ErrorMessage = "El correo no es válido."), StringLength(200)] string? Correo);

public record NuevoEnvio(
    int ClienteId,
    [Required(ErrorMessage = "El destinatario es obligatorio."), StringLength(120)] string DestinatarioNombre,
    [Required(ErrorMessage = "El teléfono es obligatorio."), RegularExpression(@"^\+?[\d\s\-]{8,20}$", ErrorMessage = "El teléfono no es válido.")] string DestinatarioTelefono,
    [Required(ErrorMessage = "La dirección es obligatoria."), StringLength(300)] string DireccionEntrega,
    int SucursalOrigenId,
    int SucursalDestinoId,
    [Range(0.01, 1000, ErrorMessage = "El peso debe estar entre 0.01 y 1000 kg.")] decimal PesoKg,
    DateOnly FechaEntregaEstimada);

public record CambioEstado(
    [EnumDataType(typeof(EstadoEnvio))] EstadoEnvio Estado,
    int SucursalId,
    [StringLength(500, ErrorMessage = "La nota admite hasta 500 caracteres.")] string? Nota);
