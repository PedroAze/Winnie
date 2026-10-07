using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CriarContas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Contas",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Titular = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SaldoInteiro = table.Column<decimal>(type: "decimal(29,0)", precision: 29, scale: 0, nullable: false),
                    SaldoCentavos = table.Column<byte>(type: "tinyint", nullable: false),
                    Versao = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contas", x => x.Id);
                    table.CheckConstraint("CK_Contas_Centavos", "[SaldoCentavos] <= 99");
                    table.CheckConstraint("CK_Contas_Id", "[Id] <> '00000000-0000-0000-0000-000000000000'");
                    table.CheckConstraint("CK_Contas_Inteiro", "[SaldoInteiro] >= 0 AND [SaldoInteiro] <= 79228162514264337593543950335");
                    table.CheckConstraint("CK_Contas_Maximo", "[SaldoInteiro] < 79228162514264337593543950335 OR [SaldoCentavos] = 0");
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Contas",
                schema: "dbo");
        }
    }
}
