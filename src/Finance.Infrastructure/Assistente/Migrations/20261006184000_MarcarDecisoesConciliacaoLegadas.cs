using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistente.Migrations
{
    /// <inheritdoc />
    public partial class MarcarDecisoesConciliacaoLegadas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH(N'TransacoesOpenFinance', N'ConciliacaoDefinidaPelaPessoa') IS NOT NULL
                EXEC(N'UPDATE [TransacoesOpenFinance]
                SET [ConciliacaoDefinidaPelaPessoa] = 1,
                    [RequerConciliacao] = CASE
                        WHEN LOWER([Revisao]) = N''requer_conciliacao'' THEN 1
                        ELSE 0
                    END
                WHERE LOWER([Revisao]) <> N''pendente'';');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH(N'TransacoesOpenFinance', N'ConciliacaoDefinidaPelaPessoa') IS NOT NULL
                EXEC(N'UPDATE [TransacoesOpenFinance]
                SET [ConciliacaoDefinidaPelaPessoa] = 0
                WHERE LOWER([Revisao]) <> N''pendente'';');
                """);
        }
    }
}
