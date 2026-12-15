using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DA.Migrations
{
    /// <inheritdoc />
    public partial class RegistroDeUso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RegistrosUso",
                columns: table => new
                {
                    IdRegistro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdReserva = table.Column<int>(type: "int", nullable: false),
                    IdUsuarioRecepcion = table.Column<int>(type: "int", nullable: false),
                    Entrega = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Devolucion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EstadoDevolucion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Observacion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequiereRevision = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrosUso", x => x.IdRegistro);
                    table.CheckConstraint("CK_RegistrosUso_Devolucion", "[Devolucion] IS NULL OR [Devolucion] >= [Entrega]");
                    table.ForeignKey(
                        name: "FK_RegistrosUso_Reservas_IdReserva",
                        column: x => x.IdReserva,
                        principalTable: "Reservas",
                        principalColumn: "IdReserva",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrosUso_Usuarios_IdUsuarioRecepcion",
                        column: x => x.IdUsuarioRecepcion,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosUso_IdReserva",
                table: "RegistrosUso",
                column: "IdReserva",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosUso_IdUsuarioRecepcion",
                table: "RegistrosUso",
                column: "IdUsuarioRecepcion");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosUso_RequiereRevision",
                table: "RegistrosUso",
                column: "RequiereRevision");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrosUso");
        }
    }
}
