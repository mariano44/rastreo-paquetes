using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Rastreo.Api.Data;
using Rastreo.Api.Models;
using Rastreo.Api.Services;

var builder = WebApplication.CreateBuilder(args);
var configuracion = builder.Configuration;

// 1. Servicios: lo que los controladores reciben en su constructor (inyección de dependencias).
builder.Services.AddDbContext<RastreoDbContext>(o => o.UseNpgsql(
    configuracion.GetConnectionString("Rastreo")
    ?? throw new InvalidOperationException("Configura ConnectionStrings:Rastreo."),
    // Reintenta si la conexión se corta, por ejemplo cuando una base gratuita despierta.
    npgsql => npgsql.EnableRetryOnFailure()));
builder.Services.AddSingleton<ServicioTokens>();
builder.Services.AddSingleton<Calendario>();
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = ServicioTokens.Emisor,
        ValidAudience = ServicioTokens.Emisor,
        IssuerSigningKey = ServicioTokens.ObtenerLlave(configuracion),
        NameClaimType = "nombre",
        RoleClaimType = "rol"
    };
});
builder.Services.AddAuthorization();

// Límite de peticiones por IP en las dos rutas que no piden sesión.
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    void Limitar(string nombre, int porDefecto) => o.AddPolicy(nombre, http =>
        RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = configuracion.GetValue($"LimitesPorMinuto:{nombre}", porDefecto),
                Window = TimeSpan.FromMinutes(1)
            }));
    Limitar("login", 10);
    Limitar("rastreo", 60);
});

var app = builder.Build();
await DatosIniciales.PrepararAsync(app.Services, configuracion);

// 2. Middleware: pasos por los que pasa cada petición, en este orden.
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
    app.MapOpenApi(); // Descripción de la API en /openapi/v1.json

app.MapControllers();
app.MapGet("/api/salud", () => Results.Ok(new { estado = "ok" }));
app.Map("/api/{**resto}", () => Results.NotFound());
app.MapFallbackToFile("index.html"); // Las demás rutas las resuelve React.

app.Run();

// Permite que el proyecto de pruebas arranque esta misma aplicación.
public partial class Program;
