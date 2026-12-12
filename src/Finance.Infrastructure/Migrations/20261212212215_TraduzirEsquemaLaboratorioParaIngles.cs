using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Migrations
{
    /// <summary>
    /// Renames the lab tables, columns and constraints to English without touching the data.
    /// </summary>
    /// <remarks>
    /// Written by hand: EF scaffolds a table plus column rename as DropTable/CreateTable, which
    /// would delete every account. The check constraints and the foreign key are dropped and
    /// recreated because their names and SQL text change; that only touches metadata.
    /// </remarks>
    public partial class TraduzirEsquemaLaboratorioParaIngles : Migration
    {
        private const string Schema = "dbo";
        private const string MaxWhole = "79228162514264337593543950335";

        private static readonly (string Old, string New)[] AccountColumns =
        [
            ("Titular", "Holder"),
            ("SaldoInteiro", "BalanceWhole"),
            ("SaldoCentavos", "BalanceCents"),
            ("Versao", "Version"),
            ("SaldoReferenciaInteiro", "ReferenceBalanceWhole"),
            ("SaldoReferenciaCentavos", "ReferenceBalanceCents"),
            ("InicioAcompanhamento", "TrackingStartedAt"),
            ("HistoricoParcial", "PartialHistory"),
            ("UltimaSequencia", "LastSequence"),
        ];

        private static readonly (string Old, string New)[] MovementColumns =
        [
            ("ContaId", "AccountId"),
            ("Sequencia", "Sequence"),
            ("Tipo", "Type"),
            ("ValorInteiro", "AmountWhole"),
            ("ValorCentavos", "AmountCents"),
            ("SaldoResultanteInteiro", "ResultingBalanceWhole"),
            ("SaldoResultanteCentavos", "ResultingBalanceCents"),
            ("OcorridaEm", "OccurredAt"),
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey("FK_Movimentacoes_Contas_ContaId", "Movimentacoes", Schema);
            DropChecks(migrationBuilder, "Contas", OldAccountChecks());
            DropChecks(migrationBuilder, "Movimentacoes", OldMovementChecks());

            migrationBuilder.RenameTable("Contas", Schema, "Accounts", Schema);
            migrationBuilder.RenameTable("Movimentacoes", Schema, "Movements", Schema);
            foreach (var (old, @new) in AccountColumns)
                migrationBuilder.RenameColumn(old, "Accounts", @new, Schema);
            foreach (var (old, @new) in MovementColumns)
                migrationBuilder.RenameColumn(old, "Movements", @new, Schema);

            RenameObject(migrationBuilder, "PK_Contas", "PK_Accounts");
            RenameObject(migrationBuilder, "PK_Movimentacoes", "PK_Movements");
            migrationBuilder.RenameIndex("IX_Movimentacoes_ContaId_Sequencia", "IX_Movements_AccountId_Sequence", "Movements", Schema);

            migrationBuilder.AddForeignKey("FK_Movements_Accounts_AccountId", "Movements", "AccountId", "Accounts",
                Schema, Schema, "Id", onDelete: ReferentialAction.Restrict);
            AddChecks(migrationBuilder, "Accounts", NewAccountChecks());
            AddChecks(migrationBuilder, "Movements", NewMovementChecks());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey("FK_Movements_Accounts_AccountId", "Movements", Schema);
            DropChecks(migrationBuilder, "Accounts", NewAccountChecks());
            DropChecks(migrationBuilder, "Movements", NewMovementChecks());

            RenameObject(migrationBuilder, "PK_Accounts", "PK_Contas");
            RenameObject(migrationBuilder, "PK_Movements", "PK_Movimentacoes");
            migrationBuilder.RenameIndex("IX_Movements_AccountId_Sequence", "IX_Movimentacoes_ContaId_Sequencia", "Movements", Schema);

            foreach (var (old, @new) in AccountColumns)
                migrationBuilder.RenameColumn(@new, "Accounts", old, Schema);
            foreach (var (old, @new) in MovementColumns)
                migrationBuilder.RenameColumn(@new, "Movements", old, Schema);
            migrationBuilder.RenameTable("Accounts", Schema, "Contas", Schema);
            migrationBuilder.RenameTable("Movements", Schema, "Movimentacoes", Schema);

            migrationBuilder.AddForeignKey("FK_Movimentacoes_Contas_ContaId", "Movimentacoes", "ContaId", "Contas",
                Schema, Schema, "Id", onDelete: ReferentialAction.Restrict);
            AddChecks(migrationBuilder, "Contas", OldAccountChecks());
            AddChecks(migrationBuilder, "Movimentacoes", OldMovementChecks());
        }

        private static void RenameObject(MigrationBuilder migrationBuilder, string oldName, string newName) =>
            migrationBuilder.Sql($"EXEC sp_rename N'{Schema}.{oldName}', N'{newName}', N'OBJECT';");

        private static void DropChecks(MigrationBuilder migrationBuilder, string table, (string Name, string Sql)[] checks)
        {
            foreach (var (name, _) in checks)
                migrationBuilder.DropCheckConstraint(name, table, Schema);
        }

        private static void AddChecks(MigrationBuilder migrationBuilder, string table, (string Name, string Sql)[] checks)
        {
            foreach (var (name, sql) in checks)
                migrationBuilder.AddCheckConstraint(name, table, sql, Schema);
        }

        private static string MoneyCheck(string whole, string cents) =>
            $"[{whole}] >= 0 AND [{whole}] <= {MaxWhole} AND [{cents}] <= 99 AND ([{whole}] < {MaxWhole} OR [{cents}] = 0)";

        private static (string Name, string Sql)[] OldAccountChecks() =>
        [
            ("CK_Contas_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'"),
            ("CK_Contas_Inteiro", $"[SaldoInteiro] >= 0 AND [SaldoInteiro] <= {MaxWhole}"),
            ("CK_Contas_Centavos", "[SaldoCentavos] <= 99"),
            ("CK_Contas_Maximo", $"[SaldoInteiro] < {MaxWhole} OR [SaldoCentavos] = 0"),
            ("CK_Contas_Referencia", MoneyCheck("SaldoReferenciaInteiro", "SaldoReferenciaCentavos")),
            ("CK_Contas_Sequencia", "[UltimaSequencia] >= 0"),
        ];

        private static (string Name, string Sql)[] NewAccountChecks() =>
        [
            ("CK_Accounts_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'"),
            ("CK_Accounts_Whole", $"[BalanceWhole] >= 0 AND [BalanceWhole] <= {MaxWhole}"),
            ("CK_Accounts_Cents", "[BalanceCents] <= 99"),
            ("CK_Accounts_Max", $"[BalanceWhole] < {MaxWhole} OR [BalanceCents] = 0"),
            ("CK_Accounts_Reference", MoneyCheck("ReferenceBalanceWhole", "ReferenceBalanceCents")),
            ("CK_Accounts_Sequence", "[LastSequence] >= 0"),
        ];

        private static (string Name, string Sql)[] OldMovementChecks() =>
        [
            ("CK_Movimentacoes_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'"),
            ("CK_Movimentacoes_Sequencia", "[Sequencia] > 0"),
            ("CK_Movimentacoes_Tipo", "[Tipo] IN (1,2)"),
            ("CK_Movimentacoes_ValorPositivo", "[ValorInteiro] > 0 OR [ValorCentavos] > 0"),
            ("CK_Movimentacoes_Valor", MoneyCheck("ValorInteiro", "ValorCentavos")),
            ("CK_Movimentacoes_SaldoResultante", MoneyCheck("SaldoResultanteInteiro", "SaldoResultanteCentavos")),
        ];

        private static (string Name, string Sql)[] NewMovementChecks() =>
        [
            ("CK_Movements_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'"),
            ("CK_Movements_Sequence", "[Sequence] > 0"),
            ("CK_Movements_Type", "[Type] IN (1,2)"),
            ("CK_Movements_PositiveAmount", "[AmountWhole] > 0 OR [AmountCents] > 0"),
            ("CK_Movements_Amount", MoneyCheck("AmountWhole", "AmountCents")),
            ("CK_Movements_ResultingBalance", MoneyCheck("ResultingBalanceWhole", "ResultingBalanceCents")),
        ];
    }
}
