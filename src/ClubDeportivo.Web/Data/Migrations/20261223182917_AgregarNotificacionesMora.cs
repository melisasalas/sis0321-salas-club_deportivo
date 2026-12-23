using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ClubDeportivo.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarNotificacionesMora : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NotificacionesMora",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SocioId = table.Column<int>(type: "integer", nullable: false),
                    FechaCorte = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaIntento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Destinatario = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CuotasVencidasImpagas = table.Column<int>(type: "integer", nullable: false),
                    CuotasTolerancia = table.Column<int>(type: "integer", nullable: false),
                    Brecha = table.Column<int>(type: "integer", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DetalleError = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificacionesMora", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotificacionesMora_Socios_SocioId",
                        column: x => x.SocioId,
                        principalTable: "Socios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotificacionesMora_SocioId_FechaCorte_Estado",
                table: "NotificacionesMora",
                columns: new[] { "SocioId", "FechaCorte", "Estado" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotificacionesMora");
        }
    }
}
