# Catálogo: Finance.Infrastructure

Revisão do código: 12/12/2026. [Índice](README.md) · [Guia explicado](../entenda-o-winnie.md).

Cada entrada aponta ao arquivo original. Assinaturas, membros e chamadas foram extraídos da sintaxe C# (Roslyn); as explicações descrevem o papel dos componentes. Chamadas listadas não representam necessariamente ordem de execução: podem estar em ramos, lambdas ou condições. `public` é acesso externo; `private` restringe ao tipo; `protected` permite classes derivadas.

- [Assistant/ApplicationUser.cs](#arquivo-1)
- [Assistant/AssistantDatabase.cs](#arquivo-2)
- [Assistant/AssistantDbContext.cs](#arquivo-3)
- [Assistant/AssistantDbContextFactory.cs](#arquivo-4)
- [Assistant/EmailSender.cs](#arquivo-5)
- [Assistant/ICurrentPerson.cs](#arquivo-6)
- [Assistant/Migrations/20261023141750_CriarAssistentePostgreSql.cs](#arquivo-7)
- [Assistant/Migrations/20261023141750_CriarAssistentePostgreSql.Designer.cs](#arquivo-8)
- [Assistant/Migrations/20261206160428_ConciliarMovimentacoesInternas.cs](#arquivo-9)
- [Assistant/Migrations/20261206160428_ConciliarMovimentacoesInternas.Designer.cs](#arquivo-10)
- [Assistant/Migrations/20261212135706_MarcarInvestimentosComoMovimentacaoInterna.cs](#arquivo-11)
- [Assistant/Migrations/20261212135706_MarcarInvestimentosComoMovimentacaoInterna.Designer.cs](#arquivo-12)
- [Assistant/Migrations/20261212143243_TraduzirEsquemaParaIngles.cs](#arquivo-13)
- [Assistant/Migrations/20261212143243_TraduzirEsquemaParaIngles.Designer.cs](#arquivo-14)
- [Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.cs](#arquivo-15)
- [Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.Designer.cs](#arquivo-16)
- [Assistant/Migrations/AssistantDbContextModelSnapshot.cs](#arquivo-17)
- [Assistant/NotificationImportService.cs](#arquivo-18)
- [Assistant/NotificationTextProtector.cs](#arquivo-19)
- [Assistant/OpenFinanceOwnership.cs](#arquivo-20)
- [Assistant/OpenFinanceService.cs](#arquivo-21)
- [Assistant/PendingReviewExpirationService.cs](#arquivo-22)
- [Assistant/Persistence/PersonalTransactionRecord.cs](#arquivo-23)
- [Assistant/PostgresErrors.cs](#arquivo-24)
- [Assistant/ReconciliationService.cs](#arquivo-25)
- [Assistant/ReviewService.cs](#arquivo-26)
- [Contracts/AccountQuery.cs](#arquivo-27)
- [Contracts/StatementContinuation.cs](#arquivo-28)
- [Contracts/StoredAccount.cs](#arquivo-29)
- [Contracts/StoredAccountPage.cs](#arquivo-30)
- [Contracts/StoredStatement.cs](#arquivo-31)
- [Exceptions/InvalidPersistedStateException.cs](#arquivo-32)
- [Exceptions/InvalidStatementContinuationException.cs](#arquivo-33)
- [Exceptions/PersistenceUnavailableException.cs](#arquivo-34)
- [Exceptions/PersistentConcurrencyException.cs](#arquivo-35)
- [Migrations/20261002021738_CriarContas.cs](#arquivo-36)
- [Migrations/20261002021738_CriarContas.Designer.cs](#arquivo-37)
- [Migrations/20261002124337_AdicionarMovimentacoesEReferencia.cs](#arquivo-38)
- [Migrations/20261002124337_AdicionarMovimentacoesEReferencia.Designer.cs](#arquivo-39)
- [Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs](#arquivo-40)
- [Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.Designer.cs](#arquivo-41)
- [Migrations/FinanceDbContextModelSnapshot.cs](#arquivo-42)
- [Persistence/AccountRecord.cs](#arquivo-43)
- [Persistence/AccountRecordConfiguration.cs](#arquivo-44)
- [Persistence/AccountRecordMapper.cs](#arquivo-45)
- [Persistence/FinanceDbContext.cs](#arquivo-46)
- [Persistence/MovementRecord.cs](#arquivo-47)
- [Persistence/MovementRecordConfiguration.cs](#arquivo-48)
- [Persistence/PersistedMoney.cs](#arquivo-49)
- [Pluggy/IPluggyClient.cs](#arquivo-50)
- [Pluggy/PluggyClient.cs](#arquivo-51)
- [Pluggy/PluggyContracts.cs](#arquivo-52)
- [Pluggy/PluggyOptions.cs](#arquivo-53)
- [Pluggy/PluggyTransactionReader.cs](#arquivo-54)
- [Services/AccountListingSqlServer.cs](#arquivo-55)
- [Services/AccountsSqlServer.cs](#arquivo-56)
- [Services/StatementsSqlServer.cs](#arquivo-57)

<a id="arquivo-1"></a>
## ApplicationUser.cs

Arquivo: [src/Finance.Infrastructure/Assistant/ApplicationUser.cs](../../src/Finance.Infrastructure/Assistant/ApplicationUser.cs)

Usuário de autenticação do Identity; o ID dele é o ID da pessoa (Person).

### `ApplicationUser` — classe

Herda/implementa: `: IdentityUser<Guid>`.

#### [ApplicationUser.ApplicationUser](../../src/Finance.Infrastructure/Assistant/ApplicationUser.cs#L7)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public ApplicationUser()`.

Operações/dependências chamadas: `Guid.NewGuid`.


<a id="arquivo-2"></a>
## AssistantDatabase.cs

Arquivo: [src/Finance.Infrastructure/Assistant/AssistantDatabase.cs](../../src/Finance.Infrastructure/Assistant/AssistantDatabase.cs)

Conexão validada com o banco pessoal PostgreSQL; recusa catálogos reservados (FinanceEstudos e os do sistema) e configuração antiga com SqlServer.

### `AssistantDatabase` — record (contrato de dados)

**Construtor primário / dados posicionais:** `AssistantDatabase(string ConnectionString, string DatabaseName)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [AssistantDatabase.Configure](../../src/Finance.Infrastructure/Assistant/AssistantDatabase.cs#L10)

Define estado de autorização, origens e permissão da instalação.

Assinatura: `public void Configure(DbContextOptionsBuilder options)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `options.UseNpgsql`.

### `AssistantDatabaseConfiguration` — classe

**Estado interno / constantes:**

- `private static readonly string[] ReservedDatabases = ["FinanceEstudos", "postgres", "template0", "template1"];`

#### [AssistantDatabaseConfiguration.Create](../../src/Finance.Infrastructure/Assistant/AssistantDatabase.cs#L19)

Monta o objeto de erro HTTP com o status e detalhes permitidos.

Assinatura: `public static AssistantDatabase Create(IConfiguration configuration)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Create`, `configuration.GetConnectionString`.

#### [AssistantDatabaseConfiguration.Create](../../src/Finance.Infrastructure/Assistant/AssistantDatabase.cs#L26)

Monta o objeto de erro HTTP com o status e detalhes permitidos.

Assinatura: `public static AssistantDatabase Create(string? connectionString, string? providerName)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `EnsurePostgreSql`, `ReservedDatabases.Contains`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Configure ConnectionStrings:Assistente to use the personal mode.");`; `throw new InvalidOperationException("Use a separate personal database.");`; `throw new InvalidOperationException("The personal database configuration is invalid. Inform host and database.");`.

#### [AssistantDatabaseConfiguration.CreateForMigrations](../../src/Finance.Infrastructure/Assistant/AssistantDatabase.cs#L47)

Configuração usada pelo dotnet ef: lê a conexão do ambiente e aplica as mesmas validações da API.

Assinatura: `public static AssistantDatabase CreateForMigrations()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Create`, `Environment.GetEnvironmentVariable`.

#### [AssistantDatabaseConfiguration.EnsurePostgreSql](../../src/Finance.Infrastructure/Assistant/AssistantDatabase.cs#L51)

Aceita só PostgreSql como provedor; configuração antiga com SqlServer falha na subida em vez de ser ignorada.

Assinatura: `private static void EnsurePostgreSql(string? providerName)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `.Trim`.

Rejeições explícitas no corpo: `throw new InvalidOperationException( "The assistant uses only PostgreSQL since 2026-12-06. Remove Assistente:Banco:Provedor=SqlServer and point ConnectionStrings:Assistente to PostgreSQL.");`; `throw new InvalidOperationException("Assistente:Banco:Provedor, when set, must be PostgreSql.");`.


<a id="arquivo-3"></a>
## AssistantDbContext.cs

Arquivo: [src/Finance.Infrastructure/Assistant/AssistantDbContext.cs](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs)

Contexto EF Core do assistente e Identity; mapeia entidades, índices, relacionamentos e filtros por pessoa.

### `AssistantDbContext` — classe

Herda/implementa: `: IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)`.

**Construtor primário / dados posicionais:** `AssistantDbContext(DbContextOptions<AssistantDbContext> options, ICurrentPerson? person = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [CurrentPersonId](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L14) | `public Guid CurrentPersonId => person?.Id ?? Guid.Empty;` |
| [People](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L15) | `public DbSet<Person> People => Set<Person>();` |
| [Installations](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L16) | `public DbSet<Installation> Installations => Set<Installation>();` |
| [CapturedNotifications](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L17) | `public DbSet<CapturedNotification> CapturedNotifications => Set<CapturedNotification>();` |
| [PersonalTransactions](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L18) | `public DbSet<PersonalTransactionRecord> PersonalTransactions => Set<PersonalTransactionRecord>();` |
| [OpenFinanceConnections](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L19) | `public DbSet<OpenFinanceConnection> OpenFinanceConnections => Set<OpenFinanceConnection>();` |
| [OpenFinanceAccounts](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L20) | `public DbSet<OpenFinanceAccount> OpenFinanceAccounts => Set<OpenFinanceAccount>();` |
| [OpenFinanceTransactions](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L21) | `public DbSet<OpenFinanceTransaction> OpenFinanceTransactions => Set<OpenFinanceTransaction>();` |
| [CnpjCompanies](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L22) | `public DbSet<CnpjCompany> CnpjCompanies => Set<CnpjCompany>();` |
| [MerchantCategoryRules](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L23) | `public DbSet<MerchantCategoryRule> MerchantCategoryRules => Set<MerchantCategoryRule>();` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [AssistantDbContext.OnModelCreating](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L24)

Configura como os tipos e relacionamentos viram tabelas, índices, constraints e filtros EF.

Assinatura: `protected override void OnModelCreating(ModelBuilder model)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnModelCreating`, `model.Entity<ApplicationUser>().HasIndex(x => x.NormalizedEmail).IsUnique() .HasFilter`, `model.Entity<ApplicationUser>().HasIndex(x => x.NormalizedEmail).IsUnique`, `model.Entity<ApplicationUser>().HasIndex`, `model.Entity<ApplicationUser>`, `model.Entity<Person>`, `e.ToTable`, `e.HasKey`, `e.Property(x => x.DisplayName).HasMaxLength(100).IsRequired`, `e.Property(x => x.DisplayName).HasMaxLength`, `e.Property`, `e.HasOne<ApplicationUser>().WithOne().HasForeignKey<Person>(x => x.Id).OnDelete`, `e.HasOne<ApplicationUser>().WithOne().HasForeignKey<Person>`, `e.HasOne<ApplicationUser>().WithOne` (lista parcial; o link mostra o corpo completo).

#### [AssistantDbContext.SaveChanges](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L149)

Gera nova versão das linhas alteradas antes de salvar (controle de concorrência otimista).

Assinatura: `public override int SaveChanges(bool acceptAllChangesOnSuccess)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `AssignNewVersions`, `base.SaveChanges`.

#### [AssistantDbContext.SaveChangesAsync](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L155)

Versão assíncrona de SaveChanges, com a mesma geração de versão.

Assinatura: `public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AssignNewVersions`, `base.SaveChangesAsync`.

#### [AssistantDbContext.AssignNewVersions](../../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs#L163)

Atribui bytes aleatórios como nova versão a toda linha versionada adicionada ou alterada.

Assinatura: `private void AssignNewVersions()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ChangeTracker.Entries<PersonalTransactionRecord>() .Where`, `ChangeTracker.Entries<PersonalTransactionRecord>`, `RandomNumberGenerator.GetBytes`, `ChangeTracker.Entries<CapturedNotification>() .Where`, `ChangeTracker.Entries<CapturedNotification>`, `entry.Property<byte[]>`.


<a id="arquivo-4"></a>
## AssistantDbContextFactory.cs

Arquivo: [src/Finance.Infrastructure/Assistant/AssistantDbContextFactory.cs](../../src/Finance.Infrastructure/Assistant/AssistantDbContextFactory.cs)

Cria contexto em tempo de desenvolvimento para comandos de migrations, exigindo catálogo pessoal separado.

### `AssistantDbContextFactory` — classe

Herda/implementa: `: IDesignTimeDbContextFactory<AssistantDbContext>`.

#### [AssistantDbContextFactory.CreateDbContext](../../src/Finance.Infrastructure/Assistant/AssistantDbContextFactory.cs#L11)

Cria o contexto para ferramentas de migrations a partir da configuração permitida.

Assinatura: `public AssistantDbContext CreateDbContext(string[] args)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `AssistantDatabaseConfiguration.CreateForMigrations().Configure`, `AssistantDatabaseConfiguration.CreateForMigrations`.


<a id="arquivo-5"></a>
## EmailSender.cs

Arquivo: [src/Finance.Infrastructure/Assistant/EmailSender.cs](../../src/Finance.Infrastructure/Assistant/EmailSender.cs)

Implementa envio SMTP das mensagens de identidade; falha de transporte vira exceção controlada.

### `EmailUnavailableException` — classe

Herda/implementa: `: Exception`.

#### [EmailUnavailableException.EmailUnavailableException](../../src/Finance.Infrastructure/Assistant/EmailSender.cs#L10)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public EmailUnavailableException()`.

### `EmailSender` — classe

Herda/implementa: `: IEmailSender<ApplicationUser>`.

**Construtor primário / dados posicionais:** `EmailSender(IConfiguration configuration)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(30);`

#### [EmailSender.SendConfirmationLinkAsync](../../src/Finance.Infrastructure/Assistant/EmailSender.cs#L18)

Envia link de confirmação de email por meio do transporte configurado.

Assinatura: `public Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SendAsync`, `WebUtility.HtmlDecode`.

#### [EmailSender.SendPasswordResetLinkAsync](../../src/Finance.Infrastructure/Assistant/EmailSender.cs#L21)

Envia link de recuperação de senha.

Assinatura: `public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SendAsync`, `WebUtility.HtmlDecode`.

#### [EmailSender.SendPasswordResetCodeAsync](../../src/Finance.Infrastructure/Assistant/EmailSender.cs#L24)

Envia código de recuperação de senha.

Assinatura: `public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SendAsync`.

#### [EmailSender.SendAsync](../../src/Finance.Infrastructure/Assistant/EmailSender.cs#L27)

Envia uma mensagem SMTP; falha de transporte vira EmailUnavailableException.

Assinatura: `private async Task SendAsync(string email, string subject, string body)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `CreateSmtpClient`, `client.SendMailAsync`.

Rejeições explícitas no corpo: `throw new EmailUnavailableException();`; `throw new EmailUnavailableException();`.

#### [EmailSender.CreateSmtpClient](../../src/Finance.Infrastructure/Assistant/EmailSender.cs#L45)

Cria o cliente SMTP com host, porta, TLS e credenciais da configuração.

Assinatura: `private SmtpClient CreateSmtpClient(string host)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `configuration.GetValue`, `string.IsNullOrEmpty`.

Estado atribuído diretamente: `EnableSsl`, `UseDefaultCredentials`.


<a id="arquivo-6"></a>
## ICurrentPerson.cs

Arquivo: [src/Finance.Infrastructure/Assistant/ICurrentPerson.cs](../../src/Finance.Infrastructure/Assistant/ICurrentPerson.cs)

Contrato que dá à infraestrutura o ID da pessoa atual sem depender de HTTP; usado nos filtros globais do EF.

### `ICurrentPerson` — interface (contrato de implementação)

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Infrastructure/Assistant/ICurrentPerson.cs#L5) | `Guid Id { get; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-7"></a>
## 20261023141750_CriarAssistentePostgreSql.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/20261023141750_CriarAssistentePostgreSql.cs](../../src/Finance.Infrastructure/Assistant/Migrations/20261023141750_CriarAssistentePostgreSql.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `CriarAssistentePostgreSql` — classe

Herda/implementa: `: Migration`.

#### [CriarAssistentePostgreSql.Up](../../src/Finance.Infrastructure/Assistant/Migrations/20261023141750_CriarAssistentePostgreSql.cs#L13)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.CreateTable`, `table.Column<Guid>`, `table.Column<string>`, `table.PrimaryKey`, `table.Column<bool>`, `table.Column<DateTimeOffset>`, `table.Column<int>`, `table.Column<int>(type: "integer", nullable: false) .Annotation`, `table.ForeignKey`, `table.UniqueConstraint`, `table.Column<decimal>`, `table.Column<DateOnly>`, `table.Column<byte[]>`, `table.Column<byte>` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`, `Cnpj`, `NomeFantasia`, `RazaoSocial`, `Cnae`, `Atividade`, `ConsultadoEm`, `PessoaId`, `ChaveEstabelecimento`, `Categoria`, `RoleId`, `ClaimType`, `ClaimValue`, `UserId`, `LoginProvider`, `ProviderKey`, `ProviderDisplayName`, `Value`, `NomeExibicao`, `Provedor`, `ItemId`, `Instituicao`, `Estado`, `UltimaAtualizacaoExterna`, `CriadaEm`, `Ativa`, `Origens`, `ConsentimentoEm`, `ConexaoId`, `AccountId`, `Tipo`, `Subtipo`, `Numero`, `Nome`, `NomeComercial`, `Saldo`, `Moeda`, `AtualizadaEm`, `InstalacaoId`, `EventoId`, `Banco`, `Pacote`, `PrimeiroRecebimento`, `DataLocalRecebimento`, `Hmac`, `Parser`, `VersaoParser`, `Motivo`, `TextoProtegido`, `Versao`, `ContaId`, `TransactionId`, `Data`, `Descricao`, `Valor`, `CategoriaPessoal`, `DescricaoPessoal`, `Revisao`, `RequerConciliacao`, `ConciliacaoDefinidaPelaPessoa`, `ObservacaoId`, `ValorInteiro`, `ValorCentavos`, `ProcedenciaData`, `Confirmacao`, `Fonte`.

#### [CriarAssistentePostgreSql.Down](../../src/Finance.Infrastructure/Assistant/Migrations/20261023141750_CriarAssistentePostgreSql.cs#L499)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropTable`.


<a id="arquivo-8"></a>
## 20261023141750_CriarAssistentePostgreSql.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/20261023141750_CriarAssistentePostgreSql.Designer.cs](../../src/Finance.Infrastructure/Assistant/Migrations/20261023141750_CriarAssistentePostgreSql.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `CriarAssistentePostgreSql` — classe

#### [CriarAssistentePostgreSql.BuildTargetModel](../../src/Finance.Infrastructure/Assistant/Migrations/20261023141750_CriarAssistentePostgreSql.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-9"></a>
## 20261206160428_ConciliarMovimentacoesInternas.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/20261206160428_ConciliarMovimentacoesInternas.cs](../../src/Finance.Infrastructure/Assistant/Migrations/20261206160428_ConciliarMovimentacoesInternas.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `ConciliarMovimentacoesInternas` — classe

Herda/implementa: `: Migration`.

#### [ConciliarMovimentacoesInternas.Up](../../src/Finance.Infrastructure/Assistant/Migrations/20261206160428_ConciliarMovimentacoesInternas.cs#L12)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.AddColumn<Guid>`, `migrationBuilder.AddColumn<bool>`, `migrationBuilder.AddColumn<decimal>`, `migrationBuilder.Sql`.

#### [ConciliarMovimentacoesInternas.Down](../../src/Finance.Infrastructure/Assistant/Migrations/20261206160428_ConciliarMovimentacoesInternas.cs#L49)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropColumn`.


<a id="arquivo-10"></a>
## 20261206160428_ConciliarMovimentacoesInternas.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/20261206160428_ConciliarMovimentacoesInternas.Designer.cs](../../src/Finance.Infrastructure/Assistant/Migrations/20261206160428_ConciliarMovimentacoesInternas.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `ConciliarMovimentacoesInternas` — classe

#### [ConciliarMovimentacoesInternas.BuildTargetModel](../../src/Finance.Infrastructure/Assistant/Migrations/20261206160428_ConciliarMovimentacoesInternas.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-11"></a>
## 20261212135706_MarcarInvestimentosComoMovimentacaoInterna.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/20261212135706_MarcarInvestimentosComoMovimentacaoInterna.cs](../../src/Finance.Infrastructure/Assistant/Migrations/20261212135706_MarcarInvestimentosComoMovimentacaoInterna.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `MarcarInvestimentosComoMovimentacaoInterna` — classe

Herda/implementa: `: Migration`.

#### [MarcarInvestimentosComoMovimentacaoInterna.Up](../../src/Finance.Infrastructure/Assistant/Migrations/20261212135706_MarcarInvestimentosComoMovimentacaoInterna.cs#L11)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.AddColumn<bool>`.

#### [MarcarInvestimentosComoMovimentacaoInterna.Down](../../src/Finance.Infrastructure/Assistant/Migrations/20261212135706_MarcarInvestimentosComoMovimentacaoInterna.cs#L29)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropColumn`.


<a id="arquivo-12"></a>
## 20261212135706_MarcarInvestimentosComoMovimentacaoInterna.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/20261212135706_MarcarInvestimentosComoMovimentacaoInterna.Designer.cs](../../src/Finance.Infrastructure/Assistant/Migrations/20261212135706_MarcarInvestimentosComoMovimentacaoInterna.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `MarcarInvestimentosComoMovimentacaoInterna` — classe

#### [MarcarInvestimentosComoMovimentacaoInterna.BuildTargetModel](../../src/Finance.Infrastructure/Assistant/Migrations/20261212135706_MarcarInvestimentosComoMovimentacaoInterna.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-13"></a>
## 20261212143243_TraduzirEsquemaParaIngles.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/20261212143243_TraduzirEsquemaParaIngles.cs](../../src/Finance.Infrastructure/Assistant/Migrations/20261212143243_TraduzirEsquemaParaIngles.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `TraduzirEsquemaParaIngles` — classe

Herda/implementa: `: Migration`.

#### [TraduzirEsquemaParaIngles.Up](../../src/Finance.Infrastructure/Assistant/Migrations/20261212143243_TraduzirEsquemaParaIngles.cs#L15)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.RenameTable`, `migrationBuilder.RenameColumn`, `migrationBuilder.Sql`, `migrationBuilder.RenameIndex`.

#### [TraduzirEsquemaParaIngles.Down](../../src/Finance.Infrastructure/Assistant/Migrations/20261212143243_TraduzirEsquemaParaIngles.cs#L144)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.RenameIndex`, `migrationBuilder.Sql`, `migrationBuilder.RenameColumn`, `migrationBuilder.RenameTable`.


<a id="arquivo-14"></a>
## 20261212143243_TraduzirEsquemaParaIngles.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/20261212143243_TraduzirEsquemaParaIngles.Designer.cs](../../src/Finance.Infrastructure/Assistant/Migrations/20261212143243_TraduzirEsquemaParaIngles.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `TraduzirEsquemaParaIngles` — classe

#### [TraduzirEsquemaParaIngles.BuildTargetModel](../../src/Finance.Infrastructure/Assistant/Migrations/20261212143243_TraduzirEsquemaParaIngles.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<string>("Bank") .IsRequired() .HasMaxLength(20) .HasColumnType`, `b.Property<string>("Bank") .IsRequired() .HasMaxLength`, `b.Property<string>("Bank") .IsRequired`, `b.Property<string>`, `b.Property<DateTimeOffset>("CreatedAt") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<Guid>("EventId") .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-15"></a>
## 20261212192924_TraduzirValoresGravadosParaIngles.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.cs](../../src/Finance.Infrastructure/Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `TraduzirValoresGravadosParaIngles` — classe

Herda/implementa: `: Migration`.

**Estado interno / constantes:**

- `private static readonly (string Old, string New)[] NotificationStates = [ ("recebida", "received"), ("ignorada", "ignored"), ("pendente", "pending"), ("confirmada", "confirmed"), ("descartada", "…`
- `private static readonly (string Old, string New)[] NotificationReasons = [ ("prazo_expirado", "review_window_expired"), ("formato_nao_homologado", "unsupported_format"), ("atualizacao_possivelmen…`
- `private static readonly (string Old, string New)[] ReviewStates = [ ("pendente", "pending"), ("confirmada", "confirmed"), ("descartada", "discarded"), ("requer_conciliacao", "needs_reconciliation…`
- `private static readonly (string Old, string New)[] TransactionTypes = [("entrada", "inflow"), ("saida", "outflow")];`
- `private static readonly (string Old, string New)[] PersonalCategories = [ ("alimentacao", "food"), ("moradia", "housing"), ("transporte", "transport"), ("saude", "health"), ("lazer", "leisure"), …`
- `private static readonly (string Old, string New)[] Confirmations = [("automatica", "automatic"), ("pessoa", "person")];`
- `private static readonly (string Old, string New)[] DateSources = [ ("notificacao", "notification"), ("estimada_recebimento", "estimated_from_receipt"), ("pessoa", "person"), ];`
- `private static readonly (string Old, string New)[] ConnectionStatuses = [("desconhecido", "unknown"), ("autorizada", "authorized")];`
- `private static readonly (string Old, string New)[] AccountTypes = [("desconhecido", "unknown")];`
- `private static readonly (string Label, string WithoutAccents, string Code)[] OpenFinanceCategories = [ ("Alimentação", "alimentacao", "food"), ("Moradia", "moradia", "housing"), ("Transporte", "t…`

#### [TraduzirValoresGravadosParaIngles.Up](../../src/Finance.Infrastructure/Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.cs#L67)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropCheckConstraint`, `Rename`, `label.ToLowerInvariant`, `Update`, `migrationBuilder.AddCheckConstraint`.

#### [TraduzirValoresGravadosParaIngles.Down](../../src/Finance.Infrastructure/Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.cs#L95)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropCheckConstraint`, `Rename`, `Reversed`, `Update`, `migrationBuilder.AddCheckConstraint`.

#### [TraduzirValoresGravadosParaIngles.Rename](../../src/Finance.Infrastructure/Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.cs#L121)

Valida e altera o nome de exibição da pessoa.

Assinatura: `private static void Rename(MigrationBuilder migrationBuilder, string table, string column, (string Old, string New)[] values)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Update`.

#### [TraduzirValoresGravadosParaIngles.Update](../../src/Finance.Infrastructure/Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.cs#L127)

Atualiza os campos externos/armazenados da entidade. Confira o código para quais campos pessoais permanecem intactos.

Assinatura: `private static void Update(MigrationBuilder migrationBuilder, string table, string column, string newValue, string condition)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.Sql`, `string.Format`.

#### [TraduzirValoresGravadosParaIngles.Reversed](../../src/Finance.Infrastructure/Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.cs#L134)

Inverte os pares (antigo, novo) para o Down usar a mesma tabela de valores do Up.

Assinatura: `private static (string Old, string New)[] Reversed((string Old, string New)[] values)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `values.Select(x => (x.New, x.Old)).ToArray`, `values.Select`.


<a id="arquivo-16"></a>
## 20261212192924_TraduzirValoresGravadosParaIngles.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.Designer.cs](../../src/Finance.Infrastructure/Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `TraduzirValoresGravadosParaIngles` — classe

#### [TraduzirValoresGravadosParaIngles.BuildTargetModel](../../src/Finance.Infrastructure/Assistant/Migrations/20261212192924_TraduzirValoresGravadosParaIngles.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<string>("Bank") .IsRequired() .HasMaxLength(20) .HasColumnType`, `b.Property<string>("Bank") .IsRequired() .HasMaxLength`, `b.Property<string>("Bank") .IsRequired`, `b.Property<string>`, `b.Property<DateTimeOffset>("CreatedAt") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<Guid>("EventId") .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-17"></a>
## AssistantDbContextModelSnapshot.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Migrations/AssistantDbContextModelSnapshot.cs](../../src/Finance.Infrastructure/Assistant/Migrations/AssistantDbContextModelSnapshot.cs)

Snapshot do modelo do contexto, utilizado para gerar novas migrations.

### `AssistantDbContextModelSnapshot` — classe

Herda/implementa: `: ModelSnapshot`.

#### [AssistantDbContextModelSnapshot.BuildModel](../../src/Finance.Infrastructure/Assistant/Migrations/AssistantDbContextModelSnapshot.cs#L16)

Snapshot do modelo EF usado para comparar a próxima mudança de esquema.

Assinatura: `protected override void BuildModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<string>("Bank") .IsRequired() .HasMaxLength(20) .HasColumnType`, `b.Property<string>("Bank") .IsRequired() .HasMaxLength`, `b.Property<string>("Bank") .IsRequired`, `b.Property<string>`, `b.Property<DateTimeOffset>("CreatedAt") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<Guid>("EventId") .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-18"></a>
## NotificationImportService.cs

Arquivo: [src/Finance.Infrastructure/Assistant/NotificationImportService.cs](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs)

Importa envelopes de notificações, valida pessoa/instalação/origem e trata reentregas idempotentes.

### `NotificationEnvelope` — record (contrato de dados)

**Construtor primário / dados posicionais:** `NotificationEnvelope(Guid EventId, Guid InstallationId, string Bank, string Package, string NotificationKey, long PostTime, DateTimeOffset FirstReceivedAt, DateOnly LocalReceivedDate, string Title, string Text, Guid? RelatedEventId = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [NotificationEnvelope.CanonicalForm](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L19)

Valores do envelope em ordem fixa, sem nomes de propriedade; é a base do HMAC.

Assinatura: `public string CanonicalForm()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `JsonSerializer.Serialize`.

### `ImportResult` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ImportResult(Guid EventId, Guid NotificationId, string Status, bool IsNew)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ImportRejectedException` — classe

Herda/implementa: `: Exception("Notification import rejected.")`.

**Construtor primário / dados posicionais:** `ImportRejectedException(int status)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Status](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L30) | `public int Status { get; } = status;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `SourcePackages` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [ByBank](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L36) | `public static IReadOnlyDictionary<string, string> ByBank { get; } = new Dictionary<string, string> { ["nubank"] = "com.nu.production", ["itau"] = "com.itau", ["bradesco"] = "com.bradesco", };` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `NotificationImportService` — classe

**Construtor primário / dados posicionais:** `NotificationImportService( AssistantDbContext db, ICurrentPerson person, TimeProvider clock, NotificationTextProtector protector, IConfiguration config)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private const int MaxNotificationKeyLength = 512;`
- `private const int MaxTitleLength = 256;`
- `private const int MaxTextLength = 12000;`
- `private const int MinHmacKeyBytes = 32;`
- `private const string UnsupportedFormatReason = "unsupported_format";`
- `private const string PossiblyRelatedUpdateReason = "possibly_related_update";`

#### [NotificationImportService.ImportAsync](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L55)

Valida o envelope e autorização de captura; cria observação ou reconhece reentrega.

Assinatura: `public async Task<ImportResult> ImportAsync(NotificationEnvelope envelope, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `EnsureComplete`, `EnsureWithinSizeLimits`, `EnsureAuthorizedSourceAsync`, `EnsureRelatedEventExistsAsync`, `ComputeHmac`, `FindExistingAsync`, `Redelivery`, `Guid.NewGuid`, `clock.GetUtcNow`, `notification.AwaitReview`, `db.CapturedNotifications.Add`, `db.Entry(notification).Property<string>`, `db.Entry`, `protector.Protect` (lista parcial; o link mostra o corpo completo).

#### [NotificationImportService.EnsureComplete](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L85)

Recusa envelope sem algum campo obrigatório.

Assinatura: `private static void EnsureComplete(NotificationEnvelope e)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `DateOnly.FromDateTime`.

Rejeições explícitas no corpo: `throw new ImportRejectedException(400);`.

#### [NotificationImportService.EnsureWithinSizeLimits](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L95)

Recusa envelope com campos acima dos tamanhos máximos.

Assinatura: `private static void EnsureWithinSizeLimits(NotificationEnvelope e)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Rejeições explícitas no corpo: `throw new ImportRejectedException(413);`.

#### [NotificationImportService.EnsureAuthorizedSourceAsync](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L100)

Confere se a instalação está ativa e autoriza o banco/pacote da notificação.

Assinatura: `private async Task EnsureAuthorizedSourceAsync(NotificationEnvelope e, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.Installations.SingleOrDefaultAsync`, `installation.Authorizes`, `SourcePackages.ByBank.TryGetValue`.

Rejeições explícitas no corpo: `throw new ImportRejectedException(403);`.

#### [NotificationImportService.EnsureRelatedEventExistsAsync](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L108)

Se o envelope cita um evento relacionado, exige que ele exista para a mesma pessoa e instalação.

Assinatura: `private async Task EnsureRelatedEventExistsAsync(NotificationEnvelope e, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.CapturedNotifications.AnyAsync`.

Rejeições explícitas no corpo: `throw new ImportRejectedException(400);`.

#### [NotificationImportService.ComputeHmac](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L116)

Calcula o HMAC do envelope sobre a forma canônica, para reconhecer reentregas.

Assinatura: `private string ComputeHmac(NotificationEnvelope envelope)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ReadHmacKey`, `Convert.ToHexString`, `HMACSHA256.HashData`, `Encoding.UTF8.GetBytes`, `envelope.CanonicalForm`, `CryptographicOperations.ZeroMemory`.

#### [NotificationImportService.ReadHmacKey](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L129)

Lê a chave do HMAC da configuração; ausente, inválida ou curta vira 503.

Assinatura: `private byte[] ReadHmacKey()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Convert.FromBase64String`.

Rejeições explícitas no corpo: `throw new ImportRejectedException(503);`; `throw new ImportRejectedException(503);`; `throw new ImportRejectedException(503);`.

#### [NotificationImportService.FindExistingAsync](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L140)

Consulta o resultado já conhecido para a identidade de observação.

Assinatura: `private Task<CapturedNotification?> FindExistingAsync(NotificationEnvelope e, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.CapturedNotifications.SingleOrDefaultAsync`.

#### [NotificationImportService.Redelivery](../../src/Finance.Infrastructure/Assistant/NotificationImportService.cs#L145)

Trata reenvio da mesma ocorrência preservando idempotência.

Assinatura: `private static ImportResult Redelivery(CapturedNotification existing, string hmac)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `CryptographicOperations.FixedTimeEquals`, `Encoding.ASCII.GetBytes`.

Rejeições explícitas no corpo: `throw new ImportRejectedException(409);`.


<a id="arquivo-19"></a>
## NotificationTextProtector.cs

Arquivo: [src/Finance.Infrastructure/Assistant/NotificationTextProtector.cs](../../src/Finance.Infrastructure/Assistant/NotificationTextProtector.cs)

Protege e recupera o texto da notificação com Data Protection, com finalidade vinculada à pessoa e à notificação.

### `NotificationTextProtector` — classe

**Construtor primário / dados posicionais:** `NotificationTextProtector(IDataProtectionProvider provider)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private const string Purpose = "Finance.Observacao.v1";`

#### [NotificationTextProtector.Protect](../../src/Finance.Infrastructure/Assistant/NotificationTextProtector.cs#L11)

Protege o texto antes de persistir.

Assinatura: `public string Protect(Guid personId, Guid notificationId, string text)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ProtectorFor(personId, notificationId).Protect`, `ProtectorFor`.

#### [NotificationTextProtector.Unprotect](../../src/Finance.Infrastructure/Assistant/NotificationTextProtector.cs#L14)

Recupera o texto protegido da notificação.

Assinatura: `public string Unprotect(Guid personId, Guid notificationId, string protectedText)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ProtectorFor(personId, notificationId).Unprotect`, `ProtectorFor`.

#### [NotificationTextProtector.ProtectorFor](../../src/Finance.Infrastructure/Assistant/NotificationTextProtector.cs#L17)

Obtém protetor de dados com finalidade vinculada aos identificadores informados.

Assinatura: `private IDataProtector ProtectorFor(Guid personId, Guid notificationId)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `provider.CreateProtector`, `personId.ToString`, `notificationId.ToString`.


<a id="arquivo-20"></a>
## OpenFinanceOwnership.cs

Arquivo: [src/Finance.Infrastructure/Assistant/OpenFinanceOwnership.cs](../../src/Finance.Infrastructure/Assistant/OpenFinanceOwnership.cs)

Regra de autorização de item externo: clientUserId do provedor ou vínculo legado administrativo quando ele está ausente.

### `OpenFinanceOwnership` — classe

**Construtor primário / dados posicionais:** `OpenFinanceOwnership(IOptions<PluggyOptions> options, ICurrentPerson person)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [OpenFinanceOwnership.BelongsToCurrentPerson](../../src/Finance.Infrastructure/Assistant/OpenFinanceOwnership.cs#L8)

Confere clientUserId autenticado pelo provedor; somente na ausência usa o mapa legado administrativo.

Assinatura: `public bool BelongsToCurrentPerson(PluggyItem item)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Guid.TryParse`, `options.Value.LegacyItemOwners.TryGetValue`.


<a id="arquivo-21"></a>
## OpenFinanceService.cs

Arquivo: [src/Finance.Infrastructure/Assistant/OpenFinanceService.cs](../../src/Finance.Infrastructure/Assistant/OpenFinanceService.cs)

Consulta itens do provedor e retorna somente os vinculados à pessoa, com total já filtrado.

### `OpenFinanceService` — classe

**Construtor primário / dados posicionais:** `OpenFinanceService(IPluggyClient pluggy, ICurrentPerson person, OpenFinanceOwnership ownership)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [OpenFinanceService.ListConnectionsAsync](../../src/Finance.Infrastructure/Assistant/OpenFinanceService.cs#L7)

Consulta itens Pluggy e filtra pela propriedade antes de calcular o total retornado.

Assinatura: `public async Task<OpenFinanceConnectionsResult> ListConnectionsAsync( CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `pluggy.ListItemsAsync`, `items.Results.Where(ownership.BelongsToCurrentPerson).ToArray`, `items.Results.Where`, `owned.Select(item => new PluggyItemSummary( item.Id, item.Connector?.Name, item.Status, item.LastUpdatedAt, "MeuPluggy")).ToArray`, `owned.Select`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("An authenticated person is required.");`.

### `OpenFinanceConnectionsResult` — record (contrato de dados)

**Construtor primário / dados posicionais:** `OpenFinanceConnectionsResult( int Total, IReadOnlyList<PluggyItemSummary> Connections)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PluggyItemSummary` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PluggyItemSummary( string Id, string? Institution, string? Status, DateTimeOffset? LastUpdatedAt, string Origin)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-22"></a>
## PendingReviewExpirationService.cs

Arquivo: [src/Finance.Infrastructure/Assistant/PendingReviewExpirationService.cs](../../src/Finance.Infrastructure/Assistant/PendingReviewExpirationService.cs)

Serviço em segundo plano que expira lotes de notificações pendentes conforme a política de retenção.

### `PendingReviewExpirationService` — classe

Herda/implementa: `: BackgroundService`.

**Construtor primário / dados posicionais:** `PendingReviewExpirationService( IServiceScopeFactory scopes, TimeProvider clock, ILogger<PendingReviewExpirationService> logger)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private const int BatchSize = 100;`
- `private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);`

#### [PendingReviewExpirationService.ExpireBatchAsync](../../src/Finance.Infrastructure/Assistant/PendingReviewExpirationService.cs#L15)

Seleciona e expira um lote de pendências, persistindo as alterações.

Assinatura: `public async Task<int> ExpireBatchAsync(CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `scopes.CreateScope`, `scope.ServiceProvider.GetRequiredService<AssistantDbContext>`, `clock.GetUtcNow`, `db.CapturedNotifications.IgnoreQueryFilters() .Where(x => x.Status == CapturedNotification.States.Pending && x.CreatedAt <= deadline) .OrderBy(x => x.CreatedAt).Take(BatchSize).ToListAsync`, `db.CapturedNotifications.IgnoreQueryFilters() .Where(x => x.Status == CapturedNotification.States.Pending && x.CreatedAt <= deadline) .OrderBy(x => x.CreatedAt).Take`, `db.CapturedNotifications.IgnoreQueryFilters() .Where(x => x.Status == CapturedNotification.States.Pending && x.CreatedAt <= deadline) .OrderBy`, `db.CapturedNotifications.IgnoreQueryFilters() .Where`, `db.CapturedNotifications.IgnoreQueryFilters`, `notification.Expire`, `db.Entry(notification).Property<string?>`, `db.Entry`, `db.SaveChangesAsync`.

#### [PendingReviewExpirationService.ExecuteAsync](../../src/Finance.Infrastructure/Assistant/PendingReviewExpirationService.cs#L34)

Laço do serviço hospedado que agenda/aguarda expiração e respeita cancelamento.

Assinatura: `protected override async Task ExecuteAsync(CancellationToken stoppingToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `timer.WaitForNextTickAsync`, `ExpireBatchAsync`, `logger.LogWarning`.


<a id="arquivo-23"></a>
## PersonalTransactionRecord.cs

Arquivo: [src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs)

Linha da tabela de movimentações pessoais; separa o valor em inteiro e centavos para a check constraint garantir exatidão.

### `PersonalTransactionRecord` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L12) | `public Guid Id { get; set; }` |
| [PersonId](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L13) | `public Guid PersonId { get; set; }` |
| [NotificationId](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L14) | `public Guid NotificationId { get; set; }` |
| [Bank](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L15) | `public string Bank { get; set; } = "";` |
| [AmountWhole](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L16) | `public decimal AmountWhole { get; set; }` |
| [AmountCents](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L17) | `public byte AmountCents { get; set; }` |
| [Type](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L18) | `public string Type { get; set; } = "";` |
| [Currency](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L19) | `public string Currency { get; set; } = "BRL";` |
| [Date](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L20) | `public DateOnly Date { get; set; }` |
| [DateSource](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L21) | `public string DateSource { get; set; } = "";` |
| [Confirmation](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L22) | `public string Confirmation { get; set; } = "";` |
| [Category](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L23) | `public string Category { get; set; } = PersonalTransaction.UnidentifiedCategory;` |
| [Source](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L24) | `public string? Source { get; set; }` |
| [Description](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L25) | `public string? Description { get; set; }` |
| [Version](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L26) | `public byte[] Version { get; set; } = [];` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [PersonalTransactionRecord.ToDomain](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L28)

Reconstitui a movimentação pessoal de domínio a partir do registro SQL.

Assinatura: `public PersonalTransaction ToDomain()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `PersistedMoney.Restore`.

#### [PersonalTransactionRecord.From](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L32)

Cria um contrato/registro a partir de outro objeto, sem tornar a representação externa a entidade de negócio.

Assinatura: `public static PersonalTransactionRecord From(PersonalTransaction transaction)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `record.Apply`.

Estado atribuído diretamente: `Id`.

#### [PersonalTransactionRecord.Apply](../../src/Finance.Infrastructure/Assistant/Persistence/PersonalTransactionRecord.cs#L42)

Copia os dados validados/de domínio para o estado deste objeto/registro.

Assinatura: `public void Apply(PersonalTransaction transaction)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `PersistedMoney.Split`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("The origin of a personal transaction cannot change.");`.

Estado atribuído diretamente: `Type`, `Currency`, `Date`, `DateSource`, `Confirmation`, `Category`, `Source`, `Description`.


<a id="arquivo-24"></a>
## PostgresErrors.cs

Arquivo: [src/Finance.Infrastructure/Assistant/PostgresErrors.cs](../../src/Finance.Infrastructure/Assistant/PostgresErrors.cs)

Reconhece violação de unicidade do PostgreSQL (23505) vinda do EF Core.

### `PostgresErrors` — classe

#### [PostgresErrors.IsUniqueViolation](../../src/Finance.Infrastructure/Assistant/PostgresErrors.cs#L8)

Informa se a falha do EF é violação de unicidade do PostgreSQL.

Assinatura: `public static bool IsUniqueViolation(DbUpdateException exception)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.


<a id="arquivo-25"></a>
## ReconciliationService.cs

Arquivo: [src/Finance.Infrastructure/Assistant/ReconciliationService.cs](../../src/Finance.Infrastructure/Assistant/ReconciliationService.cs)

Carrega as transações da pessoa, roda InternalTransferMatcher e InvestmentDescription e grava os pares; refaz tudo para o resultado não depender da ordem de sincronização.

### `ReconciliationResult` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ReconciliationResult(int PairsFormed, int PairsUndone)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ReconciliationService` — classe

**Construtor primário / dados posicionais:** `ReconciliationService(AssistantDbContext db, ICurrentPerson person)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private const string BankAccountType = "BANK";`

#### [ReconciliationService.ReconcileAsync](../../src/Finance.Infrastructure/Assistant/ReconciliationService.cs#L24)

Recalcula os pares de movimentação interna da pessoa e informa quantos pares foram formados e desfeitos.

Assinatura: `public async Task<ReconciliationResult> ReconcileAsync(CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `RecognizeInvestmentsAsync`, `(await LoadCandidatesAsync(ct)) .Where(x => !investments.Contains(x.Id)) .ToList`, `(await LoadCandidatesAsync(ct)) .Where`, `LoadCandidatesAsync`, `investments.Contains`, `InternalTransferMatcher.FindPairs(candidates).ToHashSet`, `InternalTransferMatcher.FindPairs`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id && x.CounterpartId != null) .ToDictionaryAsync`, `db.OpenFinanceTransactions .Where`, `paired.Values .Where(x => x.SignedAmount < 0m) .Select(x => new TransferPair(x.Id, x.CounterpartId!.Value)) .ToHashSet`, `paired.Values .Where(x => x.SignedAmount < 0m) .Select`, `paired.Values .Where`, `currentPairs.Except(expectedPairs).ToList`, `currentPairs.Except` (lista parcial; o link mostra o corpo completo).

#### [ReconciliationService.RejectInternalMovementAsync](../../src/Finance.Infrastructure/Assistant/ReconciliationService.cs#L63)

A pessoa diz que não é movimentação interna: desfaz o par (as duas pontas) ou o investimento, que nunca mais é marcado.

Assinatura: `public async Task<bool> RejectInternalMovementAsync(Guid transactionId, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.OpenFinanceTransactions .SingleOrDefaultAsync`, `db.OpenFinanceTransactions .SingleAsync`, `OpenFinanceTransaction.RejectPair`, `transaction.RejectInvestment`, `db.SaveChangesAsync`.

#### [ReconciliationService.LoadCandidatesAsync](../../src/Finance.Infrastructure/Assistant/ReconciliationService.cs#L84)

Carrega as transações da pessoa que podem formar par (sem descartadas nem pares recusados).

Assinatura: `private Task<List<TransferCandidate>> LoadCandidatesAsync(CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `( from transaction in db.OpenFinanceTransactions join account in db.OpenFinanceAccounts on transaction.AccountId equals account.Id where transaction.PersonId == person.Id && account.PersonId == person.Id && !transaction.CounterpartRejected && transaction.Review != ReviewStates.Discarded select new TransferCandidate( transaction.Id, transaction.AccountId, account.Type, transaction.Date, transaction.SignedAmount, transaction.Currency)) .ToListAsync`.

#### [ReconciliationService.RecognizeInvestmentsAsync](../../src/Finance.Infrastructure/Assistant/ReconciliationService.cs#L97)

Marca como investimento as transações de conta bancária cuja descrição indica aplicação/resgate.

Assinatura: `private async Task<HashSet<Guid>> RecognizeInvestmentsAsync(CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `(await db.OpenFinanceAccounts .Where(x => x.PersonId == person.Id && x.Type == BankAccountType) .Select(x => x.Id) .ToListAsync(ct)).ToHashSet`, `db.OpenFinanceAccounts .Where(x => x.PersonId == person.Id && x.Type == BankAccountType) .Select(x => x.Id) .ToListAsync`, `db.OpenFinanceAccounts .Where(x => x.PersonId == person.Id && x.Type == BankAccountType) .Select`, `db.OpenFinanceAccounts .Where`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id && (bankAccounts.Contains(x.AccountId) \|\| x.IsInvestment)) .ToListAsync`, `db.OpenFinanceTransactions .Where`, `bankAccounts.Contains`, `transaction.ApplyInvestmentRecognition`, `InvestmentDescription.DescribesInvestmentMovement`, `investments.Add`.


<a id="arquivo-26"></a>
## ReviewService.cs

Arquivo: [src/Finance.Infrastructure/Assistant/ReviewService.cs](../../src/Finance.Infrastructure/Assistant/ReviewService.cs)

Coordena consulta e revisão das notificações capturadas, valida versão e persiste confirmação/correção/exclusão.

### `ReviewFailure` — enum (opções nomeadas)

Valores: `NotFound`, `Expired`, `MissingVersion`, `InvalidVersion`, `Stale`.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ReviewException` — classe

Herda/implementa: `: Exception("Review operation rejected.")`.

**Construtor primário / dados posicionais:** `ReviewException(ReviewFailure failure)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Failure](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L13) | `public ReviewFailure Failure { get; } = failure;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `TransactionDto` — record (contrato de dados)

**Construtor primário / dados posicionais:** `TransactionDto(Guid Id, string Bank, string Type, string Amount, string Currency, DateOnly Date, string DateSource, string Confirmation, string Category, string? Source, string? Description, string Version)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PendingReviewDto` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PendingReviewDto(Guid Id, string Bank, string Status, string? Reason, DateTimeOffset FirstReceivedAt, DateOnly LocalReceivedDate, string? Text, string Version)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ReviewService` — classe

**Construtor primário / dados posicionais:** `ReviewService(AssistantDbContext db, ICurrentPerson person, TimeProvider clock, NotificationTextProtector protector)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private const int PageSize = 20;`
- `private const int VersionLength = 8;`

#### [ReviewService.ListPendingAsync](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L31)

Lista pendências visíveis da pessoa com a política de paginação do serviço.

Assinatura: `public async Task<(PendingReviewDto[] Items, int? NextPage)> ListPendingAsync(int page, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `clock.GetUtcNow`, `db.CapturedNotifications .Where(x => x.PersonId == person.Id && x.Status == States.Pending && x.CreatedAt > oldestStillOpen) .OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id) .Skip(checked((page - 1) * PageSize)).Take(PageSize + 1) .ToListAsync`, `db.CapturedNotifications .Where(x => x.PersonId == person.Id && x.Status == States.Pending && x.CreatedAt > oldestStillOpen) .OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id) .Skip(checked((page - 1) * PageSize)).Take`, `db.CapturedNotifications .Where(x => x.PersonId == person.Id && x.Status == States.Pending && x.CreatedAt > oldestStillOpen) .OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id) .Skip`, `db.CapturedNotifications .Where(x => x.PersonId == person.Id && x.Status == States.Pending && x.CreatedAt > oldestStillOpen) .OrderByDescending(x => x.CreatedAt).ThenBy`, `db.CapturedNotifications .Where(x => x.PersonId == person.Id && x.Status == States.Pending && x.CreatedAt > oldestStillOpen) .OrderByDescending`, `db.CapturedNotifications .Where`, `notifications.Take(PageSize).Select(x => ToPendingDto(x, includeText: false)).ToArray`, `notifications.Take(PageSize).Select`, `notifications.Take`, `ToPendingDto`.

#### [ReviewService.GetPendingAsync](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L44)

Busca detalhes e versão de uma pendência da pessoa.

Assinatura: `public async Task<PendingReviewDto> GetPendingAsync(Guid id, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `ToPendingDto`, `LoadPendingAsync`.

#### [ReviewService.GetTransactionAsync](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L47)

Busca detalhes e versão de uma movimentação pessoal.

Assinatura: `public async Task<TransactionDto> GetTransactionAsync(Guid id, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `ToTransactionDto`, `LoadTransactionAsync`.

#### [ReviewService.ConfirmAsync](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L50)

Confirma a pendência criando a movimentação pessoal, com verificação de versão.

Assinatura: `public async Task<TransactionDto> ConfirmAsync(Guid id, PersonalTransactionData data, string? version, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `LoadPendingAsync`, `EnsureCurrentVersion`, `VersionOf`, `notification.Confirm`, `clock.GetUtcNow`, `PersonalTransactionRecord.From`, `db.PersonalTransactions.Add`, `DiscardText`, `SaveAsync`, `ToTransactionDto`.

#### [ReviewService.CorrectAsync](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L62)

Corrige uma movimentação confirmada, com verificação de versão.

Assinatura: `public async Task<TransactionDto> CorrectAsync(Guid id, PersonalTransactionData data, string? version, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `LoadTransactionAsync`, `EnsureCurrentVersion`, `record.ToDomain`, `transaction.Correct`, `record.Apply`, `db.Entry(record).Property`, `db.Entry`, `SaveAsync`, `ToTransactionDto`.

#### [ReviewService.DiscardAsync](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L75)

Descarta a pendência e apaga o texto protegido.

Assinatura: `public async Task DiscardAsync(Guid id, string? version, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `LoadPendingAsync`, `EnsureCurrentVersion`, `VersionOf`, `notification.Discard`, `DiscardText`, `SaveAsync`.

#### [ReviewService.DeleteAsync](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L84)

Exclui a movimentação confirmada e ajusta sua observação respeitando versão/estado.

Assinatura: `public async Task DeleteAsync(Guid id, string? version, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `LoadTransactionAsync`, `EnsureCurrentVersion`, `db.CapturedNotifications.SingleAsync`, `notification.DeleteTransaction`, `DiscardText`, `db.PersonalTransactions.Remove`, `SaveAsync`.

#### [ReviewService.LoadPendingAsync](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L95)

Busca uma pendência válida e falha quando ausente ou não revisável.

Assinatura: `private async Task<CapturedNotification> LoadPendingAsync(Guid id, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.CapturedNotifications.SingleOrDefaultAsync`, `notification.Expire`, `clock.GetUtcNow`, `DiscardText`, `SaveAsync`.

Rejeições explícitas no corpo: `throw new ReviewException(ReviewFailure.Expired);`; `throw new ReviewException(ReviewFailure.NotFound);`.

#### [ReviewService.LoadTransactionAsync](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L109)

Busca movimentação visível ao usuário ou comunica ausência.

Assinatura: `private async Task<PersonalTransactionRecord> LoadTransactionAsync(Guid id, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.PersonalTransactions.SingleOrDefaultAsync`.

#### [ReviewService.DiscardText](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L114)

Apaga o texto protegido da notificação (não é mais necessário depois da decisão).

Assinatura: `private void DiscardText(CapturedNotification notification)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `db.Entry(notification).Property<string?>`, `db.Entry`.

#### [ReviewService.VersionOf](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L117)

Lê a versão atual da notificação no rastreador do EF.

Assinatura: `private byte[] VersionOf(CapturedNotification notification)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `db.Entry(notification).Property<byte[]>`, `db.Entry`.

#### [ReviewService.ToPendingDto](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L120)

Converte a observação para o contrato de pendência, incluindo o tratamento do texto protegido.

Assinatura: `private PendingReviewDto ToPendingDto(CapturedNotification notification, bool includeText)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `db.Entry(notification).Property<string?>`, `db.Entry`, `protector.Unprotect`, `Convert.ToBase64String`, `VersionOf`.

#### [ReviewService.ToTransactionDto](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L130)

Converte registro para contrato de dados de movimentação.

Assinatura: `private static TransactionDto ToTransactionDto(PersonalTransactionRecord record)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `record.ToDomain`, `t.Amount.ToString`, `Convert.ToBase64String`.

#### [ReviewService.EnsureCurrentVersion](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L138)

Compara a versão recebida com a atual, evitando sobrescrita de edição concorrente.

Assinatura: `private static void EnsureCurrentVersion(string? etag, byte[] current)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Convert.FromBase64String`, `informed.SequenceEqual`.

Rejeições explícitas no corpo: `throw new ReviewException(ReviewFailure.MissingVersion);`; `throw new ReviewException(ReviewFailure.InvalidVersion);`; `throw new ReviewException(ReviewFailure.InvalidVersion);`; `throw new ReviewException(ReviewFailure.InvalidVersion);`; `throw new ReviewException(ReviewFailure.Stale);`.

#### [ReviewService.SaveAsync](../../src/Finance.Infrastructure/Assistant/ReviewService.cs#L149)

Salva e traduz conflito de concorrência em ReviewException.

Assinatura: `private async Task SaveAsync(CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.SaveChangesAsync`, `PostgresErrors.IsUniqueViolation`.

Rejeições explícitas no corpo: `throw new ReviewException(ReviewFailure.Stale);`; `throw new ReviewException(ReviewFailure.Stale);`.


<a id="arquivo-27"></a>
## AccountQuery.cs

Arquivo: [src/Finance.Infrastructure/Contracts/AccountQuery.cs](../../src/Finance.Infrastructure/Contracts/AccountQuery.cs)

Parâmetros tipados da consulta paginada de contas do laboratório.

### `AccountQuery` — record (contrato de dados)

**Construtor primário / dados posicionais:** `AccountQuery(string Search = "", int Page = 1, Guid? VerifyId = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `public const int PageSize = 20;`
- `public const int MaxPage = 107374183;`

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-28"></a>
## StatementContinuation.cs

Arquivo: [src/Finance.Infrastructure/Contracts/StatementContinuation.cs](../../src/Finance.Infrastructure/Contracts/StatementContinuation.cs)

Dados que delimitam a continuação estável de uma consulta ao extrato.

### `StatementContinuation` — record (contrato de dados)

**Construtor primário / dados posicionais:** `StatementContinuation(Guid Position, Guid Before)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-29"></a>
## StoredAccount.cs

Arquivo: [src/Finance.Infrastructure/Contracts/StoredAccount.cs](../../src/Finance.Infrastructure/Contracts/StoredAccount.cs)

Resultado de leitura/escrita de conta do laboratório, separado do contrato HTTP.

### `StoredAccount` — record (contrato de dados)

**Construtor primário / dados posicionais:** `StoredAccount(Guid Id, Account Account)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-30"></a>
## StoredAccountPage.cs

Arquivo: [src/Finance.Infrastructure/Contracts/StoredAccountPage.cs](../../src/Finance.Infrastructure/Contracts/StoredAccountPage.cs)

Página de contas do laboratório e resultado de verificação de conta.

### `AccountVerification` — record (contrato de dados)

**Construtor primário / dados posicionais:** `AccountVerification(Guid Id, bool MatchesSearch)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `StoredAccountPage` — record (contrato de dados)

**Construtor primário / dados posicionais:** `StoredAccountPage(string Search, int Page, IReadOnlyList<StoredAccount> Accounts, bool HasNext, AccountVerification? Verification)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-31"></a>
## StoredStatement.cs

Arquivo: [src/Finance.Infrastructure/Contracts/StoredStatement.cs](../../src/Finance.Infrastructure/Contracts/StoredStatement.cs)

Resultados de persistência do extrato e seus movimentos.

### `StoredMovement` — record (contrato de dados)

**Construtor primário / dados posicionais:** `StoredMovement(Guid Id, Movement Movement)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `StoredStatement` — record (contrato de dados)

**Construtor primário / dados posicionais:** `StoredStatement(Guid AccountId, DateTimeOffset TrackingStartedAt, bool PartialHistory, decimal ReferenceBalance, Guid? PositionId, decimal PositionBalance, IReadOnlyList<StoredMovement> Movements, StatementContinuation? Continuation)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-32"></a>
## InvalidPersistedStateException.cs

Arquivo: [src/Finance.Infrastructure/Exceptions/InvalidPersistedStateException.cs](../../src/Finance.Infrastructure/Exceptions/InvalidPersistedStateException.cs)

Sinaliza dados do banco que violam as regras esperadas, sem corrigi-los silenciosamente.

### `InvalidPersistedStateException` — classe

Herda/implementa: `: Exception("The stored state is invalid.")`.

**Construtor primário / dados posicionais:** `InvalidPersistedStateException()`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-33"></a>
## InvalidStatementContinuationException.cs

Arquivo: [src/Finance.Infrastructure/Exceptions/InvalidStatementContinuationException.cs](../../src/Finance.Infrastructure/Exceptions/InvalidStatementContinuationException.cs)

Sinaliza continuação de extrato inválida/incompatível.

### `InvalidStatementContinuationException` — classe

Herda/implementa: `: Exception`.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-34"></a>
## PersistenceUnavailableException.cs

Arquivo: [src/Finance.Infrastructure/Exceptions/PersistenceUnavailableException.cs](../../src/Finance.Infrastructure/Exceptions/PersistenceUnavailableException.cs)

Sinaliza indisponibilidade da persistência sem levar detalhes SQL ao contrato externo.

### `PersistenceUnavailableException` — classe

Herda/implementa: `: Exception("The operation could not be confirmed.")`.

**Construtor primário / dados posicionais:** `PersistenceUnavailableException()`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-35"></a>
## PersistentConcurrencyException.cs

Arquivo: [src/Finance.Infrastructure/Exceptions/PersistentConcurrencyException.cs](../../src/Finance.Infrastructure/Exceptions/PersistentConcurrencyException.cs)

Sinaliza conflitos persistentes após tentativas controladas de atualização.

### `PersistentConcurrencyException` — classe

Herda/implementa: `: Exception("Could not complete because of concurrent changes.")`.

**Construtor primário / dados posicionais:** `PersistentConcurrencyException()`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-36"></a>
## 20261002021738_CriarContas.cs

Arquivo: [src/Finance.Infrastructure/Migrations/20261002021738_CriarContas.cs](../../src/Finance.Infrastructure/Migrations/20261002021738_CriarContas.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `CriarContas` — classe

Herda/implementa: `: Migration`.

#### [CriarContas.Up](../../src/Finance.Infrastructure/Migrations/20261002021738_CriarContas.cs#L12)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.EnsureSchema`, `migrationBuilder.CreateTable`, `table.Column<Guid>`, `table.Column<string>`, `table.Column<decimal>`, `table.Column<byte>`, `table.Column<byte[]>`, `table.PrimaryKey`, `table.CheckConstraint`.

Estado atribuído diretamente: `Id`, `Titular`, `SaldoInteiro`, `SaldoCentavos`, `Versao`.

#### [CriarContas.Down](../../src/Finance.Infrastructure/Migrations/20261002021738_CriarContas.cs#L39)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropTable`.


<a id="arquivo-37"></a>
## 20261002021738_CriarContas.Designer.cs

Arquivo: [src/Finance.Infrastructure/Migrations/20261002021738_CriarContas.Designer.cs](../../src/Finance.Infrastructure/Migrations/20261002021738_CriarContas.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `CriarContas` — classe

#### [CriarContas.BuildTargetModel](../../src/Finance.Infrastructure/Migrations/20261002021738_CriarContas.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .HasColumnType`, `b.Property<Guid>`, `b.Property<byte>("SaldoCentavos") .HasColumnType`, `b.Property<byte>`, `b.Property<decimal>("SaldoInteiro") .HasPrecision(29) .HasColumnType`, `b.Property<decimal>("SaldoInteiro") .HasPrecision`, `b.Property<decimal>`, `b.Property<string>("Titular") .IsRequired() .HasColumnType`, `b.Property<string>("Titular") .IsRequired`, `b.Property<string>` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-38"></a>
## 20261002124337_AdicionarMovimentacoesEReferencia.cs

Arquivo: [src/Finance.Infrastructure/Migrations/20261002124337_AdicionarMovimentacoesEReferencia.cs](../../src/Finance.Infrastructure/Migrations/20261002124337_AdicionarMovimentacoesEReferencia.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `AdicionarMovimentacoesEReferencia` — classe

Herda/implementa: `: Migration`.

#### [AdicionarMovimentacoesEReferencia.Up](../../src/Finance.Infrastructure/Migrations/20261002124337_AdicionarMovimentacoesEReferencia.cs#L12)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.Sql`, `migrationBuilder.CreateTable`, `table.Column<Guid>`, `table.Column<long>`, `table.Column<byte>`, `table.Column<decimal>`, `table.Column<DateTimeOffset>`, `table.PrimaryKey`, `table.CheckConstraint`, `table.ForeignKey`, `migrationBuilder.AddCheckConstraint`, `migrationBuilder.CreateIndex`.

Estado atribuído diretamente: `SaldoReferenciaInteiro`, `Id`, `ContaId`, `Sequencia`, `Tipo`, `ValorInteiro`, `ValorCentavos`, `SaldoResultanteInteiro`, `SaldoResultanteCentavos`, `OcorridaEm`.

#### [AdicionarMovimentacoesEReferencia.Down](../../src/Finance.Infrastructure/Migrations/20261002124337_AdicionarMovimentacoesEReferencia.cs#L83)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropTable`, `migrationBuilder.DropCheckConstraint`, `migrationBuilder.DropColumn`.


<a id="arquivo-39"></a>
## 20261002124337_AdicionarMovimentacoesEReferencia.Designer.cs

Arquivo: [src/Finance.Infrastructure/Migrations/20261002124337_AdicionarMovimentacoesEReferencia.Designer.cs](../../src/Finance.Infrastructure/Migrations/20261002124337_AdicionarMovimentacoesEReferencia.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `AdicionarMovimentacoesEReferencia` — classe

#### [AdicionarMovimentacoesEReferencia.BuildTargetModel](../../src/Finance.Infrastructure/Migrations/20261002124337_AdicionarMovimentacoesEReferencia.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .HasColumnType`, `b.Property<Guid>`, `b.Property<bool>("HistoricoParcial") .HasColumnType`, `b.Property<bool>`, `b.Property<DateTimeOffset>("InicioAcompanhamento") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<byte>("SaldoCentavos") .HasColumnType`, `b.Property<byte>`, `b.Property<decimal>("SaldoInteiro") .HasPrecision(29) .HasColumnType`, `b.Property<decimal>("SaldoInteiro") .HasPrecision` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-40"></a>
## 20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs

Arquivo: [src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `TraduzirEsquemaLaboratorioParaIngles` — classe

Herda/implementa: `: Migration`.

**Estado interno / constantes:**

- `private const string Schema = "dbo";`
- `private const string MaxWhole = "79228162514264337593543950335";`
- `private static readonly (string Old, string New)[] AccountColumns = [ ("Titular", "Holder"), ("SaldoInteiro", "BalanceWhole"), ("SaldoCentavos", "BalanceCents"), ("Versao", "Version"), ("SaldoRef…`
- `private static readonly (string Old, string New)[] MovementColumns = [ ("ContaId", "AccountId"), ("Sequencia", "Sequence"), ("Tipo", "Type"), ("ValorInteiro", "AmountWhole"), ("ValorCentavos", "A…`

#### [TraduzirEsquemaLaboratorioParaIngles.Up](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs#L46)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropForeignKey`, `DropChecks`, `OldAccountChecks`, `OldMovementChecks`, `migrationBuilder.RenameTable`, `migrationBuilder.RenameColumn`, `RenameObject`, `migrationBuilder.RenameIndex`, `migrationBuilder.AddForeignKey`, `AddChecks`, `NewAccountChecks`, `NewMovementChecks`.

#### [TraduzirEsquemaLaboratorioParaIngles.Down](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs#L70)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropForeignKey`, `DropChecks`, `NewAccountChecks`, `NewMovementChecks`, `RenameObject`, `migrationBuilder.RenameIndex`, `migrationBuilder.RenameColumn`, `migrationBuilder.RenameTable`, `migrationBuilder.AddForeignKey`, `AddChecks`, `OldAccountChecks`, `OldMovementChecks`.

#### [TraduzirEsquemaLaboratorioParaIngles.RenameObject](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs#L93)

Renomeia PK/objeto do SQL Server com sp_rename; o EF não tem operação própria para isso.

Assinatura: `private static void RenameObject(MigrationBuilder migrationBuilder, string oldName, string newName)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.Sql`.

#### [TraduzirEsquemaLaboratorioParaIngles.DropChecks](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs#L96)

Remove as check constraints antes de renomear as colunas que elas citam.

Assinatura: `private static void DropChecks(MigrationBuilder migrationBuilder, string table, (string Name, string Sql)[] checks)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropCheckConstraint`.

#### [TraduzirEsquemaLaboratorioParaIngles.AddChecks](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs#L102)

Recria as check constraints com os nomes e colunas da etapa.

Assinatura: `private static void AddChecks(MigrationBuilder migrationBuilder, string table, (string Name, string Sql)[] checks)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.AddCheckConstraint`.

#### [TraduzirEsquemaLaboratorioParaIngles.MoneyCheck](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs#L108)

Monta a expressão SQL que garante parte inteira e centavos válidos e o limite do decimal.

Assinatura: `private static string MoneyCheck(string whole, string cents)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

#### [TraduzirEsquemaLaboratorioParaIngles.OldAccountChecks](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs#L111)

Constraints da tabela de contas com nomes em português (usadas no Down).

Assinatura: `private static (string Name, string Sql)[] OldAccountChecks()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `MoneyCheck`.

#### [TraduzirEsquemaLaboratorioParaIngles.NewAccountChecks](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs#L121)

Constraints da tabela de contas com nomes em inglês (usadas no Up).

Assinatura: `private static (string Name, string Sql)[] NewAccountChecks()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `MoneyCheck`.

#### [TraduzirEsquemaLaboratorioParaIngles.OldMovementChecks](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs#L131)

Constraints da tabela de movimentos com nomes em português (usadas no Down).

Assinatura: `private static (string Name, string Sql)[] OldMovementChecks()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `MoneyCheck`.

#### [TraduzirEsquemaLaboratorioParaIngles.NewMovementChecks](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.cs#L141)

Constraints da tabela de movimentos com nomes em inglês (usadas no Up).

Assinatura: `private static (string Name, string Sql)[] NewMovementChecks()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `MoneyCheck`.


<a id="arquivo-41"></a>
## 20261212212215_TraduzirEsquemaLaboratorioParaIngles.Designer.cs

Arquivo: [src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.Designer.cs](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `TraduzirEsquemaLaboratorioParaIngles` — classe

#### [TraduzirEsquemaLaboratorioParaIngles.BuildTargetModel](../../src/Finance.Infrastructure/Migrations/20261212212215_TraduzirEsquemaLaboratorioParaIngles.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .HasColumnType`, `b.Property<Guid>`, `b.Property<byte>("BalanceCents") .HasColumnType`, `b.Property<byte>`, `b.Property<decimal>("BalanceWhole") .HasPrecision(29) .HasColumnType`, `b.Property<decimal>("BalanceWhole") .HasPrecision`, `b.Property<decimal>`, `b.Property<string>("Holder") .IsRequired() .HasColumnType`, `b.Property<string>("Holder") .IsRequired`, `b.Property<string>` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-42"></a>
## FinanceDbContextModelSnapshot.cs

Arquivo: [src/Finance.Infrastructure/Migrations/FinanceDbContextModelSnapshot.cs](../../src/Finance.Infrastructure/Migrations/FinanceDbContextModelSnapshot.cs)

Snapshot do modelo do contexto, utilizado para gerar novas migrations.

### `FinanceDbContextModelSnapshot` — classe

Herda/implementa: `: ModelSnapshot`.

#### [FinanceDbContextModelSnapshot.BuildModel](../../src/Finance.Infrastructure/Migrations/FinanceDbContextModelSnapshot.cs#L16)

Snapshot do modelo EF usado para comparar a próxima mudança de esquema.

Assinatura: `protected override void BuildModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .HasColumnType`, `b.Property<Guid>`, `b.Property<byte>("BalanceCents") .HasColumnType`, `b.Property<byte>`, `b.Property<decimal>("BalanceWhole") .HasPrecision(29) .HasColumnType`, `b.Property<decimal>("BalanceWhole") .HasPrecision`, `b.Property<decimal>`, `b.Property<string>("Holder") .IsRequired() .HasColumnType`, `b.Property<string>("Holder") .IsRequired`, `b.Property<string>` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-43"></a>
## AccountRecord.cs

Arquivo: [src/Finance.Infrastructure/Persistence/AccountRecord.cs](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs)

Modelo de armazenamento da conta fictícia, incluindo componentes monetários e controle de versão.

### `AccountRecord` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs#L4) | `public Guid Id { get; set; }` |
| [Holder](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs#L5) | `public string Holder { get; set; } = "";` |
| [BalanceWhole](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs#L6) | `public decimal BalanceWhole { get; set; }` |
| [BalanceCents](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs#L7) | `public byte BalanceCents { get; set; }` |
| [Version](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs#L8) | `public byte[] Version { get; set; } = [];` |
| [ReferenceBalanceWhole](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs#L9) | `public decimal ReferenceBalanceWhole { get; set; }` |
| [ReferenceBalanceCents](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs#L10) | `public byte ReferenceBalanceCents { get; set; }` |
| [TrackingStartedAt](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs#L11) | `public DateTimeOffset TrackingStartedAt { get; set; }` |
| [PartialHistory](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs#L12) | `public bool PartialHistory { get; set; }` |
| [LastSequence](../../src/Finance.Infrastructure/Persistence/AccountRecord.cs#L13) | `public long LastSequence { get; set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-44"></a>
## AccountRecordConfiguration.cs

Arquivo: [src/Finance.Infrastructure/Persistence/AccountRecordConfiguration.cs](../../src/Finance.Infrastructure/Persistence/AccountRecordConfiguration.cs)

Mapeamento EF da conta fictícia: campos, índices, precisão e constraints.

### `AccountRecordConfiguration` — classe

Herda/implementa: `: IEntityTypeConfiguration<AccountRecord>`.

#### [AccountRecordConfiguration.Configure](../../src/Finance.Infrastructure/Persistence/AccountRecordConfiguration.cs#L6)

Define estado de autorização, origens e permissão da instalação.

Assinatura: `public void Configure(EntityTypeBuilder<AccountRecord> builder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `builder.ToTable`, `table.HasCheckConstraint`, `builder.HasKey`, `builder.Property(x => x.Id).ValueGeneratedNever`, `builder.Property`, `builder.Property(x => x.Holder).HasColumnType("nvarchar(max)").IsRequired`, `builder.Property(x => x.Holder).HasColumnType`, `builder.Property(x => x.BalanceWhole).HasPrecision`, `builder.Property(x => x.BalanceCents).HasColumnType`, `builder.Property(x => x.ReferenceBalanceWhole).HasPrecision`, `builder.Property(x => x.TrackingStartedAt).HasColumnType`, `builder.Property(x => x.Version).IsRowVersion`.


<a id="arquivo-45"></a>
## AccountRecordMapper.cs

Arquivo: [src/Finance.Infrastructure/Persistence/AccountRecordMapper.cs](../../src/Finance.Infrastructure/Persistence/AccountRecordMapper.cs)

Faz a ponte entre o registro SQL e a entidade Account, preservando validação/exatidão.

### `AccountRecordMapper` — classe

#### [AccountRecordMapper.Restore](../../src/Finance.Infrastructure/Persistence/AccountRecordMapper.cs#L6)

Reconstrói o objeto/valor a partir de dados persistidos, verificando validade/exatidão.

Assinatura: `public static Account Restore(AccountRecord stored)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Account.Restore`, `PersistedMoney.Restore`.

Rejeições explícitas no corpo: `throw new InvalidPersistedStateException();`; `throw new InvalidPersistedStateException();`.

#### [AccountRecordMapper.Update](../../src/Finance.Infrastructure/Persistence/AccountRecordMapper.cs#L17)

Atualiza os campos externos/armazenados da entidade. Confira o código para quais campos pessoais permanecem intactos.

Assinatura: `public static void Update(AccountRecord stored, Account account)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `PersistedMoney.Split`.


<a id="arquivo-46"></a>
## FinanceDbContext.cs

Arquivo: [src/Finance.Infrastructure/Persistence/FinanceDbContext.cs](../../src/Finance.Infrastructure/Persistence/FinanceDbContext.cs)

Contexto EF exclusivo do laboratório, separado do contexto pessoal.

### `FinanceDbContext` — classe

Herda/implementa: `: DbContext`.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Accounts](../../src/Finance.Infrastructure/Persistence/FinanceDbContext.cs#L9) | `public DbSet<AccountRecord> Accounts => Set<AccountRecord>();` |
| [Movements](../../src/Finance.Infrastructure/Persistence/FinanceDbContext.cs#L10) | `public DbSet<MovementRecord> Movements => Set<MovementRecord>();` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [FinanceDbContext.FinanceDbContext](../../src/Finance.Infrastructure/Persistence/FinanceDbContext.cs#L5)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public FinanceDbContext(DbContextOptions<FinanceDbContext> options)`.

#### [FinanceDbContext.OnModelCreating](../../src/Finance.Infrastructure/Persistence/FinanceDbContext.cs#L11)

Configura como os tipos e relacionamentos viram tabelas, índices, constraints e filtros EF.

Assinatura: `protected override void OnModelCreating(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder.ApplyConfiguration`.


<a id="arquivo-47"></a>
## MovementRecord.cs

Arquivo: [src/Finance.Infrastructure/Persistence/MovementRecord.cs](../../src/Finance.Infrastructure/Persistence/MovementRecord.cs)

Registro EF do movimento fictício do laboratório, com conta, tipo, valor, saldos, data e sequência.

### `MovementRecord` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Infrastructure/Persistence/MovementRecord.cs#L4) | `public Guid Id { get; set; }` |
| [AccountId](../../src/Finance.Infrastructure/Persistence/MovementRecord.cs#L5) | `public Guid AccountId { get; set; }` |
| [Sequence](../../src/Finance.Infrastructure/Persistence/MovementRecord.cs#L6) | `public long Sequence { get; set; }` |
| [Type](../../src/Finance.Infrastructure/Persistence/MovementRecord.cs#L7) | `public byte Type { get; set; }` |
| [AmountWhole](../../src/Finance.Infrastructure/Persistence/MovementRecord.cs#L8) | `public decimal AmountWhole { get; set; }` |
| [AmountCents](../../src/Finance.Infrastructure/Persistence/MovementRecord.cs#L9) | `public byte AmountCents { get; set; }` |
| [ResultingBalanceWhole](../../src/Finance.Infrastructure/Persistence/MovementRecord.cs#L10) | `public decimal ResultingBalanceWhole { get; set; }` |
| [ResultingBalanceCents](../../src/Finance.Infrastructure/Persistence/MovementRecord.cs#L11) | `public byte ResultingBalanceCents { get; set; }` |
| [OccurredAt](../../src/Finance.Infrastructure/Persistence/MovementRecord.cs#L12) | `public DateTimeOffset OccurredAt { get; set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-48"></a>
## MovementRecordConfiguration.cs

Arquivo: [src/Finance.Infrastructure/Persistence/MovementRecordConfiguration.cs](../../src/Finance.Infrastructure/Persistence/MovementRecordConfiguration.cs)

Mapeamento EF e constraints dos movimentos do laboratório.

### `MovementRecordConfiguration` — classe

Herda/implementa: `: IEntityTypeConfiguration<MovementRecord>`.

#### [MovementRecordConfiguration.Configure](../../src/Finance.Infrastructure/Persistence/MovementRecordConfiguration.cs#L6)

Define estado de autorização, origens e permissão da instalação.

Assinatura: `public void Configure(EntityTypeBuilder<MovementRecord> b)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `b.ToTable`, `t.HasCheckConstraint`, `b.HasKey`, `b.Property(x => x.Id).ValueGeneratedNever`, `b.Property`, `b.HasOne<AccountRecord>().WithMany().HasForeignKey(x => x.AccountId).OnDelete`, `b.HasOne<AccountRecord>().WithMany().HasForeignKey`, `b.HasOne<AccountRecord>().WithMany`, `b.HasOne<AccountRecord>`, `b.HasIndex(x => new { x.AccountId, x.Sequence }).IsUnique`, `b.HasIndex`, `b.Property(x => x.AmountWhole).HasPrecision`, `b.Property(x => x.ResultingBalanceWhole).HasPrecision`, `b.Property(x => x.OccurredAt).HasColumnType`.


<a id="arquivo-49"></a>
## PersistedMoney.cs

Arquivo: [src/Finance.Infrastructure/Persistence/PersistedMoney.cs](../../src/Finance.Infrastructure/Persistence/PersistedMoney.cs)

Separa e recompõe parte inteira/centavos para persistir exatamente valores do laboratório.

### `PersistedMoney` — classe

#### [PersistedMoney.Split](../../src/Finance.Infrastructure/Persistence/PersistedMoney.cs#L5)

Separa o decimal em componentes persistíveis sem perder precisão do laboratório.

Assinatura: `public static (decimal Whole, byte Cents) Split(decimal amount)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `decimal.Truncate`.

#### [PersistedMoney.Restore](../../src/Finance.Infrastructure/Persistence/PersistedMoney.cs#L7)

Reconstrói o objeto/valor a partir de dados persistidos, verificando validade/exatidão.

Assinatura: `public static decimal Restore(decimal whole, byte cents)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `decimal.Truncate`.

Rejeições explícitas no corpo: `throw new InvalidPersistedStateException();`; `throw new InvalidPersistedStateException();`; `throw new InvalidPersistedStateException();`.


<a id="arquivo-50"></a>
## IPluggyClient.cs

Arquivo: [src/Finance.Infrastructure/Pluggy/IPluggyClient.cs](../../src/Finance.Infrastructure/Pluggy/IPluggyClient.cs)

Interface da integração externa; testes substituem chamadas reais por implementações simuladas.

### `IPluggyClient` — interface (contrato de implementação)

#### [IPluggyClient.CreateConnectTokenAsync](../../src/Finance.Infrastructure/Pluggy/IPluggyClient.cs#L5)

POST /connect-token: pede ao Pluggy um token para abrir o widget, usando o ID da pessoa como clientUserId.

Assinatura: `Task<PluggyConnectTokenResponse> CreateConnectTokenAsync( string? clientUserId, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

#### [IPluggyClient.ListItemsAsync](../../src/Finance.Infrastructure/Pluggy/IPluggyClient.cs#L9)

Consulta os itens disponíveis para as credenciais da aplicação; a autorização por pessoa é feita na camada de serviço.

Assinatura: `Task<PluggyItemsResponse> ListItemsAsync(CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

#### [IPluggyClient.GetItemAsync](../../src/Finance.Infrastructure/Pluggy/IPluggyClient.cs#L11)

Consulta um item específico no provedor; usado para comprovar seu vínculo.

Assinatura: `Task<PluggyItem> GetItemAsync(string itemId, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

#### [IPluggyClient.ListAccountsAsync](../../src/Finance.Infrastructure/Pluggy/IPluggyClient.cs#L13)

GET /connections/{id}/accounts: contas importadas da conexão.

Assinatura: `Task<PluggyAccountsResponse> ListAccountsAsync( string itemId, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

#### [IPluggyClient.ListTransactionsAsync](../../src/Finance.Infrastructure/Pluggy/IPluggyClient.cs#L17)

Consulta uma página de transações da conta externa, incluindo cursor quando fornecido.

Assinatura: `Task<PluggyTransactionsResponse> ListTransactionsAsync( string accountId, string? cursor, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.


<a id="arquivo-51"></a>
## PluggyClient.cs

Arquivo: [src/Finance.Infrastructure/Pluggy/PluggyClient.cs](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs)

Implementa HTTP com Pluggy, autenticação temporária, retentativa após 401 e desserialização de contratos.

### `PluggyClient` — classe

Herda/implementa: `: IPluggyClient`.

**Construtor primário / dados posicionais:** `PluggyClient( HttpClient httpClient, IOptions<PluggyOptions> options, TimeProvider timeProvider, ILogger<PluggyClient> logger)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private readonly PluggyOptions _options = options.Value;`
- `private readonly SemaphoreSlim _authenticationLock = new(1, 1);`
- `private string? _apiKey;`
- `private DateTimeOffset _apiKeyExpiresAt;`

#### [PluggyClient.CreateConnectTokenAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L20)

POST /connect-token: pede ao Pluggy um token para abrir o widget, usando o ID da pessoa como clientUserId.

Assinatura: `public async Task<PluggyConnectTokenResponse> CreateConnectTokenAsync( string? clientUserId, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SendWithAuthenticationAsync`, `JsonContent.Create`, `CreateDependencyExceptionAsync`, `response.Content.ReadFromJsonAsync<PluggyConnectTokenResponse>`.

Rejeições explícitas no corpo: `throw await CreateDependencyExceptionAsync(response, "create connect token", cancellationToken);`.

Estado atribuído diretamente: `Content`.

#### [PluggyClient.ListItemsAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L41)

Consulta os itens disponíveis para as credenciais da aplicação; a autorização por pessoa é feita na camada de serviço.

Assinatura: `public async Task<PluggyItemsResponse> ListItemsAsync(CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SendWithAuthenticationAsync`, `CreateDependencyExceptionAsync`, `response.Content.ReadFromJsonAsync<PluggyItemsResponse>`.

Rejeições explícitas no corpo: `throw await CreateDependencyExceptionAsync(response, "list items", cancellationToken);`.

#### [PluggyClient.GetItemAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L54)

Consulta um item específico no provedor; usado para comprovar seu vínculo.

Assinatura: `public async Task<PluggyItem> GetItemAsync( string itemId, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `SendWithAuthenticationAsync`, `Uri.EscapeDataString`, `itemId.Trim`, `CreateDependencyExceptionAsync`, `response.Content.ReadFromJsonAsync<PluggyItem>`.

Rejeições explícitas no corpo: `throw new ArgumentException("The item id is required.", nameof(itemId));`; `throw await CreateDependencyExceptionAsync(response, "get item", cancellationToken);`.

#### [PluggyClient.ListAccountsAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L74)

GET /connections/{id}/accounts: contas importadas da conexão.

Assinatura: `public async Task<PluggyAccountsResponse> ListAccountsAsync( string itemId, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `SendWithAuthenticationAsync`, `Uri.EscapeDataString`, `itemId.Trim`, `CreateDependencyExceptionAsync`, `response.Content.ReadFromJsonAsync<PluggyAccountsResponse>`.

Rejeições explícitas no corpo: `throw new ArgumentException("The item id is required.", nameof(itemId));`; `throw await CreateDependencyExceptionAsync(response, "list accounts", cancellationToken);`.

#### [PluggyClient.ListTransactionsAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L94)

Consulta uma página de transações da conta externa, incluindo cursor quando fornecido.

Assinatura: `public async Task<PluggyTransactionsResponse> ListTransactionsAsync( string accountId, string? cursor, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `Uri.EscapeDataString`, `accountId.Trim`, `SendWithAuthenticationAsync`, `CreateDependencyExceptionAsync`, `response.Content.ReadFromJsonAsync<PluggyTransactionsResponse>`.

Rejeições explícitas no corpo: `throw new ArgumentException("The account id is required.", nameof(accountId));`; `throw await CreateDependencyExceptionAsync(response, "list transactions", cancellationToken);`.

#### [PluggyClient.SendWithAuthenticationAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L117)

Envia requisição autenticada e retenta uma vez após resposta 401 com invalidação da chave temporária.

Assinatura: `private async Task<HttpResponseMessage> SendWithAuthenticationAsync( Func<HttpRequestMessage> requestFactory, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `GetApiKeyAsync`, `requestFactory`, `request.Headers.Add`, `httpClient.SendAsync`, `response.Dispose`, `InvalidateApiKey`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Pluggy authentication did not complete.");`.

#### [PluggyClient.GetApiKeyAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L138)

Usa chave configurada ou obtém chave temporária; controla cache por instância e concorrência via semáforo.

Assinatura: `private async Task<string> GetApiKeyAsync(CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `timeProvider.GetUtcNow().AddMinutes`, `timeProvider.GetUtcNow`, `_authenticationLock.WaitAsync`, `JsonContent.Create`, `httpClient.SendAsync`, `CreateDependencyExceptionAsync`, `response.Content .ReadFromJsonAsync<PluggyAuthenticationResponse>`, `timeProvider.GetUtcNow().AddHours`, `_authenticationLock.Release`.

Rejeições explícitas no corpo: `throw new PluggyDependencyException( "Configure Pluggy:ClientId and Pluggy:ClientSecret in the local secrets.");`; `throw await CreateDependencyExceptionAsync(response, "authenticate", cancellationToken);`; `throw new PluggyDependencyException("Pluggy returned an empty API key.");`.

Estado atribuído diretamente: `Content`.

#### [PluggyClient.InvalidateApiKey](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L190)

Apaga a chave temporária e validade do cache desta instância.

Assinatura: `private void InvalidateApiKey()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `logger.LogWarning`.

#### [PluggyClient.CreateDependencyExceptionAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L197)

Produz exceção com operação e status HTTP, sem incluir o corpo potencialmente sensível do provedor.

Assinatura: `private static Task<PluggyDependencyException> CreateDependencyExceptionAsync( HttpResponseMessage response, string operation, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Task.FromResult`.

### `PluggyDependencyException` — classe

Herda/implementa: `: Exception(message)`.

**Construtor primário / dados posicionais:** `PluggyDependencyException( string message, string? providerDetail = null, HttpStatusCode? providerStatusCode = null, string? operation = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [ProviderDetail](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L217) | `public string? ProviderDetail { get; } = providerDetail;` |
| [ProviderStatusCode](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L218) | `public HttpStatusCode? ProviderStatusCode { get; } = providerStatusCode;` |
| [Operation](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L219) | `public string? Operation { get; } = operation;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-52"></a>
## PluggyContracts.cs

Arquivo: [src/Finance.Infrastructure/Pluggy/PluggyContracts.cs](../../src/Finance.Infrastructure/Pluggy/PluggyContracts.cs)

Records que correspondem ao JSON recebido do Pluggy; os atributos JsonPropertyName ligam nomes JSON às propriedades C#.

### `PluggyAuthenticationResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PluggyAuthenticationResponse( [property: JsonPropertyName("apiKey")] string ApiKey)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PluggyConnectTokenResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PluggyConnectTokenResponse( [property: JsonPropertyName("accessToken")] string AccessToken)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PluggyItemsResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PluggyItemsResponse( [property: JsonPropertyName("total")] int Total, [property: JsonPropertyName("results")] IReadOnlyList<PluggyItem> Results)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PluggyItem` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PluggyItem( [property: JsonPropertyName("id")] string Id, [property: JsonPropertyName("connector")] PluggyConnector? Connector, [property: JsonPropertyName("status")] string? Status, [property: JsonPropertyName("lastUpdatedAt")] DateTimeOffset? LastUpdatedAt, [property: JsonPropertyName("clientUserId")] string? ClientUserId = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PluggyConnector` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PluggyConnector( [property: JsonPropertyName("name")] string? Name)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PluggyAccountsResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PluggyAccountsResponse( [property: JsonPropertyName("total")] int Total, [property: JsonPropertyName("results")] IReadOnlyList<PluggyAccount> Results)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PluggyAccount` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PluggyAccount( [property: JsonPropertyName("id")] string Id, [property: JsonPropertyName("type")] string? Type, [property: JsonPropertyName("subtype")] string? Subtype, [property: JsonPropertyName("number")] string? Number, [property: JsonPropertyName("name")] string? Name, [property: JsonPropertyName("marketingName")] string? MarketingName, [property: JsonPropertyName("balance")] decimal? Balance, [property: JsonPropertyName("itemId")] string ItemId, [property: JsonPropertyName("currencyCode")] string? CurrencyCode)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PluggyTransactionsResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PluggyTransactionsResponse( [property: JsonPropertyName("total")] int Total, [property: JsonPropertyName("results")] IReadOnlyList<PluggyTransaction> Results, [property: JsonPropertyName("nextCursor")] string? NextCursor)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PluggyTransaction` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PluggyTransaction( [property: JsonPropertyName("id")] string Id, [property: JsonPropertyName("accountId")] string AccountId, [property: JsonPropertyName("date")] DateTimeOffset Date, [property: JsonPropertyName("description")] string? Description, [property: JsonPropertyName("amount")] decimal Amount, [property: JsonPropertyName("currencyCode")] string? CurrencyCode, [property: JsonPropertyName("status")] string? Status, [property: JsonPropertyName("type")] string? Type)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-53"></a>
## PluggyOptions.cs

Arquivo: [src/Finance.Infrastructure/Pluggy/PluggyOptions.cs](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs)

Configuração do provedor, incluindo credenciais do servidor e mapa administrativo de proprietários legados.

### `PluggyOptions` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [ApiKey](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs#L8) | `public string ApiKey { get; set; } = "";` |
| [ClientId](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs#L9) | `public string ClientId { get; set; } = "";` |
| [ClientSecret](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs#L10) | `public string ClientSecret { get; set; } = "";` |
| [BaseUrl](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs#L11) | `public string BaseUrl { get; set; } = "https://api.pluggy.ai/";` |
| [LegacyItemOwners](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs#L15) | `[ConfigurationKeyName("ProprietariosLegados")] public Dictionary<string, Guid> LegacyItemOwners { get; set; } = new(StringComparer.Ordinal);` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `public const string SectionName = "Pluggy";`

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-54"></a>
## PluggyTransactionReader.cs

Arquivo: [src/Finance.Infrastructure/Pluggy/PluggyTransactionReader.cs](../../src/Finance.Infrastructure/Pluggy/PluggyTransactionReader.cs)

Percorre todas as páginas de transações; detecta cursor repetido e nunca apresenta o limite defensivo como sucesso.

### `PluggyTransactionReader` — classe

**Estado interno / constantes:**

- `private const int MaxPages = 1000;`

#### [PluggyTransactionReader.ReadAllAsync](../../src/Finance.Infrastructure/Pluggy/PluggyTransactionReader.cs#L10)

Percorre páginas até não haver nextCursor; detecta ciclos e falha se ultrapassar o limite defensivo.

Assinatura: `public static async IAsyncEnumerable<PluggyTransaction> ReadAllAsync( IPluggyClient pluggy, string accountId, [EnumeratorCancellation] CancellationToken cancellationToken)`.

Retorno: sequência assíncrona; consuma com await foreach.

Operações/dependências chamadas: `cancellationToken.ThrowIfCancellationRequested`, `pluggy.ListTransactionsAsync`, `string.IsNullOrWhiteSpace`, `seenCursors.Add`.

Rejeições explícitas no corpo: `throw new PluggyDependencyException("The provider repeated a transaction cursor.");`; `throw new PluggyDependencyException("The history exceeded the page limit of one sync.");`.


<a id="arquivo-55"></a>
## AccountListingSqlServer.cs

Arquivo: [src/Finance.Infrastructure/Services/AccountListingSqlServer.cs](../../src/Finance.Infrastructure/Services/AccountListingSqlServer.cs)

Consulta paginada e busca das contas fictícias no SQL Server.

### `AccountListingSqlServer` — classe

**Construtor primário / dados posicionais:** `AccountListingSqlServer(IDbContextFactory<FinanceDbContext> factory)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `public const string Collation = "Latin1_General_100_CI_AI_SC";`

#### [AccountListingSqlServer.FindAsync](../../src/Finance.Infrastructure/Services/AccountListingSqlServer.cs#L12)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public Task<StoredAccountPage> FindAsync(AccountQuery accountQuery, CancellationToken ct = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AccountsSqlServer.Execute`, `factory.CreateDbContextAsync`, `db.Accounts.AsNoTracking`, `db.Accounts.FromSqlInterpolated($""" SELECT * FROM [Accounts] WHERE CHARINDEX({accountQuery.Search}, [Holder] COLLATE Latin1_General_100_CI_AI_SC) > 0 """).AsNoTracking`, `db.Accounts.FromSqlInterpolated`, `query.OrderBy(x => EF.Functions.Collate(x.Holder, Collation)) .ThenBy(x => x.Id).Skip(offset).Take(AccountQuery.PageSize + 1).ToListAsync`, `query.OrderBy(x => EF.Functions.Collate(x.Holder, Collation)) .ThenBy(x => x.Id).Skip(offset).Take`, `query.OrderBy(x => EF.Functions.Collate(x.Holder, Collation)) .ThenBy(x => x.Id).Skip`, `query.OrderBy(x => EF.Functions.Collate(x.Holder, Collation)) .ThenBy`, `query.OrderBy`, `EF.Functions.Collate`, `rows.Select(x => new StoredAccount(x.Id, AccountRecordMapper.Restore(x))).ToArray`, `rows.Select`, `AccountRecordMapper.Restore` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new InvalidPersistedStateException();`.


<a id="arquivo-56"></a>
## AccountsSqlServer.cs

Arquivo: [src/Finance.Infrastructure/Services/AccountsSqlServer.cs](../../src/Finance.Infrastructure/Services/AccountsSqlServer.cs)

Persistência das contas fictícias: criação, leitura, alterações com concorrência e registro de movimentos.

### `AccountsSqlServer` — classe

**Construtor primário / dados posicionais:** `AccountsSqlServer(IDbContextFactory<FinanceDbContext> factory, TimeProvider clock)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [AccountsSqlServer.CreateAsync](../../src/Finance.Infrastructure/Services/AccountsSqlServer.cs#L10)

Cria uma conta fictícia e persiste seu estado inicial.

Assinatura: `public Task<StoredAccount> CreateAsync(string holder, CancellationToken cancellationToken = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Execute`, `factory.CreateDbContextAsync`, `Guid.NewGuid`, `clock.GetUtcNow().ToUniversalTime`, `clock.GetUtcNow`, `AccountRecordMapper.Update`, `db.Accounts.Add`, `db.SaveChangesAsync`.

#### [AccountsSqlServer.FindAsync](../../src/Finance.Infrastructure/Services/AccountsSqlServer.cs#L23)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public Task<StoredAccount?> FindAsync(Guid id, CancellationToken cancellationToken = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Execute`, `factory.CreateDbContextAsync`, `Read`, `AccountRecordMapper.Restore`.

#### [AccountsSqlServer.ApplyMovementAsync](../../src/Finance.Infrastructure/Services/AccountsSqlServer.cs#L30)

Executa depósito/saque fictício preservando saldo e histórico conforme concorrência e validação.

Assinatura: `public Task<StoredAccount?> ApplyMovementAsync(Guid id, MovementType type, Func<decimal> getAmount, CancellationToken cancellationToken = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Execute`, `factory.CreateDbContextAsync`, `Read`, `AccountRecordMapper.Restore`, `getAmount`, `account.Deposit`, `account.Withdraw`, `nameof`, `AccountRecordMapper.Update`, `db.Database.BeginTransactionAsync`, `db.SaveChangesAsync`, `transaction.RollbackAsync`, `clock.GetUtcNow`, `PersistedMoney.Split` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new ArgumentOutOfRangeException(nameof(type));`; `throw new InvalidPersistedStateException();`; `throw new PersistentConcurrencyException();`; `throw new PersistentConcurrencyException();`.

Estado atribuído diretamente: `Id`, `Type`, `ResultingBalanceWhole`, `OccurredAt`.

#### [AccountsSqlServer.Read](../../src/Finance.Infrastructure/Services/AccountsSqlServer.cs#L75)

Lê e interpreta os dados do contrato/componente; parâmetros e chamadas abaixo mostram a fonte exata.

Assinatura: `private static async Task<AccountRecord?> Read(FinanceDbContext db, Guid id, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.Accounts.SingleOrDefaultAsync`.

Rejeições explícitas no corpo: `throw new InvalidPersistedStateException();`.

#### [AccountsSqlServer.Execute](../../src/Finance.Infrastructure/Services/AccountsSqlServer.cs#L81)

Executa a operação do componente, controlando recursos e/ou convertendo exceções conforme as chamadas e cláusulas do método.

Assinatura: `internal static async Task<T> Execute<T>(Func<Task<T>> operation)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `operation`, `IsUnavailable`.

Rejeições explícitas no corpo: `throw new PersistenceUnavailableException();`; `throw new PersistenceUnavailableException();`.

#### [AccountsSqlServer.IsUnavailable](../../src/Finance.Infrastructure/Services/AccountsSqlServer.cs#L91)

Classifica falhas SQL que devem ser apresentadas como indisponibilidade.

Assinatura: `private static bool IsUnavailable(SqlException error)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `error.Errors.Cast<SqlError>().Any`, `error.Errors.Cast<SqlError>`.


<a id="arquivo-57"></a>
## StatementsSqlServer.cs

Arquivo: [src/Finance.Infrastructure/Services/StatementsSqlServer.cs](../../src/Finance.Infrastructure/Services/StatementsSqlServer.cs)

Consulta do extrato fictício com validação, restauração e continuação.

### `StatementsSqlServer` — classe

**Construtor primário / dados posicionais:** `StatementsSqlServer(IDbContextFactory<FinanceDbContext> factory)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [StatementsSqlServer.FindAsync](../../src/Finance.Infrastructure/Services/StatementsSqlServer.cs#L9)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public Task<StoredStatement?> FindAsync(Guid id, StatementContinuation? continuation, CancellationToken ct = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AccountsSqlServer.Execute`, `Find`.

Rejeições explícitas no corpo: `throw new InvalidPersistedStateException();`.

#### [StatementsSqlServer.Find](../../src/Finance.Infrastructure/Services/StatementsSqlServer.cs#L16)

Executa a consulta interna do extrato e constrói sua continuação.

Assinatura: `private async Task<StoredStatement?> Find(Guid id, StatementContinuation? continuation, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `factory.CreateDbContextAsync`, `db.Accounts.AsNoTracking().SingleOrDefaultAsync`, `db.Accounts.AsNoTracking`, `AccountRecordMapper.Restore`, `PersistedMoney.Restore`, `db.Movements.AsNoTracking().Where`, `db.Movements.AsNoTracking`, `query.SingleOrDefaultAsync`, `Restore`, `query.Where`, `page.Where`, `page.OrderByDescending(x => x.Sequence).Take(21).ToListAsync`, `page.OrderByDescending(x => x.Sequence).Take`, `page.OrderByDescending` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new InvalidPersistedStateException();`; `throw new InvalidStatementContinuationException();`; `throw new InvalidPersistedStateException();`; `throw new InvalidPersistedStateException();`.

#### [StatementsSqlServer.Restore](../../src/Finance.Infrastructure/Services/StatementsSqlServer.cs#L59)

Reconstrói o objeto/valor a partir de dados persistidos, verificando validade/exatidão.

Assinatura: `private static Movement Restore(MovementRecord row)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `PersistedMoney.Restore`.

Rejeições explícitas no corpo: `throw new InvalidPersistedStateException();`; `throw new InvalidPersistedStateException();`.

