using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistente.Migrations
{
    /// <inheritdoc />
    public partial class ClassificarConciliacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE [TransacoesOpenFinance] SET [RequerConciliacao] = 1 WHERE [Estado] = N'PENDING' OR UPPER([Tipo]) = N'TRANSFER';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
