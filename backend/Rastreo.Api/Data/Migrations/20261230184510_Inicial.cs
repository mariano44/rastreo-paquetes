using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Rastreo.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    correo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sucursales",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ciudad = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sucursales", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    correo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    contrasena_hash = table.Column<string>(type: "text", nullable: false),
                    rol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "envios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    numero_guia = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: false),
                    destinatario_nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    destinatario_telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    direccion_entrega = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    sucursal_origen_id = table.Column<int>(type: "integer", nullable: false),
                    sucursal_destino_id = table.Column<int>(type: "integer", nullable: false),
                    peso_kg = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fecha_registro = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_entrega_estimada = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_entrega = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_envios", x => x.id);
                    table.ForeignKey(
                        name: "FK_envios_clientes_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_envios_sucursales_sucursal_destino_id",
                        column: x => x.sucursal_destino_id,
                        principalTable: "sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_envios_sucursales_sucursal_origen_id",
                        column: x => x.sucursal_origen_id,
                        principalTable: "sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "eventos_envio",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    envio_id = table.Column<int>(type: "integer", nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fecha = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    sucursal_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: false),
                    nota = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eventos_envio", x => x.id);
                    table.ForeignKey(
                        name: "FK_eventos_envio_envios_envio_id",
                        column: x => x.envio_id,
                        principalTable: "envios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_eventos_envio_sucursales_sucursal_id",
                        column: x => x.sucursal_id,
                        principalTable: "sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_eventos_envio_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_envios_cliente_id",
                table: "envios",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "IX_envios_estado_fecha_entrega_estimada",
                table: "envios",
                columns: new[] { "estado", "fecha_entrega_estimada" });

            migrationBuilder.CreateIndex(
                name: "IX_envios_fecha_entrega",
                table: "envios",
                column: "fecha_entrega");

            migrationBuilder.CreateIndex(
                name: "IX_envios_numero_guia",
                table: "envios",
                column: "numero_guia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_envios_sucursal_destino_id",
                table: "envios",
                column: "sucursal_destino_id");

            migrationBuilder.CreateIndex(
                name: "IX_envios_sucursal_origen_id",
                table: "envios",
                column: "sucursal_origen_id");

            migrationBuilder.CreateIndex(
                name: "IX_eventos_envio_envio_id",
                table: "eventos_envio",
                column: "envio_id");

            migrationBuilder.CreateIndex(
                name: "IX_eventos_envio_sucursal_id",
                table: "eventos_envio",
                column: "sucursal_id");

            migrationBuilder.CreateIndex(
                name: "IX_eventos_envio_usuario_id",
                table: "eventos_envio",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_sucursales_nombre",
                table: "sucursales",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_correo",
                table: "usuarios",
                column: "correo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "eventos_envio");

            migrationBuilder.DropTable(
                name: "envios");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "clientes");

            migrationBuilder.DropTable(
                name: "sucursales");
        }
    }
}
