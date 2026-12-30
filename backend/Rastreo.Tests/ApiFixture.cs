using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rastreo.Api.Data;
using Rastreo.Api.Dtos;

namespace Rastreo.Tests;

/// <summary>
/// Arranca la API completa contra un PostgreSQL real, en la base "rastreo_pruebas".
/// La base se vacía al empezar; por eso el nombre está fijo y debe terminar en "_pruebas".
/// </summary>
public class ApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private const string Contrasena = "solo-para-pruebas";
    private static readonly string Conexion = Environment.GetEnvironmentVariable("RASTREO_PRUEBAS_DB")
        ?? "Host=localhost;Port=5432;Database=rastreo_pruebas;Username=rastreo;Password=rastreo_local";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Rastreo", Conexion);
        builder.UseSetting("Jwt:Llave", "llave-usada-unicamente-en-las-pruebas-123");
        builder.UseSetting("AdminInicial:Correo", "admin@pruebas.example");
        builder.UseSetting("AdminInicial:Contrasena", Contrasena);
        builder.UseSetting("LimitesPorMinuto:login", "1000");
    }

    public async Task InitializeAsync()
    {
        var opciones = new DbContextOptionsBuilder<RastreoDbContext>().UseNpgsql(Conexion).Options;
        await using (var db = new RastreoDbContext(opciones))
        {
            if (!db.Database.GetDbConnection().Database.EndsWith("_pruebas"))
                throw new InvalidOperationException("Las pruebas solo pueden usar una base terminada en _pruebas.");
            await db.Database.ExecuteSqlRawAsync("DROP SCHEMA IF EXISTS public CASCADE; CREATE SCHEMA public;");
        }

        var admin = await ClienteAdmin();
        (await admin.PostAsJsonAsync("/api/usuarios",
            new { nombre = "Operador", correo = "operador@pruebas.example", contrasena = Contrasena, rol = "Operador" }))
            .EnsureSuccessStatusCode();
    }

    Task IAsyncLifetime.DisposeAsync() => base.DisposeAsync().AsTask();

    public Task<HttpClient> ClienteAdmin() => IniciarSesion("admin@pruebas.example");
    public Task<HttpClient> ClienteOperador() => IniciarSesion("operador@pruebas.example");

    private async Task<HttpClient> IniciarSesion(string correo)
    {
        var cliente = CreateClient();
        var respuesta = await cliente.PostAsJsonAsync("/api/auth/login", new { correo, contrasena = Contrasena });
        respuesta.EnsureSuccessStatusCode();
        var sesion = await respuesta.Content.ReadFromJsonAsync<SesionRespuesta>(Json);
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion!.Token);
        return cliente;
    }

    public async Task EnBase(Func<RastreoDbContext, Task> accion)
    {
        using var alcance = Services.CreateScope();
        await accion(alcance.ServiceProvider.GetRequiredService<RastreoDbContext>());
    }
}
