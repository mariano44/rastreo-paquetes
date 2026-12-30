using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rastreo.Api.Models;
using Rastreo.Api.Services;

namespace Rastreo.Api.Data;

public static class DatosIniciales
{
    /// <summary>Crea las tablas que falten, el primer administrador y, si se pide, datos de ejemplo.</summary>
    public static async Task PrepararAsync(IServiceProvider servicios, IConfiguration configuracion)
    {
        using var alcance = servicios.CreateScope();
        var db = alcance.ServiceProvider.GetRequiredService<RastreoDbContext>();
        var hasher = alcance.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();
        await db.Database.MigrateAsync();

        if (await db.Usuarios.AnyAsync())
            return;

        var admin = CrearUsuario(configuracion.GetSection("AdminInicial"), "Administrador", Rol.Administrador, hasher)
            ?? throw new InvalidOperationException(
                "La base está vacía: configura AdminInicial:Correo y AdminInicial:Contrasena.");
        db.Usuarios.Add(admin);

        if (configuracion.GetValue<bool>("DatosDemo"))
        {
            var operador = CrearUsuario(configuracion.GetSection("OperadorDemo"), "Operador Demo", Rol.Operador, hasher);
            if (operador is not null)
                db.Usuarios.Add(operador);
            AgregarDemo(db, operador ?? admin, alcance.ServiceProvider.GetRequiredService<Calendario>().Hoy());
        }
        await db.SaveChangesAsync();
    }

    private static Usuario? CrearUsuario(IConfigurationSection datos, string nombre, Rol rol, IPasswordHasher<Usuario> hasher)
    {
        var correo = datos["Correo"];
        var contrasena = datos["Contrasena"];
        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
            return null;
        var usuario = new Usuario { Nombre = nombre, Correo = correo.Trim().ToLowerInvariant(), Rol = rol };
        usuario.ContrasenaHash = hasher.HashPassword(usuario, contrasena);
        return usuario;
    }

    // Personas, teléfonos y direcciones ficticios.
    private static void AgregarDemo(RastreoDbContext db, Usuario usuario, DateOnly hoy)
    {
        Sucursal[] sucursales =
        [
            new() { Nombre = "Centro CDMX", Ciudad = "Ciudad de México" },
            new() { Nombre = "Guadalajara Sur", Ciudad = "Guadalajara" },
            new() { Nombre = "Monterrey Norte", Ciudad = "Monterrey" },
            new() { Nombre = "Puebla Centro", Ciudad = "Puebla" }
        ];
        Cliente[] clientes =
        [
            new() { Nombre = "Papelería El Lápiz", Telefono = "55 0000 0001", Correo = "ventas@lapiz.example" },
            new() { Nombre = "Refacciones Orozco", Telefono = "33 0000 0002" },
            new() { Nombre = "Tienda Nopal", Telefono = "81 0000 0003", Correo = "hola@nopal.example" }
        ];
        string[] destinatarios = ["Ana Ejemplo", "Luis Prueba", "Carla Muestra", "Jorge Ficticio", "Elena Demo"];
        var azar = new Random(7); // Semilla fija: siempre genera los mismos datos.
        var ahora = DateTimeOffset.UtcNow;

        for (var i = 0; i < 48; i++)
        {
            var origen = sucursales[i % sucursales.Length];
            var destino = sucursales[(i + 1 + azar.Next(3)) % sucursales.Length];
            var entregado = i < 34;
            var diasDesdeUltimo = entregado ? azar.Next(0, 14) : azar.Next(0, 3);
            var ultimo = ahora.AddDays(-diasDesdeUltimo).AddMinutes(-azar.Next(1, 60));
            var registro = ultimo.AddDays(-3);

            EstadoEnvio[] ruta = entregado
                ? [EstadoEnvio.Recibido, EstadoEnvio.EnTransito, EstadoEnvio.EnReparto, EstadoEnvio.Entregado]
                : (i % 4) switch
                {
                    0 => [EstadoEnvio.Recibido],
                    1 => [EstadoEnvio.Recibido, EstadoEnvio.EnTransito],
                    2 => [EstadoEnvio.Recibido, EstadoEnvio.EnTransito, EstadoEnvio.EnReparto],
                    _ => [EstadoEnvio.Recibido, EstadoEnvio.EnTransito, EstadoEnvio.Incidencia]
                };

            db.Envios.Add(new Envio
            {
                NumeroGuia = GeneradorGuia.Nueva(),
                Cliente = clientes[i % clientes.Length],
                DestinatarioNombre = destinatarios[i % destinatarios.Length],
                DestinatarioTelefono = "55 0000 0100",
                DireccionEntrega = $"Calle Ejemplo {100 + i}, {destino.Ciudad}",
                SucursalOrigen = origen,
                SucursalDestino = destino,
                PesoKg = Math.Round((decimal)(azar.NextDouble() * 15 + 0.3), 2),
                Estado = ruta[^1],
                FechaRegistro = registro,
                FechaEntregaEstimada = entregado
                    ? hoy.AddDays(-diasDesdeUltimo + (i % 5 == 0 ? -1 : 1))
                    : hoy.AddDays(i % 3 == 0 ? -azar.Next(1, 5) : azar.Next(1, 5)),
                FechaEntrega = entregado ? ultimo : null,
                Eventos = ruta.Select((estado, paso) => new EventoEnvio
                {
                    Estado = estado,
                    Fecha = paso == ruta.Length - 1 && paso > 0 ? ultimo : registro.AddHours(paso * 20),
                    Sucursal = paso == 0 ? origen : destino,
                    Usuario = usuario,
                    Nota = estado == EstadoEnvio.Incidencia ? "Domicilio cerrado, se reprograma la visita." : null
                }).ToList()
            });
        }
    }
}
