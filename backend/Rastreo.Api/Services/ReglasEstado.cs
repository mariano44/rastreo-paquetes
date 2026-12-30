using Rastreo.Api.Models;

namespace Rastreo.Api.Services;

/// <summary>Define a qué estados puede pasar un envío desde su estado actual.</summary>
public static class ReglasEstado
{
    public static EstadoEnvio[] Siguientes(EstadoEnvio actual) => actual switch
    {
        EstadoEnvio.Recibido => [EstadoEnvio.EnTransito, EstadoEnvio.Incidencia],
        EstadoEnvio.EnTransito => [EstadoEnvio.EnReparto, EstadoEnvio.Incidencia],
        EstadoEnvio.EnReparto => [EstadoEnvio.Entregado, EstadoEnvio.Incidencia],
        EstadoEnvio.Incidencia => [EstadoEnvio.EnTransito, EstadoEnvio.EnReparto],
        _ => [] // Entregado es definitivo.
    };

    public static bool PuedeCambiar(EstadoEnvio actual, EstadoEnvio nuevo) =>
        Siguientes(actual).Contains(nuevo);
}
