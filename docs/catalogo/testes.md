# Índice dos arquivos e métodos de teste

[Catálogo](README.md) · [Como executar e interpretar testes](../arquivos-de-apoio.md).

Os nomes dos cenários descrevem a regra esperada. Métodos de fixture/handler e fábricas preparam dependências; não são todos testes independentes. As entradas apontam às assinaturas exatas, incluindo auxiliares.

Revisão: 05/12/2026. 72 arquivos de teste.

## tests/Finance.Android.Tests/AberturaInstrumentation.cs

[Abrir arquivo](../../tests/Finance.Android.Tests/AberturaInstrumentation.cs)

### AberturaInstrumentation

- [OnCreate](../../tests/Finance.Android.Tests/AberturaInstrumentation.cs#L12): `void OnCreate(Bundle? arguments)`.
- [OnStart](../../tests/Finance.Android.Tests/AberturaInstrumentation.cs#L18): `void OnStart()`.

## tests/Finance.Api.Tests/ApiCenario.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ApiCenario.cs)

### ApiCenario

- [ApiCenario](../../tests/Finance.Api.Tests/ApiCenario.cs#L21): `construtor ApiCenario(SqlServerFixture? banco = null, Action<IServiceCollection>? services = null, string? connection = null)`.
- [Interceptar](../../tests/Finance.Api.Tests/ApiCenario.cs#L34): `void Interceptar(IServiceCollection services, SqlServerFixture banco, params IInterceptor[] interceptors)`.
- [Post](../../tests/Finance.Api.Tests/ApiCenario.cs#L43): `Task<HttpResponseMessage> Post(string path, string json, string mediaType = "application/json")`.
- [Criar](../../tests/Finance.Api.Tests/ApiCenario.cs#L46): `Task<string> Criar(string titular = "Ana")`.
- [Mover](../../tests/Finance.Api.Tests/ApiCenario.cs#L55): `Task<HttpResponseMessage> Mover(string id, string operacao, string valor)`.
- [Consultar](../../tests/Finance.Api.Tests/ApiCenario.cs#L58): `Task Consultar(string id, string saldo, string titular = "Ana")`.
- [Conta](../../tests/Finance.Api.Tests/ApiCenario.cs#L65): `Task<JsonElement> Conta(HttpResponseMessage response, HttpStatusCode status, string saldo, string titular = "Ana")`.
- [Erro](../../tests/Finance.Api.Tests/ApiCenario.cs#L83): `Task Erro(HttpResponseMessage response, HttpStatusCode status, string codigo)`.
- [Dispose](../../tests/Finance.Api.Tests/ApiCenario.cs#L95): `void Dispose()`.

## tests/Finance.Api.Tests/Assistente/ApiAssistenteCenario.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/ApiAssistenteCenario.cs)

### ApiAssistenteCenario

- [ApiAssistenteCenario](../../tests/Finance.Api.Tests/Assistente/ApiAssistenteCenario.cs#L20): `construtor ApiAssistenteCenario(IAssistenteFixture banco, Action<IServiceCollection>? configurar = null)`.
- [Entrar](../../tests/Finance.Api.Tests/Assistente/ApiAssistenteCenario.cs#L45): `Task<HttpClient> Entrar(PessoaTeste pessoa)`.
- [RegistrarEConfirmar](../../tests/Finance.Api.Tests/Assistente/ApiAssistenteCenario.cs#L59): `Task RegistrarEConfirmar(PessoaTeste pessoa, IAssistenteFixture banco)`.
- [PrepararPessoa](../../tests/Finance.Api.Tests/Assistente/ApiAssistenteCenario.cs#L67): `Task<HttpClient> PrepararPessoa(PessoaTeste pessoa, IAssistenteFixture banco, string nome)`.
- [Dispose](../../tests/Finance.Api.Tests/Assistente/ApiAssistenteCenario.cs#L76): `void Dispose()`.

## tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs)

### IAssistenteFixture

- Sem métodos próprios (dados/contrato).

### AssistenteFixture

- [AssistenteFixture](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L30): `construtor AssistenteFixture(bool migrar = true)`.
- [MigrationContext](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L57): `AssistentePostgreSqlDbContext MigrationContext()`.
- [Context](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L60): `AssistenteDbContext Context()`.
- [ValidarPropriedade](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L63): `void ValidarPropriedade(string database)`.
- [Dispose](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L72): `void Dispose()`.

### PessoaTeste

- [Nova](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L86): `PessoaTeste Nova()`.

### RelogioTeste

- [GetUtcNow](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L92): `DateTimeOffset GetUtcNow()`.
- [Avancar](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L93): `void Avancar(TimeSpan tempo)`.

### CaixaEmailTeste

- [Receber](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L103): `void Receber(string email, string finalidade, string conteudo)`.
- [Ler](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L104): `string[] Ler(string email, string finalidade)`.

### EmailSenderTeste

- [SendConfirmationLinkAsync](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L110): `Task SendConfirmationLinkAsync(TUser user, string email, string confirmationLink)`.
- [SendPasswordResetLinkAsync](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L112): `Task SendPasswordResetLinkAsync(TUser user, string email, string resetLink)`.
- [SendPasswordResetCodeAsync](../../tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs#L114): `Task SendPasswordResetCodeAsync(TUser user, string email, string resetCode)`.

## tests/Finance.Api.Tests/Assistente/ClassificadorCategoriasTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/ClassificadorCategoriasTests.cs)

### ClassificadorCategoriasTests

- [ReconhecePalavrasERadicais](../../tests/Finance.Api.Tests/Assistente/ClassificadorCategoriasTests.cs#L7): `void ReconhecePalavrasERadicais(string descricao, string esperada)`.
- [NaoClassificaPedacoDePalavra](../../tests/Finance.Api.Tests/Assistente/ClassificadorCategoriasTests.cs#L31): `void NaoClassificaPedacoDePalavra(string descricao)`.
- [TransferenciaVemDoTipoMesmoComDescricaoDeOutraCategoria](../../tests/Finance.Api.Tests/Assistente/ClassificadorCategoriasTests.cs#L43): `void TransferenciaVemDoTipoMesmoComDescricaoDeOutraCategoria()`.
- [SalarioSoParaEntradas](../../tests/Finance.Api.Tests/Assistente/ClassificadorCategoriasTests.cs#L47): `void SalarioSoParaEntradas(decimal valor, string? esperada)`.

## tests/Finance.Api.Tests/Assistente/EmailSenderTransportTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/EmailSenderTransportTests.cs)

### EmailSenderTransportTests

- [LinkEmTextoSimplesMantemSeparadorDeQueryValido](../../tests/Finance.Api.Tests/Assistente/EmailSenderTransportTests.cs#L9): `Task LinkEmTextoSimplesMantemSeparadorDeQueryValido(bool recuperar)`.
- [Receber](../../tests/Finance.Api.Tests/Assistente/EmailSenderTransportTests.cs#L32): `Task<string> Receber(TcpListener listener,CancellationToken ct)`.

## tests/Finance.Api.Tests/Assistente/FixturePessoalTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/FixturePessoalTests.cs)

### FixturePessoalTests

- [BancoProprioNaoUsaSchemaAntigoNemPermiteLimparOutroCatalogo](../../tests/Finance.Api.Tests/Assistente/FixturePessoalTests.cs#L8): `Task BancoProprioNaoUsaSchemaAntigoNemPermiteLimparOutroCatalogo()`.
- [CaixaDeEmailERelogioNaoMisturamCenarios](../../tests/Finance.Api.Tests/Assistente/FixturePessoalTests.cs#L24): `Task CaixaDeEmailERelogioNaoMisturamCenarios()`.

## tests/Finance.Api.Tests/Assistente/FundacaoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/FundacaoTests.cs)

### FundacaoTests

- [Factory](../../tests/Finance.Api.Tests/Assistente/FundacaoTests.cs#L15): `WebApplicationFactory<Program> Factory(string keyring, bool falha = false)`.
- [ConfiguracaoLinuxSemCertificadoFalhaSemTentarIniciarAplicacao](../../tests/Finance.Api.Tests/Assistente/FundacaoTests.cs#L25): `void ConfiguracaoLinuxSemCertificadoFalhaSemTentarIniciarAplicacao()`.
- [HealthNaoExigeAutenticacaoENaoExpoeDadosPessoais](../../tests/Finance.Api.Tests/Assistente/FundacaoTests.cs#L34): `Task HealthNaoExigeAutenticacaoENaoExpoeDadosPessoais()`.
- [FalhaNaoExpoeDetalhesInternosEIncluiCorrelacao](../../tests/Finance.Api.Tests/Assistente/FundacaoTests.cs#L46): `Task FalhaNaoExpoeDetalhesInternosEIncluiCorrelacao()`.
- [ChavesPersistidasSobrevivemReinicioESaoIsoladasDoLaboratorio](../../tests/Finance.Api.Tests/Assistente/FundacaoTests.cs#L63): `void ChavesPersistidasSobrevivemReinicioESaoIsoladasDoLaboratorio()`.

### FalhaFilter

- [Configure](../../tests/Finance.Api.Tests/Assistente/FundacaoTests.cs#L86): `Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)`.

### ChavesTemporarias

- [ChavesTemporarias](../../tests/Finance.Api.Tests/Assistente/FundacaoTests.cs#L96): `construtor ChavesTemporarias()`.
- [Dispose](../../tests/Finance.Api.Tests/Assistente/FundacaoTests.cs#L97): `void Dispose()`.

## tests/Finance.Api.Tests/Assistente/HistoricoTransacoesTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/HistoricoTransacoesTests.cs)

### HistoricoTransacoesTests

- [Historico_PaginaEFiltraSemExporDadosDeOutraPessoa](../../tests/Finance.Api.Tests/Assistente/HistoricoTransacoesTests.cs#L12): `Task Historico_PaginaEFiltraSemExporDadosDeOutraPessoa()`.
- [Historico_RejeitaIntervaloEPaginaInvalidos](../../tests/Finance.Api.Tests/Assistente/HistoricoTransacoesTests.cs#L47): `Task Historico_RejeitaIntervaloEPaginaInvalidos()`.
- [ResumoCategorias_SeparaFonteExcluiTransferenciaEIsolaPessoa](../../tests/Finance.Api.Tests/Assistente/HistoricoTransacoesTests.cs#L57): `Task ResumoCategorias_SeparaFonteExcluiTransferenciaEIsolaPessoa()`.
- [NovaTransacao](../../tests/Finance.Api.Tests/Assistente/HistoricoTransacoesTests.cs#L92): `TransacaoOpenFinance NovaTransacao(Guid pessoa, Guid conta, string identificador, decimal valor, DateTimeOffset data, string categoria, string? tipo = "CARD")`.
- [AdicionarConta](../../tests/Finance.Api.Tests/Assistente/HistoricoTransacoesTests.cs#L101): `ContaOpenFinance AdicionarConta(Finance.Infrastructure.Assistente.AssistenteDbContext db, Guid pessoa, string banco, string nome, string tipo = "BANK")`.

## tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs)

### IdentidadeTests

- [CadastroEnviaConfirmacaoEPerfilExigeAcesso](../../tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs#L13): `Task CadastroEnviaConfirmacaoEPerfilExigeAcesso()`.
- [EmailNormalizadoUnicoELoginExigeConfirmacao](../../tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs#L25): `Task EmailNormalizadoUnicoELoginExigeConfirmacao()`.
- [Tokens](../../tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs#L36): `Task<JsonElement> Tokens(ApiAssistenteCenario api, PessoaTeste pessoa)`.
- [LogoutRevogaAcessoRefreshETodasAsSessoes](../../tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs#L43): `Task LogoutRevogaAcessoRefreshETodasAsSessoes()`.
- [AcessoExpiraEm30MinutosERefreshEm7Dias](../../tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs#L61): `Task AcessoExpiraEm30MinutosERefreshEm7Dias()`.
- [RecuperacaoUsaEmailSemRetornarCodigoERevogaTokensAnteriores](../../tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs#L76): `Task RecuperacaoUsaEmailSemRetornarCodigoERevogaTokensAnteriores()`.
- [CincoFalhasBloqueiamContaEExcessoDeTentativasRetorna429](../../tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs#L94): `Task CincoFalhasBloqueiamContaEExcessoDeTentativasRetorna429()`.
- [PerfilInvalidoPreservaNomeECookiesNaoSaoAceitos](../../tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs#L116): `Task PerfilInvalidoPreservaNomeECookiesNaoSaoAceitos()`.
- [VariacoesDaMesmaRotaNaoContornamLimiteNemHabilitamCookies](../../tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs#L129): `Task VariacoesDaMesmaRotaNaoContornamLimiteNemHabilitamCookies()`.

## tests/Finance.Api.Tests/Assistente/ImportacaoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/ImportacaoTests.cs)

### ImportacaoTests

- [Envelope](../../tests/Finance.Api.Tests/Assistente/ImportacaoTests.cs#L7): `object Envelope(Guid instalacao, Guid evento, string texto = "Compra sintetica")`.
- [ReentregaPreservaPendenciaEConflitoNaoSobrescreve](../../tests/Finance.Api.Tests/Assistente/ImportacaoTests.cs#L13): `Task ReentregaPreservaPendenciaEConflitoNaoSobrescreve()`.
- [InstalacaoNaoTransfereEntrePessoasENaoCapturaDesativada](../../tests/Finance.Api.Tests/Assistente/ImportacaoTests.cs#L34): `Task InstalacaoNaoTransfereEntrePessoasENaoCapturaDesativada()`.
- [CorridaDeReenviosCriaSomenteUmaPendencia](../../tests/Finance.Api.Tests/Assistente/ImportacaoTests.cs#L44): `Task CorridaDeReenviosCriaSomenteUmaPendencia()`.
- [EnvelopeInvalidoNaoCriaPendencia](../../tests/Finance.Api.Tests/Assistente/ImportacaoTests.cs#L54): `Task EnvelopeInvalidoNaoCriaPendencia(string campo, string valor, int esperado)`.

## tests/Finance.Api.Tests/Assistente/ModoAplicacaoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/ModoAplicacaoTests.cs)

### ModoAplicacaoTests

- [Factory](../../tests/Finance.Api.Tests/Assistente/ModoAplicacaoTests.cs#L12): `WebApplicationFactory<Program> Factory(string? modo, string? pessoal = Pessoal)`.
- [AssistenteNaoExpoeLaboratorio](../../tests/Finance.Api.Tests/Assistente/ModoAplicacaoTests.cs#L21): `Task AssistenteNaoExpoeLaboratorio(string rota)`.
- [AusenciaDeModoPreservaPaginaDoLaboratorio](../../tests/Finance.Api.Tests/Assistente/ModoAplicacaoTests.cs#L32): `Task AusenciaDeModoPreservaPaginaDoLaboratorio(string? modo)`.
- [RejeitaModoInvalidoOuSimultaneo](../../tests/Finance.Api.Tests/Assistente/ModoAplicacaoTests.cs#L42): `void RejeitaModoInvalidoOuSimultaneo(string modo)`.
- [AssistenteExigeConexaoPropriaValida](../../tests/Finance.Api.Tests/Assistente/ModoAplicacaoTests.cs#L51): `void AssistenteExigeConexaoPropriaValida(string? connection)`.
- [AssistenteRejeitaCatalogoDoLaboratorio](../../tests/Finance.Api.Tests/Assistente/ModoAplicacaoTests.cs#L62): `void AssistenteRejeitaCatalogoDoLaboratorio(string catalogo)`.

## tests/Finance.Api.Tests/Assistente/PersistenciaAssistenteTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/PersistenciaAssistenteTests.cs)

### PersistenciaAssistenteTests

- [UsaSqlServerQuandoOProvedorNaoFoiInformado](../../tests/Finance.Api.Tests/Assistente/PersistenciaAssistenteTests.cs#L7): `void UsaSqlServerQuandoOProvedorNaoFoiInformado()`.
- [AceitaPostgreSqlSomenteQuandoConfiguradoExplicitamente](../../tests/Finance.Api.Tests/Assistente/PersistenciaAssistenteTests.cs#L17): `void AceitaPostgreSqlSomenteQuandoConfiguradoExplicitamente()`.
- [RejeitaNomeDeProvedorDesconhecido](../../tests/Finance.Api.Tests/Assistente/PersistenciaAssistenteTests.cs#L27): `void RejeitaNomeDeProvedorDesconhecido()`.

## tests/Finance.Api.Tests/Assistente/PersistenciaPessoalTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/PersistenciaPessoalTests.cs)

### PersistenciaPessoalTests

- [MigrationPessoalPreservaValorMaximoEFkRejeitaVinculoCruzado](../../tests/Finance.Api.Tests/Assistente/PersistenciaPessoalTests.cs#L10): `Task MigrationPessoalPreservaValorMaximoEFkRejeitaVinculoCruzado(string texto)`.

## tests/Finance.Api.Tests/Assistente/PostgreSqlAssistenteFixture.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/PostgreSqlAssistenteFixture.cs)

### PostgreSqlAssistenteFixture

- Sem métodos próprios (dados/contrato).

## tests/Finance.Api.Tests/Assistente/PostgreSqlIntegrationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/PostgreSqlIntegrationTests.cs)

### PostgreSqlFactAttribute

- [PostgreSqlFactAttribute](../../tests/Finance.Api.Tests/Assistente/PostgreSqlIntegrationTests.cs#L14): `construtor PostgreSqlFactAttribute()`.

### PostgreSqlIntegrationTests

- [Migration_pessoal_persiste_valor_e_versao_em_banco_temporario](../../tests/Finance.Api.Tests/Assistente/PostgreSqlIntegrationTests.cs#L23): `Task Migration_pessoal_persiste_valor_e_versao_em_banco_temporario()`.
- [Api_autentica_isola_pessoas_e_rejeita_confirmacoes_concorrentes](../../tests/Finance.Api.Tests/Assistente/PostgreSqlIntegrationTests.cs#L70): `Task Api_autentica_isola_pessoas_e_rejeita_confirmacoes_concorrentes()`.
- [SemearPendencia](../../tests/Finance.Api.Tests/Assistente/PostgreSqlIntegrationTests.cs#L100): `Task<Guid> SemearPendencia(ApiAssistenteCenario api, PostgreSqlAssistenteFixture banco)`.
- [Confirmar](../../tests/Finance.Api.Tests/Assistente/PostgreSqlIntegrationTests.cs#L117): `Task<HttpResponseMessage> Confirmar(HttpClient client, Guid id, object entrada, string etag)`.

## tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs)

### RevisaoIsolamentoTests

- [RevisaoExigeAutenticacao](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L12): `Task RevisaoExigeAutenticacao(string rota)`.
- [Dados](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L23): `object Dados(string valor = "12.34", string data = "2026-10-03")`.
- [Semear](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L25): `Task<Guid> Semear(ApiAssistenteCenario api, AssistenteFixture banco, PessoaTeste pessoa)`.
- [Enviar](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L40): `Task<HttpResponseMessage> Enviar(HttpClient client, HttpMethod method, string url, object? dados = null, string? etag = null)`.
- [DuasPessoasNaoLeemNemAlteramDadosAlheios](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L48): `Task DuasPessoasNaoLeemNemAlteramDadosAlheios()`.
- [RevisaoRejeitaInvalidosEConflitoSemMutarELimpaEvidencia](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L76): `Task RevisaoRejeitaInvalidosEConflitoSemMutarELimpaEvidencia()`.
- [ExpiracaoImpedeConfirmacaoEApagaTexto](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L113): `Task ExpiracaoImpedeConfirmacaoEApagaTexto()`.
- [DuasConfirmacoesConcorrentesNaoCriamDuasMovimentacoes](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L129): `Task DuasConfirmacoesConcorrentesNaoCriamDuasMovimentacoes()`.
- [DescartarRemoveTextoENaoCriaRegistro](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L146): `Task DescartarRemoveTextoENaoCriaRegistro()`.
- [ManutencaoExpiraTextoSemDependerDeConsultaDaPessoa](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L161): `Task ManutencaoExpiraTextoSemDependerDeConsultaDaPessoa()`.
- [PerdaDeChaveNaoApagaNemReinterpretaEvidencia](../../tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs#L176): `Task PerdaDeChaveNaoApagaNemReinterpretaEvidencia()`.

## tests/Finance.Api.Tests/ConcorrenciaHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ConcorrenciaHttpTests.cs)

### ConcorrenciaHttpTests

- [HostsConcorrentesPreservamSaldo](../../tests/Finance.Api.Tests/ConcorrenciaHttpTests.cs#L22): `Task HostsConcorrentesPreservamSaldo(bool saque)`.

### BarreiraGravacao

- [SavingChangesAsync](../../tests/Finance.Api.Tests/ConcorrenciaHttpTests.cs#L11): `ValueTask<InterceptionResult<int>> SavingChangesAsync( DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)`.

## tests/Finance.Api.Tests/ConcorrenciaPersistenciaTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ConcorrenciaPersistenciaTests.cs)

### ConcorrenciaPersistenciaTests

- [RepeticaoIntencionalNaoDeduplicaNemAfetaHomonimo](../../tests/Finance.Api.Tests/ConcorrenciaPersistenciaTests.cs#L19): `Task RepeticaoIntencionalNaoDeduplicaNemAfetaHomonimo()`.
- [CincoConflitosComprovadosGeramFalhaOperacional](../../tests/Finance.Api.Tests/ConcorrenciaPersistenciaTests.cs#L40): `Task CincoConflitosComprovadosGeramFalhaOperacional()`.

### ConflitoContinuo

- [SavingChangesAsync](../../tests/Finance.Api.Tests/ConcorrenciaPersistenciaTests.cs#L10): `ValueTask<InterceptionResult<int>> SavingChangesAsync( DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)`.

## tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs)

### ConfiguracaoPersistenciaTests

- [ConfiguracaoInvalidaImpedeStartupSemExporSegredo](../../tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs#L12): `void ConfiguracaoInvalidaImpedeStartupSemExporSegredo(string connection)`.
- [IndisponibilidadeNaoVira404NemMemoriaELogsNaoExpoemConexao](../../tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs#L26): `Task IndisponibilidadeNaoVira404NemMemoriaELogsNaoExpoemConexao()`.
- [SchemaAusenteRetorna500](../../tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs#L51): `Task SchemaAusenteRetorna500()`.

### CapturaLogs

- [CreateLogger](../../tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs#L64): `ILogger CreateLogger(string categoryName)`.
- [Dispose](../../tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs#L65): `void Dispose()`.

### Logger

- [BeginScope](../../tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs#L68): `IDisposable? BeginScope(TState state)`.
- [IsEnabled](../../tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs#L69): `bool IsEnabled(LogLevel logLevel)`.
- [Log](../../tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs#L70): `void Log(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)`.

## tests/Finance.Api.Tests/ContaConsultaHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ContaConsultaHttpTests.cs)

### ContaConsultaHttpTests

- [Consultar_OutroClienteNoMesmoHost_EncontraConta](../../tests/Finance.Api.Tests/ContaConsultaHttpTests.cs#L7): `Task Consultar_OutroClienteNoMesmoHost_EncontraConta()`.
- [Consultar_Inexistente_NaoCriaConta](../../tests/Finance.Api.Tests/ContaConsultaHttpTests.cs#L18): `Task Consultar_Inexistente_NaoCriaConta()`.
- [Consultar_IdentificadorInvalido_Rejeita](../../tests/Finance.Api.Tests/ContaConsultaHttpTests.cs#L28): `Task Consultar_IdentificadorInvalido_Rejeita(string id)`.

## tests/Finance.Api.Tests/ContaCriacaoHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ContaCriacaoHttpTests.cs)

### ContaCriacaoHttpTests

- [Criar_NormalizaTitularERetornaLocalizacao](../../tests/Finance.Api.Tests/ContaCriacaoHttpTests.cs#L7): `Task Criar_NormalizaTitularERetornaLocalizacao()`.
- [Criar_TitularInvalido_Rejeita](../../tests/Finance.Api.Tests/ContaCriacaoHttpTests.cs#L16): `Task Criar_TitularInvalido_Rejeita(string json)`.
- [Criar_Homonimos_GeraIdentificadoresDistintos](../../tests/Finance.Api.Tests/ContaCriacaoHttpTests.cs#L32): `Task Criar_Homonimos_GeraIdentificadoresDistintos()`.

## tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs)

### ContaMovimentacaoHttpTests

- [Depositar_AcumulaESaldoPodeSerConsultado](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L7): `Task Depositar_AcumulaESaldoPodeSerConsultado()`.
- [Depositar_Invalido_PreservaEstado](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L25): `Task Depositar_Invalido_PreservaEstado(string saldo, string valor)`.
- [Depositar_DecimaisEZerosFinais_SaoExatos](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L39): `Task Depositar_DecimaisEZerosFinais_SaoExatos()`.
- [Depositar_EmHomonimo_NaoAlteraOutraConta](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L51): `Task Depositar_EmHomonimo_NaoAlteraOutraConta()`.
- [Depositar_Inexistente_NaoCriaConta](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L62): `Task Depositar_Inexistente_NaoCriaConta()`.
- [Depositar_DuasSolicitacoesIguais_SaoDuasOperacoes](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L72): `Task Depositar_DuasSolicitacoesIguais_SaoDuasOperacoes()`.
- [Sacar_ParcialETotal_AtualizaSaldo](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L83): `Task Sacar_ParcialETotal_AtualizaSaldo()`.
- [Sacar_SaldoInsuficiente_PreservaEstado](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L96): `Task Sacar_SaldoInsuficiente_PreservaEstado(string saldo, string valor)`.
- [Sacar_Invalido_PrecedeDisponibilidade](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L110): `Task Sacar_Invalido_PrecedeDisponibilidade(string saldo, string valor)`.
- [Sacar_AposRejeicao_UsaSaldoPreservado](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L124): `Task Sacar_AposRejeicao_UsaSaldoPreservado()`.
- [Sacar_CentavosEZerosFinais_SaoExatos](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L138): `Task Sacar_CentavosEZerosFinais_SaoExatos(string saldo, string valor, string esperado)`.
- [Sacar_Inexistente_NaoAfetaOutraConta](../../tests/Finance.Api.Tests/ContaMovimentacaoHttpTests.cs#L152): `Task Sacar_Inexistente_NaoAfetaOutraConta()`.

## tests/Finance.Api.Tests/ContaPersistenciaCriacaoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ContaPersistenciaCriacaoTests.cs)

### ContaPersistenciaCriacaoTests

- [HomonimosEUnicodePersistemSemTruncar](../../tests/Finance.Api.Tests/ContaPersistenciaCriacaoTests.cs#L6): `Task HomonimosEUnicodePersistemSemTruncar()`.
- [RejeicaoENaoEncontradaNaoCriamLinhas](../../tests/Finance.Api.Tests/ContaPersistenciaCriacaoTests.cs#L31): `Task RejeicaoENaoEncontradaNaoCriamLinhas()`.

## tests/Finance.Api.Tests/ContaPersistenciaMovimentoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ContaPersistenciaMovimentoTests.cs)

### ContaPersistenciaMovimentoTests

- [MovimentosConfirmadosSobrevivemAoReinicio](../../tests/Finance.Api.Tests/ContaPersistenciaMovimentoTests.cs#L5): `Task MovimentosConfirmadosSobrevivemAoReinicio()`.
- [RejeicaoPreservaEstadoPersistido](../../tests/Finance.Api.Tests/ContaPersistenciaMovimentoTests.cs#L35): `Task RejeicaoPreservaEstadoPersistido(string saldo, string operacao, string valor)`.
- [ZerosFracionariosNaoMudamValor](../../tests/Finance.Api.Tests/ContaPersistenciaMovimentoTests.cs#L52): `Task ZerosFracionariosNaoMudamValor()`.

## tests/Finance.Api.Tests/ContratoEntradaTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs)

### ContratoEntradaTests

- [FalhaInesperada_NaoExpoeDetalhesInternos](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs#L12): `Task FalhaInesperada_NaoExpoeDetalhesInternos()`.
- [Criar_EstruturaInvalida_Rejeita](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs#L48): `Task Criar_EstruturaInvalida_Rejeita(string body)`.
- [Criar_MidiaIncompativel_Rejeita](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs#L67): `Task Criar_MidiaIncompativel_Rejeita(string mediaType)`.
- [Depositar_ContratoInvalido_RejeitaSemAlterar](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs#L96): `Task Depositar_ContratoInvalido_RejeitaSemAlterar(string body, string codigo)`.
- [Depositar_CombinaErros_RespeitaPrecedencia](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs#L110): `Task Depositar_CombinaErros_RespeitaPrecedencia(string body, int status, string codigo)`.
- [Depositar_SemContentType_Rejeita](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs#L122): `Task Depositar_SemContentType_Rejeita()`.
- [Sacar_ContratoInvalido_RejeitaSemAlterar](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs#L133): `Task Sacar_ContratoInvalido_RejeitaSemAlterar(string body, string codigo)`.
- [Movimentar_IdInvalido_Retorna400](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs#L147): `Task Movimentar_IdInvalido_Retorna400(string operacao)`.
- [Sacar_MidiaIncompativel_Rejeita](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs#L157): `Task Sacar_MidiaIncompativel_Rejeita(string mediaType)`.

### FalhaNoTeste

- [Configure](../../tests/Finance.Api.Tests/ContratoEntradaTests.cs#L41): `Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)`.

## tests/Finance.Api.Tests/EstadoPersistidoInvalidoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/EstadoPersistidoInvalidoTests.cs)

### EstadoPersistidoInvalidoTests

- [NaoCorrigeNemMovimentaEstadoInvalido](../../tests/Finance.Api.Tests/EstadoPersistidoInvalidoTests.cs#L7): `Task NaoCorrigeNemMovimentaEstadoInvalido(bool titular)`.
- [ConstraintsRecusamComponentesInvalidos](../../tests/Finance.Api.Tests/EstadoPersistidoInvalidoTests.cs#L30): `Task ConstraintsRecusamComponentesInvalidos(string atribuicao)`.

## tests/Finance.Api.Tests/ExtratoConcorrenciaTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ExtratoConcorrenciaTests.cs)

### ExtratoConcorrenciaTests

- [DoisHostsNaoDuplicamRegistro](../../tests/Finance.Api.Tests/ExtratoConcorrenciaTests.cs#L6): `Task DoisHostsNaoDuplicamRegistro(bool saque)`.

## tests/Finance.Api.Tests/ExtratoEstadoInvalidoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ExtratoEstadoInvalidoTests.cs)

### ExtratoEstadoInvalidoTests

- [CorrupcaoNaoViraEntradaInvalida](../../tests/Finance.Api.Tests/ExtratoEstadoInvalidoTests.cs#L6): `Task CorrupcaoNaoViraEntradaInvalida(string sql)`.

## tests/Finance.Api.Tests/ExtratoFalhasTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ExtratoFalhasTests.cs)

### ExtratoFalhasTests

- [SaldoERegistroTemMesmoResultadoDuravel](../../tests/Finance.Api.Tests/ExtratoFalhasTests.cs#L6): `Task SaldoERegistroTemMesmoResultadoDuravel(string ponto)`.
- [SequenciaEsgotadaNaoEOverflowMonetario](../../tests/Finance.Api.Tests/ExtratoFalhasTests.cs#L33): `Task SequenciaEsgotadaNaoEOverflowMonetario()`.

## tests/Finance.Api.Tests/ExtratoHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ExtratoHttpTests.cs)

### ExtratoHttpTests

- [Ler](../../tests/Finance.Api.Tests/ExtratoHttpTests.cs#L6): `Task<JsonElement> Ler(ApiCenario api, string url)`.
- [VazioHomonimosEFormatoExato](../../tests/Finance.Api.Tests/ExtratoHttpTests.cs#L13): `Task VazioHomonimosEFormatoExato()`.
- [FormatoPrecedeBusca](../../tests/Finance.Api.Tests/ExtratoHttpTests.cs#L39): `Task FormatoPrecedeBusca(string query)`.

## tests/Finance.Api.Tests/ExtratoMigracaoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ExtratoMigracaoTests.cs)

### ExtratoMigracaoTests

- [MigrarPreservaReferenciaSemInventarMovimentos](../../tests/Finance.Api.Tests/ExtratoMigracaoTests.cs#L8): `Task MigrarPreservaReferenciaSemInventarMovimentos()`.

## tests/Finance.Api.Tests/ExtratoPaginacaoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ExtratoPaginacaoTests.cs)

### ExtratoPaginacaoTests

- [PosicaoFicaEstavelMesmoComNovoMovimentoERelogioRetrocedendo](../../tests/Finance.Api.Tests/ExtratoPaginacaoTests.cs#L6): `Task PosicaoFicaEstavelMesmoComNovoMovimentoERelogioRetrocedendo()`.

## tests/Finance.Api.Tests/ExtratoRegistroTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ExtratoRegistroTests.cs)

### ExtratoRegistroTests

- [RegistraApenasConfirmadosEPreservaAposReinicio](../../tests/Finance.Api.Tests/ExtratoRegistroTests.cs#L6): `Task RegistraApenasConfirmadosEPreservaAposReinicio()`.

## tests/Finance.Api.Tests/ExtratoRollbackTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ExtratoRollbackTests.cs)

### ExtratoRollbackTests

- [RollbackFalhoNaoPermiteRetry](../../tests/Finance.Api.Tests/ExtratoRollbackTests.cs#L19): `Task RollbackFalhoNaoPermiteRetry()`.

### Conflito

- [SavingChangesAsync](../../tests/Finance.Api.Tests/ExtratoRollbackTests.cs#L11): `ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData e, InterceptionResult<int> result, CancellationToken ct=default)`.

### FalhaRollback

- [TransactionRollingBackAsync](../../tests/Finance.Api.Tests/ExtratoRollbackTests.cs#L16): `ValueTask<InterceptionResult> TransactionRollingBackAsync(DbTransaction t, TransactionEventData e, InterceptionResult result, CancellationToken ct=default)`.

## tests/Finance.Api.Tests/ExtratoTestSupport.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ExtratoTestSupport.cs)

### RelogioExtrato

- [GetUtcNow](../../tests/Finance.Api.Tests/ExtratoTestSupport.cs#L9): `DateTimeOffset GetUtcNow()`.

### BarreiraExtrato

- [SavingChangesAsync](../../tests/Finance.Api.Tests/ExtratoTestSupport.cs#L15): `ValueTask<InterceptionResult<int>> SavingChangesAsync( DbContextEventData e, InterceptionResult<int> result, CancellationToken ct = default)`.

### FalhaExtrato

- [TransactionCommittingAsync](../../tests/Finance.Api.Tests/ExtratoTestSupport.cs#L28): `ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction t, TransactionEventData e, InterceptionResult result, CancellationToken ct = default)`.
- [TransactionCommittedAsync](../../tests/Finance.Api.Tests/ExtratoTestSupport.cs#L34): `Task TransactionCommittedAsync(DbTransaction t, TransactionEndEventData e, CancellationToken ct = default)`.

### FalhaSegundoSave

- [SavingChangesAsync](../../tests/Finance.Api.Tests/ExtratoTestSupport.cs#L43): `ValueTask<InterceptionResult<int>> SavingChangesAsync( DbContextEventData e, InterceptionResult<int> result, CancellationToken ct = default)`.

## tests/Finance.Api.Tests/FalhasPersistenciaTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/FalhasPersistenciaTests.cs)

### FalhasPersistenciaTests

- [FalhaNaoRepeteGravacao](../../tests/Finance.Api.Tests/FalhasPersistenciaTests.cs#L28): `Task FalhaNaoRepeteGravacao(bool depois, bool movimento)`.

### FalhaCommit

- [TransactionCommittingAsync](../../tests/Finance.Api.Tests/FalhasPersistenciaTests.cs#L14): `ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)`.
- [TransactionCommittedAsync](../../tests/Finance.Api.Tests/FalhasPersistenciaTests.cs#L20): `Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)`.

## tests/Finance.Api.Tests/IsolamentoBancoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/IsolamentoBancoTests.cs)

### IsolamentoBancoTests

- [RejeitaBancoManualEConfiguracaoAusente](../../tests/Finance.Api.Tests/IsolamentoBancoTests.cs#L4): `void RejeitaBancoManualEConfiguracaoAusente()`.
- [LimpezaPreservaBancoDeOutraFixture](../../tests/Finance.Api.Tests/IsolamentoBancoTests.cs#L11): `void LimpezaPreservaBancoDeOutraFixture()`.

## tests/Finance.Api.Tests/IsolamentoHostTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/IsolamentoHostTests.cs)

### IsolamentoHostTests

- [ReiniciarHost_PreservaContas](../../tests/Finance.Api.Tests/IsolamentoHostTests.cs#L5): `Task ReiniciarHost_PreservaContas()`.
- [HostsCompartilhamSomenteOMesmoBanco](../../tests/Finance.Api.Tests/IsolamentoHostTests.cs#L16): `Task HostsCompartilhamSomenteOMesmoBanco()`.

## tests/Finance.Api.Tests/LeitorListagemContasTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/LeitorListagemContasTests.cs)

### LeitorListagemContasTests

- [Ler](../../tests/Finance.Api.Tests/LeitorListagemContasTests.cs#L10): `ConsultaContas Ler(params (string Key,string Value)[] pairs)`.
- [DefaultsZerosIniciaisELimites](../../tests/Finance.Api.Tests/LeitorListagemContasTests.cs#L12): `void DefaultsZerosIniciaisELimites()`.
- [NaoProduzContinuacaoForaDaFaixa](../../tests/Finance.Api.Tests/LeitorListagemContasTests.cs#L26): `void NaoProduzContinuacaoForaDaFaixa()`.

## tests/Finance.Api.Tests/ListagemBuscaTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ListagemBuscaTests.cs)

### ListagemBuscaTests

- [BuscaLiteralSemDiferenciarCaixaOuAcento](../../tests/Finance.Api.Tests/ListagemBuscaTests.cs#L5): `Task BuscaLiteralSemDiferenciarCaixaOuAcento()`.
- [TermoLongoEVerificacaoIndependenteDaPagina](../../tests/Finance.Api.Tests/ListagemBuscaTests.cs#L24): `Task TermoLongoEVerificacaoIndependenteDaPagina()`.

## tests/Finance.Api.Tests/ListagemEstadoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ListagemEstadoTests.cs)

### ListagemEstadoTests

- [LeituraPreservaValoresEEstadoEConsultaPosteriorAtualizaSaldo](../../tests/Finance.Api.Tests/ListagemEstadoTests.cs#L6): `Task LeituraPreservaValoresEEstadoEConsultaPosteriorAtualizaSaldo()`.
- [CorrupcaoNaLinhaExtraNaoRetornaPaginaParcial](../../tests/Finance.Api.Tests/ListagemEstadoTests.cs#L31): `Task CorrupcaoNaLinhaExtraNaoRetornaPaginaParcial()`.
- [IndisponibilidadeNaoViraListaVazia](../../tests/Finance.Api.Tests/ListagemEstadoTests.cs#L40): `Task IndisponibilidadeNaoViraListaVazia()`.

## tests/Finance.Api.Tests/ListagemHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ListagemHttpTests.cs)

### ListagemHttpTests

- [VazioCriacaoEEnvelopeExato](../../tests/Finance.Api.Tests/ListagemHttpTests.cs#L6): `Task VazioCriacaoEEnvelopeExato()`.

## tests/Finance.Api.Tests/ListagemPaginacaoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ListagemPaginacaoTests.cs)

### ListagemPaginacaoTests

- [PaginasOrdenadasEstaveisSemPerdaEComFiltroCodificado](../../tests/Finance.Api.Tests/ListagemPaginacaoTests.cs#L8): `Task PaginasOrdenadasEstaveisSemPerdaEComFiltroCodificado()`.
- [ConsultaMaterializaSomenteVinteEUmSemCount](../../tests/Finance.Api.Tests/ListagemPaginacaoTests.cs#L39): `Task ConsultaMaterializaSomenteVinteEUmSemCount()`.

### Rastreador

- [InitializedInstance](../../tests/Finance.Api.Tests/ListagemPaginacaoTests.cs#L55): `object InitializedInstance(MaterializationInterceptionData data,object entity)`.
- [ReaderExecutingAsync](../../tests/Finance.Api.Tests/ListagemPaginacaoTests.cs#L57): `ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData,InterceptionResult<DbDataReader> result,CancellationToken ct=default)`.

## tests/Finance.Api.Tests/ListagemParametrosHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ListagemParametrosHttpTests.cs)

### ListagemParametrosHttpTests

- [QueryInvalidaRetorna400AntesDeConectar](../../tests/Finance.Api.Tests/ListagemParametrosHttpTests.cs#L5): `Task QueryInvalidaRetorna400AntesDeConectar(string query)`.

## tests/Finance.Api.Tests/ListagemTestSupport.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/ListagemTestSupport.cs)

### ListagemTestSupport

- [Ler](../../tests/Finance.Api.Tests/ListagemTestSupport.cs#L8): `Task<JsonElement> Ler(ApiCenario api, string query = "")`.
- [Preparar](../../tests/Finance.Api.Tests/ListagemTestSupport.cs#L16): `Task Preparar(SqlServerFixture banco, int count)`.
- [Foto](../../tests/Finance.Api.Tests/ListagemTestSupport.cs#L24): `Task<string> Foto(SqlServerFixture banco)`.

## tests/Finance.Api.Tests/MigrationsTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/MigrationsTests.cs)

### MigrationsTests

- [ReaplicarMigrationsPreservaTodasAsContas](../../tests/Finance.Api.Tests/MigrationsTests.cs#L6): `Task ReaplicarMigrationsPreservaTodasAsContas()`.

## tests/Finance.Api.Tests/PaginaTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/PaginaTests.cs)

### PaginaTests

- [ArquivosDaPagina_SaoServidos](../../tests/Finance.Api.Tests/PaginaTests.cs#L7): `Task ArquivosDaPagina_SaoServidos(string path, string mediaType)`.
- [Pagina_OfereceOperacoesEAviso](../../tests/Finance.Api.Tests/PaginaTests.cs#L20): `Task Pagina_OfereceOperacoesEAviso()`.
- [RotaInexistente_NaoRetornaHtmlDaPagina](../../tests/Finance.Api.Tests/PaginaTests.cs#L33): `Task RotaInexistente_NaoRetornaHtmlDaPagina()`.

## tests/Finance.Api.Tests/Pluggy/OpenFinanceIsolamentoTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceIsolamentoTests.cs)

### OpenFinanceIsolamentoTests

- [BloqueiaCadastroAlheioLegadoEIndisponibilidadeSemGravar](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceIsolamentoTests.cs#L15): `Task BloqueiaCadastroAlheioLegadoEIndisponibilidadeSemGravar()`.
- [ImportaDepoisDaVigesimaPaginaEReverteQuandoProvedorFalha](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceIsolamentoTests.cs#L52): `Task ImportaDepoisDaVigesimaPaginaEReverteQuandoProvedorFalha()`.

## tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs)

### PluggyClientTests

- [ListaItensAutenticaUmaVezEnquantoAChaveContinuaValida](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs#L11): `Task ListaItensAutenticaUmaVezEnquantoAChaveContinuaValida()`.
- [RenovaChaveQuandoPluggyResponde401](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs#L34): `Task RenovaChaveQuandoPluggyResponde401()`.
- [CriaConnectTokenComClientUserIdEApiKey](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs#L52): `Task CriaConnectTokenComClientUserIdEApiKey()`.

### RespostasPluggyHandler

- [SendAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs#L81): `Task<HttpResponseMessage> SendAsync( HttpRequestMessage request, CancellationToken cancellationToken)`.
- [Json](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs#L107): `HttpResponseMessage Json(HttpStatusCode status, object value)`.

## tests/Finance.Api.Tests/Pluggy/PluggyFake.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs)

### PluggyFake

- [GetItemAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs#L11): `Task<PluggyItem> GetItemAsync(string itemId, CancellationToken cancellationToken)`.
- [ListItemsAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs#L14): `Task<PluggyItemsResponse> ListItemsAsync(CancellationToken cancellationToken)`.
- [ListAccountsAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs#L16): `Task<PluggyAccountsResponse> ListAccountsAsync(string itemId, CancellationToken cancellationToken)`.
- [ListTransactionsAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs#L18): `Task<PluggyTransactionsResponse> ListTransactionsAsync(string accountId, string? cursor, CancellationToken cancellationToken)`.
- [CreateConnectTokenAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs#L20): `Task<PluggyConnectTokenResponse> CreateConnectTokenAsync(string? clientUserId, CancellationToken cancellationToken)`.

## tests/Finance.Api.Tests/Pluggy/PropriedadeOpenFinanceTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/PropriedadeOpenFinanceTests.cs)

### PropriedadeOpenFinanceTests

- [ListaSomenteItensDoUsuarioSemExporTotalAlheio](../../tests/Finance.Api.Tests/Pluggy/PropriedadeOpenFinanceTests.cs#L11): `Task ListaSomenteItensDoUsuarioSemExporTotalAlheio()`.
- [LegadoExigeVinculoAdministrativoESemSubstituirDonoDoProvedor](../../tests/Finance.Api.Tests/Pluggy/PropriedadeOpenFinanceTests.cs#L25): `void LegadoExigeVinculoAdministrativoESemSubstituirDonoDoProvedor()`.
- [LeMaisDeVintePaginasEAceitaPaginaVaziaComContinuacao](../../tests/Finance.Api.Tests/Pluggy/PropriedadeOpenFinanceTests.cs#L39): `Task LeMaisDeVintePaginasEAceitaPaginaVaziaComContinuacao()`.
- [CursorRepetidoFalhaSemLoopInfinito](../../tests/Finance.Api.Tests/Pluggy/PropriedadeOpenFinanceTests.cs#L53): `Task CursorRepetidoFalhaSemLoopInfinito()`.

### Pessoa

- Sem métodos próprios (dados/contrato).

## tests/Finance.Api.Tests/Pluggy/RegrasCategoriaTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/RegrasCategoriaTests.cs)

### RegrasCategoriaTests

- [CategoriaEscolhidaNaRevisaoViraRegraSoParaQuemEnsinou](../../tests/Finance.Api.Tests/Pluggy/RegrasCategoriaTests.cs#L14): `Task CategoriaEscolhidaNaRevisaoViraRegraSoParaQuemEnsinou()`.
- [CriarContaAsync](../../tests/Finance.Api.Tests/Pluggy/RegrasCategoriaTests.cs#L59): `Task<ContaOpenFinance> CriarContaAsync( Finance.Infrastructure.Assistente.AssistenteDbContext db, PluggyFake fake, string email, string itemId, string accountId)`.
- [SincronizarAsync](../../tests/Finance.Api.Tests/Pluggy/RegrasCategoriaTests.cs#L73): `Task SincronizarAsync(HttpClient cliente, ContaOpenFinance conta)`.

## tests/Finance.Api.Tests/PrecisaoHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/PrecisaoHttpTests.cs)

### PrecisaoHttpTests

- [Depositar_FronteirasExatas_PreservamDigitos](../../tests/Finance.Api.Tests/PrecisaoHttpTests.cs#L15): `Task Depositar_FronteirasExatas_PreservamDigitos(string saldo, string valor, string esperado)`.
- [Depositar_ResultadoInvalido_PreservaEstado](../../tests/Finance.Api.Tests/PrecisaoHttpTests.cs#L35): `Task Depositar_ResultadoInvalido_PreservaEstado(string saldo, string valor, string codigo)`.
- [Sacar_FronteirasExatas_PreservamDigitos](../../tests/Finance.Api.Tests/PrecisaoHttpTests.cs#L55): `Task Sacar_FronteirasExatas_PreservamDigitos(string saldo, string valor, string esperado)`.
- [Sacar_ResultadoInexato_PreservaEstado](../../tests/Finance.Api.Tests/PrecisaoHttpTests.cs#L74): `Task Sacar_ResultadoInexato_PreservaEstado()`.
- [HistoricoPreservaFronteirasN01AN13](../../tests/Finance.Api.Tests/PrecisaoHttpTests.cs#L89): `Task HistoricoPreservaFronteirasN01AN13(string inicial, string op, string valor, string esperado, bool aceita)`.

## tests/Finance.Api.Tests/SqlServerFixture.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/SqlServerFixture.cs)

### SqlServerFixture

- [SqlServerFixture](../../tests/Finance.Api.Tests/SqlServerFixture.cs#L16): `construtor SqlServerFixture(string? migration = null)`.
- [ValidarConexaoAdministrativa](../../tests/Finance.Api.Tests/SqlServerFixture.cs#L31): `string ValidarConexaoAdministrativa(string? connection)`.
- [Context](../../tests/Finance.Api.Tests/SqlServerFixture.cs#L42): `FinanceDbContext Context()`.
- [ValidarPropriedade](../../tests/Finance.Api.Tests/SqlServerFixture.cs#L45): `void ValidarPropriedade(string database)`.
- [Dispose](../../tests/Finance.Api.Tests/SqlServerFixture.cs#L51): `void Dispose()`.

## tests/Finance.Domain.Tests/Assistente/AutorizacaoCapturaTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistente/AutorizacaoCapturaTests.cs)

### AutorizacaoCapturaTests

- [OrigemInvalidaNaoAlteraAutorizacaoAnterior](../../tests/Finance.Domain.Tests/Assistente/AutorizacaoCapturaTests.cs#L5): `void OrigemInvalidaNaoAlteraAutorizacaoAnterior()`.
- [PausaImpedeCapturaESemOrigensNaoAtiva](../../tests/Finance.Domain.Tests/Assistente/AutorizacaoCapturaTests.cs#L12): `void PausaImpedeCapturaESemOrigensNaoAtiva()`.

## tests/Finance.Domain.Tests/Assistente/CnpjTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistente/CnpjTests.cs)

### CnpjTests

- [ExtrairValido_ValidaDigitos](../../tests/Finance.Domain.Tests/Assistente/CnpjTests.cs#L7): `void ExtrairValido_ValidaDigitos(string texto, string? esperado)`.

## tests/Finance.Domain.Tests/Assistente/EntidadesPessoaisTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistente/EntidadesPessoaisTests.cs)

### EntidadesPessoaisTests

- [NomeInvalidoPreservaPerfil](../../tests/Finance.Domain.Tests/Assistente/EntidadesPessoaisTests.cs#L6): `void NomeInvalidoPreservaPerfil(string nome)`.
- [IdentidadesObrigatoriasEInstalacaoComecaInativa](../../tests/Finance.Domain.Tests/Assistente/EntidadesPessoaisTests.cs#L15): `void IdentidadesObrigatoriasEInstalacaoComecaInativa()`.
- [Criar](../../tests/Finance.Domain.Tests/Assistente/EntidadesPessoaisTests.cs#L26): `Observacao Criar(DateTimeOffset agora)`.
- [ConfirmacaoInvalidaPreservaPendenciaEPrimeiroRecebimento](../../tests/Finance.Domain.Tests/Assistente/EntidadesPessoaisTests.cs#L27): `void ConfirmacaoInvalidaPreservaPendenciaEPrimeiroRecebimento()`.
- [ExpiracaoExataEm30DiasImpedeConfirmacaoEDescarteNaoReabre](../../tests/Finance.Domain.Tests/Assistente/EntidadesPessoaisTests.cs#L43): `void ExpiracaoExataEm30DiasImpedeConfirmacaoEDescarteNaoReabre()`.
- [ObservacaoIgnoradaNaoPodeSerReabertaOuConfirmada](../../tests/Finance.Domain.Tests/Assistente/EntidadesPessoaisTests.cs#L56): `void ObservacaoIgnoradaNaoPodeSerReabertaOuConfirmada()`.

## tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs)

### MovimentacaoPessoalTests

- [Dados](../../tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs#L7): `DadosMovimentacao Dados(decimal valor = 12.34m)`.
- [Criar](../../tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs#L8): `MovimentacaoPessoal Criar(DadosMovimentacao dados, string confirmacao = "automatica", string procedencia = "estimada_recebimento")`.
- [DespesaNaoExigeSaldoECategoriaDesconhecidaNaoImpedeConfirmacao](../../tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs#L11): `void DespesaNaoExigeSaldoECategoriaDesconhecidaNaoImpedeConfirmacao()`.
- [PreservaValorExatoAteCapacidadeDecimal](../../tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs#L22): `void PreservaValorExatoAteCapacidadeDecimal(string texto)`.
- [ValorInvalidoNaoAlteraEstado](../../tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs#L32): `void ValorInvalidoNaoAlteraEstado(string texto)`.
- [RejeitaCamposInvalidosAntesDeMutar](../../tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs#L46): `void RejeitaCamposInvalidosAntesDeMutar(string campo)`.
- [CorrecaoMudaDataEProcedenciaMasPreservaOrigemEIdentidade](../../tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs#L68): `void CorrecaoMudaDataEProcedenciaMasPreservaOrigemEIdentidade()`.
- [CorrecaoMesmoDiaRegistraProcedenciaPessoa](../../tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs#L81): `void CorrecaoMesmoDiaRegistraProcedenciaPessoa(string procedencia)`.

## tests/Finance.Domain.Tests/ContaRestauracaoTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/ContaRestauracaoTests.cs)

### ContaRestauracaoTests

- [RestauraEstadoValido](../../tests/Finance.Domain.Tests/ContaRestauracaoTests.cs#L6): `void RestauraEstadoValido(string saldo)`.
- [RejeitaNulo](../../tests/Finance.Domain.Tests/ContaRestauracaoTests.cs#L19): `void RejeitaNulo()`.
- [RejeitaTitularNaoNormalizado](../../tests/Finance.Domain.Tests/ContaRestauracaoTests.cs#L20): `void RejeitaTitularNaoNormalizado(string titular)`.
- [RejeitaSaldoInvalido](../../tests/Finance.Domain.Tests/ContaRestauracaoTests.cs#L27): `void RejeitaSaldoInvalido(string saldo)`.

## tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs)

### ContaCriacaoTests

- [Construtor_ComNomeValido_IniciaComTitularESaldoZero](../../tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs#L7): `void Construtor_ComNomeValido_IniciaComTitularESaldoZero()`.
- [Construtor_ComTitularNulo_RejeitaArgumento](../../tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs#L17): `void Construtor_ComTitularNulo_RejeitaArgumento()`.
- [Construtor_ComTitularEmBranco_RejeitaArgumento](../../tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs#L26): `void Construtor_ComTitularEmBranco_RejeitaArgumento(string titular)`.
- [Construtor_NormalizaSomenteExtremidades](../../tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs#L40): `void Construtor_NormalizaSomenteExtremidades(string informado, string esperado)`.
- [Construtor_ComMesmoNome_CriaContasIndependentes](../../tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs#L54): `void Construtor_ComMesmoNome_CriaContasIndependentes()`.

## tests/Finance.Domain.Tests/Entities/ContaDepositoTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Entities/ContaDepositoTests.cs)

### ContaDepositoTests

- [Depositar_ComValorValido_AumentaSaldo](../../tests/Finance.Domain.Tests/Entities/ContaDepositoTests.cs#L12): `void Depositar_ComValorValido_AumentaSaldo(decimal valor)`.
- [Depositar_VariasVezes_AcumulaSaldo](../../tests/Finance.Domain.Tests/Entities/ContaDepositoTests.cs#L25): `void Depositar_VariasVezes_AcumulaSaldo()`.
- [Depositar_Decimos_PreservaExatidao](../../tests/Finance.Domain.Tests/Entities/ContaDepositoTests.cs#L36): `void Depositar_Decimos_PreservaExatidao()`.
- [Depositar_EmContaHomonima_NaoAlteraOutraConta](../../tests/Finance.Domain.Tests/Entities/ContaDepositoTests.cs#L47): `void Depositar_EmContaHomonima_NaoAlteraOutraConta()`.
- [Depositar_ComValorInvalido_RejeitaSemAlterarEstado](../../tests/Finance.Domain.Tests/Entities/ContaDepositoTests.cs#L72): `void Depositar_ComValorInvalido_RejeitaSemAlterarEstado(decimal saldo, decimal valor)`.

## tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs)

### ContaPrecisaoTests

- [Depositar_NasFronteirasRepresentaveis_PreservaResultadoExato](../../tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs#L16): `void Depositar_NasFronteirasRepresentaveis_PreservaResultadoExato( decimal saldo, decimal valor, decimal esperado)`.
- [Depositar_AcimaDaCapacidade_RejeitaSemAlterarEstado](../../tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs#L35): `void Depositar_AcimaDaCapacidade_RejeitaSemAlterarEstado(decimal valor)`.
- [Depositar_ComResultadoInexato_RejeitaSemAlterarEstado](../../tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs#L49): `void Depositar_ComResultadoInexato_RejeitaSemAlterarEstado()`.
- [Sacar_NasFronteirasRepresentaveis_PreservaResultadoExato](../../tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs#L66): `void Sacar_NasFronteirasRepresentaveis_PreservaResultadoExato( decimal saldo, decimal valor, decimal esperado)`.
- [Sacar_ComResultadoInexato_RejeitaSemAlterarEstado](../../tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs#L81): `void Sacar_ComResultadoInexato_RejeitaSemAlterarEstado()`.

## tests/Finance.Domain.Tests/Entities/ContaSaqueTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Entities/ContaSaqueTests.cs)

### ContaSaqueTests

- [Sacar_ComValorDisponivel_DescontaExatamente](../../tests/Finance.Domain.Tests/Entities/ContaSaqueTests.cs#L17): `void Sacar_ComValorDisponivel_DescontaExatamente(decimal saldo, decimal valor, decimal esperado)`.
- [Sacar_ComValorInvalido_RejeitaArgumentoAntesDoSaldo](../../tests/Finance.Domain.Tests/Entities/ContaSaqueTests.cs#L46): `void Sacar_ComValorInvalido_RejeitaArgumentoAntesDoSaldo(decimal saldo, decimal valor)`.
- [Sacar_AcimaDoSaldo_RejeitaSemAlterarEstado](../../tests/Finance.Domain.Tests/Entities/ContaSaqueTests.cs#L67): `void Sacar_AcimaDoSaldo_RejeitaSemAlterarEstado(decimal saldo, decimal valor)`.
- [Sacar_AposRejeicao_UsaSaldoPreservado](../../tests/Finance.Domain.Tests/Entities/ContaSaqueTests.cs#L81): `void Sacar_AposRejeicao_UsaSaldoPreservado()`.

## tests/Finance.Domain.Tests/MovimentacaoTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/MovimentacaoTests.cs)

### MovimentacaoTests

- [ConservaValoresENormalizaInstante](../../tests/Finance.Domain.Tests/MovimentacaoTests.cs#L5): `void ConservaValoresENormalizaInstante(TipoMovimentacao tipo)`.
- [RejeitaEstadoInvalido](../../tests/Finance.Domain.Tests/MovimentacaoTests.cs#L18): `void RejeitaEstadoInvalido(int tipo, decimal valor, decimal saldo)`.
- [RejeitaDataAusente](../../tests/Finance.Domain.Tests/MovimentacaoTests.cs#L28): `void RejeitaDataAusente()`.

## tests/Finance.Mobile.Core.Tests/ClienteAssistenteTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/ClienteAssistenteTests.cs)

### ClienteAssistenteTests

- [Ok](../../tests/Finance.Mobile.Core.Tests/ClienteAssistenteTests.cs#L10): `HttpResponseMessage Ok(object value)`.
- [RenovaUmaVezERetentaComNovoBearer](../../tests/Finance.Mobile.Core.Tests/ClienteAssistenteTests.cs#L11): `Task RenovaUmaVezERetentaComNovoBearer()`.
- [RespostaEmVooNaoExpoeDadosAposLogout](../../tests/Finance.Mobile.Core.Tests/ClienteAssistenteTests.cs#L22): `Task RespostaEmVooNaoExpoeDadosAposLogout()`.
- [RefreshNegadoNaoRepeteIndefinidamente](../../tests/Finance.Mobile.Core.Tests/ClienteAssistenteTests.cs#L32): `Task RefreshNegadoNaoRepeteIndefinidamente()`.

### Store

- [Ler](../../tests/Finance.Mobile.Core.Tests/ClienteAssistenteTests.cs#L7): `Tokens? Ler()`.
- [Salvar](../../tests/Finance.Mobile.Core.Tests/ClienteAssistenteTests.cs#L7): `void Salvar(Tokens value)`.
- [Limpar](../../tests/Finance.Mobile.Core.Tests/ClienteAssistenteTests.cs#L7): `void Limpar()`.

### Handler

- [SendAsync](../../tests/Finance.Mobile.Core.Tests/ClienteAssistenteTests.cs#L9): `Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)`.

## tests/Finance.Mobile.Core.Tests/DashboardModelsTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/DashboardModelsTests.cs)

### DashboardModelsTests

- [AggregatorSeparatesAccountsCardsAndCurrencies](../../tests/Finance.Mobile.Core.Tests/DashboardModelsTests.cs#L7): `void AggregatorSeparatesAccountsCardsAndCurrencies()`.
- [MaskKeepsOnlySafeSuffix](../../tests/Finance.Mobile.Core.Tests/DashboardModelsTests.cs#L25): `void MaskKeepsOnlySafeSuffix(string? value, string expected)`.

## tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs)

### DashboardSyncTests

- [ContinuaOutrasContasPreservaContagemENaoDeclaraSucessoParcial](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs#L41): `Task ContinuaOutrasContasPreservaContagemENaoDeclaraSucessoParcial(bool incompleta)`.

### Store

- [Ler](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs#L12): `Tokens? Ler()`.
- [Salvar](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs#L13): `void Salvar(Tokens tokens)`.
- [Limpar](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs#L14): `void Limpar()`.

### Handler

- [SendAsync](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs#L19): `Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)`.

## tests/Finance.Mobile.Core.Tests/IdentidadeObservacaoTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/IdentidadeObservacaoTests.cs)

### IdentidadeObservacaoTests

- [CallbackInalteradoPreservaIdentidadeEDiaOriginal](../../tests/Finance.Mobile.Core.Tests/IdentidadeObservacaoTests.cs#L5): `void CallbackInalteradoPreservaIdentidadeEDiaOriginal()`.
- [RemocaoENovaPublicacaoNaoFundemComprasIguais](../../tests/Finance.Mobile.Core.Tests/IdentidadeObservacaoTests.cs#L11): `void RemocaoENovaPublicacaoNaoFundemComprasIguais()`.
- [AtualizacaoGeraIdentidadeRelacionadaSemMudarAnterior](../../tests/Finance.Mobile.Core.Tests/IdentidadeObservacaoTests.cs#L17): `void AtualizacaoGeraIdentidadeRelacionadaSemMudarAnterior()`.

## tests/Finance.Mobile.Core.Tests/MensagemDeFalhaTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/MensagemDeFalhaTests.cs)

### MensagemDeFalhaTests

- [SessaoInvalidaTemOrientacaoPropria](../../tests/Finance.Mobile.Core.Tests/MensagemDeFalhaTests.cs#L9): `void SessaoInvalidaTemOrientacaoPropria()`.
- [FalhaDeRedeTemOrientacaoDeConexao](../../tests/Finance.Mobile.Core.Tests/MensagemDeFalhaTests.cs#L13): `void FalhaDeRedeTemOrientacaoDeConexao()`.
- [OutroErroHttpPreservaMensagemSeguraDaApi](../../tests/Finance.Mobile.Core.Tests/MensagemDeFalhaTests.cs#L17): `void OutroErroHttpPreservaMensagemSeguraDaApi()`.

## tests/Finance.Mobile.Core.Tests/SessaoTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/SessaoTests.cs)

### SessaoTests

- [LogoutLimpaAntesDaRedeEInformaFalhaOffline](../../tests/Finance.Mobile.Core.Tests/SessaoTests.cs#L12): `Task LogoutLimpaAntesDaRedeEInformaFalhaOffline()`.
- [LogoutOnlineEnviaTokenAnteriorELimpaSessao](../../tests/Finance.Mobile.Core.Tests/SessaoTests.cs#L19): `Task LogoutOnlineEnviaTokenAnteriorELimpaSessao()`.
- [NovaPessoaNaoReutilizaCredenciaisAnteriores](../../tests/Finance.Mobile.Core.Tests/SessaoTests.cs#L25): `void NovaPessoaNaoReutilizaCredenciaisAnteriores()`.
- [TokenVazioNaoAlteraSessaoValida](../../tests/Finance.Mobile.Core.Tests/SessaoTests.cs#L30): `void TokenVazioNaoAlteraSessaoValida()`.

### Memoria

- [Ler](../../tests/Finance.Mobile.Core.Tests/SessaoTests.cs#L8): `Tokens? Ler()`.
- [Salvar](../../tests/Finance.Mobile.Core.Tests/SessaoTests.cs#L9): `void Salvar(Tokens tokens)`.
- [Limpar](../../tests/Finance.Mobile.Core.Tests/SessaoTests.cs#L10): `void Limpar()`.

## tests/Finance.Mobile.Core.Tests/ValorDigitadoTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/ValorDigitadoTests.cs)

### ValorDigitadoTests

- [ConverteSemPerderCentavos](../../tests/Finance.Mobile.Core.Tests/ValorDigitadoTests.cs#L7): `void ConverteSemPerderCentavos(string texto, string esperado)`.
- [RejeitaEntradaAmbiguaOuInexata](../../tests/Finance.Mobile.Core.Tests/ValorDigitadoTests.cs#L21): `void RejeitaEntradaAmbiguaOuInexata(string? texto)`.
