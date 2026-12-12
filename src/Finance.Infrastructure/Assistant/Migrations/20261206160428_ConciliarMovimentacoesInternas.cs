using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistente.Migrations
{
    /// <inheritdoc />
    public partial class ConciliarMovimentacoesInternas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ContrapartidaId",
                table: "TransacoesOpenFinance",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ContrapartidaRecusada",
                table: "TransacoesOpenFinance",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorEfetivo",
                table: "TransacoesOpenFinance",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            // Preenche as transações já importadas com a mesma regra de
            // TransacaoOpenFinance.CalcularValorEfetivo (DEBIT sai, CREDIT entra, senão o sinal).
            migrationBuilder.Sql("""
                UPDATE "TransacoesOpenFinance"
                SET "ValorEfetivo" = CASE UPPER("Tipo")
                    WHEN 'DEBIT' THEN -ABS("Valor")
                    WHEN 'CREDIT' THEN ABS("Valor")
                    ELSE "Valor"
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContrapartidaId",
                table: "TransacoesOpenFinance");

            migrationBuilder.DropColumn(
                name: "ContrapartidaRecusada",
                table: "TransacoesOpenFinance");

            migrationBuilder.DropColumn(
                name: "ValorEfetivo",
                table: "TransacoesOpenFinance");
        }
    }
}
