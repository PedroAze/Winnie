using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistente.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarRegrasCategoriaEstabelecimento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstabelecimentosCnpj",
                columns: table => new
                {
                    Cnpj = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: false),
                    NomeFantasia = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RazaoSocial = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Cnae = table.Column<int>(type: "int", nullable: true),
                    Atividade = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ConsultadoEm = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstabelecimentosCnpj", x => x.Cnpj);
                });

            migrationBuilder.CreateTable(
                name: "RegrasCategoriaEstabelecimento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChaveEstabelecimento = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegrasCategoriaEstabelecimento", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegrasCategoriaEstabelecimento_PessoaId_ChaveEstabelecimento",
                table: "RegrasCategoriaEstabelecimento",
                columns: new[] { "PessoaId", "ChaveEstabelecimento" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EstabelecimentosCnpj");

            migrationBuilder.DropTable(
                name: "RegrasCategoriaEstabelecimento");
        }
    }
}
