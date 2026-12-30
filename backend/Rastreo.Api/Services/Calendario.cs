namespace Rastreo.Api.Services;

/// <summary>
/// Las fechas se guardan en UTC, pero "hoy" depende de la zona horaria del negocio:
/// una entrega a las 9 p. m. en México ya es del día siguiente en UTC.
/// </summary>
public class Calendario(IConfiguration configuracion)
{
    public string ZonaId { get; } = configuracion["ZonaHoraria"] ?? "America/Mexico_City";

    public DateOnly Hoy()
    {
        var zona = TimeZoneInfo.FindSystemTimeZoneById(ZonaId);
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, zona).DateTime);
    }
}
