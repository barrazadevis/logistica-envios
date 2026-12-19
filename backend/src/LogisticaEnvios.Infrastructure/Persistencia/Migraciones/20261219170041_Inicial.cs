using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogisticaEnvios.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ciudades",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Departamento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ciudades", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "Consecutivos",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    UltimoValor = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consecutivos", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "ParametrosNegocio",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParametrosNegocio", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "RangosValorDeclarado",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Hasta = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Porcentaje = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RangosValorDeclarado", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ContrasenaHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Envios",
                columns: table => new
                {
                    NumeroRemesa = table.Column<long>(type: "bigint", nullable: false),
                    FechaVenta = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Remitente_TipoDocumento = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Remitente_NumeroDocumento = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    Remitente_PrimerNombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Remitente_SegundoNombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Remitente_PrimerApellido = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Remitente_SegundoApellido = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Remitente_CiudadCodigo = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: false),
                    Remitente_CiudadNombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Remitente_Direccion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Remitente_Telefono = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Destinatario_TipoDocumento = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Destinatario_NumeroDocumento = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    Destinatario_PrimerNombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Destinatario_SegundoNombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Destinatario_PrimerApellido = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Destinatario_SegundoApellido = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Destinatario_CiudadCodigo = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: false),
                    Destinatario_CiudadNombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Destinatario_Direccion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Destinatario_Telefono = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    LargoM = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    AnchoM = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    AltoM = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    PesoKg = table.Column<decimal>(type: "decimal(8,3)", precision: 8, scale: 3, nullable: false),
                    ValorDeclarado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorBruto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PorcentajeRecargo = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    CargoValorDeclarado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PorcentajeIva = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Iva = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Envios", x => x.NumeroRemesa);
                    table.ForeignKey(
                        name: "FK_Envios_Ciudades_Destinatario_CiudadCodigo",
                        column: x => x.Destinatario_CiudadCodigo,
                        principalTable: "Ciudades",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Envios_Ciudades_Remitente_CiudadCodigo",
                        column: x => x.Remitente_CiudadCodigo,
                        principalTable: "Ciudades",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Envios_Destinatario_CiudadCodigo",
                table: "Envios",
                column: "Destinatario_CiudadCodigo");

            migrationBuilder.CreateIndex(
                name: "IX_Envios_Remitente_CiudadCodigo",
                table: "Envios",
                column: "Remitente_CiudadCodigo");

            migrationBuilder.CreateIndex(
                name: "IX_RangosValorDeclarado_Hasta",
                table: "RangosValorDeclarado",
                column: "Hasta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_NombreUsuario",
                table: "Usuarios",
                column: "NombreUsuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consecutivos");

            migrationBuilder.DropTable(
                name: "Envios");

            migrationBuilder.DropTable(
                name: "ParametrosNegocio");

            migrationBuilder.DropTable(
                name: "RangosValorDeclarado");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Ciudades");
        }
    }
}
