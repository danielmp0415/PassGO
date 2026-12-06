using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Integracion.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMPLEADO",
                columns: table => new
                {
                    EMP_NUM = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EMP_NOMBRE = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    EMP_APELLIDO = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    EMP_USUARIO = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    EMP_CLAVE = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    EMP_CEDULA = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    EMP_FECHA_INGRESO = table.Column<DateOnly>(type: "date", nullable: true),
                    EMP_SEXO = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: true),
                    EMP_ROL = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__EMPLEADO__2D5BB15A248BD7EA", x => x.EMP_NUM);
                });

            migrationBuilder.CreateTable(
                name: "USUARIO",
                columns: table => new
                {
                    USU_NUM = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    USU_NOMBRE = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    USU_APELLIDO = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    USU_CEDULA = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    USU_CLAVE = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    USU_SEXO = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__USUARIO__BD23095827045E6B", x => x.USU_NUM);
                });

            migrationBuilder.CreateTable(
                name: "SOLICITUD",
                columns: table => new
                {
                    SOL_NUMERO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SOL_CEDULA = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    SOL_CORREO = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    SOL_TELEFONO = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    SOL_OFICINA = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    SOL_RAZON = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    SOL_NOMBRE = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    SOL_APELLIDO = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    SOL_DIRECCION = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    SOL_FECHA_NACIMIENTO = table.Column<DateOnly>(type: "date", nullable: true),
                    SOL_LUGAR_NACIMIENTO = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    SOL_PAIS_NACIMIENTO = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    SOL_SEXO = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: true),
                    SOL_TIPO = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    SOL_FOTO = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    SOL_ACTA_NAC = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    SOL_FOTO_CEDULA = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    SOL_MOTIVO_RENOVACION = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    SOL_ESTADO = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    USU_NUM = table.Column<int>(type: "int", nullable: true),
                    EMP_NUM = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__SOLICITU__27CF0756C49DD43E", x => x.SOL_NUMERO);
                    table.ForeignKey(
                        name: "FK__SOLICITUD__EMP_N__29572725",
                        column: x => x.EMP_NUM,
                        principalTable: "EMPLEADO",
                        principalColumn: "EMP_NUM");
                    table.ForeignKey(
                        name: "FK__SOLICITUD__USU_N__286302EC",
                        column: x => x.USU_NUM,
                        principalTable: "USUARIO",
                        principalColumn: "USU_NUM");
                });

            migrationBuilder.CreateTable(
                name: "DATOS_TUTOR",
                columns: table => new
                {
                    TUT_NUMERO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SOL_NUMERO = table.Column<int>(type: "int", nullable: true),
                    TUT_NOMBRE = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    TUT_APELLIDO = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    TUT_DIRECCION = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    TUT_FECHA_NACIMIENTO = table.Column<DateOnly>(type: "date", nullable: true),
                    TUT_PAIS_NACIMIENTO = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    TUT_CARTA_AUTORIZACION = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DATOS_TU__0C551CE7D3A9D76F", x => x.TUT_NUMERO);
                    table.ForeignKey(
                        name: "FK__DATOS_TUT__SOL_N__2C3393D0",
                        column: x => x.SOL_NUMERO,
                        principalTable: "SOLICITUD",
                        principalColumn: "SOL_NUMERO");
                });

            migrationBuilder.CreateTable(
                name: "PASAPORTE",
                columns: table => new
                {
                    PAS_NUMERO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SOL_NUMERO = table.Column<int>(type: "int", nullable: true),
                    USU_NUM = table.Column<int>(type: "int", nullable: true),
                    PAS_CODIGO_PAIS = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    PAS_NACIONALIDAD = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    PAS_FECHA_EXPEDICION = table.Column<DateOnly>(type: "date", nullable: true),
                    PAS_FECHA_EXPIRACION = table.Column<DateOnly>(type: "date", nullable: true),
                    PAS_FIRMA = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    PAS_ESTADO = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PASAPORT__D54C6098D0A9ED85", x => x.PAS_NUMERO);
                    table.ForeignKey(
                        name: "FK__PASAPORTE__SOL_N__2F10007B",
                        column: x => x.SOL_NUMERO,
                        principalTable: "SOLICITUD",
                        principalColumn: "SOL_NUMERO");
                    table.ForeignKey(
                        name: "FK__PASAPORTE__USU_N__300424B4",
                        column: x => x.USU_NUM,
                        principalTable: "USUARIO",
                        principalColumn: "USU_NUM");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DATOS_TUTOR_SOL_NUMERO",
                table: "DATOS_TUTOR",
                column: "SOL_NUMERO");

            migrationBuilder.CreateIndex(
                name: "IX_PASAPORTE_SOL_NUMERO",
                table: "PASAPORTE",
                column: "SOL_NUMERO");

            migrationBuilder.CreateIndex(
                name: "IX_PASAPORTE_USU_NUM",
                table: "PASAPORTE",
                column: "USU_NUM");

            migrationBuilder.CreateIndex(
                name: "IX_SOLICITUD_EMP_NUM",
                table: "SOLICITUD",
                column: "EMP_NUM");

            migrationBuilder.CreateIndex(
                name: "IX_SOLICITUD_USU_NUM",
                table: "SOLICITUD",
                column: "USU_NUM");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DATOS_TUTOR");

            migrationBuilder.DropTable(
                name: "PASAPORTE");

            migrationBuilder.DropTable(
                name: "SOLICITUD");

            migrationBuilder.DropTable(
                name: "EMPLEADO");

            migrationBuilder.DropTable(
                name: "USUARIO");
        }
    }
}
