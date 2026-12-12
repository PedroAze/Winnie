# Catálogo: Finance.Api

Revisão do código: 12/12/2026. [Índice](README.md) · [Guia explicado](../entenda-o-winnie.md).

Cada entrada aponta ao arquivo original. Assinaturas, membros e chamadas foram extraídos da sintaxe C# (Roslyn); as explicações descrevem o papel dos componentes. Chamadas listadas não representam necessariamente ordem de execução: podem estar em ramos, lambdas ou condições. `public` é acesso externo; `private` restringe ao tipo; `protected` permite classes derivadas.

- [Assistant/AssistantConfiguration.cs](#arquivo-1)
- [Assistant/AssistantDataProtection.cs](#arquivo-2)
- [Assistant/AssistantProblems.cs](#arquivo-3)
- [Assistant/AssistantSetup.cs](#arquivo-4)
- [Assistant/BrasilApiCnpjClient.cs](#arquivo-5)
- [Assistant/CategoryClassifier.cs](#arquivo-6)
- [Assistant/CnpjEnrichmentService.cs](#arquivo-7)
- [Assistant/HttpCurrentPerson.cs](#arquivo-8)
- [Assistant/IdentityEndpoints.cs](#arquivo-9)
- [Assistant/NotificationEndpoints.cs](#arquivo-10)
- [Assistant/OpenFinanceEndpoints.Categories.cs](#arquivo-11)
- [Assistant/OpenFinanceEndpoints.Connections.cs](#arquivo-12)
- [Assistant/OpenFinanceEndpoints.cs](#arquivo-13)
- [Assistant/OpenFinanceEndpoints.History.cs](#arquivo-14)
- [Assistant/OpenFinanceEndpoints.Reconciliation.cs](#arquivo-15)
- [Assistant/OpenFinanceEndpoints.Sync.cs](#arquivo-16)
- [Assistant/OpenFinanceOwnershipFilter.cs](#arquivo-17)
- [Assistant/PaymentIntermediaries.cs](#arquivo-18)
- [Assistant/PersonalCategories.cs](#arquivo-19)
- [Assistant/ProfileEndpoints.cs](#arquivo-20)
- [Assistant/ReviewEndpoints.cs](#arquivo-21)
- [Assistant/SecurityStampValidation.cs](#arquivo-22)
- [Assistant/SourceEndpoints.cs](#arquivo-23)
- [Contracts/AccountListResponse.cs](#arquivo-24)
- [Contracts/AccountResponse.cs](#arquivo-25)
- [Contracts/StatementResponse.cs](#arquivo-26)
- [Endpoints/AccountEndpoints.cs](#arquivo-27)
- [Endpoints/AccountListEndpoints.cs](#arquivo-28)
- [Endpoints/StatementEndpoints.cs](#arquivo-29)
- [Errors/LabProblems.cs](#arquivo-30)
- [Program.cs](#arquivo-31)
- [Properties/AssemblyInfo.cs](#arquivo-32)
- [Serialization/AccountListQueryReader.cs](#arquivo-33)
- [Serialization/MoneyText.cs](#arquivo-34)
- [Serialization/RequestReader.cs](#arquivo-35)
- [Serialization/StatementQueryReader.cs](#arquivo-36)
- [Services/AccountService.cs](#arquivo-37)

<a id="arquivo-1"></a>
## AssistantConfiguration.cs

Arquivo: [src/Finance.Api/Assistant/AssistantConfiguration.cs](../../src/Finance.Api/Assistant/AssistantConfiguration.cs)

Lê ModoAplicacao (Laboratorio/Assistente) e valida a conexão do banco pessoal antes de subir o modo Assistente.

### `AssistantConfiguration` — classe

#### [AssistantConfiguration.IsAssistantMode](../../src/Finance.Api/Assistant/AssistantConfiguration.cs#L7)

Interpreta ModoAplicacao e rejeita valores desconhecidos.

Assinatura: `public static bool IsAssistantMode(IConfiguration configuration)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `.Trim`.

#### [AssistantConfiguration.ValidateDatabase](../../src/Finance.Api/Assistant/AssistantConfiguration.cs#L18)

Valida servidor/catálogo pessoal antes de iniciar o modo Assistente.

Assinatura: `public static AssistantDatabase ValidateDatabase(IConfiguration configuration)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `AssistantDatabaseConfiguration.Create`, `string.Equals`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("The assistant needs a database separate from the study lab.");`.


<a id="arquivo-2"></a>
## AssistantDataProtection.cs

Arquivo: [src/Finance.Api/Assistant/AssistantDataProtection.cs](../../src/Finance.Api/Assistant/AssistantDataProtection.cs)

Configura o keyring do Data Protection (DPAPI no Windows, certificado no Linux) usado pelo Identity e pela proteção dos textos.

### `AssistantDataProtection` — classe

**Estado interno / constantes:**

- `private const string ApplicationName = "Finance.Assistente";`
- `private const string DefaultKeyRingFolder = "FinanceAssistente";`

#### [AssistantDataProtection.AddKeyRing](../../src/Finance.Api/Assistant/AssistantDataProtection.cs#L14)

Configura o Data Protection: pasta do keyring, nome da aplicação e proteção da chave (DPAPI ou certificado).

Assinatura: `public static void AddKeyRing(WebApplicationBuilder builder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ResolveKeyRingDirectory`, `builder.Services.AddDataProtection() .SetApplicationName(ApplicationName) .PersistKeysToFileSystem`, `builder.Services.AddDataProtection() .SetApplicationName`, `builder.Services.AddDataProtection`, `OperatingSystem.IsWindows`, `protection.ProtectKeysWithDpapi`, `ValidateLinuxCertificate`, `protection.ProtectKeysWithCertificate`.

#### [AssistantDataProtection.ValidateLinuxCertificate](../../src/Finance.Api/Assistant/AssistantDataProtection.cs#L33)

Fora do Windows, exige caminho absoluto existente e senha do certificado que protege o keyring do Data Protection.

Assinatura: `public static void ValidateLinuxCertificate(string? certificatePath, string? certificatePassword)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Path.IsPathFullyQualified`, `File.Exists`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Configure the key ring protection certificate to run the assistant outside Windows.");`; `throw new InvalidOperationException("Assistente:KeyRingCertificatePath must point to an existing certificate outside the application.");`.

#### [AssistantDataProtection.ResolveKeyRingDirectory](../../src/Finance.Api/Assistant/AssistantDataProtection.cs#L42)

Escolhe a pasta do keyring (configurada ou padrão em LocalApplicationData) e recusa pasta dentro do repositório.

Assinatura: `private static string ResolveKeyRingDirectory(WebApplicationBuilder builder)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Path.Combine`, `Environment.GetFolderPath`, `Path.IsPathFullyQualified`, `Path.GetFullPath`, `IsInside`, `ApplicationRoot`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Assistente:KeyRingPath must be an absolute path outside the repository.");`; `throw new InvalidOperationException("The personal key ring must live outside the repository and the application.");`.

#### [AssistantDataProtection.ApplicationRoot](../../src/Finance.Api/Assistant/AssistantDataProtection.cs#L58)

Sobe a partir do content root até achar o .git, para saber onde fica o repositório.

Assinatura: `private static string ApplicationRoot(string contentRoot)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Directory.Exists`, `Path.Combine`, `File.Exists`.

#### [AssistantDataProtection.IsInside](../../src/Finance.Api/Assistant/AssistantDataProtection.cs#L67)

Informa se um caminho está dentro de outro, sem se enganar com ".." no caminho relativo.

Assinatura: `private static bool IsInside(string path, string root)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Path.GetRelativePath`, `Path.IsPathRooted`, `relative.StartsWith`.


<a id="arquivo-3"></a>
## AssistantProblems.cs

Arquivo: [src/Finance.Api/Assistant/AssistantProblems.cs](../../src/Finance.Api/Assistant/AssistantProblems.cs)

Padroniza respostas de erro HTTP do modo pessoal sem expor detalhes internos.

### `AssistantProblems` — classe

#### [AssistantProblems.Error](../../src/Finance.Api/Assistant/AssistantProblems.cs#L7)

Cria resposta padronizada de erro com status, código, mensagem e correlação.

Assinatura: `public static IResult Error(HttpContext context, int status, string code, string detail)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Results.Problem`.

#### [AssistantProblems.Internal](../../src/Finance.Api/Assistant/AssistantProblems.cs#L11)

Produz resposta genérica de falha interna sem expor detalhes do servidor.

Assinatura: `public static IResult Internal(HttpContext context)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Results.Problem`.


<a id="arquivo-4"></a>
## AssistantSetup.cs

Arquivo: [src/Finance.Api/Assistant/AssistantSetup.cs](../../src/Finance.Api/Assistant/AssistantSetup.cs)

Monta o modo Assistente: registra Identity, keyring, serviços, clientes HTTP (Pluggy, BrasilAPI) e mapeia todas as rotas /api/assistant.

### `AssistantSetup` — classe

#### [AssistantSetup.AddAssistant](../../src/Finance.Api/Assistant/AssistantSetup.cs#L9)

Registra no contêiner tudo o que o modo Assistente usa: Identity, keyring, serviços, clientes HTTP e serviço de expiração.

Assinatura: `public static void AddAssistant(this WebApplicationBuilder builder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `AssistantConfiguration.ValidateDatabase`, `IdentityEndpoints.AddAssistantIdentity`, `AssistantDataProtection.AddKeyRing`, `builder.Services.AddScoped<NotificationImportService>`, `builder.Services.AddScoped<NotificationTextProtector>`, `builder.Services.AddScoped<ReviewService>`, `builder.Services.AddScoped<ReconciliationService>`, `builder.Services.AddScoped<OpenFinanceService>`, `builder.Services.AddScoped<OpenFinanceOwnership>`, `builder.Services.AddScoped<CnpjEnrichmentService>`, `builder.Services.AddHostedService<PendingReviewExpirationService>`, `builder.Services.Configure<PluggyOptions>`, `builder.Configuration.GetSection`, `builder.Services.AddHttpClient<IPluggyClient, PluggyClient>().ConfigureHttpClient` (lista parcial; o link mostra o corpo completo).

#### [AssistantSetup.UseNoStoreCache](../../src/Finance.Api/Assistant/AssistantSetup.cs#L41)

Middleware que marca toda resposta com Cache-Control: no-store (dados pessoais não ficam em cache).

Assinatura: `public static void UseNoStoreCache(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.Use`, `context.Response.OnStarting`, `next`.

#### [AssistantSetup.MapAssistant](../../src/Finance.Api/Assistant/AssistantSetup.cs#L51)

Aplica os middlewares do modo Assistente e registra todos os grupos de rotas /api/assistant.

Assinatura: `public static void MapAssistant(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.UseAuthentication`, `app.Use`, `app.UseAuthorization`, `app.UseRateLimiter`, `app.MapIdentity`, `app.MapProfile`, `app.MapSources`, `app.MapNotifications`, `app.MapReview`, `app.MapOpenFinance`.


<a id="arquivo-5"></a>
## BrasilApiCnpjClient.cs

Arquivo: [src/Finance.Api/Assistant/BrasilApiCnpjClient.cs](../../src/Finance.Api/Assistant/BrasilApiCnpjClient.cs)

Consulta pública de CNPJ na BrasilAPI. Devolve PublicCnpjData ou null (não encontrado/indisponível) sem derrubar a requisição.

### `ICnpjLookup` — interface (contrato de implementação)

#### [ICnpjLookup.FindAsync](../../src/Finance.Api/Assistant/BrasilApiCnpjClient.cs#L9)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `Task<PublicCnpjData?> FindAsync(string cnpj, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

### `PublicCnpjData` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PublicCnpjData(string Cnpj, string? TradeName, string? LegalName, int? Cnae, string? Activity)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `BrasilApiCnpjClient` — classe

Herda/implementa: `: ICnpjLookup`.

**Construtor primário / dados posicionais:** `BrasilApiCnpjClient(HttpClient httpClient, ILogger<BrasilApiCnpjClient> logger)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [BrasilApiCnpjClient.FindAsync](../../src/Finance.Api/Assistant/BrasilApiCnpjClient.cs#L21)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public async Task<PublicCnpjData?> FindAsync(string cnpj, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `httpClient.GetAsync`, `response.Content.ReadFromJsonAsync<BrasilApiResponse>`, `logger.LogWarning`.

Rejeições explícitas no corpo: `throw new HttpRequestException("Public CNPJ lookup unavailable.");`.

### `BrasilApiResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `BrasilApiResponse( [property: JsonPropertyName("nome_fantasia")] string? TradeName, [property: JsonPropertyName("razao_social")] string? LegalName, [property: JsonPropertyName("cnae_fiscal")] int? Cnae, [property: JsonPropertyName("cnae_fiscal_descricao")] string? CnaeDescription)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-6"></a>
## CategoryClassifier.cs

Arquivo: [src/Finance.Api/Assistant/CategoryClassifier.cs](../../src/Finance.Api/Assistant/CategoryClassifier.cs)

Sugestão local de categoria por palavras-chave na descrição. Conservadora: nunca sobrescreve categoria escolhida pela pessoa.

### `CategoryClassifier` — classe

**Estado interno / constantes:**

- `private const string ProviderTransferType = "TRANSFER";`
- `private static readonly Rule[] Rules = [ new(PersonalCategories.Food, ["ifood", "uber eats", "rappi", "mercado", "supermerc*", "restaurante*", "lanch*", "padaria", "acougue"]), new(PersonalCatego…`

#### [CategoryClassifier.Suggest](../../src/Finance.Api/Assistant/CategoryClassifier.cs#L36)

Quebra a descrição em palavras e devolve a categoria da primeira regra cujo termo casa por palavra inteira (ou radical com *); transferências do provedor viram "transfer".

Assinatura: `public static string? Suggest(string description, decimal signedAmount, string? type)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.Equals`, `PaymentIntermediaries.WithoutIntermediaries`, `PersonalCategories.Words`, `Rules .Where(rule => !rule.IncomingOnly \|\| signedAmount > 0m) .FirstOrDefault`, `Rules .Where`, `rule.Terms.Any`, `ContainsTerm`.

#### [CategoryClassifier.ContainsTerm](../../src/Finance.Api/Assistant/CategoryClassifier.cs#L50)

Verifica se as palavras do termo aparecem em sequência na descrição.

Assinatura: `private static bool ContainsTerm(string[] words, string term)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `term.Split`, `MatchesWord`.

#### [CategoryClassifier.MatchesWord](../../src/Finance.Api/Assistant/CategoryClassifier.cs#L63)

Compara uma palavra com uma parte do termo: igualdade exata, ou prefixo quando a parte termina em *.

Assinatura: `private static bool MatchesWord(string word, string part)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `part.EndsWith`, `word.StartsWith`.

### `Rule` — record (contrato de dados)

**Construtor primário / dados posicionais:** `Rule(string Category, string[] Terms, bool IncomingOnly = false)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-7"></a>
## CnpjEnrichmentService.cs

Arquivo: [src/Finance.Api/Assistant/CnpjEnrichmentService.cs](../../src/Finance.Api/Assistant/CnpjEnrichmentService.cs)

Extrai um CNPJ válido da descrição, usa o cache em CnpjCompanies e só consulta a BrasilAPI quando ainda não há registro.

### `CnpjEnrichmentService` — classe

**Construtor primário / dados posicionais:** `CnpjEnrichmentService(AssistantDbContext db, ICnpjLookup lookup, TimeProvider clock)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [CnpjEnrichmentService.EnrichAsync](../../src/Finance.Api/Assistant/CnpjEnrichmentService.cs#L10)

Para cada transação com CNPJ na descrição, usa o cache ou consulta a BrasilAPI e grava o estabelecimento.

Assinatura: `public async Task<CnpjCompany?> EnrichAsync(string description, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Cnpj.ExtractValid`, `db.CnpjCompanies.FindAsync`, `lookup.FindAsync`, `clock.GetUtcNow`, `db.CnpjCompanies.Add`, `db.SaveChangesAsync`.


<a id="arquivo-8"></a>
## HttpCurrentPerson.cs

Arquivo: [src/Finance.Api/Assistant/HttpCurrentPerson.cs](../../src/Finance.Api/Assistant/HttpCurrentPerson.cs)

Implementa ICurrentPerson lendo o ID da pessoa nas claims da requisição HTTP.

### `HttpCurrentPerson` — classe

Herda/implementa: `: ICurrentPerson`.

**Construtor primário / dados posicionais:** `HttpCurrentPerson(IHttpContextAccessor accessor)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Api/Assistant/HttpCurrentPerson.cs#L8) | `public Guid Id => Guid.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-9"></a>
## IdentityEndpoints.cs

Arquivo: [src/Finance.Api/Assistant/IdentityEndpoints.cs](../../src/Finance.Api/Assistant/IdentityEndpoints.cs)

Registra Identity, contexto pessoal e serviços relacionados; mapeia endpoints de cadastro/acesso e logout.

### `IdentityEndpoints` — classe

**Estado interno / constantes:**

- `private const string IdentityRateLimitPolicy = "identity";`

#### [IdentityEndpoints.AddAssistantIdentity](../../src/Finance.Api/Assistant/IdentityEndpoints.cs#L16)

Registra serviços/configuração no contêiner; a responsabilidade concreta está no nome da classe e chamadas abaixo.

Assinatura: `public static void AddAssistantIdentity(WebApplicationBuilder builder, AssistantDatabase database)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `builder.Services.AddHttpContextAccessor`, `builder.Services.AddScoped<ICurrentPerson, HttpCurrentPerson>`, `builder.Services.AddDbContext<AssistantDbContext>`, `builder.Services.AddIdentityApiEndpoints<ApplicationUser>(options => { options.User.RequireUniqueEmail = true; options.SignIn.RequireConfirmedEmail = true; options.Lockout.MaxFailedAccessAttempts = 5; options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); }).AddEntityFrameworkStores<AssistantDbContext>`, `builder.Services.AddIdentityApiEndpoints<ApplicationUser>`, `TimeSpan.FromMinutes`, `builder.Services.Configure<AuthenticationOptions>`, `builder.Services.AddOptions<BearerTokenOptions>(IdentityConstants.BearerScheme).Configure<TimeProvider>`, `builder.Services.AddOptions<BearerTokenOptions>`, `TimeSpan.FromDays`, `builder.Services.AddAuthorization`, `new AuthorizationPolicyBuilder(IdentityConstants.BearerScheme).RequireAuthenticatedUser().Build`, `new AuthorizationPolicyBuilder(IdentityConstants.BearerScheme).RequireAuthenticatedUser`, `builder.Services.AddTransient<IEmailSender<ApplicationUser>, EmailSender>` (lista parcial; o link mostra o corpo completo).

#### [IdentityEndpoints.MapIdentity](../../src/Finance.Api/Assistant/IdentityEndpoints.cs#L55)

Registra endpoints de autenticação do Identity e operações complementares, incluindo logout.

Assinatura: `public static void MapIdentity(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGroup("/api/assistant/auth").RequireRateLimiting`, `app.MapGroup`, `auth.AddEndpointFilter`, `context.HttpContext.GetEndpoint`, `.EndsWith`, `bool.TryParse`, `Results.BadRequest`, `next`, `Results.Problem`, `auth.MapIdentityApi<ApplicationUser>`, `auth.MapPost("/logout", async (HttpContext context, UserManager<ApplicationUser> users) => { var user = await users.GetUserAsync(context.User); if (user is null) return Results.Unauthorized(); var result = await users.UpdateSecurityStampAsync(user); return result.Succeeded ? Results.NoContent() : AssistantProblems.Internal(context); }).RequireAuthorization`, `auth.MapPost`, `users.GetUserAsync`, `Results.Unauthorized` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-10"></a>
## NotificationEndpoints.cs

Arquivo: [src/Finance.Api/Assistant/NotificationEndpoints.cs](../../src/Finance.Api/Assistant/NotificationEndpoints.cs)

Recebe envelopes da captura autenticada e traduz o resultado de importação para HTTP.

### `NotificationEndpoints` — classe

**Estado interno / constantes:**

- `private const int MaxBodyBytes = 32768;`
- `private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, };`

#### [NotificationEndpoints.MapNotifications](../../src/Finance.Api/Assistant/NotificationEndpoints.cs#L17)

Registra o endpoint que importa envelopes de notificação.

Assinatura: `public static void MapNotifications(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapPost("/api/assistant/notifications", async (HttpContext context, NotificationImportService service, CancellationToken ct) => { try { var body = await ReadLimitedBodyAsync(context.Request, ct); var envelope = JsonSerializer.Deserialize<NotificationEnvelope>(body, Json) ?? throw new ImportRejectedException(400); var result = await service.ImportAsync(envelope, ct); return Results.Json(new { eventId = result.EventId, notificationId = result.NotificationId, status = result.Status }, statusCode: result.IsNew ? StatusCodes.Status201Created : StatusCodes.Status200OK); } catch (JsonException) { return AssistantProblems.Error(context, 400, "invalid_input", "Envelope invalido."); } catch (ImportRejectedException ex) { return AssistantProblems.Error(context, ex.Status, "import_rejected", "Confira autorizacao, origem e dados da observacao."); } }).RequireAuthorization`, `app.MapPost`, `ReadLimitedBodyAsync`, `JsonSerializer.Deserialize<NotificationEnvelope>`, `service.ImportAsync`, `Results.Json`, `AssistantProblems.Error`.

#### [NotificationEndpoints.ReadLimitedBodyAsync](../../src/Finance.Api/Assistant/NotificationEndpoints.cs#L41)

Lê o corpo da requisição até o limite de tamanho; acima dele recusa com 413 sem ler o resto.

Assinatura: `private static async Task<byte[]> ReadLimitedBodyAsync(HttpRequest request, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `request.Body.ReadAsync`, `body.Write`, `body.ToArray`.

Rejeições explícitas no corpo: `throw new ImportRejectedException(413);`; `throw new ImportRejectedException(413);`.


<a id="arquivo-11"></a>
## OpenFinanceEndpoints.Categories.cs

Arquivo: [src/Finance.Api/Assistant/OpenFinanceEndpoints.Categories.cs](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Categories.cs)

Parte de OpenFinanceEndpoints: sugestão automática de categorias, enriquecimento por CNPJ e CRUD/reaplicação das regras por estabelecimento.

### `OpenFinanceEndpoints` — classe

#### [OpenFinanceEndpoints.MapCategories](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Categories.cs#L8)

Registra as rotas de sugestão de categorias, enriquecimento CNPJ e regras por estabelecimento.

Assinatura: `private static void MapCategories(RouteGroupBuilder group)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `group.MapPost`, `group.MapGet`, `group.MapDelete`.

#### [OpenFinanceEndpoints.SuggestCategoriesAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Categories.cs#L18)

POST /history/categories/suggest: aplica o classificador às transações sem categoria e informa quantas foram classificadas.

Assinatura: `private static async Task<IResult> SuggestCategoriesAsync( AssistantDbContext db, ICurrentPerson person, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `NotAuthenticated`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id && x.PersonalCategory == null) .ToListAsync`, `db.OpenFinanceTransactions .Where`, `CategoryClassifier.Suggest`, `transaction.SuggestCategory`, `db.SaveChangesAsync`, `Results.Ok`.

#### [OpenFinanceEndpoints.EnrichMerchantsAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Categories.cs#L37)

POST /history/merchants/enrich: consulta CNPJs encontrados nas descrições (com cache) e informa quantos foram enriquecidos.

Assinatura: `private static async Task<IResult> EnrichMerchantsAsync( AssistantDbContext db, ICurrentPerson person, CnpjEnrichmentService enrichment, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `NotAuthenticated`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id) .Select(x => x.Description) .Distinct() .ToListAsync`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id) .Select(x => x.Description) .Distinct`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id) .Select`, `db.OpenFinanceTransactions .Where`, `enrichment.EnrichAsync`, `Results.Ok`.

#### [OpenFinanceEndpoints.ListCategoryRulesAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Categories.cs#L56)

GET /history/category-rules: lista as regras aprendidas da pessoa.

Assinatura: `private static async Task<IResult> ListCategoryRulesAsync(AssistantDbContext db, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.MerchantCategoryRules .OrderBy(x => x.MerchantKey) .Select(x => new { id = x.Id, merchant = x.MerchantKey, category = x.Category }) .ToListAsync`, `db.MerchantCategoryRules .OrderBy(x => x.MerchantKey) .Select`, `db.MerchantCategoryRules .OrderBy`, `Results.Ok`.

#### [OpenFinanceEndpoints.ReapplyCategoryRulesAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Categories.cs#L66)

POST /history/category-rules/reapply: aplica as regras às transações ainda sem categoria (carrega as regras uma única vez).

Assinatura: `private static async Task<IResult> ReapplyCategoryRulesAsync( AssistantDbContext db, ICurrentPerson person, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.MerchantCategoryRules .ToDictionaryAsync`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id && x.PersonalCategory == null) .ToListAsync`, `db.OpenFinanceTransactions .Where`, `PersonalCategories.RuleKey`, `rules.TryGetValue`, `transaction.SuggestCategory`, `db.SaveChangesAsync`, `Results.Ok`.

#### [OpenFinanceEndpoints.DeleteCategoryRuleAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Categories.cs#L85)

DELETE /history/category-rules/{id}: remove uma regra da pessoa; regra de outra pessoa resulta em 404 pelo filtro global.

Assinatura: `private static async Task<IResult> DeleteCategoryRuleAsync( Guid id, AssistantDbContext db, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.MerchantCategoryRules.SingleOrDefaultAsync`, `NotFound`, `db.MerchantCategoryRules.Remove`, `db.SaveChangesAsync`, `Results.NoContent`.


<a id="arquivo-12"></a>
## OpenFinanceEndpoints.Connections.cs

Arquivo: [src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs)

Parte de OpenFinanceEndpoints: token do widget, registro/listagem/exclusão de conexões, sempre revalidando o dono do item no Pluggy.

### `OpenFinanceEndpoints` — classe

**Estado interno / constantes:**

- `private const int MaxItemIdLength = 200;`
- `private const string AuthorizedStatus = "authorized";`

#### [OpenFinanceEndpoints.MapConnections](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs#L14)

Registra as rotas de token do widget e de conexões.

Assinatura: `private static void MapConnections(RouteGroupBuilder group)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `group.MapPost`, `group.MapGet`, `group.MapDelete`.

#### [OpenFinanceEndpoints.CreateConnectTokenAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs#L24)

POST /connect-token: pede ao Pluggy um token para abrir o widget, usando o ID da pessoa como clientUserId.

Assinatura: `private static async Task<IResult> CreateConnectTokenAsync( IPluggyClient pluggy, ICurrentPerson person, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `NotAuthenticated`, `pluggy.CreateConnectTokenAsync`, `person.Id.ToString`, `Results.Ok`, `PluggyUnavailable`.

#### [OpenFinanceEndpoints.ListProviderConnectionsAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs#L40)

GET /connections: lista no Pluggy os itens que pertencem à pessoa.

Assinatura: `private static async Task<IResult> ListProviderConnectionsAsync( OpenFinanceService service, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `service.ListConnectionsAsync`, `Results.Ok`, `result.Connections.Select`, `PluggyUnavailable`.

#### [OpenFinanceEndpoints.RegisterConnectionAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs#L70)

POST /connections: valida no Pluggy que o item pertence à pessoa e grava/atualiza a conexão local.

Assinatura: `private static async Task<IResult> RegisterConnectionAsync( ConnectionRegistrationRequest request, AssistantDbContext db, ICurrentPerson person, IPluggyClient pluggy, OpenFinanceOwnership ownership, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `NotAuthenticated`, `string.IsNullOrWhiteSpace`, `request.ItemId.Trim`, `InvalidData`, `pluggy.GetItemAsync`, `PluggyUnavailable`, `ownership.BelongsToCurrentPerson`, `AssistantProblems.Error`, `db.OpenFinanceConnections.SingleOrDefaultAsync`, `Guid.NewGuid`, `db.OpenFinanceConnections.Add`, `connection.Update`, `db.SaveChangesAsync`, `Results.Ok`.

#### [OpenFinanceEndpoints.ListSavedConnectionsAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs#L115)

GET /saved-connections: revalida cada conexão salva no provedor, atualiza nome/estado e devolve só as autorizadas.

Assinatura: `private static async Task<IResult> ListSavedConnectionsAsync( AssistantDbContext db, IPluggyClient pluggy, OpenFinanceOwnership ownership, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.OpenFinanceConnections.ToListAsync`, `pluggy.GetItemAsync`, `PluggyUnavailable`, `ownership.BelongsToCurrentPerson`, `owned.Add`, `IdentifyInstitutionAsync`, `connection.Update`, `db.SaveChangesAsync`, `Results.Ok`, `owned .OrderBy(x => x.Institution) .Select`, `owned .OrderBy`.

#### [OpenFinanceEndpoints.IdentifyInstitutionAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs#L158)

Escolhe o nome exibido da instituição; se o conector tiver nome genérico, tenta o nome da primeira conta. Falha aqui só gera log.

Assinatura: `private static async Task<string?> IdentifyInstitutionAsync( IPluggyClient pluggy, OpenFinanceConnection connection, PluggyItem item, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `IsProviderPlaceholderName`, `pluggy.ListAccountsAsync`, `accounts.Results .Select(x => x.MarketingName ?? x.Name) .FirstOrDefault`, `accounts.Results .Select`, `string.IsNullOrWhiteSpace`, `LogPluggyFailure`.

#### [OpenFinanceEndpoints.ListLocalConnectionsAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs#L178)

GET /local-connections: lista as conexões gravadas sem consultar o provedor (resposta rápida para o app).

Assinatura: `private static async Task<IResult> ListLocalConnectionsAsync( AssistantDbContext db, ICurrentPerson person, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.OpenFinanceConnections .Where(x => x.PersonId == person.Id) .OrderBy(x => x.Institution) .Select(x => new { id = x.Id, institution = x.Institution, status = x.Status, createdAt = x.CreatedAt, updatedAt = x.ProviderUpdatedAt, }) .ToListAsync`, `db.OpenFinanceConnections .Where(x => x.PersonId == person.Id) .OrderBy(x => x.Institution) .Select`, `db.OpenFinanceConnections .Where(x => x.PersonId == person.Id) .OrderBy`, `db.OpenFinanceConnections .Where`, `Results.Ok`.

#### [OpenFinanceEndpoints.DeleteConnectionAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs#L197)

DELETE /connections/{id}: apaga conexão, contas e transações importadas numa única transação de banco.

Assinatura: `private static async Task<IResult> DeleteConnectionAsync( Guid connectionId, AssistantDbContext db, ICurrentPerson person, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.OpenFinanceConnections.AnyAsync`, `NotFound`, `db.Database.BeginTransactionAsync`, `db.OpenFinanceAccounts.Where`, `accounts.Select`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id && accountIds.Contains(x.AccountId)) .ExecuteDeleteAsync`, `db.OpenFinanceTransactions .Where`, `accountIds.Contains`, `accounts.ExecuteDeleteAsync`, `db.OpenFinanceConnections .Where(x => x.Id == connectionId && x.PersonId == person.Id) .ExecuteDeleteAsync`, `db.OpenFinanceConnections .Where`, `dbTransaction.CommitAsync`, `Results.NoContent`.


<a id="arquivo-13"></a>
## OpenFinanceEndpoints.cs

Arquivo: [src/Finance.Api/Assistant/OpenFinanceEndpoints.cs](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs)

Ponto de entrada das rotas Open Finance: cria o grupo autenticado /api/assistant/open-finance com o filtro de propriedade e chama os Map* dos arquivos parciais (Connections, Sync, History, Categories, Reconciliation). Também guarda os helpers de erro e os records de requisição.

### `OpenFinanceEndpoints` — classe

**Estado interno / constantes:**

- `private const string BankAccountType = "BANK";`
- `private const string CreditCardAccountType = "CREDIT";`

#### [OpenFinanceEndpoints.MapOpenFinance](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs#L21)

Cria o grupo /api/assistant/open-finance com o filtro de propriedade e registra as rotas dos arquivos parciais.

Assinatura: `public static void MapOpenFinance(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGroup("/api/assistant/open-finance") .RequireAuthorization() .AddEndpointFilter<OpenFinanceOwnershipFilter>`, `app.MapGroup("/api/assistant/open-finance") .RequireAuthorization`, `app.MapGroup`, `MapConnections`, `MapSync`, `MapHistory`, `MapCategories`, `MapReconciliation`.

#### [OpenFinanceEndpoints.NotAuthenticated](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs#L34)

Atalho para a resposta 401 padronizada.

Assinatura: `private static IResult NotAuthenticated(HttpContext context)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `AssistantProblems.Error`.

#### [OpenFinanceEndpoints.InvalidData](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs#L37)

Atalho para a resposta 422 padronizada com a mensagem informada.

Assinatura: `private static IResult InvalidData(HttpContext context, string message)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `AssistantProblems.Error`.

#### [OpenFinanceEndpoints.NotFound](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs#L40)

Atalho para a resposta 404 padronizada com a mensagem informada.

Assinatura: `private static IResult NotFound(HttpContext context, string message)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `AssistantProblems.Error`.

#### [OpenFinanceEndpoints.PluggyUnavailable](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs#L44)

Registra a falha do provedor e devolve 503 com mensagem amigável.

Assinatura: `private static IResult PluggyUnavailable( HttpContext context, PluggyDependencyException exception, string action, object? resource, string messageForPerson)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `LogPluggyFailure`, `AssistantProblems.Error`.

#### [OpenFinanceEndpoints.LogPluggyFailure](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs#L52)

Log estruturado da falha do Pluggy (ação, recurso, operação, status e correlação), sem dados pessoais.

Assinatura: `private static void LogPluggyFailure( HttpContext context, PluggyDependencyException exception, string action, object? resource)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `context.RequestServices.GetRequiredService<ILoggerFactory>() .CreateLogger("Finance.Pluggy") .LogWarning`, `context.RequestServices.GetRequiredService<ILoggerFactory>() .CreateLogger`, `context.RequestServices.GetRequiredService<ILoggerFactory>`, `.ToString`.

#### [OpenFinanceEndpoints.IsProviderPlaceholderName](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs#L70)

Identifica rótulos ausentes ou genéricos do provedor para tentar usar o nome da instituição.

Assinatura: `private static bool IsProviderPlaceholderName(string? name)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `name.Contains`, `name.Equals`.

#### [OpenFinanceEndpoints.MaskAccountNumber](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs#L75)

Mostra só os quatro últimos caracteres do número da conta.

Assinatura: `private static string? MaskAccountNumber(string? number)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `number.Trim`.

### `ConnectionRegistrationRequest` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ConnectionRegistrationRequest(string ItemId, string? Institution = null, string? Status = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `TransactionReviewRequest` — record (contrato de dados)

**Construtor primário / dados posicionais:** `TransactionReviewRequest( string Review, string? Category = null, string? PersonalDescription = null, bool? NeedsReconciliation = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `TransactionHistoryQuery` — record (contrato de dados)

**Construtor primário / dados posicionais:** `TransactionHistoryQuery( int Page = 1, DateOnly? StartDate = null, DateOnly? EndDate = null, Guid? InstitutionId = null, Guid? AccountId = null, string? Direction = null, string? Review = null, string? Category = null, string? Search = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `public const string Inflow = "inflow";`
- `public const string Outflow = "outflow";`
- `public const string Neutral = "neutral";`

#### [TransactionHistoryQuery.IsValidDirection](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs#L107)

Aceita vazio, "inflow" ou "outflow".

Assinatura: `public static bool IsValidDirection(string? direction)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`.

#### [TransactionHistoryQuery.IsValidReview](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs#L110)

Aceita vazio ou um dos estados de revisão conhecidos.

Assinatura: `public static bool IsValidReview(string? review)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `ReviewStates.IsValid`.


<a id="arquivo-14"></a>
## OpenFinanceEndpoints.History.cs

Arquivo: [src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs)

Parte de OpenFinanceEndpoints: opções de filtro, histórico paginado e resumos por categoria e por mês (ignora descartadas e transferências).

### `OpenFinanceEndpoints` — classe

**Estado interno / constantes:**

- `private const int HistoryPageSize = 25;`
- `private const int MaxHistoryPage = 10_000;`
- `private const int DefaultHistoryDays = 30;`
- `private const int DefaultSummaryMonths = 6;`
- `private const int MaxSummaryMonths = 24;`
- `private const string ProviderTransferType = "TRANSFER";`
- `private const string PreferredCurrency = "BRL";`
- `private const string UncategorizedLabel = "Sem categoria";`
- `private const string UnnamedInstitution = "Instituição conectada";`
- `private const string UnnamedAccount = "Conta";`
- `private const string ImportedDataNotice = "Dados importados; não representam saldo oficial. Transferências entre suas contas e pagamento de fatura não entram no total.";`
- `private const string BankAccountsSource = "accounts";`
- `private const string CardsSource = "cards";`
- `private const string AllSources = "all";`
- `private const string InvestmentMovement = "investment";`
- `private const string BetweenAccountsMovement = "between_accounts";`

#### [OpenFinanceEndpoints.MapHistory](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs#L31)

Registra as rotas de histórico e resumos.

Assinatura: `private static void MapHistory(RouteGroupBuilder group)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `group.MapGet`.

#### [OpenFinanceEndpoints.ListFilterOptionsAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs#L43)

GET /history/filter-options: instituições, contas e categorias que já possuem movimentações.

Assinatura: `private static async Task<IResult> ListFilterOptionsAsync( AssistantDbContext db, ICurrentPerson person, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.OpenFinanceConnections .Where(x => x.PersonId == person.Id && db.OpenFinanceAccounts.Any(a => a.ConnectionId == x.Id && db.OpenFinanceTransactions.Any(t => t.AccountId == a.Id))) .OrderBy(x => x.Institution) .Select(x => new { id = x.Id, name = x.Institution ?? UnnamedInstitution }) .ToListAsync`, `db.OpenFinanceConnections .Where(x => x.PersonId == person.Id && db.OpenFinanceAccounts.Any(a => a.ConnectionId == x.Id && db.OpenFinanceTransactions.Any(t => t.AccountId == a.Id))) .OrderBy(x => x.Institution) .Select`, `db.OpenFinanceConnections .Where(x => x.PersonId == person.Id && db.OpenFinanceAccounts.Any(a => a.ConnectionId == x.Id && db.OpenFinanceTransactions.Any(t => t.AccountId == a.Id))) .OrderBy`, `db.OpenFinanceConnections .Where`, `db.OpenFinanceAccounts.Any`, `db.OpenFinanceTransactions.Any`, `db.OpenFinanceAccounts .Where(x => x.PersonId == person.Id && db.OpenFinanceTransactions.Any(t => t.AccountId == x.Id)) .OrderBy(x => x.Name) .Select(x => new { id = x.Id, connectionId = x.ConnectionId, name = x.Name ?? UnnamedAccount, type = x.Type }) .ToListAsync`, `db.OpenFinanceAccounts .Where(x => x.PersonId == person.Id && db.OpenFinanceTransactions.Any(t => t.AccountId == x.Id)) .OrderBy(x => x.Name) .Select`, `db.OpenFinanceAccounts .Where(x => x.PersonId == person.Id && db.OpenFinanceTransactions.Any(t => t.AccountId == x.Id)) .OrderBy`, `db.OpenFinanceAccounts .Where`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id && x.PersonalCategory != null) .Select(x => x.PersonalCategory!) .Distinct() .ToListAsync`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id && x.PersonalCategory != null) .Select(x => x.PersonalCategory!) .Distinct`, `db.OpenFinanceTransactions .Where(x => x.PersonId == person.Id && x.PersonalCategory != null) .Select`, `db.OpenFinanceTransactions .Where` (lista parcial; o link mostra o corpo completo).

#### [OpenFinanceEndpoints.SearchHistoryAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs#L72)

GET /history/transactions: valida filtros, monta a consulta com joins e devolve página de 25 itens com número de conta mascarado.

Assinatura: `private static async Task<IResult> SearchHistoryAsync( [AsParameters] TransactionHistoryQuery request, AssistantDbContext db, ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `NotAuthenticated`, `InvalidData`, `TransactionHistoryQuery.IsValidDirection`, `TransactionHistoryQuery.IsValidReview`, `DateOnly.FromDateTime`, `clock.GetUtcNow`, `today.AddDays`, `db.OpenFinanceConnections .AnyAsync`, `NotFound`, `db.OpenFinanceAccounts .AnyAsync`, `PersonalCategories.Canonical`, `string.IsNullOrWhiteSpace`, `UtcDayRange`, `query.Where` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `IsInternalMovement`, `AccountId`, `InstitutionId`.

#### [OpenFinanceEndpoints.SummarizeByCategoryAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs#L185)

GET /history/category-summary: soma saídas por categoria no período/fonte/moeda, com percentual de cada uma.

Assinatura: `private static async Task<IResult> SummarizeByCategoryAsync( DateOnly? startDate, DateOnly? endDate, Guid? accountId, string? source, string? currency, AssistantDbContext db, ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `DateOnly.FromDateTime`, `clock.GetUtcNow`, `periodEnd.AddMonths`, `InvalidData`, `NormalizeSource`, `UtcDayRange`, `transaction.Type.ToUpper`, `AccountBelongsToPersonAsync`, `NotFound`, `query.Where`, `AccountTypeOf`, `query.Select(x => x.transaction.Currency).Distinct().OrderBy(x => x).ToListAsync`, `query.Select(x => x.transaction.Currency).Distinct().OrderBy`, `query.Select(x => x.transaction.Currency).Distinct` (lista parcial; o link mostra o corpo completo).

#### [OpenFinanceEndpoints.SummarizeByMonthAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs#L247)

GET /history/monthly-summary: entradas, saídas e resultado dos últimos N meses (1 a 24), preenchendo meses vazios com zero.

Assinatura: `private static async Task<IResult> SummarizeByMonthAsync( int? months, string? currency, Guid? accountId, string? source, AssistantDbContext db, ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `InvalidData`, `NormalizeSource`, `db.OpenFinanceTransactions.Where`, `AccountBelongsToPersonAsync`, `NotFound`, `transactions.Where`, `AccountTypeOf`, `db.OpenFinanceAccounts .Where(x => x.PersonId == person.Id && x.Type == accountType) .Select`, `db.OpenFinanceAccounts .Where`, `sourceAccounts.Contains`, `transactions.Select(x => x.Currency).Distinct().OrderBy(x => x).ToListAsync`, `transactions.Select(x => x.Currency).Distinct().OrderBy`, `transactions.Select(x => x.Currency).Distinct`, `transactions.Select` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `Incoming`, `Outgoing`.

#### [OpenFinanceEndpoints.UtcDayRange](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs#L302)

Converte duas datas em intervalo UTC fechado no início e aberto no fim (dia seguinte 00:00).

Assinatura: `private static (DateTimeOffset Start, DateTimeOffset EndExclusive) UtcDayRange(DateOnly start, DateOnly end)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `start.ToDateTime`, `end.AddDays(1).ToDateTime`, `end.AddDays`.

#### [OpenFinanceEndpoints.NormalizeSource](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs#L307)

Normaliza "accounts"/"cards"/"all" (padrão "accounts"); devolve null se o valor não for reconhecido.

Assinatura: `private static string? NormalizeSource(string? source)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `source.Trim().ToLowerInvariant`, `source.Trim`.

#### [OpenFinanceEndpoints.AccountTypeOf](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs#L314)

Mapeia a fonte para o tipo de conta do Pluggy (BANK/CREDIT); null em "all".

Assinatura: `private static string? AccountTypeOf(string source)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Estado atribuído diretamente: `BankAccountsSource`, `CardsSource`.

#### [OpenFinanceEndpoints.TryChooseCurrency](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs#L325)

Escolhe a moeda do resumo (pedida, senão BRL, senão a primeira) e falha se a pedida não existe nos dados.

Assinatura: `private static bool TryChooseCurrency(IReadOnlyList<string> available, string? requested, out string? chosen)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `available.FirstOrDefault`, `requested.Trim().ToUpperInvariant`, `requested.Trim`, `available.Contains`.

#### [OpenFinanceEndpoints.AccountBelongsToPersonAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs#L333)

Confere se a conta existe e é da pessoa autenticada.

Assinatura: `private static Task<bool> AccountBelongsToPersonAsync(AssistantDbContext db, Guid accountId, Guid personId, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.OpenFinanceAccounts.AnyAsync`.


<a id="arquivo-15"></a>
## OpenFinanceEndpoints.Reconciliation.cs

Arquivo: [src/Finance.Api/Assistant/OpenFinanceEndpoints.Reconciliation.cs](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Reconciliation.cs)

Parte de OpenFinanceEndpoints: recalcular movimentações internas (POST /history/reconciliation) e recusar uma marcação (DELETE /transactions/{id}/internal-movement).

### `OpenFinanceEndpoints` — classe

#### [OpenFinanceEndpoints.MapReconciliation](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Reconciliation.cs#L12)

Registra as rotas de movimentação interna.

Assinatura: `private static void MapReconciliation(RouteGroupBuilder group)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `group.MapPost`, `group.MapDelete`.

#### [OpenFinanceEndpoints.ReconcileAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Reconciliation.cs#L18)

Recalcula os pares de movimentação interna da pessoa e informa quantos pares foram formados e desfeitos.

Assinatura: `private static async Task<IResult> ReconcileAsync(ReconciliationService reconciliation, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `reconciliation.ReconcileAsync`, `Results.Ok`.

#### [OpenFinanceEndpoints.RejectInternalMovementAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Reconciliation.cs#L28)

A pessoa diz que não é movimentação interna: desfaz o par (as duas pontas) ou o investimento, que nunca mais é marcado.

Assinatura: `private static async Task<IResult> RejectInternalMovementAsync( Guid transactionId, ReconciliationService reconciliation, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `reconciliation.RejectInternalMovementAsync`, `Results.NoContent`, `NotFound`.


<a id="arquivo-16"></a>
## OpenFinanceEndpoints.Sync.cs

Arquivo: [src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs)

Parte de OpenFinanceEndpoints: sincronização e listagem de contas e transações, e revisão de transação (que também aprende regra de categoria).

### `OpenFinanceEndpoints` — classe

**Estado interno / constantes:**

- `private const int AccountTransactionsPageSize = 50;`
- `private const int MaxAccountTransactionsPage = 10_000;`
- `private const string UnknownAccountType = "unknown";`

#### [OpenFinanceEndpoints.MapSync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs#L15)

Registra as rotas de contas, transações e revisão.

Assinatura: `private static void MapSync(RouteGroupBuilder group)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `group.MapPost`, `group.MapGet`, `group.MapPatch`.

#### [OpenFinanceEndpoints.SyncAccountsAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs#L24)

POST /connections/{id}/accounts/sync: importa/atualiza contas do item; resposta inconsistente do provedor aborta tudo.

Assinatura: `private static async Task<IResult> SyncAccountsAsync( Guid connectionId, AssistantDbContext db, IPluggyClient pluggy, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.OpenFinanceConnections.SingleOrDefaultAsync`, `NotFound`, `pluggy.ListAccountsAsync`, `PluggyUnavailable`, `db.OpenFinanceAccounts .Where(x => x.ConnectionId == connection.Id) .ToDictionaryAsync`, `db.OpenFinanceAccounts .Where`, `string.IsNullOrWhiteSpace`, `saved.TryGetValue`, `account.Update`, `db.OpenFinanceAccounts.Add`, `Guid.NewGuid`, `providerAccounts.Results .Select(x => x.Name) .FirstOrDefault`, `providerAccounts.Results .Select`, `IsProviderPlaceholderName` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new PluggyDependencyException("Provider account without a valid link to the item.");`.

#### [OpenFinanceEndpoints.ListAccountsAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs#L75)

GET /connections/{id}/accounts: contas importadas da conexão.

Assinatura: `private static async Task<IResult> ListAccountsAsync( Guid connectionId, AssistantDbContext db, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.OpenFinanceConnections.AnyAsync`, `NotFound`, `db.OpenFinanceAccounts .Where(x => x.ConnectionId == connectionId) .OrderBy(x => x.Name) .Select(x => new { id = x.Id, accountId = x.ProviderAccountId, type = x.Type, subtype = x.Subtype, number = x.Number, name = x.Name, marketingName = x.MarketingName, balance = x.Balance, currency = x.Currency, updatedAt = x.UpdatedAt, }).ToListAsync`, `db.OpenFinanceAccounts .Where(x => x.ConnectionId == connectionId) .OrderBy(x => x.Name) .Select`, `db.OpenFinanceAccounts .Where(x => x.ConnectionId == connectionId) .OrderBy`, `db.OpenFinanceAccounts .Where`, `Results.Ok`.

#### [OpenFinanceEndpoints.SyncTransactionsAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs#L105)

POST /accounts/{id}/transactions/sync: lê todas as páginas, cria/atualiza transações e sugere categoria (regra aprendida → classificador). Falha no meio não grava nada.

Assinatura: `private static async Task<IResult> SyncTransactionsAsync( Guid accountId, AssistantDbContext db, IPluggyClient pluggy, ReconciliationService reconciliation, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.OpenFinanceAccounts.SingleOrDefaultAsync`, `NotFound`, `db.OpenFinanceTransactions .Where(x => x.AccountId == account.Id) .ToDictionaryAsync`, `db.OpenFinanceTransactions .Where`, `db.MerchantCategoryRules .ToDictionaryAsync`, `saved.Keys.ToHashSet`, `PluggyTransactionReader.ReadAllAsync`, `string.IsNullOrWhiteSpace`, `string.Equals`, `saved.TryGetValue`, `transaction.Update`, `transaction.SuggestCategory`, `SuggestCategory`, `seenIds.Add` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new PluggyDependencyException("Provider transaction incomplete or from another account.");`.

#### [OpenFinanceEndpoints.SuggestCategory](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs#L170)

Categoria sugerida para a transação externa: primeiro a regra da pessoa para o estabelecimento, depois o classificador.

Assinatura: `private static string? SuggestCategory(OpenFinanceTransaction transaction, IReadOnlyDictionary<string, string> rules)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `PersonalCategories.RuleKey`, `rules.GetValueOrDefault`, `CategoryClassifier.Suggest`.

#### [OpenFinanceEndpoints.ListAccountTransactionsAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs#L179)

GET /accounts/{id}/transactions: transações da conta, com filtros opcionais de estado e revisão.

Assinatura: `private static async Task<IResult> ListAccountTransactionsAsync( Guid accountId, string? status, string? review, int? page, AssistantDbContext db, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `InvalidData`, `db.OpenFinanceAccounts.AnyAsync`, `NotFound`, `db.OpenFinanceTransactions.Where`, `string.IsNullOrWhiteSpace`, `query.Where`, `query.CountAsync`, `query .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id) .Skip((pageNumber - 1) * AccountTransactionsPageSize).Take(AccountTransactionsPageSize) .Select(x => new { id = x.Id, transactionId = x.ProviderTransactionId, date = x.Date, description = x.Description, amount = x.Amount, currency = x.Currency, status = x.Status, type = x.Type, category = x.PersonalCategory, personalDescription = x.PersonalDescription, review = x.Review, needsReconciliation = x.NeedsReconciliation, updatedAt = x.UpdatedAt, }).ToListAsync`, `query .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id) .Skip((pageNumber - 1) * AccountTransactionsPageSize).Take(AccountTransactionsPageSize) .Select`, `query .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id) .Skip((pageNumber - 1) * AccountTransactionsPageSize).Take`, `query .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id) .Skip`, `query .OrderByDescending(x => x.Date).ThenByDescending`, `query .OrderByDescending`, `Results.Ok`.

#### [OpenFinanceEndpoints.ReviewTransactionAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs#L236)

PATCH /transactions/{id}/review: aplica revisão/categoria/descrição; se houver categoria, aprende regra para o estabelecimento.

Assinatura: `private static async Task<IResult> ReviewTransactionAsync( Guid transactionId, HttpRequest httpRequest, AssistantDbContext db, ICurrentPerson person, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `httpRequest.ReadFromJsonAsync<TransactionReviewRequest>`, `InvalidData`, `PersonalCategories.Canonical`, `string.IsNullOrWhiteSpace`, `db.OpenFinanceTransactions .SingleOrDefaultAsync`, `NotFound`, `transaction.ApplyReview`, `LearnCategoryRuleAsync`, `db.SaveChangesAsync`, `Results.Ok`.

#### [OpenFinanceEndpoints.LearnCategoryRuleAsync](../../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs#L281)

Cria ou atualiza a regra (pessoa, estabelecimento) → categoria; ignora chaves com menos de 3 letras.

Assinatura: `private static async Task LearnCategoryRuleAsync( AssistantDbContext db, Guid personId, string description, string category, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `PersonalCategories.RuleKey`, `db.MerchantCategoryRules .SingleOrDefaultAsync`, `db.MerchantCategoryRules.Add`, `Guid.NewGuid`, `rule.ChangeCategory`.


<a id="arquivo-17"></a>
## OpenFinanceOwnershipFilter.cs

Arquivo: [src/Finance.Api/Assistant/OpenFinanceOwnershipFilter.cs](../../src/Finance.Api/Assistant/OpenFinanceOwnershipFilter.cs)

Resolve conexão/conta/transação no escopo da pessoa e revalida seu dono externo antes de executar a rota.

### `OpenFinanceOwnershipFilter` — classe

Herda/implementa: `: IEndpointFilter`.

**Estado interno / constantes:**

- `private const string ConnectionRouteKey = "connectionId";`
- `private const string AccountRouteKey = "accountId";`
- `private const string TransactionRouteKey = "transactionId";`

#### [OpenFinanceOwnershipFilter.InvokeAsync](../../src/Finance.Api/Assistant/OpenFinanceOwnershipFilter.cs#L19)

Filtro que resolve a cadeia local transação→conta→conexão, valida dono no provedor e só então permite executar a rota.

Assinatura: `public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext invocation, EndpointFilterDelegate next)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `FindProviderItemAsync`, `AssistantProblems.Error`, `BelongsToCurrentPersonAsync`, `next`.

#### [OpenFinanceOwnershipFilter.FindProviderItemAsync](../../src/Finance.Api/Assistant/OpenFinanceOwnershipFilter.cs#L39)

Descobre o item do provedor da rota (conexão, conta ou transação) no escopo da pessoa.

Assinatura: `private static async Task<(bool PointsToRecord, string? ItemId)> FindProviderItemAsync(HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `context.RequestServices.GetRequiredService<AssistantDbContext>`, `route.TryGetValue`, `Guid.Parse`, `connection!.ToString`, `db.OpenFinanceConnections.Where(x => x.Id == id).Select(x => x.ProviderItemId).SingleOrDefaultAsync`, `db.OpenFinanceConnections.Where(x => x.Id == id).Select`, `db.OpenFinanceConnections.Where`, `account!.ToString`, `(from a in db.OpenFinanceAccounts join c in db.OpenFinanceConnections on a.ConnectionId equals c.Id where a.Id == id select c.ProviderItemId).SingleOrDefaultAsync`, `transaction!.ToString`, `(from t in db.OpenFinanceTransactions join a in db.OpenFinanceAccounts on t.AccountId equals a.Id join c in db.OpenFinanceConnections on a.ConnectionId equals c.Id where t.Id == id select c.ProviderItemId).SingleOrDefaultAsync`.

#### [OpenFinanceOwnershipFilter.BelongsToCurrentPersonAsync](../../src/Finance.Api/Assistant/OpenFinanceOwnershipFilter.cs#L68)

Confirma no Pluggy que o item pertence à pessoa autenticada.

Assinatura: `private static async Task<bool> BelongsToCurrentPersonAsync(HttpContext context, string itemId, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `context.RequestServices.GetRequiredService<IPluggyClient>().GetItemAsync`, `context.RequestServices.GetRequiredService<IPluggyClient>`, `context.RequestServices.GetRequiredService<OpenFinanceOwnership>`, `ownership.BelongsToCurrentPerson`.


<a id="arquivo-18"></a>
## PaymentIntermediaries.cs

Arquivo: [src/Finance.Api/Assistant/PaymentIntermediaries.cs](../../src/Finance.Api/Assistant/PaymentIntermediaries.cs)

Lista de intermediadores de pagamento (Mercado Pago, PicPay, PagSeguro...) e remoção desses nomes da descrição, para a regra por estabelecimento usar o vendedor de verdade.

### `PaymentIntermediaries` — classe

**Estado interno / constantes:**

- `private static readonly string[][] Names = [ ["mercado", "pago"], ["mercadopago"], ["mercado", "livre"], ["mercadolivre"], ["mp"], ["picpay"], ["pagseguro"], ["pagbank"], ["pag"], ["sumup"], ["pa…`
- `private static readonly HashSet<string> GenericWords = new(StringComparer.Ordinal) { "pix", "ted", "doc", "compra", "pagamento", "enviado", "enviada", "recebido", "recebida", "debito", "credito", };`

#### [PaymentIntermediaries.WithoutIntermediaries](../../src/Finance.Api/Assistant/PaymentIntermediaries.cs#L25)

Remove das palavras o nome do intermediador ("MP *POSTO SHELL" → posto, shell).

Assinatura: `public static string[] WithoutIntermediaries(IReadOnlyList<string> words)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Names.FirstOrDefault`, `StartsAt`, `remaining.Add`, `remaining.ToArray`.

#### [PaymentIntermediaries.HidesTheSeller](../../src/Finance.Api/Assistant/PaymentIntermediaries.cs#L41)

Informa se, tirando o intermediador, só sobram números ou palavras genéricas (não dá para saber o vendedor).

Assinatura: `public static bool HidesTheSeller(string description)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `PersonalCategories.Words`, `WithoutIntermediaries`, `remaining.All`, `word.All`, `GenericWords.Contains`.

#### [PaymentIntermediaries.StartsAt](../../src/Finance.Api/Assistant/PaymentIntermediaries.cs#L49)

Informa se o nome do intermediador aparece a partir da posição indicada.

Assinatura: `private static bool StartsAt(IReadOnlyList<string> words, int start, string[] name)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `name.Select((part, i) => words[start + i] == part).All`, `name.Select`.


<a id="arquivo-19"></a>
## PersonalCategories.cs

Arquivo: [src/Finance.Api/Assistant/PersonalCategories.cs](../../src/Finance.Api/Assistant/PersonalCategories.cs)

Lista fechada de categorias pessoais e normalizações: grafia canônica, comparação sem acento e chave de estabelecimento (só letras, maiúsculas).

### `PersonalCategories` — classe

**Estado interno / constantes:**

- `public const string Food = "food";`
- `public const string Housing = "housing";`
- `public const string Transport = "transport";`
- `public const string Health = "health";`
- `public const string Education = "education";`
- `public const string Leisure = "leisure";`
- `public const string Subscriptions = "subscriptions";`
- `public const string Salary = "salary";`
- `public const string Transfer = "transfer";`
- `public const string Investments = "investments";`
- `public const string Other = "other";`
- `private static readonly string[] All = [ Food, Housing, Transport, Health, Education, Leisure, Subscriptions, Salary, Transfer, Investments, Other, ];`
- `private static readonly Regex Word = new(@"[\p{L}\p{N}]+", RegexOptions.Compiled);`

#### [PersonalCategories.Canonical](../../src/Finance.Api/Assistant/PersonalCategories.cs#L35)

Devolve o código gravado da categoria ("Health" → "health") ou null se ela não pertence à lista.

Assinatura: `public static string? Canonical(string? category)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `ComparisonKey`, `All.FirstOrDefault`.

#### [PersonalCategories.ComparisonKey](../../src/Finance.Api/Assistant/PersonalCategories.cs#L43)

Remove acentos e passa para minúsculas, para comparar categorias digitadas de formas diferentes.

Assinatura: `public static string ComparisonKey(string text)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `text.Trim().Normalize(NormalizationForm.FormD) .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark) .ToArray`, `text.Trim().Normalize(NormalizationForm.FormD) .Where`, `text.Trim().Normalize`, `text.Trim`, `CharUnicodeInfo.GetUnicodeCategory`, `withoutAccents.ToLowerInvariant`.

#### [PersonalCategories.Words](../../src/Finance.Api/Assistant/PersonalCategories.cs#L52)

Separa a descrição normalizada (sem acento, minúscula) em sequências de letras ou dígitos.

Assinatura: `public static string[] Words(string text)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Word.Matches(ComparisonKey(text)).Select(m => m.Value).ToArray`, `Word.Matches(ComparisonKey(text)).Select`, `Word.Matches`, `ComparisonKey`.

#### [PersonalCategories.MerchantKey](../../src/Finance.Api/Assistant/PersonalCategories.cs#L59)

Mantém só as letras da descrição, em maiúsculas, para que compras no mesmo lugar com números diferentes caiam na mesma regra.

Assinatura: `public static string MerchantKey(string description)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `description.ToUpperInvariant().Where(char.IsLetter).ToArray`, `description.ToUpperInvariant().Where`, `description.ToUpperInvariant`.

#### [PersonalCategories.RuleKey](../../src/Finance.Api/Assistant/PersonalCategories.cs#L67)

Chave da regra por estabelecimento, ou null quando curta demais ou quando o intermediador esconde o vendedor.

Assinatura: `public static string? RuleKey(string description)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `MerchantKey`, `PaymentIntermediaries.HidesTheSeller`.


<a id="arquivo-20"></a>
## ProfileEndpoints.cs

Arquivo: [src/Finance.Api/Assistant/ProfileEndpoints.cs](../../src/Finance.Api/Assistant/ProfileEndpoints.cs)

Consulta e salva o perfil da pessoa autenticada.

### `ProfileEndpoints` — classe

#### [ProfileEndpoints.MapProfile](../../src/Finance.Api/Assistant/ProfileEndpoints.cs#L12)

Registra GET/PUT do perfil da pessoa autenticada.

Assinatura: `public static void MapProfile(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGroup("/api/assistant/profile").RequireAuthorization`, `app.MapGroup`, `group.MapGet`, `group.MapPut`.

#### [ProfileEndpoints.GetProfileAsync](../../src/Finance.Api/Assistant/ProfileEndpoints.cs#L19)

GET do perfil da pessoa autenticada.

Assinatura: `private static async Task<IResult> GetProfileAsync(AssistantDbContext db, ICurrentPerson person)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.People.SingleOrDefaultAsync`, `Results.NotFound`, `Results.Ok`, `ToResponse`.

#### [ProfileEndpoints.SaveProfileAsync](../../src/Finance.Api/Assistant/ProfileEndpoints.cs#L25)

PUT do perfil: valida e salva o nome de exibição.

Assinatura: `private static async Task<IResult> SaveProfileAsync(ProfileInput request, AssistantDbContext db, ICurrentPerson person, HttpContext context)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.People.SingleOrDefaultAsync`, `db.People.Add`, `profile.Rename`, `db.SaveChangesAsync`, `Results.Ok`, `ToResponse`, `AssistantProblems.Error`.

#### [ProfileEndpoints.ToResponse](../../src/Finance.Api/Assistant/ProfileEndpoints.cs#L41)

Converte a pessoa no contrato de resposta do perfil.

Assinatura: `private static object ToResponse(Person profile)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

### `ProfileInput` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ProfileInput(string DisplayName)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-21"></a>
## ReviewEndpoints.cs

Arquivo: [src/Finance.Api/Assistant/ReviewEndpoints.cs](../../src/Finance.Api/Assistant/ReviewEndpoints.cs)

Mapeia consulta e alterações de pendências/movimentações da captura, incluindo ETag e tradução de falhas.

### `ReviewEndpoints` — classe

**Estado interno / constantes:**

- `private const int PageSize = 20;`
- `private const string ReloadAndCheckMessage = "Recarregue o registro e confira os dados antes de tentar novamente.";`
- `private const string PageQueryKey = "page";`
- `private const string AmountField = "amount";`
- `private static readonly HashSet<string> RequestFields = typeof(TransactionInput).GetProperties() .Select(x => x.Name).ToHashSet(StringComparer.Ordinal);`

#### [ReviewEndpoints.MapReview](../../src/Finance.Api/Assistant/ReviewEndpoints.cs#L33)

Registra endpoints de consulta, confirmação, correção, descarte e exclusão da captura.

Assinatura: `public static void MapReview(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGroup("/api/assistant").RequireAuthorization`, `app.MapGroup`, `group.MapGet`, `HandleReviewErrors`, `ListPendingAsync`, `WithVersion`, `service.GetPendingAsync`, `service.GetTransactionAsync`, `group.MapPost`, `service.ConfirmAsync`, `request.ToDomain`, `group.MapPut`, `service.CorrectAsync`, `group.MapDelete` (lista parcial; o link mostra o corpo completo).

#### [ReviewEndpoints.ListPendingAsync](../../src/Finance.Api/Assistant/ReviewEndpoints.cs#L63)

Lista pendências visíveis da pessoa com a política de paginação do serviço.

Assinatura: `private static async Task<IResult> ListPendingAsync(HttpContext context, ReviewService service, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `query.Keys.Any`, `query.TryGetValue`, `AssistantProblems.Error`, `int.TryParse`, `service.ListPendingAsync`, `Results.Ok`.

#### [ReviewEndpoints.WithVersion](../../src/Finance.Api/Assistant/ReviewEndpoints.cs#L77)

Devolve 200 com o ETag da versão do recurso.

Assinatura: `private static IResult WithVersion<T>(HttpContext context, T dto, Func<T, string> version)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `version`, `Results.Ok`.

#### [ReviewEndpoints.HandleReviewErrors](../../src/Finance.Api/Assistant/ReviewEndpoints.cs#L83)

Traduz ReviewException em resposta HTTP: 404 not found, 410 expirada, 428 sem versão, 412 versão antiga, 400 inválida.

Assinatura: `private static async Task<IResult> HandleReviewErrors(HttpContext context, Func<Task<IResult>> action)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `action`, `AssistantProblems.Error`, `RequestField`.

#### [ReviewEndpoints.RequestField](../../src/Finance.Api/Assistant/ReviewEndpoints.cs#L119)

Nome em camelCase do campo da requisição que causou o erro, ou "body".

Assinatura: `private static string RequestField(string? propertyName)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `RequestFields.Contains`, `JsonNamingPolicy.CamelCase.ConvertName`.

### `TransactionInput` — record (contrato de dados)

**Construtor primário / dados posicionais:** `TransactionInput(string Amount, string Currency, string Type, string Date, string Category = PersonalTransaction.UnidentifiedCategory, string? Source = null, string? Description = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [TransactionInput.ToDomain](../../src/Finance.Api/Assistant/ReviewEndpoints.cs#L22)

Reconstitui a movimentação pessoal de domínio a partir do registro SQL.

Assinatura: `public PersonalTransactionData ToDomain()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ArgumentNullException.ThrowIfNull`, `MoneyText.ValidateFormat`, `MoneyText.ParseExactly`, `DateOnly.TryParseExact`, `nameof`.

Rejeições explícitas no corpo: `throw new ArgumentException("Invalid date.", nameof(Date));`.


<a id="arquivo-22"></a>
## SecurityStampValidation.cs

Arquivo: [src/Finance.Api/Assistant/SecurityStampValidation.cs](../../src/Finance.Api/Assistant/SecurityStampValidation.cs)

Obtém a pessoa autenticada a partir das claims e verifica se a sessão continua válida no Identity.

### `SecurityStampValidation` — classe

#### [SecurityStampValidation.ValidateSecurityStampAsync](../../src/Finance.Api/Assistant/SecurityStampValidation.cs#L11)

Confere no Identity se o security stamp da sessão ainda é válido; desafia autenticação quando foi revogada.

Assinatura: `public static async Task ValidateSecurityStampAsync(HttpContext context, RequestDelegate next)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `context.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>`, `signIn.ValidateSecurityStampAsync`, `context.ChallengeAsync`, `next`.


<a id="arquivo-23"></a>
## SourceEndpoints.cs

Arquivo: [src/Finance.Api/Assistant/SourceEndpoints.cs](../../src/Finance.Api/Assistant/SourceEndpoints.cs)

Expõe origens de captura e configuração de instalação/autorização por pessoa.

### `SourceEndpoints` — classe

#### [SourceEndpoints.MapSources](../../src/Finance.Api/Assistant/SourceEndpoints.cs#L12)

Registra consulta de origens e configuração de autorização da instalação.

Assinatura: `public static void MapSources(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGroup("/api/assistant").RequireAuthorization`, `app.MapGroup`, `group.MapGet`, `Results.Ok`, `SourcePackages.ByBank.Select`, `Array.Empty<string>`, `group.MapPut`.

#### [SourceEndpoints.ConfigureInstallationAsync](../../src/Finance.Api/Assistant/SourceEndpoints.cs#L20)

Grava a configuração da instalação (autorização, bancos, permissão); exige perfil salvo e trata ID de instalação de outra pessoa como conflito.

Assinatura: `private static async Task<IResult> ConfigureInstallationAsync(Guid id, InstallationInput request, AssistantDbContext db, ICurrentPerson person, TimeProvider clock, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.People.AnyAsync`, `AssistantProblems.Error`, `db.Installations.IgnoreQueryFilters().SingleOrDefaultAsync`, `db.Installations.IgnoreQueryFilters`, `Results.Conflict`, `db.Installations.Add`, `installation.Configure`, `clock.GetUtcNow`, `db.SaveChangesAsync`, `Results.Ok`, `Results.BadRequest`, `PostgresErrors.IsUniqueViolation`.

### `InstallationInput` — record (contrato de dados)

**Construtor primário / dados posicionais:** `InstallationInput(string[] Sources, bool CaptureEnabled)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-24"></a>
## AccountListResponse.cs

Arquivo: [src/Finance.Api/Contracts/AccountListResponse.cs](../../src/Finance.Api/Contracts/AccountListResponse.cs)

Contrato de listagem paginada das contas fictícias.

### `AccountVerificationResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `AccountVerificationResponse(string Id, bool MatchesSearch)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `AccountListResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `AccountListResponse(string Search, int Page, IReadOnlyList<AccountResponse> Accounts, string? NextPage, AccountVerificationResponse? Verification)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [AccountListResponse.From](../../src/Finance.Api/Contracts/AccountListResponse.cs#L12)

Cria um contrato/registro a partir de outro objeto, sem tornar a representação externa a entidade de negócio.

Assinatura: `public static AccountListResponse From(StoredAccountPage page)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `AccountListQueryReader.Invalid`, `(page.Page + 1).ToString`, `page.Verification.Id.ToString`, `QueryHelpers.AddQueryString`, `page.Accounts.Select(x => AccountResponse.From(x.Id, x.Account)).ToArray`, `page.Accounts.Select`, `AccountResponse.From`, `v.Id.ToString`.

Rejeições explícitas no corpo: `throw AccountListQueryReader.Invalid();`.


<a id="arquivo-25"></a>
## AccountResponse.cs

Arquivo: [src/Finance.Api/Contracts/AccountResponse.cs](../../src/Finance.Api/Contracts/AccountResponse.cs)

Contrato HTTP de conta do laboratório: converte o estado armazenado para a resposta externa.

### `AccountResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `AccountResponse(string Id, string Holder, string Balance, string Currency)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [AccountResponse.From](../../src/Finance.Api/Contracts/AccountResponse.cs#L8)

Cria um contrato/registro a partir de outro objeto, sem tornar a representação externa a entidade de negócio.

Assinatura: `public static AccountResponse From(Guid id, Account account)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `id.ToString`, `account.Balance.ToString`.


<a id="arquivo-26"></a>
## StatementResponse.cs

Arquivo: [src/Finance.Api/Contracts/StatementResponse.cs](../../src/Finance.Api/Contracts/StatementResponse.cs)

Contratos de extrato e movimento do laboratório, com formatação de dinheiro/data.

### `MovementResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `MovementResponse(string Id, string Type, string Amount, string OccurredAt, string ResultingBalance)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `StatementResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `StatementResponse(string AccountId, string Currency, string TrackingStartedAt, bool PartialHistory, string ReferenceBalance, string? PositionId, string PositionBalance, IReadOnlyList<MovementResponse> Movements, string? NextPage)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [StatementResponse.From](../../src/Finance.Api/Contracts/StatementResponse.cs#L9)

Cria um contrato/registro a partir de outro objeto, sem tornar a representação externa a entidade de negócio.

Assinatura: `public static StatementResponse From(StoredStatement e)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `e.AccountId.ToString`, `Timestamp`, `Money`, `.ToString`, `e.Movements.Select(x => new MovementResponse(x.Id.ToString("D"), x.Movement.Type == MovementType.Deposit ? "deposit" : "withdrawal", Money(x.Movement.Amount), Timestamp(x.Movement.OccurredAt), Money(x.Movement.ResultingBalance))).ToArray`, `e.Movements.Select`, `x.Id.ToString`.

#### [StatementResponse.Money](../../src/Finance.Api/Contracts/StatementResponse.cs#L16)

Formata valor monetário no formato do contrato de extrato.

Assinatura: `private static string Money(decimal value)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `value.ToString`.

#### [StatementResponse.Timestamp](../../src/Finance.Api/Contracts/StatementResponse.cs#L17)

Formata data no formato do contrato de extrato.

Assinatura: `private static string Timestamp(DateTimeOffset value)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `value.ToUniversalTime().ToString`, `value.ToUniversalTime`.


<a id="arquivo-27"></a>
## AccountEndpoints.cs

Arquivo: [src/Finance.Api/Endpoints/AccountEndpoints.cs](../../src/Finance.Api/Endpoints/AccountEndpoints.cs)

Rotas do laboratório para criar/consultar conta e depositar/sacar; não movimentam bancos reais.

### `AccountEndpoints` — classe

#### [AccountEndpoints.MapAccounts](../../src/Finance.Api/Endpoints/AccountEndpoints.cs#L12)

Registra criar/consultar/depositar/sacar no modo laboratório.

Assinatura: `public static void MapAccounts(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapPost`, `Execute`, `RequestReader.ReadField`, `accounts.CreateAsync`, `Results.Created`, `LabProblems.InvalidHolder`, `app.MapGet`, `accounts.FindAsync`, `RequestReader.ReadId`, `LabProblems.NotFound`, `Results.Ok`, `MapMovement`.

#### [AccountEndpoints.MapMovement](../../src/Finance.Api/Endpoints/AccountEndpoints.cs#L38)

Registra uma rota de movimento (depósito ou saque) para o MovementType informado; substitui o antigo argumento bool.

Assinatura: `private static void MapMovement(IEndpointRouteBuilder app, string route, MovementType type)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapPost`, `Execute`, `RequestReader.ReadField`, `MoneyText.ValidateFormat`, `RequestReader.ReadId`, `ExecuteMovement`, `accounts.ApplyMovementAsync`.

#### [AccountEndpoints.ExecuteMovement](../../src/Finance.Api/Endpoints/AccountEndpoints.cs#L47)

Lê e valida a operação monetária recebida e chama o serviço do laboratório.

Assinatura: `private static async Task<IResult> ExecuteMovement(Func<Task<AccountResponse?>> movement)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `movement`, `LabProblems.NotFound`, `Results.Ok`, `LabProblems.Create`.

#### [AccountEndpoints.Execute](../../src/Finance.Api/Endpoints/AccountEndpoints.cs#L76)

Executa a operação do componente, controlando recursos e/ou convertendo exceções conforme as chamadas e cláusulas do método.

Assinatura: `private static async Task<IResult> Execute(Func<Task<IResult>> operation)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `operation`, `error.ToResult`.


<a id="arquivo-28"></a>
## AccountListEndpoints.cs

Arquivo: [src/Finance.Api/Endpoints/AccountListEndpoints.cs](../../src/Finance.Api/Endpoints/AccountListEndpoints.cs)

Rota de pesquisa/listagem das contas fictícias.

### `AccountListEndpoints` — classe

#### [AccountListEndpoints.MapAccountList](../../src/Finance.Api/Endpoints/AccountListEndpoints.cs#L10)

Registra busca e paginação de contas fictícias.

Assinatura: `public static void MapAccountList(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGet`, `AccountListQueryReader.Read`, `listing.FindAsync`, `Results.Ok`, `AccountListResponse.From`, `e.ToResult`.


<a id="arquivo-29"></a>
## StatementEndpoints.cs

Arquivo: [src/Finance.Api/Endpoints/StatementEndpoints.cs](../../src/Finance.Api/Endpoints/StatementEndpoints.cs)

Rota de consulta do extrato do laboratório, com validação e continuação.

### `StatementEndpoints` — classe

#### [StatementEndpoints.MapStatements](../../src/Finance.Api/Endpoints/StatementEndpoints.cs#L9)

Registra consulta do extrato fictício.

Assinatura: `public static void MapStatements(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGet`, `RequestReader.ReadId`, `StatementQueryReader.Read`, `statements.FindAsync`, `LabProblems.NotFound`, `Results.Ok`, `StatementResponse.From`, `error.ToResult`, `LabProblems.Create`.


<a id="arquivo-30"></a>
## LabProblems.cs

Arquivo: [src/Finance.Api/Errors/LabProblems.cs](../../src/Finance.Api/Errors/LabProblems.cs)

Erros padronizados do laboratório e exceção de requisição inválida.

### `LabProblems` — classe

#### [LabProblems.Create](../../src/Finance.Api/Errors/LabProblems.cs#L5)

Monta o objeto de erro HTTP com o status e detalhes permitidos.

Assinatura: `public static IResult Create(int status, string code, string title, string detail)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Results.Problem`.

#### [LabProblems.PersistenceUnavailable](../../src/Finance.Api/Errors/LabProblems.cs#L9)

Retorna erro controlado de dependência SQL indisponível.

Assinatura: `public static IResult PersistenceUnavailable()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Create`.

#### [LabProblems.PersistentConcurrency](../../src/Finance.Api/Errors/LabProblems.cs#L12)

Retorna erro de operação que não venceu conflitos concorrentes.

Assinatura: `public static IResult PersistentConcurrency()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Create`.

#### [LabProblems.Internal](../../src/Finance.Api/Errors/LabProblems.cs#L15)

Produz resposta genérica de falha interna sem expor detalhes do servidor.

Assinatura: `public static IResult Internal()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Create`.

#### [LabProblems.NotFound](../../src/Finance.Api/Errors/LabProblems.cs#L18)

Atalho para a resposta 404 padronizada com a mensagem informada.

Assinatura: `public static IResult NotFound()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Create`.

#### [LabProblems.InvalidHolder](../../src/Finance.Api/Errors/LabProblems.cs#L21)

Retorna erro para titular que viola o contrato.

Assinatura: `public static IResult InvalidHolder()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Create`.

#### [LabProblems.InvalidInput](../../src/Finance.Api/Errors/LabProblems.cs#L24)

Traduz uma falha de entrada para resposta HTTP.

Assinatura: `public static InvalidRequestException InvalidInput(string code, string detail, int status = 400)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

### `InvalidRequestException` — classe

Herda/implementa: `: Exception(detail)`.

**Construtor primário / dados posicionais:** `InvalidRequestException(int status, string code, string detail)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [InvalidRequestException.ToResult](../../src/Finance.Api/Errors/LabProblems.cs#L32)

Obtém o resultado HTTP associado à exceção de requisição inválida.

Assinatura: `public IResult ToResult()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `LabProblems.Create`.


<a id="arquivo-31"></a>
## Program.cs

Arquivo: [src/Finance.Api/Program.cs](../../src/Finance.Api/Program.cs)

Ponto de entrada da API: lê configuração, registra dependências, monta middleware, registra rotas e inicia o servidor. O corpo está em instruções de nível superior.

### `Program` — classe

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-32"></a>
## AssemblyInfo.cs

Arquivo: [src/Finance.Api/Properties/AssemblyInfo.cs](../../src/Finance.Api/Properties/AssemblyInfo.cs)

Atributos do assembly; não contém uma classe de negócio nem um fluxo executável próprio.

Este arquivo contém atributos ou código sem declaração própria de tipo.


<a id="arquivo-33"></a>
## AccountListQueryReader.cs

Arquivo: [src/Finance.Api/Serialization/AccountListQueryReader.cs](../../src/Finance.Api/Serialization/AccountListQueryReader.cs)

Lê/valida busca, paginação e verificação de ID da listagem de contas.

### `AccountListQueryReader` — classe

#### [AccountListQueryReader.Read](../../src/Finance.Api/Serialization/AccountListQueryReader.cs#L9)

Lê e interpreta os dados do contrato/componente; parâmetros e chamadas abaixo mostram a fonte exata.

Assinatura: `public static AccountQuery Read(IQueryCollection query)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Invalid`, `query["search"].ToString().Trim`, `query["search"].ToString`, `search.Contains`, `query.ContainsKey`, `query["page"].ToString`, `text.Any`, `int.TryParse`, `query["verifyId"].ToString`, `Guid.TryParseExact`.

Rejeições explícitas no corpo: `throw Invalid();`; `throw Invalid();`; `throw Invalid();`; `throw Invalid();`.

#### [AccountListQueryReader.Invalid](../../src/Finance.Api/Serialization/AccountListQueryReader.cs#L36)

Constrói a falha de parâmetros inválidos da listagem.

Assinatura: `internal static InvalidRequestException Invalid()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `LabProblems.InvalidInput`.


<a id="arquivo-34"></a>
## MoneyText.cs

Arquivo: [src/Finance.Api/Serialization/MoneyText.cs](../../src/Finance.Api/Serialization/MoneyText.cs)

Interpreta valores monetários textuais sem arredondamento silencioso no contrato do laboratório.

### `MoneyText` — classe

#### [MoneyText.ValidateFormat](../../src/Finance.Api/Serialization/MoneyText.cs#L9)

Valida a sintaxe textual do dinheiro antes da conversão numérica.

Assinatura: `public static void ValidateFormat(string text)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Regex.IsMatch`, `LabProblems.InvalidInput`.

Rejeições explícitas no corpo: `throw LabProblems.InvalidInput("invalid_amount", "Informe o valor como texto decimal, com ponto e sem separador de milhar.");`.

#### [MoneyText.ParseExactly](../../src/Finance.Api/Serialization/MoneyText.cs#L16)

Converte o texto em decimal somente se o valor puder ser representado exatamente.

Assinatura: `public static decimal ParseExactly(string text)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `decimal.TryParse`, `Normalize`, `amount.ToString`, `LabProblems.InvalidInput`.

Rejeições explícitas no corpo: `throw LabProblems.InvalidInput("invalid_amount", "O valor informado não pode ser representado exatamente.");`.

#### [MoneyText.Normalize](../../src/Finance.Api/Serialization/MoneyText.cs#L27)

Remove espaços/normaliza representação e aplica os limites definidos no componente.

Assinatura: `private static string Normalize(string text)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `text.StartsWith`, `(negative ? text[1..] : text).Split`, `parts[0].TrimStart`, `parts[1].TrimEnd`.


<a id="arquivo-35"></a>
## RequestReader.cs

Arquivo: [src/Finance.Api/Serialization/RequestReader.cs](../../src/Finance.Api/Serialization/RequestReader.cs)

Valida o corpo JSON e os identificadores aceitos pelas rotas do laboratório.

### `RequestReader` — classe

#### [RequestReader.ReadField](../../src/Finance.Api/Serialization/RequestReader.cs#L9)

Lê o campo permitido do JSON e rejeita estruturas/formatos inválidos.

Assinatura: `public static async Task<string> ReadField(HttpRequest request, string field)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `MediaTypeHeaderValue.TryParse`, `string.Equals`, `media.Parameters.Any`, `.Trim`, `LabProblems.InvalidInput`, `JsonDocument.ParseAsync`, `document.RootElement.EnumerateObject().ToArray`, `document.RootElement.EnumerateObject`, `properties.Any`, `document.RootElement.TryGetProperty`, `value.GetString`.

Rejeições explícitas no corpo: `throw LabProblems.InvalidInput("invalid_content_type", "Use application/json com codificação UTF-8.", 415);`; `throw LabProblems.InvalidInput("invalid_request", "O corpo deve conter um objeto JSON válido.");`; `throw LabProblems.InvalidInput("invalid_request", "O corpo deve ser um objeto JSON.");`; `throw LabProblems.InvalidInput("invalid_request", "Há campos desconhecidos ou repetidos na solicitação.");`; `throw LabProblems.InvalidInput(field == "holder" ? "invalid_holder" : "invalid_amount", $"O campo {field} é obrigatório e deve ser texto.");`.

#### [RequestReader.ReadId](../../src/Finance.Api/Serialization/RequestReader.cs#L44)

Valida e converte o identificador da rota.

Assinatura: `public static Guid ReadId(string id)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Guid.TryParseExact`, `LabProblems.InvalidInput`.

Rejeições explícitas no corpo: `throw LabProblems.InvalidInput("invalid_id", "Use um identificador de conta válido com hífens.");`.


<a id="arquivo-36"></a>
## StatementQueryReader.cs

Arquivo: [src/Finance.Api/Serialization/StatementQueryReader.cs](../../src/Finance.Api/Serialization/StatementQueryReader.cs)

Lê e valida os parâmetros da consulta de extrato do laboratório.

### `StatementQueryReader` — classe

#### [StatementQueryReader.Read](../../src/Finance.Api/Serialization/StatementQueryReader.cs#L6)

Lê e interpreta os dados do contrato/componente; parâmetros e chamadas abaixo mostram a fonte exata.

Assinatura: `public static StatementContinuation? Read(IQueryCollection query)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `query.Keys.Any`, `query.TryGetValue`, `Guid.TryParseExact`, `LabProblems.InvalidInput`.

Rejeições explícitas no corpo: `throw LabProblems.InvalidInput("invalid_statement_parameter", "Informe position e before válidos, juntos e sem parâmetros adicionais.");`.


<a id="arquivo-37"></a>
## AccountService.cs

Arquivo: [src/Finance.Api/Services/AccountService.cs](../../src/Finance.Api/Services/AccountService.cs)

Fachada da API que encaminha operações do laboratório para persistência.

### `AccountService` — classe

**Construtor primário / dados posicionais:** `AccountService(AccountsSqlServer accounts)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [AccountService.CreateAsync](../../src/Finance.Api/Services/AccountService.cs#L9)

Cria uma conta fictícia e persiste seu estado inicial.

Assinatura: `public async Task<AccountResponse> CreateAsync(string holder, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `accounts.CreateAsync`, `AccountResponse.From`.

#### [AccountService.FindAsync](../../src/Finance.Api/Services/AccountService.cs#L14)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public async Task<AccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `accounts.FindAsync`, `AccountResponse.From`.

#### [AccountService.ApplyMovementAsync](../../src/Finance.Api/Services/AccountService.cs#L19)

Executa depósito/saque fictício preservando saldo e histórico conforme concorrência e validação.

Assinatura: `public async Task<AccountResponse?> ApplyMovementAsync(Guid id, MovementType type, string amount, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `accounts.ApplyMovementAsync`, `MoneyText.ParseExactly`, `AccountResponse.From`.

