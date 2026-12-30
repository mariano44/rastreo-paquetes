using Rastreo.Api.Models;
using Rastreo.Api.Services;

namespace Rastreo.Tests;

public class ReglasTests
{
    [Theory]
    [InlineData(EstadoEnvio.Recibido, EstadoEnvio.EnTransito, true)]
    [InlineData(EstadoEnvio.Recibido, EstadoEnvio.Entregado, false)]
    [InlineData(EstadoEnvio.EnTransito, EstadoEnvio.EnReparto, true)]
    [InlineData(EstadoEnvio.EnReparto, EstadoEnvio.Entregado, true)]
    [InlineData(EstadoEnvio.EnReparto, EstadoEnvio.Incidencia, true)]
    [InlineData(EstadoEnvio.Incidencia, EstadoEnvio.EnReparto, true)]
    [InlineData(EstadoEnvio.Entregado, EstadoEnvio.EnTransito, false)]
    [InlineData(EstadoEnvio.Entregado, EstadoEnvio.Incidencia, false)]
    public void Valida_cambios_de_estado(EstadoEnvio actual, EstadoEnvio nuevo, bool esperado) =>
        Assert.Equal(esperado, ReglasEstado.PuedeCambiar(actual, nuevo));

    [Fact]
    public void La_guia_tiene_el_formato_esperado_y_no_se_repite()
    {
        var guias = Enumerable.Range(0, 1000).Select(_ => GeneradorGuia.Nueva()).ToList();
        Assert.All(guias, g => Assert.Matches("^RP[2-9A-HJ-NP-Z]{10}$", g));
        Assert.Equal(guias.Count, guias.Distinct().Count());
    }
}
