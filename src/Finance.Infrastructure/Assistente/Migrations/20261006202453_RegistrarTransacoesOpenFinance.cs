using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistente.Migrations
{
    /// <inheritdoc />
    public partial class RegistrarTransacoesOpenFinance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_ContasOpenFinance_Id_PessoaId",
                table: "ContasOpenFinance",
                columns: new[] { "Id", "PessoaId" });

            migrationBuilder.CreateTable(
                name: "TransacoesOpenFinance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, collation: "Latin1_General_100_BIN2"),
                    Data = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Moeda = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Tipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AtualizadaEm = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransacoesOpenFinance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransacoesOpenFinance_ContasOpenFinance_ContaId_PessoaId",
                        columns: x => new { x.ContaId, x.PessoaId },
                        principalTable: "ContasOpenFinance",
                        principalColumns: new[] { "Id", "PessoaId" });
                    table.ForeignKey(
                        name: "FK_TransacoesOpenFinance_Pessoas_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransacoesOpenFinance_ContaId_PessoaId",
                table: "TransacoesOpenFinance",
                columns: new[] { "ContaId", "PessoaId" });

            migrationBuilder.CreateIndex(
                name: "IX_TransacoesOpenFinance_ContaId_TransactionId",
                table: "TransacoesOpenFinance",
                columns: new[] { "ContaId", "TransactionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransacoesOpenFinance_PessoaId",
                table: "TransacoesOpenFinance",
                column: "PessoaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransacoesOpenFinance");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ContasOpenFinance_Id_PessoaId",
                table: "ContasOpenFinance");
        }
    }
}
