using Rastreo.Api.Models;

namespace Rastreo.Api.Dtos;

// Lo que la API devuelve. Se usan tipos propios, y no las tablas, para decidir
// exactamente qué datos salen.

public record SesionRespuesta(string Token, string Nombre, Rol Rol);
public record UsuarioRespuesta(int Id, string Nombre, string Correo, Rol Rol);
public record SucursalRespuesta(int Id, string Nombre, string Ciudad);
public record ClienteRespuesta(int Id, string Nombre, string Telefono, string? Correo, int TotalEnvios);

public record EnvioResumen(
    int Id, string NumeroGuia, string Cliente, string DestinatarioNombre, string Origen, string Destino,
    EstadoEnvio Estado, DateOnly FechaEntregaEstimada, bool Atrasado);

public record Pagina<T>(List<T> Elementos, int Total, int Numero, int Tamano);

public record EventoRespuesta(EstadoEnvio Estado, DateTimeOffset Fecha, string Sucursal, string Usuario, string? Nota);

public record EnvioDetalle(
    int Id, string NumeroGuia, string Cliente, string DestinatarioNombre, string DestinatarioTelefono,
    string DireccionEntrega, string Origen, string Destino, decimal PesoKg, EstadoEnvio Estado,
    DateTimeOffset FechaRegistro, DateOnly FechaEntregaEstimada, DateTimeOffset? FechaEntrega,
    List<EventoRespuesta> Eventos, EstadoEnvio[] EstadosSiguientes);

// Página pública: sin nombres, teléfonos, direcciones, empleados ni notas internas.
public record RastreoEvento(EstadoEnvio Estado, DateTimeOffset Fecha, string Ciudad);
public record RastreoPublico(
    string NumeroGuia, EstadoEnvio Estado, string CiudadOrigen, string CiudadDestino,
    DateOnly FechaEntregaEstimada, DateTimeOffset? FechaEntrega, List<RastreoEvento> Eventos);

public record EntregasPorDia(DateOnly Dia, int Entregados, int ATiempo);
public record EnvioAtrasado(
    int Id, string NumeroGuia, string Destino, EstadoEnvio Estado, DateOnly FechaEntregaEstimada, int DiasAtraso);
public record PanelRespuesta(
    List<EntregasPorDia> EntregasPorDia, List<EnvioAtrasado> Atrasados, int TotalAtrasados, int Activos);
