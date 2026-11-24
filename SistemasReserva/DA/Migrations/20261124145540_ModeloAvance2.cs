using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DA.Migrations
{
    /// <inheritdoc />
    public partial class ModeloAvance2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Rol_IdRol",
                table: "Usuarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Rol",
                table: "Rol");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Recurso",
                table: "Recurso");

            migrationBuilder.RenameTable(
                name: "Rol",
                newName: "Roles");

            migrationBuilder.RenameTable(
                name: "Recurso",
                newName: "Recursos");

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Usuarios",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Usuarios",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Activo",
                table: "Usuarios",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Roles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Ubicacion",
                table: "Recursos",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Recursos",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Recursos",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                table: "Recursos",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "Activo",
                table: "Recursos",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Roles",
                table: "Roles",
                column: "IdRol");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Recursos",
                table: "Recursos",
                column: "IdRecurso");

            migrationBuilder.CreateTable(
                name: "Bloqueos",
                columns: table => new
                {
                    IdBloqueo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRecurso = table.Column<int>(type: "int", nullable: false),
                    Inicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Fin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bloqueos", x => x.IdBloqueo);
                    table.CheckConstraint("CK_Bloqueos_Rango", "[Fin] > [Inicio]");
                    table.ForeignKey(
                        name: "FK_Bloqueos_Recursos_IdRecurso",
                        column: x => x.IdRecurso,
                        principalTable: "Recursos",
                        principalColumn: "IdRecurso",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Caracteristicas",
                columns: table => new
                {
                    IdCaracteristica = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Caracteristicas", x => x.IdCaracteristica);
                });

            migrationBuilder.CreateTable(
                name: "HorariosRecurso",
                columns: table => new
                {
                    IdHorario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRecurso = table.Column<int>(type: "int", nullable: false),
                    DiaSemana = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    HoraApertura = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraCierre = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HorariosRecurso", x => x.IdHorario);
                    table.CheckConstraint("CK_HorariosRecurso_Rango", "[HoraCierre] > [HoraApertura]");
                    table.ForeignKey(
                        name: "FK_HorariosRecurso_Recursos_IdRecurso",
                        column: x => x.IdRecurso,
                        principalTable: "Recursos",
                        principalColumn: "IdRecurso",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecursoAprobadores",
                columns: table => new
                {
                    IdRecurso = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecursoAprobadores", x => new { x.IdRecurso, x.IdUsuario });
                    table.ForeignKey(
                        name: "FK_RecursoAprobadores_Recursos_IdRecurso",
                        column: x => x.IdRecurso,
                        principalTable: "Recursos",
                        principalColumn: "IdRecurso",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecursoAprobadores_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RecursoCaracteristicas",
                columns: table => new
                {
                    IdRecurso = table.Column<int>(type: "int", nullable: false),
                    IdCaracteristica = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecursoCaracteristicas", x => new { x.IdRecurso, x.IdCaracteristica });
                    table.CheckConstraint("CK_RecursoCaracteristicas_Cantidad", "[Cantidad] > 0");
                    table.ForeignKey(
                        name: "FK_RecursoCaracteristicas_Caracteristicas_IdCaracteristica",
                        column: x => x.IdCaracteristica,
                        principalTable: "Caracteristicas",
                        principalColumn: "IdCaracteristica",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecursoCaracteristicas_Recursos_IdRecurso",
                        column: x => x.IdRecurso,
                        principalTable: "Recursos",
                        principalColumn: "IdRecurso",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Caracteristicas",
                columns: new[] { "IdCaracteristica", "Nombre" },
                values: new object[,]
                {
                    { 1, "Proyector" },
                    { 2, "Aire acondicionado" },
                    { 3, "Pizarra" },
                    { 4, "Computadora" },
                    { 5, "Sistema de sonido" },
                    { 6, "Videoconferencia" }
                });

            migrationBuilder.InsertData(
                table: "Recursos",
                columns: new[] { "IdRecurso", "Activo", "Capacidad", "Codigo", "Nombre", "RequiereAprobacion", "Tipo", "Ubicacion" },
                values: new object[,]
                {
                    { 1, true, 8, "SALA-101", "Sala de estudio 101", false, "Sala", "Biblioteca, piso 1" },
                    { 2, true, 12, "SALA-205", "Sala de reuniones 205", false, "Sala", "Edificio A, piso 2" },
                    { 3, true, 120, "AUD-001", "Auditorio principal", true, "Sala", "Edificio central" },
                    { 4, true, 30, "LAB-INF1", "Laboratorio de informática 1", true, "Laboratorio", "Edificio B, piso 1" },
                    { 5, true, 24, "LAB-QUI1", "Laboratorio de química", false, "Laboratorio", "Edificio C, piso 1" },
                    { 6, true, 1, "AV-PROY01", "Proyector portátil 01", false, "EquipoAudiovisual", "Préstamos audiovisuales" },
                    { 7, true, 1, "AV-CAM01", "Cámara de video 4K", true, "EquipoAudiovisual", "Préstamos audiovisuales" },
                    { 8, true, 1, "AV-PARL01", "Kit de parlantes", false, "EquipoAudiovisual", "Préstamos audiovisuales" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "IdRol", "Nombre" },
                values: new object[,]
                {
                    { 1, "Administrador" },
                    { 2, "Aprobador" },
                    { 3, "Usuario" },
                    { 4, "Recepcion" }
                });

            migrationBuilder.InsertData(
                table: "Bloqueos",
                columns: new[] { "IdBloqueo", "Fin", "IdRecurso", "Inicio", "Motivo" },
                values: new object[] { 1, new DateTime(2026, 12, 7, 13, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2026, 12, 7, 7, 0, 0, 0, DateTimeKind.Unspecified), "Mantenimiento preventivo de equipos" });

            migrationBuilder.InsertData(
                table: "HorariosRecurso",
                columns: new[] { "IdHorario", "DiaSemana", "HoraApertura", "HoraCierre", "IdRecurso" },
                values: new object[,]
                {
                    { 1, "Monday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 1 },
                    { 2, "Tuesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 1 },
                    { 3, "Wednesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 1 },
                    { 4, "Thursday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 1 },
                    { 5, "Friday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 1 },
                    { 6, "Saturday", new TimeOnly(8, 0, 0), new TimeOnly(12, 0, 0), 1 },
                    { 7, "Monday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 2 },
                    { 8, "Tuesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 2 },
                    { 9, "Wednesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 2 },
                    { 10, "Thursday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 2 },
                    { 11, "Friday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 2 },
                    { 12, "Saturday", new TimeOnly(8, 0, 0), new TimeOnly(12, 0, 0), 2 },
                    { 13, "Monday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 3 },
                    { 14, "Tuesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 3 },
                    { 15, "Wednesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 3 },
                    { 16, "Thursday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 3 },
                    { 17, "Friday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 3 },
                    { 18, "Saturday", new TimeOnly(8, 0, 0), new TimeOnly(12, 0, 0), 3 },
                    { 19, "Monday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 4 },
                    { 20, "Tuesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 4 },
                    { 21, "Wednesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 4 },
                    { 22, "Thursday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 4 },
                    { 23, "Friday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 4 },
                    { 24, "Saturday", new TimeOnly(8, 0, 0), new TimeOnly(12, 0, 0), 4 },
                    { 25, "Monday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 5 },
                    { 26, "Tuesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 5 },
                    { 27, "Wednesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 5 },
                    { 28, "Thursday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 5 },
                    { 29, "Friday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 5 },
                    { 30, "Saturday", new TimeOnly(8, 0, 0), new TimeOnly(12, 0, 0), 5 },
                    { 31, "Monday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 6 },
                    { 32, "Tuesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 6 },
                    { 33, "Wednesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 6 },
                    { 34, "Thursday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 6 },
                    { 35, "Friday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 6 },
                    { 36, "Saturday", new TimeOnly(8, 0, 0), new TimeOnly(12, 0, 0), 6 },
                    { 37, "Monday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 7 },
                    { 38, "Tuesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 7 },
                    { 39, "Wednesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 7 },
                    { 40, "Thursday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 7 },
                    { 41, "Friday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 7 },
                    { 42, "Saturday", new TimeOnly(8, 0, 0), new TimeOnly(12, 0, 0), 7 },
                    { 43, "Monday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 8 },
                    { 44, "Tuesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 8 },
                    { 45, "Wednesday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 8 },
                    { 46, "Thursday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 8 },
                    { 47, "Friday", new TimeOnly(7, 0, 0), new TimeOnly(21, 0, 0), 8 },
                    { 48, "Saturday", new TimeOnly(8, 0, 0), new TimeOnly(12, 0, 0), 8 }
                });

            migrationBuilder.InsertData(
                table: "RecursoCaracteristicas",
                columns: new[] { "IdCaracteristica", "IdRecurso", "Cantidad" },
                values: new object[,]
                {
                    { 3, 1, 1 },
                    { 1, 2, 1 },
                    { 6, 2, 1 },
                    { 1, 3, 2 },
                    { 2, 3, 4 },
                    { 5, 3, 1 },
                    { 1, 4, 1 },
                    { 4, 4, 30 },
                    { 3, 5, 2 }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "IdUsuario", "Activo", "Correo", "IdRol", "Identificacion", "Nombre", "PasswordHash" },
                values: new object[,]
                {
                    { 1, true, "admin@reservas.test", 1, "100000001", "Administrador de Prueba", "AQAAAAIAAYagAAAAECx17gXzcVQZMarp3eitqyUlcv1iWODG5GlssZaULFf9sGebON8hxLb6suI+z62Q5Q==" },
                    { 2, true, "aprobador@reservas.test", 2, "100000002", "Aprobador de Prueba", "AQAAAAIAAYagAAAAECx17gXzcVQZMarp3eitqyUlcv1iWODG5GlssZaULFf9sGebON8hxLb6suI+z62Q5Q==" },
                    { 3, true, "usuario@reservas.test", 3, "100000003", "Usuario de Prueba", "AQAAAAIAAYagAAAAECx17gXzcVQZMarp3eitqyUlcv1iWODG5GlssZaULFf9sGebON8hxLb6suI+z62Q5Q==" },
                    { 4, true, "recepcion@reservas.test", 4, "100000004", "Recepción de Prueba", "AQAAAAIAAYagAAAAECx17gXzcVQZMarp3eitqyUlcv1iWODG5GlssZaULFf9sGebON8hxLb6suI+z62Q5Q==" }
                });

            migrationBuilder.InsertData(
                table: "RecursoAprobadores",
                columns: new[] { "IdRecurso", "IdUsuario" },
                values: new object[,]
                {
                    { 3, 2 },
                    { 4, 2 },
                    { 7, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Identificacion",
                table: "Usuarios",
                column: "Identificacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Nombre",
                table: "Roles",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recursos_Codigo",
                table: "Recursos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bloqueos_IdRecurso_Inicio_Fin",
                table: "Bloqueos",
                columns: new[] { "IdRecurso", "Inicio", "Fin" });

            migrationBuilder.CreateIndex(
                name: "IX_Caracteristicas_Nombre",
                table: "Caracteristicas",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HorariosRecurso_IdRecurso_DiaSemana",
                table: "HorariosRecurso",
                columns: new[] { "IdRecurso", "DiaSemana" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecursoAprobadores_IdUsuario",
                table: "RecursoAprobadores",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_RecursoCaracteristicas_IdCaracteristica",
                table: "RecursoCaracteristicas",
                column: "IdCaracteristica");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Roles_IdRol",
                table: "Usuarios",
                column: "IdRol",
                principalTable: "Roles",
                principalColumn: "IdRol",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Roles_IdRol",
                table: "Usuarios");

            migrationBuilder.DropTable(
                name: "Bloqueos");

            migrationBuilder.DropTable(
                name: "HorariosRecurso");

            migrationBuilder.DropTable(
                name: "RecursoAprobadores");

            migrationBuilder.DropTable(
                name: "RecursoCaracteristicas");

            migrationBuilder.DropTable(
                name: "Caracteristicas");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Identificacion",
                table: "Usuarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Roles",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Roles_Nombre",
                table: "Roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Recursos",
                table: "Recursos");

            migrationBuilder.DropIndex(
                name: "IX_Recursos_Codigo",
                table: "Recursos");

            migrationBuilder.DeleteData(
                table: "Recursos",
                keyColumn: "IdRecurso",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Recursos",
                keyColumn: "IdRecurso",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Recursos",
                keyColumn: "IdRecurso",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Recursos",
                keyColumn: "IdRecurso",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Recursos",
                keyColumn: "IdRecurso",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Recursos",
                keyColumn: "IdRecurso",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Recursos",
                keyColumn: "IdRecurso",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Recursos",
                keyColumn: "IdRecurso",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "IdRol",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "IdRol",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "IdRol",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "IdRol",
                keyValue: 4);

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "Rol");

            migrationBuilder.RenameTable(
                name: "Recursos",
                newName: "Recurso");

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Usuarios",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<bool>(
                name: "Activo",
                table: "Usuarios",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Rol",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Ubicacion",
                table: "Recurso",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Recurso",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Recurso",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                table: "Recurso",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<bool>(
                name: "Activo",
                table: "Recurso",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Rol",
                table: "Rol",
                column: "IdRol");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Recurso",
                table: "Recurso",
                column: "IdRecurso");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Rol_IdRol",
                table: "Usuarios",
                column: "IdRol",
                principalTable: "Rol",
                principalColumn: "IdRol",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
