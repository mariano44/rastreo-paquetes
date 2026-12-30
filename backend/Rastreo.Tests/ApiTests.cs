using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Rastreo.Api.Dtos;
using Rastreo.Api.Models;

namespace Rastreo.Tests;

public class ApiTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private static async Task<T> Leer<T>(HttpResponseMessage respuesta)
    {
        Assert.True(respuesta.IsSuccessStatusCode, await respuesta.Content.ReadAsStringAsync());
        return (await respuesta.Content.ReadFromJsonAsync<T>(ApiFixture.Json))!;
    }

    private static object DatosEnvio(int cliente, int origen, int destino, int dias = 3, decimal peso = 2.5m) => new
    {
        clienteId = cliente, destinatarioNombre = "Persona Secreta", destinatarioTelefono = "5500009999",
        direccionEntrega = "Calle Privada 42", sucursalOrigenId = origen, sucursalDestinoId = destino,
        pesoKg = peso, fechaEntregaEstimada = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(dias)
    };

    private async Task<(EnvioDetalle Envio, int Origen, int Destino, int Cliente)> CrearEnvio(HttpClient operador)
    {
        var admin = await api.ClienteAdmin();
        var clave = Guid.NewGuid().ToString("N");
        var origen = await Leer<SucursalRespuesta>(await admin.PostAsJsonAsync("/api/sucursales", new { nombre = "O" + clave, ciudad = "Puebla" }));
        var destino = await Leer<SucursalRespuesta>(await admin.PostAsJsonAsync("/api/sucursales", new { nombre = "D" + clave, ciudad = "Monterrey" }));
        var cliente = await Leer<ClienteRespuesta>(await operador.PostAsJsonAsync("/api/clientes", new { nombre = "Remitente Oculto", telefono = "5500001111" }));
        var envio = await Leer<EnvioDetalle>(await operador.PostAsJsonAsync("/api/envios", DatosEnvio(cliente.Id, origen.Id, destino.Id)));
        return (envio, origen.Id, destino.Id, cliente.Id);
    }

    private static Task<HttpResponseMessage> Cambiar(HttpClient http, int id, string estado, int sucursal, string? nota = null) =>
        http.PostAsJsonAsync($"/api/envios/{id}/estado", new { estado, sucursalId = sucursal, nota });

    [Fact]
    public async Task Rechaza_contrasena_incorrecta_y_peticiones_sin_sesion()
    {
        var anonimo = api.CreateClient();
        var login = await anonimo.PostAsJsonAsync("/api/auth/login", new { correo = "admin@pruebas.example", contrasena = "incorrecta" });
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
        foreach (var ruta in new[] { "envios", "clientes", "sucursales", "usuarios", "panel" })
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.GetAsync("/api/" + ruta)).StatusCode);
    }

    [Fact]
    public async Task El_operador_no_puede_administrar()
    {
        var operador = await api.ClienteOperador();
        Assert.Equal(HttpStatusCode.Forbidden, (await operador.GetAsync("/api/usuarios")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await operador.PostAsJsonAsync("/api/sucursales", new { nombre = "X", ciudad = "Y" })).StatusCode);
    }

    [Fact]
    public async Task Recorre_el_envio_hasta_entregarlo_y_guarda_el_historial()
    {
        var operador = await api.ClienteOperador();
        var (envio, origen, destino, _) = await CrearEnvio(operador);
        Assert.StartsWith("RP", envio.NumeroGuia);
        Assert.Equal(EstadoEnvio.Recibido, Assert.Single(envio.Eventos).Estado);

        Assert.Equal(HttpStatusCode.Conflict, (await Cambiar(operador, envio.Id, "Entregado", destino)).StatusCode);

        await Leer<EnvioDetalle>(await Cambiar(operador, envio.Id, "EnTransito", origen));
        Assert.Equal(HttpStatusCode.BadRequest, (await Cambiar(operador, envio.Id, "Incidencia", destino)).StatusCode);
        await Leer<EnvioDetalle>(await Cambiar(operador, envio.Id, "Incidencia", destino, "Dirección incompleta"));
        await Leer<EnvioDetalle>(await Cambiar(operador, envio.Id, "EnReparto", destino));
        var final = await Leer<EnvioDetalle>(await Cambiar(operador, envio.Id, "Entregado", destino));

        Assert.NotNull(final.FechaEntrega);
        Assert.Empty(final.EstadosSiguientes);
        Assert.Equal(
            [EstadoEnvio.Entregado, EstadoEnvio.EnReparto, EstadoEnvio.Incidencia, EstadoEnvio.EnTransito, EstadoEnvio.Recibido],
            final.Eventos.Select(e => e.Estado));
        Assert.All(final.Eventos, e => Assert.Equal("Operador", e.Usuario));
    }

    [Fact]
    public async Task La_pagina_publica_no_muestra_datos_personales()
    {
        var operador = await api.ClienteOperador();
        var (envio, origen, _, _) = await CrearEnvio(operador);
        await Leer<EnvioDetalle>(await Cambiar(operador, envio.Id, "Incidencia", origen, "Nota interna reservada"));

        var respuesta = await api.CreateClient().GetAsync($"/api/rastreo/{envio.NumeroGuia.ToLower()}");
        var publico = await Leer<RastreoPublico>(respuesta);
        Assert.Equal(2, publico.Eventos.Count);
        Assert.Equal("Monterrey", publico.CiudadDestino);

        var texto = await respuesta.Content.ReadAsStringAsync();
        foreach (var privado in new[] { "Secreta", "5500009999", "Privada", "Oculto", "5500001111", "Operador", "reservada" })
            Assert.DoesNotContain(privado, texto);

        Assert.Equal(HttpStatusCode.NotFound, (await api.CreateClient().GetAsync("/api/rastreo/RPNOEXISTE22")).StatusCode);
    }

    [Fact]
    public async Task Valida_los_datos_del_envio()
    {
        var operador = await api.ClienteOperador();
        var (_, origen, destino, cliente) = await CrearEnvio(operador);
        object[] invalidos =
        [
            DatosEnvio(999999, origen, destino),
            DatosEnvio(cliente, 999999, destino),
            DatosEnvio(cliente, origen, destino, dias: -5),
            DatosEnvio(cliente, origen, destino, peso: 0)
        ];
        foreach (var datos in invalidos)
            Assert.Equal(HttpStatusCode.BadRequest, (await operador.PostAsJsonAsync("/api/envios", datos)).StatusCode);
    }

    [Fact]
    public async Task El_panel_cuenta_entregas_y_atrasados()
    {
        var operador = await api.ClienteOperador();
        var antes = await operador.GetFromJsonAsync<PanelRespuesta>("/api/panel?dias=7", ApiFixture.Json);
        Assert.Equal(7, antes!.EntregasPorDia.Count);

        var (entregado, _, destino, _) = await CrearEnvio(operador);
        foreach (var estado in new[] { "EnTransito", "EnReparto", "Entregado" })
            await Leer<EnvioDetalle>(await Cambiar(operador, entregado.Id, estado, destino));

        var (atrasado, _, _, _) = await CrearEnvio(operador);
        await api.EnBase(db => db.Envios.Where(e => e.Id == atrasado.Id).ExecuteUpdateAsync(s =>
            s.SetProperty(e => e.FechaEntregaEstimada, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-10))));

        var despues = await operador.GetFromJsonAsync<PanelRespuesta>("/api/panel?dias=7", ApiFixture.Json);
        Assert.Equal(antes.EntregasPorDia[^1].Entregados + 1, despues!.EntregasPorDia[^1].Entregados);
        Assert.Equal(antes.EntregasPorDia[^1].ATiempo + 1, despues.EntregasPorDia[^1].ATiempo);
        Assert.Equal(antes.TotalAtrasados + 1, despues.TotalAtrasados);
        Assert.Contains(despues.Atrasados, a => a.Id == atrasado.Id && a.DiasAtraso >= 9);
    }

    [Fact]
    public async Task Dos_cambios_simultaneos_no_se_pisan()
    {
        var operador = await api.ClienteOperador();
        var (envio, _, _, _) = await CrearEnvio(operador);
        await api.EnBase(async db =>
        {
            var copia = await db.Envios.SingleAsync(e => e.Id == envio.Id);
            await db.Envios.Where(e => e.Id == envio.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(e => e.Estado, EstadoEnvio.Incidencia));
            copia.Estado = EstadoEnvio.EnTransito;
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => db.SaveChangesAsync());
        });
    }
}
