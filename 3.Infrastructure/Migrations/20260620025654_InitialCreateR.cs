using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _3.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateR : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Envios",
                columns: table => new
                {
                    IdEnvio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoEnvio = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Remitente = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Destinatario = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CiudadOrigen = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CiudadDestino = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Peso = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    Costo = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Envios", x => x.IdEnvio);
                });

            migrationBuilder.CreateTable(
                name: "Exportaciones",
                columns: table => new
                {
                    IdExportacion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FechaSolicitud = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RutaArchivo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TipoExportacion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exportaciones", x => x.IdExportacion);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Envios_CodigoEnvio",
                table: "Envios",
                column: "CodigoEnvio",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Envios");

            migrationBuilder.DropTable(
                name: "Exportaciones");
        }
    }
}
