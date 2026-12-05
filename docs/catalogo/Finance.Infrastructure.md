# Catálogo: Finance.Infrastructure

Revisão do código: 05/12/2026. [Índice](README.md) · [Guia explicado](../entenda-o-winnie.md).

Cada entrada aponta ao arquivo original. Assinaturas, membros e chamadas foram extraídos da sintaxe C# (Roslyn); as explicações descrevem o papel dos componentes. Chamadas listadas não representam necessariamente ordem de execução: podem estar em ramos, lambdas ou condições. `public` é acesso externo; `private` restringe ao tipo; `protected` permite classes derivadas.

- [Assistente/AssistenteDbContext.cs](#arquivo-1)
- [Assistente/AssistenteDbContextFactory.cs](#arquivo-2)
- [Assistente/AssistentePostgreSqlDbContext.cs](#arquivo-3)
- [Assistente/AssistentePostgreSqlDbContextFactory.cs](#arquivo-4)
- [Assistente/EmailSender.cs](#arquivo-5)
- [Assistente/ErrosPersistenciaAssistente.cs](#arquivo-6)
- [Assistente/ExpiracaoPendenciasService.cs](#arquivo-7)
- [Assistente/ImportacaoService.cs](#arquivo-8)
- [Assistente/Migrations/20261004005958_CriarAssistentePessoal.cs](#arquivo-9)
- [Assistente/Migrations/20261004005958_CriarAssistentePessoal.Designer.cs](#arquivo-10)
- [Assistente/Migrations/20261004154339_AutorizarCaptura.cs](#arquivo-11)
- [Assistente/Migrations/20261004154339_AutorizarCaptura.Designer.cs](#arquivo-12)
- [Assistente/Migrations/20261006171111_RegistrarConexoesOpenFinance.cs](#arquivo-13)
- [Assistente/Migrations/20261006171111_RegistrarConexoesOpenFinance.Designer.cs](#arquivo-14)
- [Assistente/Migrations/20261006182013_RegistrarContasOpenFinance.cs](#arquivo-15)
- [Assistente/Migrations/20261006182013_RegistrarContasOpenFinance.Designer.cs](#arquivo-16)
- [Assistente/Migrations/20261006184000_MarcarDecisoesConciliacaoLegadas.cs](#arquivo-17)
- [Assistente/Migrations/20261006184000_MarcarDecisoesConciliacaoLegadas.Designer.cs](#arquivo-18)
- [Assistente/Migrations/20261006202453_RegistrarTransacoesOpenFinance.cs](#arquivo-19)
- [Assistente/Migrations/20261006202453_RegistrarTransacoesOpenFinance.Designer.cs](#arquivo-20)
- [Assistente/Migrations/20261006205002_AdicionarRevisaoTransacoesOpenFinance.cs](#arquivo-21)
- [Assistente/Migrations/20261006205002_AdicionarRevisaoTransacoesOpenFinance.Designer.cs](#arquivo-22)
- [Assistente/Migrations/20261006205031_NormalizarRevisaoTransacoes.cs](#arquivo-23)
- [Assistente/Migrations/20261006205031_NormalizarRevisaoTransacoes.Designer.cs](#arquivo-24)
- [Assistente/Migrations/20261006205056_ClassificarConciliacaoInicial.cs](#arquivo-25)
- [Assistente/Migrations/20261006205056_ClassificarConciliacaoInicial.Designer.cs](#arquivo-26)
- [Assistente/Migrations/20261006210816_PreservarDecisaoConciliacao.cs](#arquivo-27)
- [Assistente/Migrations/20261006210816_PreservarDecisaoConciliacao.Designer.cs](#arquivo-28)
- [Assistente/Migrations/20261017135518_AdicionarEstabelecimentosCnpj.cs](#arquivo-29)
- [Assistente/Migrations/20261017135518_AdicionarEstabelecimentosCnpj.Designer.cs](#arquivo-30)
- [Assistente/Migrations/20261017174313_AdicionarRegrasCategoriaEstabelecimento.cs](#arquivo-31)
- [Assistente/Migrations/20261017174313_AdicionarRegrasCategoriaEstabelecimento.Designer.cs](#arquivo-32)
- [Assistente/Migrations/AssistenteDbContextModelSnapshot.cs](#arquivo-33)
- [Assistente/OpenFinanceService.cs](#arquivo-34)
- [Assistente/Persistence/MovimentacaoRegistro.cs](#arquivo-35)
- [Assistente/PersistenciaAssistente.cs](#arquivo-36)
- [Assistente/PostgreSqlMigrations/20261023141750_CriarAssistentePostgreSql.cs](#arquivo-37)
- [Assistente/PostgreSqlMigrations/20261023141750_CriarAssistentePostgreSql.Designer.cs](#arquivo-38)
- [Assistente/PostgreSqlMigrations/AssistentePostgreSqlDbContextModelSnapshot.cs](#arquivo-39)
- [Assistente/PropriedadeOpenFinance.cs](#arquivo-40)
- [Assistente/ProtecaoObservacoes.cs](#arquivo-41)
- [Assistente/RevisaoService.cs](#arquivo-42)
- [Assistente/UsuarioIdentity.cs](#arquivo-43)
- [Contracts/ConsultaContas.cs](#arquivo-44)
- [Contracts/ContaArmazenada.cs](#arquivo-45)
- [Contracts/ContinuacaoExtrato.cs](#arquivo-46)
- [Contracts/ExtratoArmazenado.cs](#arquivo-47)
- [Contracts/PaginaContasArmazenada.cs](#arquivo-48)
- [Exceptions/ConcorrenciaPersistenteException.cs](#arquivo-49)
- [Exceptions/ContinuacaoExtratoInvalidaException.cs](#arquivo-50)
- [Exceptions/EstadoPersistidoInvalidoException.cs](#arquivo-51)
- [Exceptions/PersistenciaIndisponivelException.cs](#arquivo-52)
- [Migrations/20261002021738_CriarContas.cs](#arquivo-53)
- [Migrations/20261002021738_CriarContas.Designer.cs](#arquivo-54)
- [Migrations/20261002124337_AdicionarMovimentacoesEReferencia.cs](#arquivo-55)
- [Migrations/20261002124337_AdicionarMovimentacoesEReferencia.Designer.cs](#arquivo-56)
- [Migrations/FinanceDbContextModelSnapshot.cs](#arquivo-57)
- [Persistence/ContaRegistro.cs](#arquivo-58)
- [Persistence/ContaRegistroConfiguration.cs](#arquivo-59)
- [Persistence/ContaRegistroMapper.cs](#arquivo-60)
- [Persistence/FinanceDbContext.cs](#arquivo-61)
- [Persistence/MovimentacaoRegistro.cs](#arquivo-62)
- [Persistence/MovimentacaoRegistroConfiguration.cs](#arquivo-63)
- [Persistence/ValorMonetarioPersistido.cs](#arquivo-64)
- [Pluggy/IPluggyClient.cs](#arquivo-65)
- [Pluggy/LeitorTransacoesPluggy.cs](#arquivo-66)
- [Pluggy/PluggyClient.cs](#arquivo-67)
- [Pluggy/PluggyContracts.cs](#arquivo-68)
- [Pluggy/PluggyOptions.cs](#arquivo-69)
- [Services/ContasSqlServer.cs](#arquivo-70)
- [Services/ExtratosSqlServer.cs](#arquivo-71)
- [Services/ListagemContasSqlServer.cs](#arquivo-72)

<a id="arquivo-1"></a>
## AssistenteDbContext.cs

Arquivo: [src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs)

Contexto EF Core do assistente e Identity; mapeia entidades, índices, relacionamentos e filtros por pessoa.

### `AssistenteDbContext` — classe

Herda/implementa: `: IdentityDbContext<UsuarioIdentity, IdentityRole<Guid>, Guid>(options)`.

**Construtor primário / dados posicionais:** `AssistenteDbContext(DbContextOptions options, IPessoaAtual? pessoa = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [PessoaId](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L13) | `public Guid PessoaId => pessoa?.Id ?? Guid.Empty;` |
| [Pessoas](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L14) | `public DbSet<Pessoa> Pessoas => Set<Pessoa>();` |
| [Instalacoes](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L15) | `public DbSet<Instalacao> Instalacoes => Set<Instalacao>();` |
| [Observacoes](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L16) | `public DbSet<Observacao> Observacoes => Set<Observacao>();` |
| [Movimentacoes](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L17) | `public DbSet<MovimentacaoRegistro> Movimentacoes => Set<MovimentacaoRegistro>();` |
| [ConexoesOpenFinance](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L18) | `public DbSet<ConexaoOpenFinance> ConexoesOpenFinance => Set<ConexaoOpenFinance>();` |
| [ContasOpenFinance](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L19) | `public DbSet<ContaOpenFinance> ContasOpenFinance => Set<ContaOpenFinance>();` |
| [TransacoesOpenFinance](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L20) | `public DbSet<TransacaoOpenFinance> TransacoesOpenFinance => Set<TransacaoOpenFinance>();` |
| [EstabelecimentosCnpj](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L21) | `public DbSet<EstabelecimentoCnpj> EstabelecimentosCnpj => Set<EstabelecimentoCnpj>();` |
| [RegrasCategoriaEstabelecimento](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L22) | `public DbSet<RegraCategoriaEstabelecimento> RegrasCategoriaEstabelecimento => Set<RegraCategoriaEstabelecimento>();` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [AssistenteDbContext.OnModelCreating](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L23)

Configura como os tipos e relacionamentos viram tabelas, índices, constraints e filtros EF.

Assinatura: `protected override void OnModelCreating(ModelBuilder model)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnModelCreating`, `string.Equals`, `model.Entity<UsuarioIdentity>().HasIndex(x => x.NormalizedEmail).IsUnique() .HasFilter`, `model.Entity<UsuarioIdentity>().HasIndex(x => x.NormalizedEmail).IsUnique`, `model.Entity<UsuarioIdentity>().HasIndex`, `model.Entity<UsuarioIdentity>`, `Coluna`, `model.Entity<Pessoa>`, `e.ToTable`, `e.HasKey`, `e.Property(x => x.NomeExibicao).HasMaxLength(100).IsRequired`, `e.Property(x => x.NomeExibicao).HasMaxLength`, `e.Property`, `e.HasOne<UsuarioIdentity>().WithOne().HasForeignKey<Pessoa>(x => x.Id).OnDelete` (lista parcial; o link mostra o corpo completo).

#### [AssistenteDbContext.SaveChanges](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L158)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `public override int SaveChanges(bool acceptAllChangesOnSuccess)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `PrepararVersoesPostgreSql`, `base.SaveChanges`.

#### [AssistenteDbContext.SaveChangesAsync](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L164)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `PrepararVersoesPostgreSql`, `base.SaveChangesAsync`.

#### [AssistenteDbContext.PrepararVersoesPostgreSql](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L170)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void PrepararVersoesPostgreSql()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.Equals`, `ChangeTracker.Entries<MovimentacaoRegistro>() .Where`, `ChangeTracker.Entries<MovimentacaoRegistro>`, `RandomNumberGenerator.GetBytes`, `ChangeTracker.Entries<Observacao>() .Where`, `ChangeTracker.Entries<Observacao>`, `entrada.Property<byte[]>`.

### Funções locais

São auxiliares declarados dentro de outro método/fluxo, não endpoints independentes.

- [Coluna](../../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs#L29): `string Coluna(string nome)`. Auxilia o fluxo que a contém; consulte o corpo no link para a regra específica.

<a id="arquivo-2"></a>
## AssistenteDbContextFactory.cs

Arquivo: [src/Finance.Infrastructure/Assistente/AssistenteDbContextFactory.cs](../../src/Finance.Infrastructure/Assistente/AssistenteDbContextFactory.cs)

Cria contexto em tempo de desenvolvimento para comandos de migrations, exigindo catálogo pessoal separado.

### `AssistenteDbContextFactory` — classe

Herda/implementa: `: IDesignTimeDbContextFactory<AssistenteDbContext>`.

#### [AssistenteDbContextFactory.CreateDbContext](../../src/Finance.Infrastructure/Assistente/AssistenteDbContextFactory.cs#L7)

Cria o contexto para ferramentas de migrations a partir da configuração permitida.

Assinatura: `public AssistenteDbContext CreateDbContext(string[] args)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ConfiguracaoPersistenciaAssistente.CriarParaMigrations`, `persistencia.Configurar`.


<a id="arquivo-3"></a>
## AssistentePostgreSqlDbContext.cs

Arquivo: [src/Finance.Infrastructure/Assistente/AssistentePostgreSqlDbContext.cs](../../src/Finance.Infrastructure/Assistente/AssistentePostgreSqlDbContext.cs)

Subclasse vazia do AssistenteDbContext que existe só para manter um histórico de migrations PostgreSQL separado do SQL Server.

### `AssistentePostgreSqlDbContext` — classe

Herda/implementa: `: AssistenteDbContext(options, pessoa)`.

**Construtor primário / dados posicionais:** `AssistentePostgreSqlDbContext( DbContextOptions<AssistentePostgreSqlDbContext> options, IPessoaAtual? pessoa = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-4"></a>
## AssistentePostgreSqlDbContextFactory.cs

Arquivo: [src/Finance.Infrastructure/Assistente/AssistentePostgreSqlDbContextFactory.cs](../../src/Finance.Infrastructure/Assistente/AssistentePostgreSqlDbContextFactory.cs)

Cria o contexto PostgreSQL em tempo de design (dotnet ef), exigindo Assistente__Banco__Provedor=PostgreSql.

### `AssistentePostgreSqlDbContextFactory` — classe

Herda/implementa: `: IDesignTimeDbContextFactory<AssistentePostgreSqlDbContext>`.

#### [AssistentePostgreSqlDbContextFactory.CreateDbContext](../../src/Finance.Infrastructure/Assistente/AssistentePostgreSqlDbContextFactory.cs#L8)

Cria o contexto para ferramentas de migrations a partir da configuração permitida.

Assinatura: `public AssistentePostgreSqlDbContext CreateDbContext(string[] args)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ConfiguracaoPersistenciaAssistente.CriarParaMigrations`, `persistencia.Configurar`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Defina Assistente__Banco__Provedor=PostgreSql antes de criar migrations PostgreSQL.");`.


<a id="arquivo-5"></a>
## EmailSender.cs

Arquivo: [src/Finance.Infrastructure/Assistente/EmailSender.cs](../../src/Finance.Infrastructure/Assistente/EmailSender.cs)

Implementa envio SMTP das mensagens de identidade; falha de transporte vira exceção controlada.

### `EnvioEmailIndisponivelException` — classe

Herda/implementa: `: Exception`.

#### [EnvioEmailIndisponivelException.EnvioEmailIndisponivelException](../../src/Finance.Infrastructure/Assistente/EmailSender.cs#L9)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public EnvioEmailIndisponivelException()`.

### `EmailSender` — classe

Herda/implementa: `: IEmailSender<UsuarioIdentity>`.

**Construtor primário / dados posicionais:** `EmailSender(IConfiguration configuration)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [EmailSender.SendConfirmationLinkAsync](../../src/Finance.Infrastructure/Assistente/EmailSender.cs#L14)

Envia link de confirmação de email por meio do transporte configurado.

Assinatura: `public Task SendConfirmationLinkAsync(UsuarioIdentity user, string email, string confirmationLink)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Enviar`, `WebUtility.HtmlDecode`.

#### [EmailSender.SendPasswordResetLinkAsync](../../src/Finance.Infrastructure/Assistente/EmailSender.cs#L16)

Envia link de recuperação de senha.

Assinatura: `public Task SendPasswordResetLinkAsync(UsuarioIdentity user, string email, string resetLink)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Enviar`, `WebUtility.HtmlDecode`.

#### [EmailSender.SendPasswordResetCodeAsync](../../src/Finance.Infrastructure/Assistente/EmailSender.cs#L18)

Envia código de recuperação de senha.

Assinatura: `public Task SendPasswordResetCodeAsync(UsuarioIdentity user, string email, string resetCode)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Enviar`.

#### [EmailSender.Enviar](../../src/Finance.Infrastructure/Assistente/EmailSender.cs#L21)

Envia os dados pelo transporte deste componente: HTTP no cliente móvel, SMTP no EmailSender ou fila no JobService.

Assinatura: `private async Task Enviar(string email, string assunto, string mensagem)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `configuration.GetValue`, `string.IsNullOrEmpty`, `TimeSpan.FromSeconds`, `client.SendMailAsync`.

Rejeições explícitas no corpo: `throw new EnvioEmailIndisponivelException();`; `throw new EnvioEmailIndisponivelException();`.


<a id="arquivo-6"></a>
## ErrosPersistenciaAssistente.cs

Arquivo: [src/Finance.Infrastructure/Assistente/ErrosPersistenciaAssistente.cs](../../src/Finance.Infrastructure/Assistente/ErrosPersistenciaAssistente.cs)

Reconhece violação de unicidade tanto no SQL Server (2601/2627) quanto no PostgreSQL (23505).

### `ErrosPersistenciaAssistente` — classe

#### [ErrosPersistenciaAssistente.EhViolacaoDeUnicidade](../../src/Finance.Infrastructure/Assistente/ErrosPersistenciaAssistente.cs#L9)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `public static bool EhViolacaoDeUnicidade(DbUpdateException exception)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.


<a id="arquivo-7"></a>
## ExpiracaoPendenciasService.cs

Arquivo: [src/Finance.Infrastructure/Assistente/ExpiracaoPendenciasService.cs](../../src/Finance.Infrastructure/Assistente/ExpiracaoPendenciasService.cs)

Serviço em segundo plano que expira lotes de observações pendentes conforme a política de retenção.

### `ExpiracaoPendenciasService` — classe

Herda/implementa: `: BackgroundService`.

**Construtor primário / dados posicionais:** `ExpiracaoPendenciasService(IServiceScopeFactory scopes, TimeProvider clock, ILogger<ExpiracaoPendenciasService> logger)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [ExpiracaoPendenciasService.ExpirarLote](../../src/Finance.Infrastructure/Assistente/ExpiracaoPendenciasService.cs#L9)

Seleciona e expira um lote de pendências, persistindo as alterações.

Assinatura: `public async Task<int> ExpirarLote(CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `scopes.CreateScope`, `scope.ServiceProvider.GetRequiredService<AssistenteDbContext>`, `clock.GetUtcNow`, `agora.AddDays`, `db.Observacoes.IgnoreQueryFilters().Where(x => x.Estado == "pendente" && x.CriadaEm <= limite) .OrderBy(x => x.CriadaEm).Take(100).ToListAsync`, `db.Observacoes.IgnoreQueryFilters().Where(x => x.Estado == "pendente" && x.CriadaEm <= limite) .OrderBy(x => x.CriadaEm).Take`, `db.Observacoes.IgnoreQueryFilters().Where(x => x.Estado == "pendente" && x.CriadaEm <= limite) .OrderBy`, `db.Observacoes.IgnoreQueryFilters().Where`, `db.Observacoes.IgnoreQueryFilters`, `obs.Expirar`, `db.Entry(obs).Property<string?>`, `db.Entry`, `db.SaveChangesAsync`.

#### [ExpiracaoPendenciasService.ExecuteAsync](../../src/Finance.Infrastructure/Assistente/ExpiracaoPendenciasService.cs#L26)

Laço do serviço hospedado que agenda/aguarda expiração e respeita cancelamento.

Assinatura: `protected override async Task ExecuteAsync(CancellationToken stoppingToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `TimeSpan.FromMinutes`, `timer.WaitForNextTickAsync`, `ExpirarLote`, `logger.LogWarning`.


<a id="arquivo-8"></a>
## ImportacaoService.cs

Arquivo: [src/Finance.Infrastructure/Assistente/ImportacaoService.cs](../../src/Finance.Infrastructure/Assistente/ImportacaoService.cs)

Importa envelopes de notificações, valida pessoa/instalação/origem e trata reentregas idempotentes.

### `EnvelopeObservacao` — record (contrato de dados)

**Construtor primário / dados posicionais:** `EnvelopeObservacao(Guid EventoId, Guid InstalacaoId, string Banco, string Pacote, string ChaveNotificacao, long PostTime, DateTimeOffset PrimeiroRecebimento, DateOnly DataLocalRecebimento, string Titulo, string Texto, Guid? EventoRelacionadoId = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ResultadoImportacao` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ResultadoImportacao(Guid EventoId, Guid ObservacaoId, string Estado, bool Nova)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ImportacaoException` — classe

Herda/implementa: `: Exception("Importacao rejeitada.")`.

**Construtor primário / dados posicionais:** `ImportacaoException(int status)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Status](../../src/Finance.Infrastructure/Assistente/ImportacaoService.cs#L12) | `public int Status { get; } = status;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `CatalogoOrigens` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Pacotes](../../src/Finance.Infrastructure/Assistente/ImportacaoService.cs#L16) | `public static IReadOnlyDictionary<string, string> Pacotes { get; } = new Dictionary<string, string> { ["nubank"] = "com.nu.production", ["itau"] = "com.itau", ["bradesco"] = "com.bradesco" };` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ImportacaoService` — classe

**Construtor primário / dados posicionais:** `ImportacaoService(AssistenteDbContext db, IPessoaAtual pessoa, TimeProvider clock, ProtecaoObservacoes protecao, IConfiguration config)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [ImportacaoService.Importar](../../src/Finance.Infrastructure/Assistente/ImportacaoService.cs#L21)

Valida o envelope e autorização de captura; cria observação ou reconhece reentrega.

Assinatura: `public async Task<ResultadoImportacao> Importar(EnvelopeObservacao e, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `DateOnly.FromDateTime`, `db.Instalacoes.SingleOrDefaultAsync`, `instalacao.Autoriza`, `CatalogoOrigens.Pacotes.TryGetValue`, `db.Observacoes.AnyAsync`, `Convert.FromBase64String`, `Convert.ToHexString`, `HMACSHA256.HashData`, `Encoding.UTF8.GetBytes`, `JsonSerializer.Serialize`, `CryptographicOperations.ZeroMemory`, `Existente`, `Reentrega` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new ImportacaoException(400);`; `throw new ImportacaoException(413);`; `throw new ImportacaoException(403);`; `throw new ImportacaoException(400);`; `throw new ImportacaoException(503);`.

#### [ImportacaoService.Existente](../../src/Finance.Infrastructure/Assistente/ImportacaoService.cs#L54)

Consulta o resultado já conhecido para a identidade de observação.

Assinatura: `private Task<Observacao?> Existente(EnvelopeObservacao e, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.Observacoes.SingleOrDefaultAsync`.

#### [ImportacaoService.Reentrega](../../src/Finance.Infrastructure/Assistente/ImportacaoService.cs#L55)

Trata reenvio da mesma ocorrência preservando idempotência.

Assinatura: `private static ResultadoImportacao Reentrega(Observacao obs, string hmac)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `CryptographicOperations.FixedTimeEquals`, `Encoding.ASCII.GetBytes`.

Rejeições explícitas no corpo: `throw new ImportacaoException(409);`.


<a id="arquivo-9"></a>
## 20261004005958_CriarAssistentePessoal.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261004005958_CriarAssistentePessoal.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261004005958_CriarAssistentePessoal.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `CriarAssistentePessoal` — classe

Herda/implementa: `: Migration`.

#### [CriarAssistentePessoal.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261004005958_CriarAssistentePessoal.cs#L12)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.CreateTable`, `table.Column<Guid>`, `table.Column<string>`, `table.PrimaryKey`, `table.Column<bool>`, `table.Column<DateTimeOffset>`, `table.Column<int>`, `table.Column<int>(type: "int", nullable: false) .Annotation`, `table.ForeignKey`, `table.UniqueConstraint`, `table.Column<DateOnly>`, `table.Column<byte[]>`, `table.Column<decimal>`, `table.Column<byte>` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`, `RoleId`, `ClaimType`, `ClaimValue`, `UserId`, `LoginProvider`, `ProviderKey`, `ProviderDisplayName`, `Value`, `NomeExibicao`, `PessoaId`, `Ativa`, `InstalacaoId`, `EventoId`, `Banco`, `Pacote`, `PrimeiroRecebimento`, `DataLocalRecebimento`, `CriadaEm`, `Hmac`, `Parser`, `VersaoParser`, `Estado`, `Motivo`, `TextoProtegido`, `Versao`, `ObservacaoId`, `ValorInteiro`, `ValorCentavos`, `Tipo`, `Moeda`, `Data`, `ProcedenciaData`, `Confirmacao`, `Categoria`, `Fonte`, `Descricao`.

#### [CriarAssistentePessoal.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261004005958_CriarAssistentePessoal.cs#L331)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropTable`.


<a id="arquivo-10"></a>
## 20261004005958_CriarAssistentePessoal.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261004005958_CriarAssistentePessoal.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261004005958_CriarAssistentePessoal.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `CriarAssistentePessoal` — classe

#### [CriarAssistentePessoal.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261004005958_CriarAssistentePessoal.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<bool>("Ativa") .HasColumnType`, `b.Property<bool>`, `b.Property<Guid>("PessoaId") .HasColumnType`, `b.HasKey`, `b.HasIndex`, `b.ToTable`, `b.Property<string>("Banco") .IsRequired() .HasMaxLength(20) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-11"></a>
## 20261004154339_AutorizarCaptura.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261004154339_AutorizarCaptura.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261004154339_AutorizarCaptura.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `AutorizarCaptura` — classe

Herda/implementa: `: Migration`.

#### [AutorizarCaptura.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261004154339_AutorizarCaptura.cs#L12)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.AddColumn<DateTimeOffset>`, `migrationBuilder.AddColumn<string>`.

#### [AutorizarCaptura.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261004154339_AutorizarCaptura.cs#L30)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropColumn`.


<a id="arquivo-12"></a>
## 20261004154339_AutorizarCaptura.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261004154339_AutorizarCaptura.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261004154339_AutorizarCaptura.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `AutorizarCaptura` — classe

#### [AutorizarCaptura.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261004154339_AutorizarCaptura.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<bool>("Ativa") .HasColumnType`, `b.Property<bool>`, `b.Property<DateTimeOffset?>("ConsentimentoEm") .HasColumnType`, `b.Property<DateTimeOffset?>`, `b.Property<string>("Origens") .IsRequired() .HasMaxLength(100) .HasColumnType`, `b.Property<string>("Origens") .IsRequired() .HasMaxLength`, `b.Property<string>("Origens") .IsRequired` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-13"></a>
## 20261006171111_RegistrarConexoesOpenFinance.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006171111_RegistrarConexoesOpenFinance.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006171111_RegistrarConexoesOpenFinance.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `RegistrarConexoesOpenFinance` — classe

Herda/implementa: `: Migration`.

#### [RegistrarConexoesOpenFinance.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261006171111_RegistrarConexoesOpenFinance.cs#L12)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.CreateTable`, `table.Column<Guid>`, `table.Column<string>`, `table.Column<DateTimeOffset>`, `table.PrimaryKey`, `table.ForeignKey`, `migrationBuilder.CreateIndex`.

Estado atribuído diretamente: `Id`, `PessoaId`, `Provedor`, `ItemId`, `Instituicao`, `Estado`, `UltimaAtualizacaoExterna`, `CriadaEm`.

#### [RegistrarConexoesOpenFinance.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261006171111_RegistrarConexoesOpenFinance.cs#L45)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropTable`.


<a id="arquivo-14"></a>
## 20261006171111_RegistrarConexoesOpenFinance.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006171111_RegistrarConexoesOpenFinance.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006171111_RegistrarConexoesOpenFinance.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `RegistrarConexoesOpenFinance` — classe

#### [RegistrarConexoesOpenFinance.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261006171111_RegistrarConexoesOpenFinance.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-15"></a>
## 20261006182013_RegistrarContasOpenFinance.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006182013_RegistrarContasOpenFinance.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006182013_RegistrarContasOpenFinance.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `RegistrarContasOpenFinance` — classe

Herda/implementa: `: Migration`.

#### [RegistrarContasOpenFinance.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261006182013_RegistrarContasOpenFinance.cs#L12)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.AddUniqueConstraint`, `migrationBuilder.CreateTable`, `table.Column<Guid>`, `table.Column<string>`, `table.Column<decimal>`, `table.Column<DateTimeOffset>`, `table.PrimaryKey`, `table.ForeignKey`, `migrationBuilder.CreateIndex`.

Estado atribuído diretamente: `Id`, `PessoaId`, `ConexaoId`, `AccountId`, `Tipo`, `Subtipo`, `Numero`, `Nome`, `NomeComercial`, `Saldo`, `Moeda`, `AtualizadaEm`.

#### [RegistrarContasOpenFinance.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261006182013_RegistrarContasOpenFinance.cs#L69)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropTable`, `migrationBuilder.DropUniqueConstraint`.


<a id="arquivo-16"></a>
## 20261006182013_RegistrarContasOpenFinance.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006182013_RegistrarContasOpenFinance.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006182013_RegistrarContasOpenFinance.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `RegistrarContasOpenFinance` — classe

#### [RegistrarContasOpenFinance.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261006182013_RegistrarContasOpenFinance.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-17"></a>
## 20261006184000_MarcarDecisoesConciliacaoLegadas.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006184000_MarcarDecisoesConciliacaoLegadas.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006184000_MarcarDecisoesConciliacaoLegadas.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `MarcarDecisoesConciliacaoLegadas` — classe

Herda/implementa: `: Migration`.

#### [MarcarDecisoesConciliacaoLegadas.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261006184000_MarcarDecisoesConciliacaoLegadas.cs#L11)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.Sql`.

#### [MarcarDecisoesConciliacaoLegadas.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261006184000_MarcarDecisoesConciliacaoLegadas.cs#L27)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.Sql`.


<a id="arquivo-18"></a>
## 20261006184000_MarcarDecisoesConciliacaoLegadas.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006184000_MarcarDecisoesConciliacaoLegadas.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006184000_MarcarDecisoesConciliacaoLegadas.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `MarcarDecisoesConciliacaoLegadas` — classe

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-19"></a>
## 20261006202453_RegistrarTransacoesOpenFinance.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006202453_RegistrarTransacoesOpenFinance.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006202453_RegistrarTransacoesOpenFinance.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `RegistrarTransacoesOpenFinance` — classe

Herda/implementa: `: Migration`.

#### [RegistrarTransacoesOpenFinance.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261006202453_RegistrarTransacoesOpenFinance.cs#L12)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.AddUniqueConstraint`, `migrationBuilder.CreateTable`, `table.Column<Guid>`, `table.Column<string>`, `table.Column<DateTimeOffset>`, `table.Column<decimal>`, `table.PrimaryKey`, `table.ForeignKey`, `migrationBuilder.CreateIndex`.

Estado atribuído diretamente: `Id`, `PessoaId`, `ContaId`, `TransactionId`, `Data`, `Descricao`, `Valor`, `Moeda`, `Estado`, `Tipo`, `AtualizadaEm`.

#### [RegistrarTransacoesOpenFinance.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261006202453_RegistrarTransacoesOpenFinance.cs#L68)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropTable`, `migrationBuilder.DropUniqueConstraint`.


<a id="arquivo-20"></a>
## 20261006202453_RegistrarTransacoesOpenFinance.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006202453_RegistrarTransacoesOpenFinance.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006202453_RegistrarTransacoesOpenFinance.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `RegistrarTransacoesOpenFinance` — classe

#### [RegistrarTransacoesOpenFinance.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261006202453_RegistrarTransacoesOpenFinance.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-21"></a>
## 20261006205002_AdicionarRevisaoTransacoesOpenFinance.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006205002_AdicionarRevisaoTransacoesOpenFinance.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205002_AdicionarRevisaoTransacoesOpenFinance.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `AdicionarRevisaoTransacoesOpenFinance` — classe

Herda/implementa: `: Migration`.

#### [AdicionarRevisaoTransacoesOpenFinance.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205002_AdicionarRevisaoTransacoesOpenFinance.cs#L11)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.AddColumn<string>`, `migrationBuilder.AddColumn<bool>`.

#### [AdicionarRevisaoTransacoesOpenFinance.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205002_AdicionarRevisaoTransacoesOpenFinance.cs#L44)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropColumn`.


<a id="arquivo-22"></a>
## 20261006205002_AdicionarRevisaoTransacoesOpenFinance.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006205002_AdicionarRevisaoTransacoesOpenFinance.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205002_AdicionarRevisaoTransacoesOpenFinance.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `AdicionarRevisaoTransacoesOpenFinance` — classe

#### [AdicionarRevisaoTransacoesOpenFinance.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205002_AdicionarRevisaoTransacoesOpenFinance.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-23"></a>
## 20261006205031_NormalizarRevisaoTransacoes.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006205031_NormalizarRevisaoTransacoes.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205031_NormalizarRevisaoTransacoes.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `NormalizarRevisaoTransacoes` — classe

Herda/implementa: `: Migration`.

#### [NormalizarRevisaoTransacoes.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205031_NormalizarRevisaoTransacoes.cs#L11)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.Sql`.

#### [NormalizarRevisaoTransacoes.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205031_NormalizarRevisaoTransacoes.cs#L18)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.


<a id="arquivo-24"></a>
## 20261006205031_NormalizarRevisaoTransacoes.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006205031_NormalizarRevisaoTransacoes.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205031_NormalizarRevisaoTransacoes.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `NormalizarRevisaoTransacoes` — classe

#### [NormalizarRevisaoTransacoes.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205031_NormalizarRevisaoTransacoes.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-25"></a>
## 20261006205056_ClassificarConciliacaoInicial.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006205056_ClassificarConciliacaoInicial.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205056_ClassificarConciliacaoInicial.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `ClassificarConciliacaoInicial` — classe

Herda/implementa: `: Migration`.

#### [ClassificarConciliacaoInicial.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205056_ClassificarConciliacaoInicial.cs#L11)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.Sql`.

#### [ClassificarConciliacaoInicial.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205056_ClassificarConciliacaoInicial.cs#L18)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.


<a id="arquivo-26"></a>
## 20261006205056_ClassificarConciliacaoInicial.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006205056_ClassificarConciliacaoInicial.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205056_ClassificarConciliacaoInicial.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `ClassificarConciliacaoInicial` — classe

#### [ClassificarConciliacaoInicial.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261006205056_ClassificarConciliacaoInicial.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-27"></a>
## 20261006210816_PreservarDecisaoConciliacao.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006210816_PreservarDecisaoConciliacao.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006210816_PreservarDecisaoConciliacao.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `PreservarDecisaoConciliacao` — classe

Herda/implementa: `: Migration`.

#### [PreservarDecisaoConciliacao.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261006210816_PreservarDecisaoConciliacao.cs#L11)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.AddColumn<bool>`, `migrationBuilder.Sql`.

#### [PreservarDecisaoConciliacao.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261006210816_PreservarDecisaoConciliacao.cs#L31)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropColumn`.


<a id="arquivo-28"></a>
## 20261006210816_PreservarDecisaoConciliacao.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261006210816_PreservarDecisaoConciliacao.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261006210816_PreservarDecisaoConciliacao.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `PreservarDecisaoConciliacao` — classe

#### [PreservarDecisaoConciliacao.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261006210816_PreservarDecisaoConciliacao.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-29"></a>
## 20261017135518_AdicionarEstabelecimentosCnpj.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261017135518_AdicionarEstabelecimentosCnpj.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261017135518_AdicionarEstabelecimentosCnpj.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `AdicionarEstabelecimentosCnpj` — classe

Herda/implementa: `: Migration`.

#### [AdicionarEstabelecimentosCnpj.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261017135518_AdicionarEstabelecimentosCnpj.cs#L11)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

#### [AdicionarEstabelecimentosCnpj.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261017135518_AdicionarEstabelecimentosCnpj.cs#L17)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.


<a id="arquivo-30"></a>
## 20261017135518_AdicionarEstabelecimentosCnpj.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261017135518_AdicionarEstabelecimentosCnpj.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261017135518_AdicionarEstabelecimentosCnpj.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `AdicionarEstabelecimentosCnpj` — classe

#### [AdicionarEstabelecimentosCnpj.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261017135518_AdicionarEstabelecimentosCnpj.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-31"></a>
## 20261017174313_AdicionarRegrasCategoriaEstabelecimento.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261017174313_AdicionarRegrasCategoriaEstabelecimento.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261017174313_AdicionarRegrasCategoriaEstabelecimento.cs)

Mudança versionada do esquema/dados. O prefixo do arquivo define a ordenação, não o momento em que um usuário fez uma transação.

### `AdicionarRegrasCategoriaEstabelecimento` — classe

Herda/implementa: `: Migration`.

#### [AdicionarRegrasCategoriaEstabelecimento.Up](../../src/Finance.Infrastructure/Assistente/Migrations/20261017174313_AdicionarRegrasCategoriaEstabelecimento.cs#L12)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.CreateTable`, `table.Column<string>`, `table.Column<int>`, `table.Column<DateTimeOffset>`, `table.PrimaryKey`, `table.Column<Guid>`, `migrationBuilder.CreateIndex`.

Estado atribuído diretamente: `Cnpj`, `NomeFantasia`, `RazaoSocial`, `Cnae`, `Atividade`, `ConsultadoEm`, `Id`, `PessoaId`, `ChaveEstabelecimento`, `Categoria`.

#### [AdicionarRegrasCategoriaEstabelecimento.Down](../../src/Finance.Infrastructure/Assistente/Migrations/20261017174313_AdicionarRegrasCategoriaEstabelecimento.cs#L52)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropTable`.


<a id="arquivo-32"></a>
## 20261017174313_AdicionarRegrasCategoriaEstabelecimento.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/20261017174313_AdicionarRegrasCategoriaEstabelecimento.Designer.cs](../../src/Finance.Infrastructure/Assistente/Migrations/20261017174313_AdicionarRegrasCategoriaEstabelecimento.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `AdicionarRegrasCategoriaEstabelecimento` — classe

#### [AdicionarRegrasCategoriaEstabelecimento.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/Migrations/20261017174313_AdicionarRegrasCategoriaEstabelecimento.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-33"></a>
## AssistenteDbContextModelSnapshot.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Migrations/AssistenteDbContextModelSnapshot.cs](../../src/Finance.Infrastructure/Assistente/Migrations/AssistenteDbContextModelSnapshot.cs)

Snapshot do modelo do contexto, utilizado para gerar novas migrations.

### `AssistenteDbContextModelSnapshot` — classe

Herda/implementa: `: ModelSnapshot`.

#### [AssistenteDbContextModelSnapshot.BuildModel](../../src/Finance.Infrastructure/Assistente/Migrations/AssistenteDbContextModelSnapshot.cs#L16)

Snapshot do modelo EF usado para comparar a próxima mudança de esquema.

Assinatura: `protected override void BuildModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-34"></a>
## OpenFinanceService.cs

Arquivo: [src/Finance.Infrastructure/Assistente/OpenFinanceService.cs](../../src/Finance.Infrastructure/Assistente/OpenFinanceService.cs)

Consulta itens do provedor e retorna somente os vinculados à pessoa, com total já filtrado.

### `OpenFinanceService` — classe

**Construtor primário / dados posicionais:** `OpenFinanceService(IPluggyClient pluggy, IPessoaAtual pessoa, PropriedadeOpenFinance propriedade)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [OpenFinanceService.ConsultarConexoesAsync](../../src/Finance.Infrastructure/Assistente/OpenFinanceService.cs#L7)

Consulta itens Pluggy e filtra pela propriedade antes de calcular o total retornado.

Assinatura: `public async Task<OpenFinanceConnectionsResult> ConsultarConexoesAsync( CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `pluggy.ListItemsAsync`, `items.Results.Where(propriedade.PertenceAPessoa).ToArray`, `items.Results.Where`, `permitidos.Select(item => new OpenFinanceConnection( item.Id, item.Connector?.Name, item.Status, item.LastUpdatedAt, "MeuPluggy")).ToArray`, `permitidos.Select`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("A pessoa autenticada é obrigatória.");`.

### `OpenFinanceConnectionsResult` — record (contrato de dados)

**Construtor primário / dados posicionais:** `OpenFinanceConnectionsResult( int Total, IReadOnlyList<OpenFinanceConnection> Connections)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `OpenFinanceConnection` — record (contrato de dados)

**Construtor primário / dados posicionais:** `OpenFinanceConnection( string Id, string? Institution, string? Status, DateTimeOffset? LastUpdatedAt, string Origin)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-35"></a>
## MovimentacaoRegistro.cs

Arquivo: [src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs)

Registro EF de movimentação pessoal e conversões com o domínio.

### `MovimentacaoRegistro` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L8) | `public Guid Id { get; set; }` |
| [PessoaId](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L9) | `public Guid PessoaId { get; set; }` |
| [ObservacaoId](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L10) | `public Guid ObservacaoId { get; set; }` |
| [Banco](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L11) | `public string Banco { get; set; } = "";` |
| [ValorInteiro](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L12) | `public decimal ValorInteiro { get; set; }` |
| [ValorCentavos](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L13) | `public byte ValorCentavos { get; set; }` |
| [Tipo](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L14) | `public string Tipo { get; set; } = "";` |
| [Moeda](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L15) | `public string Moeda { get; set; } = "BRL";` |
| [Data](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L16) | `public DateOnly Data { get; set; }` |
| [ProcedenciaData](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L17) | `public string ProcedenciaData { get; set; } = "";` |
| [Confirmacao](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L18) | `public string Confirmacao { get; set; } = "";` |
| [Categoria](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L19) | `public string Categoria { get; set; } = "nao_identificada";` |
| [Fonte](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L20) | `public string? Fonte { get; set; }` |
| [Descricao](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L21) | `public string? Descricao { get; set; }` |
| [Versao](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L22) | `public byte[] Versao { get; set; } = [];` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [MovimentacaoRegistro.Dominio](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L23)

Reconstitui a movimentação pessoal de domínio a partir do registro SQL.

Assinatura: `public MovimentacaoPessoal Dominio()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ValorMonetarioPersistido.Restaurar`.

#### [MovimentacaoRegistro.De](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L25)

Cria um contrato/registro a partir de outro objeto, sem tornar a representação externa a entidade de negócio.

Assinatura: `public static MovimentacaoRegistro De(MovimentacaoPessoal movimento)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `registro.Aplicar`.

#### [MovimentacaoRegistro.Aplicar](../../src/Finance.Infrastructure/Assistente/Persistence/MovimentacaoRegistro.cs#L30)

Copia os dados validados/de domínio para o estado deste objeto/registro.

Assinatura: `public void Aplicar(MovimentacaoPessoal movimento)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ValorMonetarioPersistido.Separar`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Origem imutavel.");`.

Estado atribuído diretamente: `Tipo`, `ProcedenciaData`, `Categoria`.


<a id="arquivo-36"></a>
## PersistenciaAssistente.cs

Arquivo: [src/Finance.Infrastructure/Assistente/PersistenciaAssistente.cs](../../src/Finance.Infrastructure/Assistente/PersistenciaAssistente.cs)

Escolhe o provedor do banco pessoal (SqlServer ou PostgreSql) a partir da configuração e configura o EF Core de acordo.

### `ProvedorBancoAssistente` — enum (opções nomeadas)

Valores: `SqlServer`, `PostgreSql`.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PersistenciaAssistente` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PersistenciaAssistente( ProvedorBancoAssistente Provedor, string ConnectionString, string NomeBanco)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [PersistenciaAssistente.Configurar](../../src/Finance.Infrastructure/Assistente/PersistenciaAssistente.cs#L19)

Define estado de autorização, origens e permissão da instalação.

Assinatura: `public void Configurar(DbContextOptionsBuilder options)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `options.UseNpgsql`, `options.UseSqlServer`.

### `ConfiguracaoPersistenciaAssistente` — classe

#### [ConfiguracaoPersistenciaAssistente.Criar](../../src/Finance.Infrastructure/Assistente/PersistenciaAssistente.cs#L30)

Monta o objeto de erro HTTP com o status e detalhes permitidos.

Assinatura: `public static PersistenciaAssistente Criar(IConfiguration configuration)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Criar`, `configuration.GetConnectionString`.

#### [ConfiguracaoPersistenciaAssistente.Criar](../../src/Finance.Infrastructure/Assistente/PersistenciaAssistente.cs#L33)

Monta o objeto de erro HTTP com o status e detalhes permitidos.

Assinatura: `public static PersistenciaAssistente Criar(string? connectionString, string? nomeProvedor)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `.Trim`, `new[] { "FinanceEstudos", "master", "tempdb", "model", "msdb", "postgres", "template0", "template1" } .Contains`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Configure ConnectionStrings:Assistente para usar o modo pessoal.");`; `throw new InvalidOperationException("Informe um catalogo pessoal separado.");`; `throw new InvalidOperationException("A configuracao de persistencia pessoal e invalida. Informe servidor e banco.");`.

#### [ConfiguracaoPersistenciaAssistente.CriarParaMigrations](../../src/Finance.Infrastructure/Assistente/PersistenciaAssistente.cs#L66)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `public static PersistenciaAssistente CriarParaMigrations()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Criar`, `Environment.GetEnvironmentVariable`.


<a id="arquivo-37"></a>
## 20261023141750_CriarAssistentePostgreSql.cs

Arquivo: [src/Finance.Infrastructure/Assistente/PostgreSqlMigrations/20261023141750_CriarAssistentePostgreSql.cs](../../src/Finance.Infrastructure/Assistente/PostgreSqlMigrations/20261023141750_CriarAssistentePostgreSql.cs)

Declara os tipos abaixo; seus membros e contratos estão detalhados nesta entrada.

### `CriarAssistentePostgreSql` — classe

Herda/implementa: `: Migration`.

#### [CriarAssistentePostgreSql.Up](../../src/Finance.Infrastructure/Assistente/PostgreSqlMigrations/20261023141750_CriarAssistentePostgreSql.cs#L13)

Aplica as mudanças desta migration ao banco; veja operações abaixo para tabelas/colunas afetadas.

Assinatura: `protected override void Up(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.CreateTable`, `table.Column<Guid>`, `table.Column<string>`, `table.PrimaryKey`, `table.Column<bool>`, `table.Column<DateTimeOffset>`, `table.Column<int>`, `table.Column<int>(type: "integer", nullable: false) .Annotation`, `table.ForeignKey`, `table.UniqueConstraint`, `table.Column<decimal>`, `table.Column<DateOnly>`, `table.Column<byte[]>`, `table.Column<byte>` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`, `Cnpj`, `NomeFantasia`, `RazaoSocial`, `Cnae`, `Atividade`, `ConsultadoEm`, `PessoaId`, `ChaveEstabelecimento`, `Categoria`, `RoleId`, `ClaimType`, `ClaimValue`, `UserId`, `LoginProvider`, `ProviderKey`, `ProviderDisplayName`, `Value`, `NomeExibicao`, `Provedor`, `ItemId`, `Instituicao`, `Estado`, `UltimaAtualizacaoExterna`, `CriadaEm`, `Ativa`, `Origens`, `ConsentimentoEm`, `ConexaoId`, `AccountId`, `Tipo`, `Subtipo`, `Numero`, `Nome`, `NomeComercial`, `Saldo`, `Moeda`, `AtualizadaEm`, `InstalacaoId`, `EventoId`, `Banco`, `Pacote`, `PrimeiroRecebimento`, `DataLocalRecebimento`, `Hmac`, `Parser`, `VersaoParser`, `Motivo`, `TextoProtegido`, `Versao`, `ContaId`, `TransactionId`, `Data`, `Descricao`, `Valor`, `CategoriaPessoal`, `DescricaoPessoal`, `Revisao`, `RequerConciliacao`, `ConciliacaoDefinidaPelaPessoa`, `ObservacaoId`, `ValorInteiro`, `ValorCentavos`, `ProcedenciaData`, `Confirmacao`, `Fonte`.

#### [CriarAssistentePostgreSql.Down](../../src/Finance.Infrastructure/Assistente/PostgreSqlMigrations/20261023141750_CriarAssistentePostgreSql.cs#L499)

Descreve reversão desta migration. Algumas migrations de dados não revertem a informação histórica.

Assinatura: `protected override void Down(MigrationBuilder migrationBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `migrationBuilder.DropTable`.


<a id="arquivo-38"></a>
## 20261023141750_CriarAssistentePostgreSql.Designer.cs

Arquivo: [src/Finance.Infrastructure/Assistente/PostgreSqlMigrations/20261023141750_CriarAssistentePostgreSql.Designer.cs](../../src/Finance.Infrastructure/Assistente/PostgreSqlMigrations/20261023141750_CriarAssistentePostgreSql.Designer.cs)

Declara os tipos abaixo; seus membros e contratos estão detalhados nesta entrada.

### `CriarAssistentePostgreSql` — classe

#### [CriarAssistentePostgreSql.BuildTargetModel](../../src/Finance.Infrastructure/Assistente/PostgreSqlMigrations/20261023141750_CriarAssistentePostgreSql.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-39"></a>
## AssistentePostgreSqlDbContextModelSnapshot.cs

Arquivo: [src/Finance.Infrastructure/Assistente/PostgreSqlMigrations/AssistentePostgreSqlDbContextModelSnapshot.cs](../../src/Finance.Infrastructure/Assistente/PostgreSqlMigrations/AssistentePostgreSqlDbContextModelSnapshot.cs)

Declara os tipos abaixo; seus membros e contratos estão detalhados nesta entrada.

### `AssistentePostgreSqlDbContextModelSnapshot` — classe

Herda/implementa: `: ModelSnapshot`.

#### [AssistentePostgreSqlDbContextModelSnapshot.BuildModel](../../src/Finance.Infrastructure/Assistente/PostgreSqlMigrations/AssistentePostgreSqlDbContextModelSnapshot.cs#L16)

Snapshot do modelo EF usado para comparar a próxima mudança de esquema.

Assinatura: `protected override void BuildModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd() .HasColumnType`, `b.Property<Guid>("Id") .ValueGeneratedOnAdd`, `b.Property<Guid>`, `b.Property<DateTimeOffset>("CriadaEm") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength(50) .HasColumnType`, `b.Property<string>("Estado") .IsRequired() .HasMaxLength`, `b.Property<string>("Estado") .IsRequired`, `b.Property<string>`, `b.Property<string>("Instituicao") .HasMaxLength(200) .HasColumnType` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-40"></a>
## PropriedadeOpenFinance.cs

Arquivo: [src/Finance.Infrastructure/Assistente/PropriedadeOpenFinance.cs](../../src/Finance.Infrastructure/Assistente/PropriedadeOpenFinance.cs)

Regra de autorização de item externo: clientUserId do provedor ou vínculo legado administrativo quando ele está ausente.

### `PropriedadeOpenFinance` — classe

**Construtor primário / dados posicionais:** `PropriedadeOpenFinance(IOptions<PluggyOptions> options, IPessoaAtual pessoa)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [PropriedadeOpenFinance.PertenceAPessoa](../../src/Finance.Infrastructure/Assistente/PropriedadeOpenFinance.cs#L8)

Confere clientUserId autenticado pelo provedor; somente na ausência usa o mapa legado administrativo.

Assinatura: `public bool PertenceAPessoa(PluggyItem item)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Guid.TryParse`, `options.Value.ProprietariosLegados.TryGetValue`.


<a id="arquivo-41"></a>
## ProtecaoObservacoes.cs

Arquivo: [src/Finance.Infrastructure/Assistente/ProtecaoObservacoes.cs](../../src/Finance.Infrastructure/Assistente/ProtecaoObservacoes.cs)

Protege e recupera texto de observação com Data Protection e finalidade vinculada à pessoa/observação.

### `ProtecaoObservacoes` — classe

**Construtor primário / dados posicionais:** `ProtecaoObservacoes(IDataProtectionProvider provider)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [ProtecaoObservacoes.Protetor](../../src/Finance.Infrastructure/Assistente/ProtecaoObservacoes.cs#L6)

Obtém protetor de dados com finalidade vinculada aos identificadores informados.

Assinatura: `private IDataProtector Protetor(Guid pessoa, Guid observacao)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `provider.CreateProtector`, `pessoa.ToString`, `observacao.ToString`.

#### [ProtecaoObservacoes.Proteger](../../src/Finance.Infrastructure/Assistente/ProtecaoObservacoes.cs#L7)

Protege o texto antes de persistir.

Assinatura: `public string Proteger(Guid pessoa, Guid observacao, string texto)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Protetor(pessoa, observacao).Protect`, `Protetor`.

#### [ProtecaoObservacoes.Abrir](../../src/Finance.Infrastructure/Assistente/ProtecaoObservacoes.cs#L8)

Recupera o conteúdo protegido; em TelaBase é a navegação genérica para outra Activity.

Assinatura: `public string Abrir(Guid pessoa, Guid observacao, string textoProtegido)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Protetor(pessoa, observacao).Unprotect`, `Protetor`.


<a id="arquivo-42"></a>
## RevisaoService.cs

Arquivo: [src/Finance.Infrastructure/Assistente/RevisaoService.cs](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs)

Coordena consulta e revisão das observações capturadas, valida versão e persiste confirmação/correção/exclusão.

### `FalhaRevisao` — enum (opções nomeadas)

Valores: `NaoEncontrado`, `Expirada`, `SemVersao`, `VersaoInvalida`, `Desatualizada`, `EstadoInvalido`.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `RevisaoException` — classe

Herda/implementa: `: Exception("Operacao de revisao rejeitada.")`.

**Construtor primário / dados posicionais:** `RevisaoException(FalhaRevisao falha)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Falha](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L10) | `public FalhaRevisao Falha { get; } = falha;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `MovimentoDto` — record (contrato de dados)

**Construtor primário / dados posicionais:** `MovimentoDto(Guid Id, string Banco, string Tipo, string Valor, string Moeda, DateOnly Data, string ProcedenciaData, string ModoConfirmacao, string Categoria, string? Fonte, string? Descricao, string Versao)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PendenciaDto` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PendenciaDto(Guid Id, string Banco, string Estado, string? Motivo, DateTimeOffset PrimeiroRecebimento, DateOnly DataLocalRecebimento, string? Texto, string Versao)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `RevisaoService` — classe

**Construtor primário / dados posicionais:** `RevisaoService(AssistenteDbContext db, IPessoaAtual pessoa, TimeProvider clock, ProtecaoObservacoes protecao)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [RevisaoService.Listar](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L18)

Lista pendências visíveis da pessoa com a política de paginação do serviço.

Assinatura: `public async Task<(PendenciaDto[] Itens, int? ProximaPagina)> Listar(int pagina, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `clock.GetUtcNow().AddDays`, `clock.GetUtcNow`, `db.Observacoes.Where(x => x.PessoaId == pessoa.Id && x.Estado == "pendente" && x.CriadaEm > limite) .OrderByDescending(x => x.CriadaEm).ThenBy(x => x.Id).Skip(checked((pagina - 1) * 20)).Take(21).ToListAsync`, `db.Observacoes.Where(x => x.PessoaId == pessoa.Id && x.Estado == "pendente" && x.CriadaEm > limite) .OrderByDescending(x => x.CriadaEm).ThenBy(x => x.Id).Skip(checked((pagina - 1) * 20)).Take`, `db.Observacoes.Where(x => x.PessoaId == pessoa.Id && x.Estado == "pendente" && x.CriadaEm > limite) .OrderByDescending(x => x.CriadaEm).ThenBy(x => x.Id).Skip`, `db.Observacoes.Where(x => x.PessoaId == pessoa.Id && x.Estado == "pendente" && x.CriadaEm > limite) .OrderByDescending(x => x.CriadaEm).ThenBy`, `db.Observacoes.Where(x => x.PessoaId == pessoa.Id && x.Estado == "pendente" && x.CriadaEm > limite) .OrderByDescending`, `db.Observacoes.Where`, `registros.Take(20).Select(x => Pendencia(x, incluirTexto: false)).ToArray`, `registros.Take(20).Select`, `registros.Take`, `Pendencia`.

#### [RevisaoService.DetalharPendencia](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L25)

Busca detalhes e versão de uma pendência da pessoa.

Assinatura: `public async Task<PendenciaDto> DetalharPendencia(Guid id, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Pendencia`, `ObterPendencia`.

#### [RevisaoService.DetalharMovimento](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L26)

Busca detalhes e versão de uma movimentação pessoal.

Assinatura: `public async Task<MovimentoDto> DetalharMovimento(Guid id, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Dto`, `ObterMovimento`.

#### [RevisaoService.Confirmar](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L27)

Confirma a observação; no serviço cria a movimentação e salva a transição com verificação de versão.

Assinatura: `public async Task<MovimentoDto> Confirmar(Guid id, DadosMovimentacao dados, string? versao, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `ObterPendencia`, `ValidarVersao`, `db.Entry(obs).Property<byte[]>`, `db.Entry`, `obs.Confirmar`, `clock.GetUtcNow`, `MovimentacaoRegistro.De`, `db.Movimentacoes.Add`, `db.Entry(obs).Property<string?>`, `Salvar`, `Dto`.

#### [RevisaoService.Corrigir](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L38)

Aplica correção validada; no serviço de revisão também exige versão e persiste a mudança.

Assinatura: `public async Task<MovimentoDto> Corrigir(Guid id, DadosMovimentacao dados, string? versao, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `ObterMovimento`, `ValidarVersao`, `registro.Dominio`, `movimento.Corrigir`, `registro.Aplicar`, `db.Entry(registro).Property`, `db.Entry`, `Salvar`, `Dto`.

#### [RevisaoService.Descartar](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L50)

Descarta o item/observação solicitado segundo o escopo e validações do componente.

Assinatura: `public async Task Descartar(Guid id, string? versao, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `ObterPendencia`, `ValidarVersao`, `db.Entry(obs).Property<byte[]>`, `db.Entry`, `obs.Descartar`, `db.Entry(obs).Property<string?>`, `Salvar`.

#### [RevisaoService.Excluir](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L58)

Exclui a movimentação confirmada e ajusta sua observação respeitando versão/estado.

Assinatura: `public async Task Excluir(Guid id, string? versao, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `ObterMovimento`, `ValidarVersao`, `db.Observacoes.SingleAsync`, `obs.ExcluirMovimentacao`, `db.Entry(obs).Property<string?>`, `db.Entry`, `db.Movimentacoes.Remove`, `Salvar`.

#### [RevisaoService.ObterPendencia](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L68)

Busca uma pendência válida e falha quando ausente ou não revisável.

Assinatura: `private async Task<Observacao> ObterPendencia(Guid id, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.Observacoes.SingleOrDefaultAsync`, `obs.Expirar`, `clock.GetUtcNow`, `db.Entry(obs).Property<string?>`, `db.Entry`, `Salvar`.

Rejeições explícitas no corpo: `throw new RevisaoException(FalhaRevisao.Expirada);`; `throw new RevisaoException(FalhaRevisao.NaoEncontrado);`.

#### [RevisaoService.ObterMovimento](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L81)

Busca movimentação visível ao usuário ou comunica ausência.

Assinatura: `private async Task<MovimentacaoRegistro> ObterMovimento(Guid id, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.Movimentacoes.SingleOrDefaultAsync`.

#### [RevisaoService.Pendencia](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L84)

Converte a observação para o contrato de pendência, incluindo o tratamento do texto protegido.

Assinatura: `private PendenciaDto Pendencia(Observacao obs, bool incluirTexto)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `db.Entry(obs).Property<string?>`, `db.Entry`, `protecao.Abrir`, `Convert.ToBase64String`, `db.Entry(obs).Property<byte[]>`.

#### [RevisaoService.Dto](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L91)

Converte registro para contrato de dados de movimentação.

Assinatura: `private static MovimentoDto Dto(MovimentacaoRegistro registro)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `registro.Dominio`, `m.Valor.ToString`, `Convert.ToBase64String`.

#### [RevisaoService.ValidarVersao](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L97)

Compara a versão recebida com a atual, evitando sobrescrita de edição concorrente.

Assinatura: `private static void ValidarVersao(string? versao, byte[] atual)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Convert.FromBase64String`, `informada.SequenceEqual`.

Rejeições explícitas no corpo: `throw new RevisaoException(FalhaRevisao.SemVersao);`; `throw new RevisaoException(FalhaRevisao.VersaoInvalida);`; `throw new RevisaoException(FalhaRevisao.VersaoInvalida);`; `throw new RevisaoException(FalhaRevisao.VersaoInvalida);`; `throw new RevisaoException(FalhaRevisao.Desatualizada);`.

#### [RevisaoService.Salvar](../../src/Finance.Infrastructure/Assistente/RevisaoService.cs#L107)

Persiste os dados sob responsabilidade deste componente; em RevisaoService também traduz conflitos de concorrência.

Assinatura: `private async Task Salvar(CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.SaveChangesAsync`, `ErrosPersistenciaAssistente.EhViolacaoDeUnicidade`.

Rejeições explícitas no corpo: `throw new RevisaoException(FalhaRevisao.Desatualizada);`; `throw new RevisaoException(FalhaRevisao.Desatualizada);`.


<a id="arquivo-43"></a>
## UsuarioIdentity.cs

Arquivo: [src/Finance.Infrastructure/Assistente/UsuarioIdentity.cs](../../src/Finance.Infrastructure/Assistente/UsuarioIdentity.cs)

Usuário de autenticação baseado em Identity e interface que fornece o ID da pessoa atual.

### `UsuarioIdentity` — classe

Herda/implementa: `: IdentityUser<Guid>`.

#### [UsuarioIdentity.UsuarioIdentity](../../src/Finance.Infrastructure/Assistente/UsuarioIdentity.cs#L5)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public UsuarioIdentity()`.

Operações/dependências chamadas: `Guid.NewGuid`.

### `IPessoaAtual` — interface (contrato de implementação)

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Infrastructure/Assistente/UsuarioIdentity.cs#L7) | `Guid Id { get; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-44"></a>
## ConsultaContas.cs

Arquivo: [src/Finance.Infrastructure/Contracts/ConsultaContas.cs](../../src/Finance.Infrastructure/Contracts/ConsultaContas.cs)

Parâmetros tipados da consulta paginada de contas do laboratório.

### `ConsultaContas` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ConsultaContas(string Busca = "", int Pagina = 1, Guid? VerificarId = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `public const int TamanhoPagina = 20;`
- `public const int PaginaMaxima = 107374183;`

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-45"></a>
## ContaArmazenada.cs

Arquivo: [src/Finance.Infrastructure/Contracts/ContaArmazenada.cs](../../src/Finance.Infrastructure/Contracts/ContaArmazenada.cs)

Resultado de leitura/escrita de conta do laboratório, separado do contrato HTTP.

### `ContaArmazenada` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ContaArmazenada(Guid Id, Conta Conta)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-46"></a>
## ContinuacaoExtrato.cs

Arquivo: [src/Finance.Infrastructure/Contracts/ContinuacaoExtrato.cs](../../src/Finance.Infrastructure/Contracts/ContinuacaoExtrato.cs)

Dados que delimitam a continuação estável de uma consulta ao extrato.

### `ContinuacaoExtrato` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ContinuacaoExtrato(Guid Posicao, Guid Antes)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-47"></a>
## ExtratoArmazenado.cs

Arquivo: [src/Finance.Infrastructure/Contracts/ExtratoArmazenado.cs](../../src/Finance.Infrastructure/Contracts/ExtratoArmazenado.cs)

Resultados de persistência do extrato e seus movimentos.

### `MovimentoArmazenado` — record (contrato de dados)

**Construtor primário / dados posicionais:** `MovimentoArmazenado(Guid Id, Movimentacao Movimento)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ExtratoArmazenado` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ExtratoArmazenado(Guid ContaId, DateTimeOffset InicioAcompanhamento, bool HistoricoParcial, decimal SaldoReferencia, Guid? PosicaoId, decimal SaldoPosicao, IReadOnlyList<MovimentoArmazenado> Movimentos, ContinuacaoExtrato? Continuacao)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-48"></a>
## PaginaContasArmazenada.cs

Arquivo: [src/Finance.Infrastructure/Contracts/PaginaContasArmazenada.cs](../../src/Finance.Infrastructure/Contracts/PaginaContasArmazenada.cs)

Página de contas do laboratório e resultado de verificação de conta.

### `VerificacaoConta` — record (contrato de dados)

**Construtor primário / dados posicionais:** `VerificacaoConta(Guid Id, bool CorrespondeBusca)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PaginaContasArmazenada` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PaginaContasArmazenada(string Busca, int Pagina, IReadOnlyList<ContaArmazenada> Contas, bool TemProxima, VerificacaoConta? Verificacao)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-49"></a>
## ConcorrenciaPersistenteException.cs

Arquivo: [src/Finance.Infrastructure/Exceptions/ConcorrenciaPersistenteException.cs](../../src/Finance.Infrastructure/Exceptions/ConcorrenciaPersistenteException.cs)

Sinaliza conflitos persistentes após tentativas controladas de atualização.

### `ConcorrenciaPersistenteException` — classe

Herda/implementa: `: Exception("Não foi possível concluir devido a alterações concorrentes.")`.

**Construtor primário / dados posicionais:** `ConcorrenciaPersistenteException()`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-50"></a>
## ContinuacaoExtratoInvalidaException.cs

Arquivo: [src/Finance.Infrastructure/Exceptions/ContinuacaoExtratoInvalidaException.cs](../../src/Finance.Infrastructure/Exceptions/ContinuacaoExtratoInvalidaException.cs)

Sinaliza continuação de extrato inválida/incompatível.

### `ContinuacaoExtratoInvalidaException` — classe

Herda/implementa: `: Exception`.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-51"></a>
## EstadoPersistidoInvalidoException.cs

Arquivo: [src/Finance.Infrastructure/Exceptions/EstadoPersistidoInvalidoException.cs](../../src/Finance.Infrastructure/Exceptions/EstadoPersistidoInvalidoException.cs)

Sinaliza dados do banco que violam as regras esperadas, sem corrigi-los silenciosamente.

### `EstadoPersistidoInvalidoException` — classe

Herda/implementa: `: Exception("O estado armazenado é inválido.")`.

**Construtor primário / dados posicionais:** `EstadoPersistidoInvalidoException()`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-52"></a>
## PersistenciaIndisponivelException.cs

Arquivo: [src/Finance.Infrastructure/Exceptions/PersistenciaIndisponivelException.cs](../../src/Finance.Infrastructure/Exceptions/PersistenciaIndisponivelException.cs)

Sinaliza indisponibilidade da persistência sem levar detalhes SQL ao contrato externo.

### `PersistenciaIndisponivelException` — classe

Herda/implementa: `: Exception("Não foi possível confirmar a operação.")`.

**Construtor primário / dados posicionais:** `PersistenciaIndisponivelException()`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-53"></a>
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


<a id="arquivo-54"></a>
## 20261002021738_CriarContas.Designer.cs

Arquivo: [src/Finance.Infrastructure/Migrations/20261002021738_CriarContas.Designer.cs](../../src/Finance.Infrastructure/Migrations/20261002021738_CriarContas.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `CriarContas` — classe

#### [CriarContas.BuildTargetModel](../../src/Finance.Infrastructure/Migrations/20261002021738_CriarContas.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .HasColumnType`, `b.Property<Guid>`, `b.Property<byte>("SaldoCentavos") .HasColumnType`, `b.Property<byte>`, `b.Property<decimal>("SaldoInteiro") .HasPrecision(29) .HasColumnType`, `b.Property<decimal>("SaldoInteiro") .HasPrecision`, `b.Property<decimal>`, `b.Property<string>("Titular") .IsRequired() .HasColumnType`, `b.Property<string>("Titular") .IsRequired`, `b.Property<string>` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-55"></a>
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


<a id="arquivo-56"></a>
## 20261002124337_AdicionarMovimentacoesEReferencia.Designer.cs

Arquivo: [src/Finance.Infrastructure/Migrations/20261002124337_AdicionarMovimentacoesEReferencia.Designer.cs](../../src/Finance.Infrastructure/Migrations/20261002124337_AdicionarMovimentacoesEReferencia.Designer.cs)

Metadados de modelo gerados pelo Entity Framework para esta migration.

### `AdicionarMovimentacoesEReferencia` — classe

#### [AdicionarMovimentacoesEReferencia.BuildTargetModel](../../src/Finance.Infrastructure/Migrations/20261002124337_AdicionarMovimentacoesEReferencia.Designer.cs#L19)

Metadados gerados pelo EF com o modelo da etapa; não é regra de negócio escrita para cada requisição.

Assinatura: `protected override void BuildTargetModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .HasColumnType`, `b.Property<Guid>`, `b.Property<bool>("HistoricoParcial") .HasColumnType`, `b.Property<bool>`, `b.Property<DateTimeOffset>("InicioAcompanhamento") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<byte>("SaldoCentavos") .HasColumnType`, `b.Property<byte>`, `b.Property<decimal>("SaldoInteiro") .HasPrecision(29) .HasColumnType`, `b.Property<decimal>("SaldoInteiro") .HasPrecision` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-57"></a>
## FinanceDbContextModelSnapshot.cs

Arquivo: [src/Finance.Infrastructure/Migrations/FinanceDbContextModelSnapshot.cs](../../src/Finance.Infrastructure/Migrations/FinanceDbContextModelSnapshot.cs)

Snapshot do modelo do contexto, utilizado para gerar novas migrations.

### `FinanceDbContextModelSnapshot` — classe

Herda/implementa: `: ModelSnapshot`.

#### [FinanceDbContextModelSnapshot.BuildModel](../../src/Finance.Infrastructure/Migrations/FinanceDbContextModelSnapshot.cs#L16)

Snapshot do modelo EF usado para comparar a próxima mudança de esquema.

Assinatura: `protected override void BuildModel(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder .HasAnnotation("ProductVersion", "8.0.31") .HasAnnotation`, `modelBuilder .HasAnnotation`, `SqlServerModelBuilderExtensions.UseIdentityColumns`, `modelBuilder.Entity`, `b.Property<Guid>("Id") .HasColumnType`, `b.Property<Guid>`, `b.Property<bool>("HistoricoParcial") .HasColumnType`, `b.Property<bool>`, `b.Property<DateTimeOffset>("InicioAcompanhamento") .HasColumnType`, `b.Property<DateTimeOffset>`, `b.Property<byte>("SaldoCentavos") .HasColumnType`, `b.Property<byte>`, `b.Property<decimal>("SaldoInteiro") .HasPrecision(29) .HasColumnType`, `b.Property<decimal>("SaldoInteiro") .HasPrecision` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-58"></a>
## ContaRegistro.cs

Arquivo: [src/Finance.Infrastructure/Persistence/ContaRegistro.cs](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs)

Modelo de armazenamento da conta fictícia, incluindo componentes monetários e controle de versão.

### `ContaRegistro` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs#L4) | `public Guid Id { get; set; }` |
| [Titular](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs#L5) | `public string Titular { get; set; } = "";` |
| [SaldoInteiro](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs#L6) | `public decimal SaldoInteiro { get; set; }` |
| [SaldoCentavos](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs#L7) | `public byte SaldoCentavos { get; set; }` |
| [Versao](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs#L8) | `public byte[] Versao { get; set; } = [];` |
| [SaldoReferenciaInteiro](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs#L9) | `public decimal SaldoReferenciaInteiro { get; set; }` |
| [SaldoReferenciaCentavos](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs#L10) | `public byte SaldoReferenciaCentavos { get; set; }` |
| [InicioAcompanhamento](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs#L11) | `public DateTimeOffset InicioAcompanhamento { get; set; }` |
| [HistoricoParcial](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs#L12) | `public bool HistoricoParcial { get; set; }` |
| [UltimaSequencia](../../src/Finance.Infrastructure/Persistence/ContaRegistro.cs#L13) | `public long UltimaSequencia { get; set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-59"></a>
## ContaRegistroConfiguration.cs

Arquivo: [src/Finance.Infrastructure/Persistence/ContaRegistroConfiguration.cs](../../src/Finance.Infrastructure/Persistence/ContaRegistroConfiguration.cs)

Mapeamento EF da conta fictícia: campos, índices, precisão e constraints.

### `ContaRegistroConfiguration` — classe

Herda/implementa: `: IEntityTypeConfiguration<ContaRegistro>`.

#### [ContaRegistroConfiguration.Configure](../../src/Finance.Infrastructure/Persistence/ContaRegistroConfiguration.cs#L6)

Define mapeamento EF Core deste tipo de registro.

Assinatura: `public void Configure(EntityTypeBuilder<ContaRegistro> builder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `builder.ToTable`, `table.HasCheckConstraint`, `builder.Property(x => x.SaldoReferenciaInteiro).HasPrecision`, `builder.Property`, `builder.Property(x => x.InicioAcompanhamento).HasColumnType`, `builder.HasKey`, `builder.Property(x => x.Id).ValueGeneratedNever`, `builder.Property(x => x.Titular).HasColumnType("nvarchar(max)").IsRequired`, `builder.Property(x => x.Titular).HasColumnType`, `builder.Property(x => x.SaldoInteiro).HasPrecision`, `builder.Property(x => x.SaldoCentavos).HasColumnType`, `builder.Property(x => x.Versao).IsRowVersion`.


<a id="arquivo-60"></a>
## ContaRegistroMapper.cs

Arquivo: [src/Finance.Infrastructure/Persistence/ContaRegistroMapper.cs](../../src/Finance.Infrastructure/Persistence/ContaRegistroMapper.cs)

Faz a ponte entre registro SQL e entidade Conta, preservando validação/exatidão.

### `ContaRegistroMapper` — classe

#### [ContaRegistroMapper.Restaurar](../../src/Finance.Infrastructure/Persistence/ContaRegistroMapper.cs#L6)

Reconstrói o objeto/valor a partir de dados persistidos, verificando validade/exatidão.

Assinatura: `public static Conta Restaurar(ContaRegistro registro)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Conta.Restaurar`, `ValorMonetarioPersistido.Restaurar`.

Rejeições explícitas no corpo: `throw new EstadoPersistidoInvalidoException();`; `throw new EstadoPersistidoInvalidoException();`.

#### [ContaRegistroMapper.Atualizar](../../src/Finance.Infrastructure/Persistence/ContaRegistroMapper.cs#L17)

Atualiza os campos externos/armazenados da entidade. Confira o código para quais campos pessoais permanecem intactos.

Assinatura: `public static void Atualizar(ContaRegistro registro, Conta conta)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ValorMonetarioPersistido.Separar`.


<a id="arquivo-61"></a>
## FinanceDbContext.cs

Arquivo: [src/Finance.Infrastructure/Persistence/FinanceDbContext.cs](../../src/Finance.Infrastructure/Persistence/FinanceDbContext.cs)

Contexto EF exclusivo do laboratório, separado do contexto pessoal.

### `FinanceDbContext` — classe

Herda/implementa: `: DbContext`.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Contas](../../src/Finance.Infrastructure/Persistence/FinanceDbContext.cs#L9) | `public DbSet<ContaRegistro> Contas => Set<ContaRegistro>();` |
| [Movimentacoes](../../src/Finance.Infrastructure/Persistence/FinanceDbContext.cs#L10) | `public DbSet<MovimentacaoRegistro> Movimentacoes => Set<MovimentacaoRegistro>();` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [FinanceDbContext.FinanceDbContext](../../src/Finance.Infrastructure/Persistence/FinanceDbContext.cs#L5)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public FinanceDbContext(DbContextOptions<FinanceDbContext> options)`.

#### [FinanceDbContext.OnModelCreating](../../src/Finance.Infrastructure/Persistence/FinanceDbContext.cs#L11)

Configura como os tipos e relacionamentos viram tabelas, índices, constraints e filtros EF.

Assinatura: `protected override void OnModelCreating(ModelBuilder modelBuilder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `modelBuilder.ApplyConfiguration`.


<a id="arquivo-62"></a>
## MovimentacaoRegistro.cs

Arquivo: [src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs)

Registro EF do movimento fictício, com conta, tipo, valor, saldos, data e sequência.

### `MovimentacaoRegistro` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs#L4) | `public Guid Id { get; set; }` |
| [ContaId](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs#L5) | `public Guid ContaId { get; set; }` |
| [Sequencia](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs#L6) | `public long Sequencia { get; set; }` |
| [Tipo](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs#L7) | `public byte Tipo { get; set; }` |
| [ValorInteiro](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs#L8) | `public decimal ValorInteiro { get; set; }` |
| [ValorCentavos](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs#L9) | `public byte ValorCentavos { get; set; }` |
| [SaldoResultanteInteiro](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs#L10) | `public decimal SaldoResultanteInteiro { get; set; }` |
| [SaldoResultanteCentavos](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs#L11) | `public byte SaldoResultanteCentavos { get; set; }` |
| [OcorridaEm](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs#L12) | `public DateTimeOffset OcorridaEm { get; set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-63"></a>
## MovimentacaoRegistroConfiguration.cs

Arquivo: [src/Finance.Infrastructure/Persistence/MovimentacaoRegistroConfiguration.cs](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistroConfiguration.cs)

Mapeamento EF e constraints dos movimentos do laboratório.

### `MovimentacaoRegistroConfiguration` — classe

Herda/implementa: `: IEntityTypeConfiguration<MovimentacaoRegistro>`.

#### [MovimentacaoRegistroConfiguration.Configure](../../src/Finance.Infrastructure/Persistence/MovimentacaoRegistroConfiguration.cs#L6)

Define mapeamento EF Core deste tipo de registro.

Assinatura: `public void Configure(EntityTypeBuilder<MovimentacaoRegistro> b)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `b.ToTable`, `t.HasCheckConstraint`, `b.HasKey`, `b.Property(x => x.Id).ValueGeneratedNever`, `b.Property`, `b.HasOne<ContaRegistro>().WithMany().HasForeignKey(x => x.ContaId).OnDelete`, `b.HasOne<ContaRegistro>().WithMany().HasForeignKey`, `b.HasOne<ContaRegistro>().WithMany`, `b.HasOne<ContaRegistro>`, `b.HasIndex(x => new { x.ContaId, x.Sequencia }).IsUnique`, `b.HasIndex`, `b.Property(x => x.ValorInteiro).HasPrecision`, `b.Property(x => x.SaldoResultanteInteiro).HasPrecision`, `b.Property(x => x.OcorridaEm).HasColumnType`.


<a id="arquivo-64"></a>
## ValorMonetarioPersistido.cs

Arquivo: [src/Finance.Infrastructure/Persistence/ValorMonetarioPersistido.cs](../../src/Finance.Infrastructure/Persistence/ValorMonetarioPersistido.cs)

Separa e recompõe parte inteira/centavos para persistir exatamente valores do laboratório.

### `ValorMonetarioPersistido` — classe

#### [ValorMonetarioPersistido.Separar](../../src/Finance.Infrastructure/Persistence/ValorMonetarioPersistido.cs#L5)

Separa o decimal em componentes persistíveis sem perder precisão do laboratório.

Assinatura: `public static (decimal Inteiro, byte Centavos) Separar(decimal valor)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `decimal.Truncate`.

#### [ValorMonetarioPersistido.Restaurar](../../src/Finance.Infrastructure/Persistence/ValorMonetarioPersistido.cs#L7)

Reconstrói o objeto/valor a partir de dados persistidos, verificando validade/exatidão.

Assinatura: `public static decimal Restaurar(decimal inteiro, byte centavos)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `decimal.Truncate`.

Rejeições explícitas no corpo: `throw new EstadoPersistidoInvalidoException();`; `throw new EstadoPersistidoInvalidoException();`; `throw new EstadoPersistidoInvalidoException();`.


<a id="arquivo-65"></a>
## IPluggyClient.cs

Arquivo: [src/Finance.Infrastructure/Pluggy/IPluggyClient.cs](../../src/Finance.Infrastructure/Pluggy/IPluggyClient.cs)

Interface da integração externa; testes substituem chamadas reais por implementações simuladas.

### `IPluggyClient` — interface (contrato de implementação)

#### [IPluggyClient.CreateConnectTokenAsync](../../src/Finance.Infrastructure/Pluggy/IPluggyClient.cs#L5)

Solicita token temporário para o widget com clientUserId determinado pelo servidor.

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

Consulta contas do item externo informado.

Assinatura: `Task<PluggyAccountsResponse> ListAccountsAsync( string itemId, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

#### [IPluggyClient.ListTransactionsAsync](../../src/Finance.Infrastructure/Pluggy/IPluggyClient.cs#L17)

Consulta uma página de transações da conta externa, incluindo cursor quando fornecido.

Assinatura: `Task<PluggyTransactionsResponse> ListTransactionsAsync( string accountId, string? cursor, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.


<a id="arquivo-66"></a>
## LeitorTransacoesPluggy.cs

Arquivo: [src/Finance.Infrastructure/Pluggy/LeitorTransacoesPluggy.cs](../../src/Finance.Infrastructure/Pluggy/LeitorTransacoesPluggy.cs)

Percorre todas as páginas de transações; detecta cursor repetido e nunca apresenta o limite defensivo como sucesso.

### `LeitorTransacoesPluggy` — classe

#### [LeitorTransacoesPluggy.LerTodasAsync](../../src/Finance.Infrastructure/Pluggy/LeitorTransacoesPluggy.cs#L7)

Percorre páginas até não haver nextCursor; detecta ciclos e falha se ultrapassar o limite defensivo.

Assinatura: `public static async IAsyncEnumerable<PluggyTransaction> LerTodasAsync( IPluggyClient pluggy, string accountId, [EnumeratorCancellation] CancellationToken cancellationToken)`.

Retorno: sequência assíncrona; consuma com await foreach.

Operações/dependências chamadas: `cancellationToken.ThrowIfCancellationRequested`, `pluggy.ListTransactionsAsync`, `string.IsNullOrWhiteSpace`, `visitados.Add`.

Rejeições explícitas no corpo: `throw new PluggyDependencyException("O provedor repetiu o cursor de transações.");`; `throw new PluggyDependencyException("O histórico excedeu o limite de páginas de uma sincronização.");`.


<a id="arquivo-67"></a>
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

Solicita token temporário para o widget com clientUserId determinado pelo servidor.

Assinatura: `public async Task<PluggyConnectTokenResponse> CreateConnectTokenAsync( string? clientUserId, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SendWithAuthenticationAsync`, `JsonContent.Create`, `CreateDependencyExceptionAsync`, `response.Content.ReadFromJsonAsync<PluggyConnectTokenResponse>`.

Rejeições explícitas no corpo: `throw await CreateDependencyExceptionAsync(response, "criar token de conexão", cancellationToken);`.

Estado atribuído diretamente: `Content`.

#### [PluggyClient.ListItemsAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L41)

Consulta os itens disponíveis para as credenciais da aplicação; a autorização por pessoa é feita na camada de serviço.

Assinatura: `public async Task<PluggyItemsResponse> ListItemsAsync(CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SendWithAuthenticationAsync`, `CreateDependencyExceptionAsync`, `response.Content.ReadFromJsonAsync<PluggyItemsResponse>`.

Rejeições explícitas no corpo: `throw await CreateDependencyExceptionAsync(response, "listar conexoes", cancellationToken);`.

#### [PluggyClient.GetItemAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L54)

Consulta um item específico no provedor; usado para comprovar seu vínculo.

Assinatura: `public async Task<PluggyItem> GetItemAsync( string itemId, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `SendWithAuthenticationAsync`, `Uri.EscapeDataString`, `itemId.Trim`, `CreateDependencyExceptionAsync`, `response.Content.ReadFromJsonAsync<PluggyItem>`.

Rejeições explícitas no corpo: `throw new ArgumentException("O identificador do Item é obrigatório.", nameof(itemId));`; `throw await CreateDependencyExceptionAsync(response, "consultar conexao", cancellationToken);`.

#### [PluggyClient.ListAccountsAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L74)

Consulta contas do item externo informado.

Assinatura: `public async Task<PluggyAccountsResponse> ListAccountsAsync( string itemId, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `SendWithAuthenticationAsync`, `Uri.EscapeDataString`, `itemId.Trim`, `CreateDependencyExceptionAsync`, `response.Content.ReadFromJsonAsync<PluggyAccountsResponse>`.

Rejeições explícitas no corpo: `throw new ArgumentException("O identificador do Item é obrigatório.", nameof(itemId));`; `throw await CreateDependencyExceptionAsync(response, "listar contas", cancellationToken);`.

#### [PluggyClient.ListTransactionsAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L94)

Consulta uma página de transações da conta externa, incluindo cursor quando fornecido.

Assinatura: `public async Task<PluggyTransactionsResponse> ListTransactionsAsync( string accountId, string? cursor, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `Uri.EscapeDataString`, `accountId.Trim`, `SendWithAuthenticationAsync`, `CreateDependencyExceptionAsync`, `response.Content.ReadFromJsonAsync<PluggyTransactionsResponse>`.

Rejeições explícitas no corpo: `throw new ArgumentException("O identificador da conta é obrigatório.", nameof(accountId));`; `throw await CreateDependencyExceptionAsync(response, "listar transacoes", cancellationToken);`.

#### [PluggyClient.SendWithAuthenticationAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L117)

Envia requisição autenticada e retenta uma vez após resposta 401 com invalidação da chave temporária.

Assinatura: `private async Task<HttpResponseMessage> SendWithAuthenticationAsync( Func<HttpRequestMessage> requestFactory, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `GetApiKeyAsync`, `requestFactory`, `request.Headers.Add`, `httpClient.SendAsync`, `response.Dispose`, `InvalidateApiKey`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("A autenticação Pluggy não foi concluída.");`.

#### [PluggyClient.GetApiKeyAsync](../../src/Finance.Infrastructure/Pluggy/PluggyClient.cs#L138)

Usa chave configurada ou obtém chave temporária; controla cache por instância e concorrência via semáforo.

Assinatura: `private async Task<string> GetApiKeyAsync(CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `timeProvider.GetUtcNow().AddMinutes`, `timeProvider.GetUtcNow`, `_authenticationLock.WaitAsync`, `JsonContent.Create`, `httpClient.SendAsync`, `CreateDependencyExceptionAsync`, `response.Content .ReadFromJsonAsync<PluggyAuthenticationResponse>`, `timeProvider.GetUtcNow().AddHours`, `_authenticationLock.Release`.

Rejeições explícitas no corpo: `throw new PluggyDependencyException( "Configure Pluggy:ClientId e Pluggy:ClientSecret nos segredos locais.");`; `throw await CreateDependencyExceptionAsync(response, "autenticar", cancellationToken);`; `throw new PluggyDependencyException("A Pluggy devolveu uma API Key vazia.");`.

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


<a id="arquivo-68"></a>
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


<a id="arquivo-69"></a>
## PluggyOptions.cs

Arquivo: [src/Finance.Infrastructure/Pluggy/PluggyOptions.cs](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs)

Configuração do provedor, incluindo credenciais do servidor e mapa administrativo de proprietários legados.

### `PluggyOptions` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [ApiKey](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs#L6) | `public string ApiKey { get; set; } = "";` |
| [ClientId](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs#L7) | `public string ClientId { get; set; } = "";` |
| [ClientSecret](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs#L8) | `public string ClientSecret { get; set; } = "";` |
| [BaseUrl](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs#L9) | `public string BaseUrl { get; set; } = "https://api.pluggy.ai/";` |
| [ProprietariosLegados](../../src/Finance.Infrastructure/Pluggy/PluggyOptions.cs#L11) | `public Dictionary<string, Guid> ProprietariosLegados { get; set; } = new(StringComparer.Ordinal);` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `public const string SectionName = "Pluggy";`

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-70"></a>
## ContasSqlServer.cs

Arquivo: [src/Finance.Infrastructure/Services/ContasSqlServer.cs](../../src/Finance.Infrastructure/Services/ContasSqlServer.cs)

Persistência das contas fictícias: criação, leitura, alterações com concorrência e registro de movimentos.

### `ContasSqlServer` — classe

**Construtor primário / dados posicionais:** `ContasSqlServer(IDbContextFactory<FinanceDbContext> factory, TimeProvider relogio)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [ContasSqlServer.CriarAsync](../../src/Finance.Infrastructure/Services/ContasSqlServer.cs#L10)

Cria uma conta fictícia e persiste seu estado inicial.

Assinatura: `public Task<ContaArmazenada> CriarAsync(string titular, CancellationToken cancellationToken = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Executar`, `factory.CreateDbContextAsync`, `Guid.NewGuid`, `relogio.GetUtcNow().ToUniversalTime`, `relogio.GetUtcNow`, `ContaRegistroMapper.Atualizar`, `db.Contas.Add`, `db.SaveChangesAsync`.

#### [ContasSqlServer.ConsultarAsync](../../src/Finance.Infrastructure/Services/ContasSqlServer.cs#L23)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public Task<ContaArmazenada?> ConsultarAsync(Guid id, CancellationToken cancellationToken = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Executar`, `factory.CreateDbContextAsync`, `Ler`, `ContaRegistroMapper.Restaurar`.

#### [ContasSqlServer.MovimentarAsync](../../src/Finance.Infrastructure/Services/ContasSqlServer.cs#L30)

Executa depósito/saque fictício preservando saldo e histórico conforme concorrência e validação.

Assinatura: `public Task<ContaArmazenada?> MovimentarAsync(Guid id, TipoMovimentacao tipo, Func<decimal> obterValor, CancellationToken cancellationToken = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Executar`, `factory.CreateDbContextAsync`, `Ler`, `ContaRegistroMapper.Restaurar`, `obterValor`, `conta.Depositar`, `conta.Sacar`, `nameof`, `ContaRegistroMapper.Atualizar`, `db.Database.BeginTransactionAsync`, `db.SaveChangesAsync`, `transaction.RollbackAsync`, `relogio.GetUtcNow`, `ValorMonetarioPersistido.Separar` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new ArgumentOutOfRangeException(nameof(tipo));`; `throw new EstadoPersistidoInvalidoException();`; `throw new ConcorrenciaPersistenteException();`; `throw new ConcorrenciaPersistenteException();`.

Estado atribuído diretamente: `Id`, `Tipo`, `SaldoResultanteInteiro`, `OcorridaEm`.

#### [ContasSqlServer.Ler](../../src/Finance.Infrastructure/Services/ContasSqlServer.cs#L75)

Lê e interpreta os dados do contrato/componente; parâmetros e chamadas abaixo mostram a fonte exata.

Assinatura: `private static async Task<ContaRegistro?> Ler(FinanceDbContext db, Guid id, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.Contas.SingleOrDefaultAsync`.

Rejeições explícitas no corpo: `throw new EstadoPersistidoInvalidoException();`.

#### [ContasSqlServer.Executar](../../src/Finance.Infrastructure/Services/ContasSqlServer.cs#L81)

Executa a operação do componente, controlando recursos e/ou convertendo exceções conforme as chamadas e cláusulas do método.

Assinatura: `internal static async Task<T> Executar<T>(Func<Task<T>> operacao)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `operacao`, `Indisponivel`.

Rejeições explícitas no corpo: `throw new PersistenciaIndisponivelException();`; `throw new PersistenciaIndisponivelException();`.

#### [ContasSqlServer.Indisponivel](../../src/Finance.Infrastructure/Services/ContasSqlServer.cs#L88)

Classifica falhas SQL que devem ser apresentadas como indisponibilidade.

Assinatura: `private static bool Indisponivel(SqlException erro)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `erro.Errors.Cast<SqlError>().Any`, `erro.Errors.Cast<SqlError>`.


<a id="arquivo-71"></a>
## ExtratosSqlServer.cs

Arquivo: [src/Finance.Infrastructure/Services/ExtratosSqlServer.cs](../../src/Finance.Infrastructure/Services/ExtratosSqlServer.cs)

Consulta do extrato fictício com validação, restauração e continuação.

### `ExtratosSqlServer` — classe

**Construtor primário / dados posicionais:** `ExtratosSqlServer(IDbContextFactory<FinanceDbContext> factory)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [ExtratosSqlServer.ConsultarAsync](../../src/Finance.Infrastructure/Services/ExtratosSqlServer.cs#L9)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public Task<ExtratoArmazenado?> ConsultarAsync(Guid id, ContinuacaoExtrato? continuacao, CancellationToken ct = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `ContasSqlServer.Executar`, `Consultar`.

Rejeições explícitas no corpo: `throw new EstadoPersistidoInvalidoException();`.

#### [ExtratosSqlServer.Consultar](../../src/Finance.Infrastructure/Services/ExtratosSqlServer.cs#L16)

Executa a consulta interna do extrato e constrói sua continuação.

Assinatura: `private async Task<ExtratoArmazenado?> Consultar(Guid id, ContinuacaoExtrato? continuacao, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `factory.CreateDbContextAsync`, `db.Contas.AsNoTracking().SingleOrDefaultAsync`, `db.Contas.AsNoTracking`, `ContaRegistroMapper.Restaurar`, `ValorMonetarioPersistido.Restaurar`, `db.Movimentacoes.AsNoTracking().Where`, `db.Movimentacoes.AsNoTracking`, `query.SingleOrDefaultAsync`, `Restaurar`, `query.Where`, `pagina.Where`, `pagina.OrderByDescending(x => x.Sequencia).Take(21).ToListAsync`, `pagina.OrderByDescending(x => x.Sequencia).Take`, `pagina.OrderByDescending` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new EstadoPersistidoInvalidoException();`; `throw new ContinuacaoExtratoInvalidaException();`; `throw new EstadoPersistidoInvalidoException();`; `throw new EstadoPersistidoInvalidoException();`.

#### [ExtratosSqlServer.Restaurar](../../src/Finance.Infrastructure/Services/ExtratosSqlServer.cs#L59)

Reconstrói o objeto/valor a partir de dados persistidos, verificando validade/exatidão.

Assinatura: `private static Movimentacao Restaurar(MovimentacaoRegistro row)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ValorMonetarioPersistido.Restaurar`.

Rejeições explícitas no corpo: `throw new EstadoPersistidoInvalidoException();`; `throw new EstadoPersistidoInvalidoException();`.


<a id="arquivo-72"></a>
## ListagemContasSqlServer.cs

Arquivo: [src/Finance.Infrastructure/Services/ListagemContasSqlServer.cs](../../src/Finance.Infrastructure/Services/ListagemContasSqlServer.cs)

Consulta paginada e busca das contas fictícias no SQL Server.

### `ListagemContasSqlServer` — classe

**Construtor primário / dados posicionais:** `ListagemContasSqlServer(IDbContextFactory<FinanceDbContext> factory)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `public const string Collation = "Latin1_General_100_CI_AI_SC";`

#### [ListagemContasSqlServer.ConsultarAsync](../../src/Finance.Infrastructure/Services/ListagemContasSqlServer.cs#L12)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public Task<PaginaContasArmazenada> ConsultarAsync(ConsultaContas consulta, CancellationToken ct = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `ContasSqlServer.Executar`, `factory.CreateDbContextAsync`, `db.Contas.AsNoTracking`, `db.Contas.FromSqlInterpolated($""" SELECT * FROM [Contas] WHERE CHARINDEX({consulta.Busca}, [Titular] COLLATE Latin1_General_100_CI_AI_SC) > 0 """).AsNoTracking`, `db.Contas.FromSqlInterpolated`, `query.OrderBy(x => EF.Functions.Collate(x.Titular, Collation)) .ThenBy(x => x.Id).Skip(offset).Take(ConsultaContas.TamanhoPagina + 1).ToListAsync`, `query.OrderBy(x => EF.Functions.Collate(x.Titular, Collation)) .ThenBy(x => x.Id).Skip(offset).Take`, `query.OrderBy(x => EF.Functions.Collate(x.Titular, Collation)) .ThenBy(x => x.Id).Skip`, `query.OrderBy(x => EF.Functions.Collate(x.Titular, Collation)) .ThenBy`, `query.OrderBy`, `EF.Functions.Collate`, `rows.Select(x => new ContaArmazenada(x.Id, ContaRegistroMapper.Restaurar(x))).ToArray`, `rows.Select`, `ContaRegistroMapper.Restaurar` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new EstadoPersistidoInvalidoException();`.

