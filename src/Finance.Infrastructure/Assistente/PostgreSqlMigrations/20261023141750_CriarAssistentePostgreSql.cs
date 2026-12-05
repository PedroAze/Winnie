using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Finance.Infrastructure.Assistente.PostgreSqlMigrations
{
    /// <inheritdoc />
    public partial class CriarAssistentePostgreSql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstabelecimentosCnpj",
                columns: table => new
                {
                    Cnpj = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: false),
                    NomeFantasia = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    RazaoSocial = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Cnae = table.Column<int>(type: "integer", nullable: true),
                    Atividade = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    ConsultadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstabelecimentosCnpj", x => x.Cnpj);
                });

            migrationBuilder.CreateTable(
                name: "RegrasCategoriaEstabelecimento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ChaveEstabelecimento = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Categoria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegrasCategoriaEstabelecimento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pessoas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NomeExibicao = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pessoas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pessoas_AspNetUsers_Id",
                        column: x => x.Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ConexoesOpenFinance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Provedor = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ItemId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Instituicao = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Estado = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UltimaAtualizacaoExterna = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CriadaEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConexoesOpenFinance", x => x.Id);
                    table.UniqueConstraint("AK_ConexoesOpenFinance_Id_PessoaId", x => new { x.Id, x.PessoaId });
                    table.ForeignKey(
                        name: "FK_ConexoesOpenFinance_Pessoas_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Instalacoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Ativa = table.Column<bool>(type: "boolean", nullable: false),
                    Origens = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ConsentimentoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instalacoes", x => x.Id);
                    table.UniqueConstraint("AK_Instalacoes_Id_PessoaId", x => new { x.Id, x.PessoaId });
                    table.ForeignKey(
                        name: "FK_Instalacoes_Pessoas_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ContasOpenFinance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConexaoId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Subtipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Numero = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Nome = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    NomeComercial = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Saldo = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true),
                    Moeda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    AtualizadaEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContasOpenFinance", x => x.Id);
                    table.UniqueConstraint("AK_ContasOpenFinance_Id_PessoaId", x => new { x.Id, x.PessoaId });
                    table.ForeignKey(
                        name: "FK_ContasOpenFinance_ConexoesOpenFinance_ConexaoId_PessoaId",
                        columns: x => new { x.ConexaoId, x.PessoaId },
                        principalTable: "ConexoesOpenFinance",
                        principalColumns: new[] { "Id", "PessoaId" });
                    table.ForeignKey(
                        name: "FK_ContasOpenFinance_Pessoas_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Observacoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uuid", nullable: false),
                    InstalacaoId = table.Column<Guid>(type: "uuid", nullable: false),
                    EventoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Banco = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Pacote = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    PrimeiroRecebimento = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DataLocalRecebimento = table.Column<DateOnly>(type: "date", nullable: false),
                    CriadaEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Hmac = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Parser = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    VersaoParser = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Motivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    TextoProtegido = table.Column<string>(type: "character varying(100000)", maxLength: 100000, nullable: true),
                    Versao = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Observacoes", x => x.Id);
                    table.UniqueConstraint("AK_Observacoes_Id_PessoaId", x => new { x.Id, x.PessoaId });
                    table.ForeignKey(
                        name: "FK_Observacoes_Instalacoes_InstalacaoId_PessoaId",
                        columns: x => new { x.InstalacaoId, x.PessoaId },
                        principalTable: "Instalacoes",
                        principalColumns: new[] { "Id", "PessoaId" });
                });

            migrationBuilder.CreateTable(
                name: "TransacoesOpenFinance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContaId = table.Column<Guid>(type: "uuid", nullable: false),
                    TransactionId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Data = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Valor = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    Moeda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CategoriaPessoal = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DescricaoPessoal = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Revisao = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    RequerConciliacao = table.Column<bool>(type: "boolean", nullable: false),
                    ConciliacaoDefinidaPelaPessoa = table.Column<bool>(type: "boolean", nullable: false),
                    AtualizadaEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransacoesOpenFinance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransacoesOpenFinance_ContasOpenFinance_ContaId_PessoaId",
                        columns: x => new { x.ContaId, x.PessoaId },
                        principalTable: "ContasOpenFinance",
                        principalColumns: new[] { "Id", "PessoaId" });
                    table.ForeignKey(
                        name: "FK_TransacoesOpenFinance_Pessoas_PessoaId",
                        column: x => x.PessoaId,
                        principalTable: "Pessoas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MovimentacoesPessoais",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PessoaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ObservacaoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Banco = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ValorInteiro = table.Column<decimal>(type: "numeric(29,0)", precision: 29, scale: 0, nullable: false),
                    ValorCentavos = table.Column<byte>(type: "smallint", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Moeda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    ProcedenciaData = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Confirmacao = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Categoria = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Fonte = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Descricao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Versao = table.Column<byte[]>(type: "bytea", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimentacoesPessoais", x => x.Id);
                    table.CheckConstraint("CK_Movimentacao_Moeda", "\"Moeda\" = 'BRL'");
                    table.CheckConstraint("CK_Movimentacao_Tipo", "\"Tipo\" IN ('entrada', 'saida')");
                    table.CheckConstraint("CK_Movimentacao_Valor", "\"ValorInteiro\" >= 0 AND \"ValorInteiro\" <= 79228162514264337593543950335 AND \"ValorCentavos\" <= 99 AND (\"ValorInteiro\" > 0 OR \"ValorCentavos\" > 0)");
                    table.ForeignKey(
                        name: "FK_MovimentacoesPessoais_Observacoes_ObservacaoId_PessoaId",
                        columns: x => new { x.ObservacaoId, x.PessoaId },
                        principalTable: "Observacoes",
                        principalColumns: new[] { "Id", "PessoaId" });
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail",
                unique: true,
                filter: "\"NormalizedEmail\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConexoesOpenFinance_PessoaId_ItemId",
                table: "ConexoesOpenFinance",
                columns: new[] { "PessoaId", "ItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContasOpenFinance_ConexaoId_AccountId",
                table: "ContasOpenFinance",
                columns: new[] { "ConexaoId", "AccountId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContasOpenFinance_ConexaoId_PessoaId",
                table: "ContasOpenFinance",
                columns: new[] { "ConexaoId", "PessoaId" });

            migrationBuilder.CreateIndex(
                name: "IX_ContasOpenFinance_PessoaId",
                table: "ContasOpenFinance",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Instalacoes_PessoaId",
                table: "Instalacoes",
                column: "PessoaId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacoesPessoais_ObservacaoId",
                table: "MovimentacoesPessoais",
                column: "ObservacaoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacoesPessoais_ObservacaoId_PessoaId",
                table: "MovimentacoesPessoais",
                columns: new[] { "ObservacaoId", "PessoaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Observacoes_InstalacaoId_PessoaId",
                table: "Observacoes",
                columns: new[] { "InstalacaoId", "PessoaId" });

            migrationBuilder.CreateIndex(
                name: "IX_Observacoes_PessoaId_InstalacaoId_EventoId",
                table: "Observacoes",
                columns: new[] { "PessoaId", "InstalacaoId", "EventoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegrasCategoriaEstabelecimento_PessoaId_ChaveEstabelecimento",
                table: "RegrasCategoriaEstabelecimento",
                columns: new[] { "PessoaId", "ChaveEstabelecimento" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransacoesOpenFinance_ContaId_PessoaId",
                table: "TransacoesOpenFinance",
                columns: new[] { "ContaId", "PessoaId" });

            migrationBuilder.CreateIndex(
                name: "IX_TransacoesOpenFinance_ContaId_TransactionId",
                table: "TransacoesOpenFinance",
                columns: new[] { "ContaId", "TransactionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransacoesOpenFinance_PessoaId",
                table: "TransacoesOpenFinance",
                column: "PessoaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "EstabelecimentosCnpj");

            migrationBuilder.DropTable(
                name: "MovimentacoesPessoais");

            migrationBuilder.DropTable(
                name: "RegrasCategoriaEstabelecimento");

            migrationBuilder.DropTable(
                name: "TransacoesOpenFinance");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Observacoes");

            migrationBuilder.DropTable(
                name: "ContasOpenFinance");

            migrationBuilder.DropTable(
                name: "Instalacoes");

            migrationBuilder.DropTable(
                name: "ConexoesOpenFinance");

            migrationBuilder.DropTable(
                name: "Pessoas");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
