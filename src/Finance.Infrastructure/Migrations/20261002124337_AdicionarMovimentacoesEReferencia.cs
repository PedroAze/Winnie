using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarMovimentacoesEReferencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Janela sem escritores antigos: preencher antes de tornar obrigatório.
            migrationBuilder.Sql("""
                ALTER TABLE dbo.Contas ADD HistoricoParcial bit NULL, InicioAcompanhamento datetimeoffset(7) NULL,
                    SaldoReferenciaInteiro decimal(29,0) NULL, SaldoReferenciaCentavos tinyint NULL, UltimaSequencia bigint NULL;
                """);
            migrationBuilder.Sql("""
                DECLARE @inicio datetimeoffset(7) = TODATETIMEOFFSET(SYSUTCDATETIME(), '+00:00');
                UPDATE dbo.Contas SET HistoricoParcial=1, InicioAcompanhamento=@inicio,
                    SaldoReferenciaInteiro=SaldoInteiro, SaldoReferenciaCentavos=SaldoCentavos, UltimaSequencia=0;
                ALTER TABLE dbo.Contas ALTER COLUMN HistoricoParcial bit NOT NULL;
                ALTER TABLE dbo.Contas ALTER COLUMN InicioAcompanhamento datetimeoffset(7) NOT NULL;
                ALTER TABLE dbo.Contas ALTER COLUMN SaldoReferenciaInteiro decimal(29,0) NOT NULL;
                ALTER TABLE dbo.Contas ALTER COLUMN SaldoReferenciaCentavos tinyint NOT NULL;
                ALTER TABLE dbo.Contas ALTER COLUMN UltimaSequencia bigint NOT NULL;
                """);
            migrationBuilder.CreateTable(
                name: "Movimentacoes",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sequencia = table.Column<long>(type: "bigint", nullable: false),
                    Tipo = table.Column<byte>(type: "tinyint", nullable: false),
                    ValorInteiro = table.Column<decimal>(type: "decimal(29,0)", precision: 29, scale: 0, nullable: false),
                    ValorCentavos = table.Column<byte>(type: "tinyint", nullable: false),
                    SaldoResultanteInteiro = table.Column<decimal>(type: "decimal(29,0)", precision: 29, scale: 0, nullable: false),
                    SaldoResultanteCentavos = table.Column<byte>(type: "tinyint", nullable: false),
                    OcorridaEm = table.Column<DateTimeOffset>(type: "datetimeoffset(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movimentacoes", x => x.Id);
                    table.CheckConstraint("CK_Movimentacoes_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'");
                    table.CheckConstraint("CK_Movimentacoes_SaldoResultante", "[SaldoResultanteInteiro] >= 0 AND [SaldoResultanteInteiro] <= 79228162514264337593543950335 AND [SaldoResultanteCentavos] <= 99 AND ([SaldoResultanteInteiro] < 79228162514264337593543950335 OR [SaldoResultanteCentavos] = 0)");
                    table.CheckConstraint("CK_Movimentacoes_Sequencia", "[Sequencia] > 0");
                    table.CheckConstraint("CK_Movimentacoes_Tipo", "[Tipo] IN (1,2)");
                    table.CheckConstraint("CK_Movimentacoes_Valor", "[ValorInteiro] >= 0 AND [ValorInteiro] <= 79228162514264337593543950335 AND [ValorCentavos] <= 99 AND ([ValorInteiro] < 79228162514264337593543950335 OR [ValorCentavos] = 0)");
                    table.CheckConstraint("CK_Movimentacoes_ValorPositivo", "[ValorInteiro] > 0 OR [ValorCentavos] > 0");
                    table.ForeignKey(
                        name: "FK_Movimentacoes_Contas_ContaId",
                        column: x => x.ContaId,
                        principalSchema: "dbo",
                        principalTable: "Contas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Contas_Referencia",
                schema: "dbo",
                table: "Contas",
                sql: "[SaldoReferenciaInteiro] >= 0 AND [SaldoReferenciaInteiro] <= 79228162514264337593543950335 AND [SaldoReferenciaCentavos] <= 99 AND ([SaldoReferenciaInteiro] < 79228162514264337593543950335 OR [SaldoReferenciaCentavos] = 0)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Contas_Sequencia",
                schema: "dbo",
                table: "Contas",
                sql: "[UltimaSequencia] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_Movimentacoes_ContaId_Sequencia",
                schema: "dbo",
                table: "Movimentacoes",
                columns: new[] { "ContaId", "Sequencia" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Movimentacoes",
                schema: "dbo");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Contas_Referencia",
                schema: "dbo",
                table: "Contas");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Contas_Sequencia",
                schema: "dbo",
                table: "Contas");

            migrationBuilder.DropColumn(
                name: "HistoricoParcial",
                schema: "dbo",
                table: "Contas");

            migrationBuilder.DropColumn(
                name: "InicioAcompanhamento",
                schema: "dbo",
                table: "Contas");

            migrationBuilder.DropColumn(
                name: "SaldoReferenciaCentavos",
                schema: "dbo",
                table: "Contas");

            migrationBuilder.DropColumn(
                name: "SaldoReferenciaInteiro",
                schema: "dbo",
                table: "Contas");

            migrationBuilder.DropColumn(
                name: "UltimaSequencia",
                schema: "dbo",
                table: "Contas");
        }
    }
}
