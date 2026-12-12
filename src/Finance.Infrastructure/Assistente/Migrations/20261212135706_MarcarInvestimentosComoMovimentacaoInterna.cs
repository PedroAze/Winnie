using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistente.Migrations
{
    /// <inheritdoc />
    public partial class MarcarInvestimentosComoMovimentacaoInterna : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Investimento",
                table: "TransacoesOpenFinance",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "InvestimentoRecusado",
                table: "TransacoesOpenFinance",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Investimento",
                table: "TransacoesOpenFinance");

            migrationBuilder.DropColumn(
                name: "InvestimentoRecusado",
                table: "TransacoesOpenFinance");
        }
    }
}
