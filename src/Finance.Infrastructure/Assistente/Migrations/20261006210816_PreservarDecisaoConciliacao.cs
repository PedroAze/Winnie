using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistente.Migrations
{
    /// <inheritdoc />
    public partial class PreservarDecisaoConciliacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ConciliacaoDefinidaPelaPessoa",
                table: "TransacoesOpenFinance",
                type: "bit",
                nullable: false,
                defaultValue: false);
            // A migration legada tem ID anterior à criação da tabela. Executar a
            // transformação aqui garante a ordem em instalações novas/atualizações.
            migrationBuilder.Sql(
                """
                UPDATE [TransacoesOpenFinance]
                SET [ConciliacaoDefinidaPelaPessoa] = 1,
                    [RequerConciliacao] = CASE WHEN LOWER([Revisao]) = N'requer_conciliacao' THEN 1 ELSE 0 END
                WHERE LOWER([Revisao]) <> N'pendente';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConciliacaoDefinidaPelaPessoa",
                table: "TransacoesOpenFinance");
        }
    }
}
