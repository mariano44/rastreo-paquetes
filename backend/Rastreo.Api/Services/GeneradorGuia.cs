using System.Security.Cryptography;

namespace Rastreo.Api.Services;

public static class GeneradorGuia
{
    // Sin 0, O, 1 ni I, que se confunden al leer una guía impresa.
    private const string Alfabeto = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";

    /// <summary>
    /// La guía es aleatoria y no consecutiva: como la consulta es pública, con números
    /// seguidos cualquiera podría recorrer todos los envíos. Son 32^10 combinaciones y
    /// un índice único en la base impide repetidos.
    /// </summary>
    public static string Nueva() => "RP" + RandomNumberGenerator.GetString(Alfabeto, 10);
}
