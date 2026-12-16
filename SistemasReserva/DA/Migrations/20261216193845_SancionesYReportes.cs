using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DA.Migrations
{
    /// <inheritdoc />
    public partial class SancionesYReportes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Sanciones",
                columns: table => new
                {
                    IdSancion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdSancionado = table.Column<int>(type: "int", nullable: false),
                    IdSancionador = table.Column<int>(type: "int", nullable: true),
                    IdRegistro = table.Column<int>(type: "int", nullable: true),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    IdUsuarioLevanto = table.Column<int>(type: "int", nullable: true),
                    FechaLevantada = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sanciones", x => x.IdSancion);
                    table.CheckConstraint("CK_Sanciones_Rango", "[FechaFin] > [FechaInicio]");
                    table.ForeignKey(
                        name: "FK_Sanciones_RegistrosUso_IdRegistro",
                        column: x => x.IdRegistro,
                        principalTable: "RegistrosUso",
                        principalColumn: "IdRegistro",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sanciones_Usuarios_IdSancionado",
                        column: x => x.IdSancionado,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sanciones_Usuarios_IdSancionador",
                        column: x => x.IdSancionador,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sanciones_Usuarios_IdUsuarioLevanto",
                        column: x => x.IdUsuarioLevanto,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sanciones_IdRegistro",
                table: "Sanciones",
                column: "IdRegistro",
                unique: true,
                filter: "[IdRegistro] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Sanciones_IdSancionado_Activo",
                table: "Sanciones",
                columns: new[] { "IdSancionado", "Activo" });

            migrationBuilder.CreateIndex(
                name: "IX_Sanciones_IdSancionador",
                table: "Sanciones",
                column: "IdSancionador");

            migrationBuilder.CreateIndex(
                name: "IX_Sanciones_IdUsuarioLevanto",
                table: "Sanciones",
                column: "IdUsuarioLevanto");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.sp_ReporteOcupacionPorPeriodo
    @Desde datetime2 = NULL,
    @Hasta datetime2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        rec.Codigo,
        rec.Nombre,
        rec.Tipo,
        COUNT(res.IdReserva) AS TotalReservas,
        ISNULL(SUM(CASE WHEN res.Estado = N'Completada' THEN 1 ELSE 0 END), 0) AS Completadas,
        ISNULL(SUM(CASE WHEN res.Estado = N'NoShow' THEN 1 ELSE 0 END), 0) AS NoShow,
        CAST(ISNULL(SUM(DATEDIFF(MINUTE, res.FechaInicio, res.FechaFin)), 0) / 60.0 AS decimal(10, 2)) AS HorasReservadas
    FROM dbo.Recursos rec
    INNER JOIN dbo.Reservas res ON res.IdRecurso = rec.IdRecurso
    WHERE (@Desde IS NULL OR res.FechaInicio >= @Desde)
      AND (@Hasta IS NULL OR res.FechaInicio < @Hasta)
    GROUP BY rec.Codigo, rec.Nombre, rec.Tipo
    ORDER BY TotalReservas DESC, rec.Codigo ASC;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_ReporteOcupacionPorPeriodo;");

            migrationBuilder.DropTable(
                name: "Sanciones");
        }
    }
}
