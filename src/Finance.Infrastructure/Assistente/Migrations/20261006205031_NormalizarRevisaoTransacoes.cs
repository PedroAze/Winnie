using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistente.Migrations
{
    /// <inheritdoc />
    public partial class NormalizarRevisaoTransacoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE [TransacoesOpenFinance] SET [Revisao] = N'pendente' WHERE [Revisao] IS NULL OR [Revisao] = N'';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
