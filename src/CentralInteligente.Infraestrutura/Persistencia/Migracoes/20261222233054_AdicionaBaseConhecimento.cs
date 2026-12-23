using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CentralInteligente.Infraestrutura.Persistencia.Migracoes
{
    /// <inheritdoc />
    public partial class AdicionaBaseConhecimento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "artigos_conhecimento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Conteudo = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                    Categoria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEmUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    AtualizadoEmUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    EmpresaId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_artigos_conhecimento", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_artigos_conhecimento_EmpresaId_Ativo",
                table: "artigos_conhecimento",
                columns: new[] { "EmpresaId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "IX_artigos_conhecimento_EmpresaId_Categoria",
                table: "artigos_conhecimento",
                columns: new[] { "EmpresaId", "Categoria" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "artigos_conhecimento");
        }
    }
}
