using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistente.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarRevisaoTransacoesOpenFinance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CategoriaPessoal",
                table: "TransacoesOpenFinance",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescricaoPessoal",
                table: "TransacoesOpenFinance",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequerConciliacao",
                table: "TransacoesOpenFinance",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Revisao",
                table: "TransacoesOpenFinance",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoriaPessoal",
                table: "TransacoesOpenFinance");

            migrationBuilder.DropColumn(
                name: "DescricaoPessoal",
                table: "TransacoesOpenFinance");

            migrationBuilder.DropColumn(
                name: "RequerConciliacao",
                table: "TransacoesOpenFinance");

            migrationBuilder.DropColumn(
                name: "Revisao",
                table: "TransacoesOpenFinance");
        }
    }
}
