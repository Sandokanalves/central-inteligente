using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CentralInteligente.Infraestrutura.Persistencia.Migracoes
{
    /// <inheritdoc />
    public partial class AdicionaSlaChamados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PrazoPrimeiraRespostaUtc",
                table: "chamados",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PrazoResolucaoUtc",
                table: "chamados",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PrimeiroAtendimentoEmUtc",
                table: "chamados",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_chamados_EmpresaId_PrazoResolucaoUtc",
                table: "chamados",
                columns: new[] { "EmpresaId", "PrazoResolucaoUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_chamados_EmpresaId_PrazoResolucaoUtc",
                table: "chamados");

            migrationBuilder.DropColumn(
                name: "PrazoPrimeiraRespostaUtc",
                table: "chamados");

            migrationBuilder.DropColumn(
                name: "PrazoResolucaoUtc",
                table: "chamados");

            migrationBuilder.DropColumn(
                name: "PrimeiroAtendimentoEmUtc",
                table: "chamados");
        }
    }
}
