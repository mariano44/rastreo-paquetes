using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Rastreo.Api.Models;

namespace Rastreo.Api.Data;

/// <summary>Representa la base de datos: cada DbSet es una tabla.</summary>
public class RastreoDbContext(DbContextOptions<RastreoDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Sucursal> Sucursales => Set<Sucursal>();
    public DbSet<Envio> Envios => Set<Envio>();
    public DbSet<EventoEnvio> EventosEnvio => Set<EventoEnvio>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Usuario>(u =>
        {
            u.ToTable("usuarios");
            u.Property(x => x.Nombre).HasMaxLength(120);
            u.Property(x => x.Correo).HasMaxLength(200);
            u.Property(x => x.Rol).HasConversion<string>().HasMaxLength(20);
            u.HasIndex(x => x.Correo).IsUnique();
        });

        modelo.Entity<Cliente>(c =>
        {
            c.ToTable("clientes");
            c.Property(x => x.Nombre).HasMaxLength(120);
            c.Property(x => x.Telefono).HasMaxLength(20);
            c.Property(x => x.Correo).HasMaxLength(200);
        });

        modelo.Entity<Sucursal>(s =>
        {
            s.ToTable("sucursales");
            s.Property(x => x.Nombre).HasMaxLength(120);
            s.Property(x => x.Ciudad).HasMaxLength(120);
            s.HasIndex(x => x.Nombre).IsUnique();
        });

        modelo.Entity<Envio>(e =>
        {
            e.ToTable("envios");
            e.Property(x => x.NumeroGuia).HasMaxLength(12);
            e.Property(x => x.DestinatarioNombre).HasMaxLength(120);
            e.Property(x => x.DestinatarioTelefono).HasMaxLength(20);
            e.Property(x => x.DireccionEntrega).HasMaxLength(300);
            e.Property(x => x.PesoKg).HasPrecision(8, 2);
            e.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Version).IsRowVersion();
            e.HasIndex(x => x.NumeroGuia).IsUnique();
            e.HasIndex(x => x.FechaEntrega);
            e.HasIndex(x => new { x.Estado, x.FechaEntregaEstimada });

            // Restrict: no se puede borrar un cliente o sucursal que tenga envíos.
            e.HasOne(x => x.Cliente).WithMany(c => c.Envios)
                .HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.SucursalOrigen).WithMany()
                .HasForeignKey(x => x.SucursalOrigenId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.SucursalDestino).WithMany()
                .HasForeignKey(x => x.SucursalDestinoId).OnDelete(DeleteBehavior.Restrict);
        });

        modelo.Entity<EventoEnvio>(ev =>
        {
            ev.ToTable("eventos_envio");
            ev.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
            ev.Property(x => x.Nota).HasMaxLength(500);
            ev.HasOne(x => x.Envio).WithMany(e => e.Eventos)
                .HasForeignKey(x => x.EnvioId).OnDelete(DeleteBehavior.Cascade);
            ev.HasOne(x => x.Sucursal).WithMany()
                .HasForeignKey(x => x.SucursalId).OnDelete(DeleteBehavior.Restrict);
            ev.HasOne(x => x.Usuario).WithMany()
                .HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });

        // NumeroGuia -> numero_guia, para escribir SQL sin comillas.
        foreach (var propiedad in modelo.Model.GetEntityTypes().SelectMany(t => t.GetProperties()))
        {
            propiedad.SetColumnName(propiedad.Name == nameof(Envio.Version)
                ? "xmin" // columna interna de PostgreSQL
                : Regex.Replace(propiedad.Name, "(?<=[a-z0-9])([A-Z])", "_$1").ToLowerInvariant());
        }
    }
}
