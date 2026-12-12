using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Assistant.Migrations
{
    /// <summary>
    /// Refactor PR 4b: the stored codes (states, types, reasons, categories) go from Portuguese
    /// to English, together with the API contract. The app shows the codes with Portuguese labels.
    /// </summary>
    /// <remarks>
    /// Written by hand: EF only sees the check constraint change. Open Finance categories were
    /// stored as labels ("Saúde") and, in a few rows, without accents ("saude"); both become the
    /// code ("health"). Down goes back to the label with accents, which the old API accepted.
    /// </remarks>
    public partial class TraduzirValoresGravadosParaIngles : Migration
    {
        private static readonly (string Old, string New)[] NotificationStates =
        [
            ("recebida", "received"), ("ignorada", "ignored"), ("pendente", "pending"), ("confirmada", "confirmed"),
            ("descartada", "discarded"), ("expirada", "expired"), ("excluida", "deleted"),
        ];

        private static readonly (string Old, string New)[] NotificationReasons =
        [
            ("prazo_expirado", "review_window_expired"), ("formato_nao_homologado", "unsupported_format"),
            ("atualizacao_possivelmente_relacionada", "possibly_related_update"), ("dados_incompletos", "incomplete_data"),
        ];

        private static readonly (string Old, string New)[] ReviewStates =
        [
            ("pendente", "pending"), ("confirmada", "confirmed"), ("descartada", "discarded"),
            ("requer_conciliacao", "needs_reconciliation"),
        ];

        private static readonly (string Old, string New)[] TransactionTypes = [("entrada", "inflow"), ("saida", "outflow")];

        private static readonly (string Old, string New)[] PersonalCategories =
        [
            ("alimentacao", "food"), ("moradia", "housing"), ("transporte", "transport"), ("saude", "health"),
            ("lazer", "leisure"), ("educacao", "education"), ("compras", "shopping"), ("servicos", "services"),
            ("remuneracao", "income"), ("outras", "other"), ("nao_identificada", "unidentified"),
        ];

        private static readonly (string Old, string New)[] Confirmations = [("automatica", "automatic"), ("pessoa", "person")];

        private static readonly (string Old, string New)[] DateSources =
        [
            ("notificacao", "notification"), ("estimada_recebimento", "estimated_from_receipt"), ("pessoa", "person"),
        ];

        private static readonly (string Old, string New)[] ConnectionStatuses = [("desconhecido", "unknown"), ("autorizada", "authorized")];

        private static readonly (string Old, string New)[] AccountTypes = [("desconhecido", "unknown")];

        // Label as the old API stored it, the same label without accents, and the new code.
        private static readonly (string Label, string WithoutAccents, string Code)[] OpenFinanceCategories =
        [
            ("Alimentação", "alimentacao", "food"), ("Moradia", "moradia", "housing"), ("Transporte", "transporte", "transport"),
            ("Saúde", "saude", "health"), ("Educação", "educacao", "education"), ("Lazer", "lazer", "leisure"),
            ("Assinaturas", "assinaturas", "subscriptions"), ("Salário", "salario", "salary"),
            ("Transferência", "transferencia", "transfer"), ("Investimentos", "investimentos", "investments"),
            ("Outros", "outros", "other"),
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(name: "CK_PersonalTransaction_Type", table: "PersonalTransactions");

            Rename(migrationBuilder, "CapturedNotifications", "Status", NotificationStates);
            Rename(migrationBuilder, "CapturedNotifications", "Reason", NotificationReasons);
            Rename(migrationBuilder, "OpenFinanceTransactions", "Review", ReviewStates);
            Rename(migrationBuilder, "PersonalTransactions", "Type", TransactionTypes);
            Rename(migrationBuilder, "PersonalTransactions", "Category", PersonalCategories);
            Rename(migrationBuilder, "PersonalTransactions", "Confirmation", Confirmations);
            Rename(migrationBuilder, "PersonalTransactions", "DateSource", DateSources);
            Rename(migrationBuilder, "OpenFinanceConnections", "Status", ConnectionStatuses);
            Rename(migrationBuilder, "OpenFinanceAccounts", "Type", AccountTypes);
            foreach (var (label, withoutAccents, code) in OpenFinanceCategories)
            {
                // lower() so "SAÚDE" or "saúde" typed by an old client also become the code.
                var match = $"lower({{0}}) IN ('{label.ToLowerInvariant()}', '{withoutAccents}')";
                Update(migrationBuilder, "OpenFinanceTransactions", "PersonalCategory", code, match);
                Update(migrationBuilder, "MerchantCategoryRules", "Category", code, match);
            }

            migrationBuilder.AddCheckConstraint(
                name: "CK_PersonalTransaction_Type",
                table: "PersonalTransactions",
                sql: "\"Type\" IN ('inflow', 'outflow')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(name: "CK_PersonalTransaction_Type", table: "PersonalTransactions");

            Rename(migrationBuilder, "CapturedNotifications", "Status", Reversed(NotificationStates));
            Rename(migrationBuilder, "CapturedNotifications", "Reason", Reversed(NotificationReasons));
            Rename(migrationBuilder, "OpenFinanceTransactions", "Review", Reversed(ReviewStates));
            Rename(migrationBuilder, "PersonalTransactions", "Type", Reversed(TransactionTypes));
            Rename(migrationBuilder, "PersonalTransactions", "Category", Reversed(PersonalCategories));
            Rename(migrationBuilder, "PersonalTransactions", "Confirmation", Reversed(Confirmations));
            Rename(migrationBuilder, "PersonalTransactions", "DateSource", Reversed(DateSources));
            Rename(migrationBuilder, "OpenFinanceConnections", "Status", Reversed(ConnectionStatuses));
            Rename(migrationBuilder, "OpenFinanceAccounts", "Type", Reversed(AccountTypes));
            foreach (var (label, _, code) in OpenFinanceCategories)
            {
                Update(migrationBuilder, "OpenFinanceTransactions", "PersonalCategory", label, $"{{0}} = '{code}'");
                Update(migrationBuilder, "MerchantCategoryRules", "Category", label, $"{{0}} = '{code}'");
            }

            migrationBuilder.AddCheckConstraint(
                name: "CK_PersonalTransaction_Type",
                table: "PersonalTransactions",
                sql: "\"Type\" IN ('entrada', 'saida')");
        }

        // The values are constants of this class, never input, so building the SQL text is safe.
        private static void Rename(MigrationBuilder migrationBuilder, string table, string column, (string Old, string New)[] values)
        {
            foreach (var (oldValue, newValue) in values)
                Update(migrationBuilder, table, column, newValue, $"{{0}} = '{oldValue}'");
        }

        private static void Update(MigrationBuilder migrationBuilder, string table, string column, string newValue, string condition)
        {
            var quotedColumn = $"\"{column}\"";
            migrationBuilder.Sql(
                $"UPDATE \"{table}\" SET {quotedColumn} = '{newValue}' WHERE {string.Format(condition, quotedColumn)};");
        }

        private static (string Old, string New)[] Reversed((string Old, string New)[] values)
            => values.Select(x => (x.New, x.Old)).ToArray();
    }
}
