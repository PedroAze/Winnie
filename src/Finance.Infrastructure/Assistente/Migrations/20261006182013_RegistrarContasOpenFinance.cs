using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistente.Migrations
{
    /// <inheritdoc />
    public partial class RegistrarContasOpenFinance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_ConexoesOpenFinance_Id_PessoaId",
                table: "ConexoesOpenFinance",
                columns: new[] { "Id", "PessoaId" });

            migrationBuilder.CreateTable(
                name: "ContasOpenFinance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConexaoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, collation: "Latin1_General_100_BIN2"),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Subtipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Numero = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NomeComercial = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Saldo = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: true),
                    Moeda = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    AtualizadaEm = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContasOpenFinance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContasOpenFinance_ConexoesOpenFinance_ConexaoId_PessoaId",
                        columns: x => new { x.ConexaoId, x.PessoaId },
                        principalTable: "ConexoesOpenFinance",
                        principalColumns: new[] { "Id", "PessoaId" });
                    table.ForeignKey(
                        name: "FK_ContasOpenFinance_Pessoas_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContasOpenFinance_ConexaoId_AccountId",
                table: "ContasOpenFinance",
                columns: new[] { "ConexaoId", "AccountId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContasOpenFinance_ConexaoId_PessoaId",
                table: "ContasOpenFinance",
                columns: new[] { "ConexaoId", "PessoaId" });

            migrationBuilder.CreateIndex(
                name: "IX_ContasOpenFinance_PessoaId",
                table: "ContasOpenFinance",
                column: "PessoaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContasOpenFinance");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ConexoesOpenFinance_Id_PessoaId",
                table: "ConexoesOpenFinance");
        }
    }
}
