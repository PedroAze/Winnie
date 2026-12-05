# Catálogo: Finance.Api

Revisão do código: 05/12/2026. [Índice](README.md) · [Guia explicado](../entenda-o-winnie.md).

Cada entrada aponta ao arquivo original. Assinaturas, membros e chamadas foram extraídos da sintaxe C# (Roslyn); as explicações descrevem o papel dos componentes. Chamadas listadas não representam necessariamente ordem de execução: podem estar em ramos, lambdas ou condições. `public` é acesso externo; `private` restringe ao tipo; `protected` permite classes derivadas.

- [Assistente/AutorizacaoPessoal.cs](#arquivo-1)
- [Assistente/BrasilApiCnpjClient.cs](#arquivo-2)
- [Assistente/CategoriasPessoais.cs](#arquivo-3)
- [Assistente/ClassificadorCategorias.cs](#arquivo-4)
- [Assistente/ConfiguracaoAssistente.cs](#arquivo-5)
- [Assistente/EnriquecimentoCnpjService.cs](#arquivo-6)
- [Assistente/IdentidadeEndpoints.cs](#arquivo-7)
- [Assistente/ObservacoesEndpoints.cs](#arquivo-8)
- [Assistente/OrigensEndpoints.cs](#arquivo-9)
- [Assistente/PerfilEndpoints.cs](#arquivo-10)
- [Assistente/PluggyEndpoints.Categorias.cs](#arquivo-11)
- [Assistente/PluggyEndpoints.Conexoes.cs](#arquivo-12)
- [Assistente/PluggyEndpoints.cs](#arquivo-13)
- [Assistente/PluggyEndpoints.Historico.cs](#arquivo-14)
- [Assistente/PluggyEndpoints.Sincronizacao.cs](#arquivo-15)
- [Assistente/ProblemasAssistente.cs](#arquivo-16)
- [Assistente/PropriedadeOpenFinanceFilter.cs](#arquivo-17)
- [Assistente/ProtecaoAssistente.cs](#arquivo-18)
- [Assistente/RevisaoEndpoints.cs](#arquivo-19)
- [Contracts/ContaResponse.cs](#arquivo-20)
- [Contracts/ExtratoResponse.cs](#arquivo-21)
- [Contracts/ListagemContasResponse.cs](#arquivo-22)
- [Endpoints/ContasEndpoints.cs](#arquivo-23)
- [Endpoints/ExtratosEndpoints.cs](#arquivo-24)
- [Endpoints/ListagemContasEndpoints.cs](#arquivo-25)
- [Errors/ProblemasHttp.cs](#arquivo-26)
- [Program.cs](#arquivo-27)
- [Properties/AssemblyInfo.cs](#arquivo-28)
- [Serialization/LeitorExtrato.cs](#arquivo-29)
- [Serialization/LeitorListagemContas.cs](#arquivo-30)
- [Serialization/LeitorRequisicao.cs](#arquivo-31)
- [Serialization/ValorMonetarioTexto.cs](#arquivo-32)
- [Services/ContasService.cs](#arquivo-33)

<a id="arquivo-1"></a>
## AutorizacaoPessoal.cs

Arquivo: [src/Finance.Api/Assistente/AutorizacaoPessoal.cs](../../src/Finance.Api/Assistente/AutorizacaoPessoal.cs)

Obtém a pessoa autenticada a partir das claims e verifica se a sessão continua válida no Identity.

### `PessoaAtual` — classe

Herda/implementa: `: IPessoaAtual`.

**Construtor primário / dados posicionais:** `PessoaAtual(IHttpContextAccessor accessor)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Api/Assistente/AutorizacaoPessoal.cs#L9) | `public Guid Id => Guid.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `AutorizacaoPessoal` — classe

#### [AutorizacaoPessoal.ValidarStamp](../../src/Finance.Api/Assistente/AutorizacaoPessoal.cs#L14)

Confere no Identity se o security stamp da sessão ainda é válido; desafia autenticação quando foi revogada.

Assinatura: `public static async Task ValidarStamp(HttpContext context, RequestDelegate next)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `context.RequestServices.GetRequiredService<SignInManager<UsuarioIdentity>>`, `signIn.ValidateSecurityStampAsync`, `context.ChallengeAsync`, `next`.


<a id="arquivo-2"></a>
## BrasilApiCnpjClient.cs

Arquivo: [src/Finance.Api/Assistente/BrasilApiCnpjClient.cs](../../src/Finance.Api/Assistente/BrasilApiCnpjClient.cs)

Consulta pública de CNPJ na BrasilAPI. Devolve DadosPublicosCnpj ou null (não encontrado/indisponível) sem derrubar a requisição.

### `IConsultaCnpj` — interface (contrato de implementação)

#### [IConsultaCnpj.ConsultarAsync](../../src/Finance.Api/Assistente/BrasilApiCnpjClient.cs#L9)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `Task<DadosPublicosCnpj?> ConsultarAsync(string cnpj, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

### `DadosPublicosCnpj` — record (contrato de dados)

**Construtor primário / dados posicionais:** `DadosPublicosCnpj(string Cnpj, string? NomeFantasia, string? RazaoSocial, int? Cnae, string? Atividade)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `BrasilApiCnpjClient` — classe

Herda/implementa: `: IConsultaCnpj`.

**Construtor primário / dados posicionais:** `BrasilApiCnpjClient(HttpClient httpClient, ILogger<BrasilApiCnpjClient> logger)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [BrasilApiCnpjClient.ConsultarAsync](../../src/Finance.Api/Assistente/BrasilApiCnpjClient.cs#L17)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public async Task<DadosPublicosCnpj?> ConsultarAsync(string cnpj, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `httpClient.GetAsync`, `response.Content.ReadFromJsonAsync<RespostaBrasilApi>`, `logger.LogWarning`.

Rejeições explícitas no corpo: `throw new HttpRequestException("Consulta pública de CNPJ indisponível.");`.

### `RespostaBrasilApi` — record (contrato de dados)

**Construtor primário / dados posicionais:** `RespostaBrasilApi( [property: JsonPropertyName("nome_fantasia")] string? NomeFantasia, [property: JsonPropertyName("razao_social")] string? RazaoSocial, [property: JsonPropertyName("cnae_fiscal")] int? CnaeFiscal, [property: JsonPropertyName("cnae_fiscal_descricao")] string? CnaeFiscalDescricao)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-3"></a>
## CategoriasPessoais.cs

Arquivo: [src/Finance.Api/Assistente/CategoriasPessoais.cs](../../src/Finance.Api/Assistente/CategoriasPessoais.cs)

Lista fechada de categorias pessoais e normalizações: grafia canônica, comparação sem acento e chave de estabelecimento (só letras, maiúsculas).

### `CategoriasPessoais` — classe

**Estado interno / constantes:**

- `private static readonly string[] Iniciais = [ "Alimentação", "Moradia", "Transporte", "Saúde", "Educação", "Lazer", "Assinaturas", "Salário", "Transferência", "Investimentos", "Outros" ];`

#### [CategoriasPessoais.Canonica](../../src/Finance.Api/Assistente/CategoriasPessoais.cs#L21)

Devolve a grafia oficial da categoria ("saude" → "Saúde") ou null se ela não pertence à lista.

Assinatura: `public static string? Canonica(string? categoria)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `ChaveDeComparacao`, `Iniciais.FirstOrDefault`.

#### [CategoriasPessoais.ChaveDeComparacao](../../src/Finance.Api/Assistente/CategoriasPessoais.cs#L29)

Remove acentos e passa para minúsculas, para comparar categorias digitadas de formas diferentes.

Assinatura: `public static string ChaveDeComparacao(string valor)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `valor.Trim().Normalize(NormalizationForm.FormD) .Where(caractere => CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark) .ToArray`, `valor.Trim().Normalize(NormalizationForm.FormD) .Where`, `valor.Trim().Normalize`, `valor.Trim`, `CharUnicodeInfo.GetUnicodeCategory`, `semAcentos.ToLowerInvariant`.

#### [CategoriasPessoais.ChaveEstabelecimento](../../src/Finance.Api/Assistente/CategoriasPessoais.cs#L41)

Mantém só as letras da descrição, em maiúsculas, para que compras no mesmo lugar com números diferentes caiam na mesma regra.

Assinatura: `public static string ChaveEstabelecimento(string descricao)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `descricao.ToUpperInvariant().Where(char.IsLetter).ToArray`, `descricao.ToUpperInvariant().Where`, `descricao.ToUpperInvariant`.


<a id="arquivo-4"></a>
## ClassificadorCategorias.cs

Arquivo: [src/Finance.Api/Assistente/ClassificadorCategorias.cs](../../src/Finance.Api/Assistente/ClassificadorCategorias.cs)

Sugestão local de categoria por palavras-chave na descrição. Conservadora: nunca sobrescreve categoria escolhida pela pessoa.

### `ClassificadorCategorias` — classe

**Estado interno / constantes:**

- `private static readonly Regra[] Regras = [ new("Alimentação", ["ifood", "uber eats", "rappi", "mercado", "supermerc*", "restaurante*", "lanch*", "padaria", "acougue"]), new("Transporte", ["uber",…`
- `private static readonly Regex Palavra = new(@"[\p{L}\p{N}]+", RegexOptions.Compiled);`

#### [ClassificadorCategorias.Sugerir](../../src/Finance.Api/Assistente/ClassificadorCategorias.cs#L34)

Quebra a descrição em palavras e devolve a categoria da primeira regra cujo termo casa por palavra inteira (ou radical com *); transferências viram Transferência.

Assinatura: `public static string? Sugerir(string descricao, decimal valor, string? tipo)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.Equals`, `Palavras`, `Regras .Where(regra => !regra.SomenteEntradas \|\| valor > 0m) .FirstOrDefault`, `Regras .Where`, `regra.Termos.Any`, `ContemTermo`.

#### [ClassificadorCategorias.Palavras](../../src/Finance.Api/Assistente/ClassificadorCategorias.cs#L49)

Separa a descrição normalizada (sem acento, minúscula) em sequências de letras ou dígitos.

Assinatura: `private static string[] Palavras(string texto)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Palavra.Matches(CategoriasPessoais.ChaveDeComparacao(texto)).Select(m => m.Value).ToArray`, `Palavra.Matches(CategoriasPessoais.ChaveDeComparacao(texto)).Select`, `Palavra.Matches`, `CategoriasPessoais.ChaveDeComparacao`.

#### [ClassificadorCategorias.ContemTermo](../../src/Finance.Api/Assistente/ClassificadorCategorias.cs#L53)

Verifica se as palavras do termo aparecem em sequência na descrição.

Assinatura: `private static bool ContemTermo(string[] palavras, string termo)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `termo.Split`, `CasaPalavra`.

#### [ClassificadorCategorias.CasaPalavra](../../src/Finance.Api/Assistente/ClassificadorCategorias.cs#L66)

Compara uma palavra com uma parte do termo: igualdade exata, ou prefixo quando a parte termina em *.

Assinatura: `private static bool CasaPalavra(string palavra, string parte)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `parte.EndsWith`, `palavra.StartsWith`.

### `Regra` — record (contrato de dados)

**Construtor primário / dados posicionais:** `Regra(string Categoria, string[] Termos, bool SomenteEntradas = false)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-5"></a>
## ConfiguracaoAssistente.cs

Arquivo: [src/Finance.Api/Assistente/ConfiguracaoAssistente.cs](../../src/Finance.Api/Assistente/ConfiguracaoAssistente.cs)

Seleciona modo Laboratorio/Assistente e valida a configuração da conexão pessoal.

### `ConfiguracaoAssistente` — classe

#### [ConfiguracaoAssistente.SelecionarModo](../../src/Finance.Api/Assistente/ConfiguracaoAssistente.cs#L7)

Interpreta ModoAplicacao e rejeita valores desconhecidos.

Assinatura: `public static bool SelecionarModo(IConfiguration configuration)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `.Trim`.

#### [ConfiguracaoAssistente.ValidarConexao](../../src/Finance.Api/Assistente/ConfiguracaoAssistente.cs#L18)

Valida servidor/catálogo pessoal antes de iniciar o modo Assistente.

Assinatura: `public static PersistenciaAssistente ValidarConexao(IConfiguration configuration)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ConfiguracaoPersistenciaAssistente.Criar`, `string.Equals`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("O assistente exige catalogo separado do laboratorio.");`.


<a id="arquivo-6"></a>
## EnriquecimentoCnpjService.cs

Arquivo: [src/Finance.Api/Assistente/EnriquecimentoCnpjService.cs](../../src/Finance.Api/Assistente/EnriquecimentoCnpjService.cs)

Extrai um CNPJ válido da descrição, usa o cache em EstabelecimentosCnpj e só consulta a BrasilAPI quando ainda não há registro.

### `EnriquecimentoCnpjService` — classe

**Construtor primário / dados posicionais:** `EnriquecimentoCnpjService(AssistenteDbContext db, IConsultaCnpj consulta, TimeProvider relogio)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [EnriquecimentoCnpjService.ConsultarAsync](../../src/Finance.Api/Assistente/EnriquecimentoCnpjService.cs#L9)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public async Task<EstabelecimentoCnpj?> ConsultarAsync(string descricao, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Cnpj.ExtrairValido`, `db.EstabelecimentosCnpj.FindAsync`, `consulta.ConsultarAsync`, `relogio.GetUtcNow`, `db.EstabelecimentosCnpj.Add`, `db.SaveChangesAsync`.


<a id="arquivo-7"></a>
## IdentidadeEndpoints.cs

Arquivo: [src/Finance.Api/Assistente/IdentidadeEndpoints.cs](../../src/Finance.Api/Assistente/IdentidadeEndpoints.cs)

Registra Identity, contexto pessoal e serviços relacionados; mapeia endpoints de cadastro/acesso e logout.

### `IdentidadeEndpoints` — classe

#### [IdentidadeEndpoints.Registrar](../../src/Finance.Api/Assistente/IdentidadeEndpoints.cs#L14)

Registra serviços/configuração no contêiner; a responsabilidade concreta está no nome da classe e chamadas abaixo.

Assinatura: `public static void Registrar(WebApplicationBuilder builder, PersistenciaAssistente persistencia)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `builder.Services.AddHttpContextAccessor`, `builder.Services.AddScoped<IPessoaAtual, PessoaAtual>`, `builder.Services.AddDbContext<AssistenteDbContext>`, `builder.Services.AddIdentityApiEndpoints<UsuarioIdentity>(options => { options.User.RequireUniqueEmail = true; options.SignIn.RequireConfirmedEmail = true; options.Lockout.MaxFailedAccessAttempts = 5; options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); }).AddEntityFrameworkStores<AssistenteDbContext>`, `builder.Services.AddIdentityApiEndpoints<UsuarioIdentity>`, `TimeSpan.FromMinutes`, `builder.Services.Configure<AuthenticationOptions>`, `builder.Services.AddOptions<BearerTokenOptions>(IdentityConstants.BearerScheme).Configure<TimeProvider>`, `builder.Services.AddOptions<BearerTokenOptions>`, `TimeSpan.FromDays`, `builder.Services.AddAuthorization`, `new AuthorizationPolicyBuilder(IdentityConstants.BearerScheme).RequireAuthenticatedUser().Build`, `new AuthorizationPolicyBuilder(IdentityConstants.BearerScheme).RequireAuthenticatedUser`, `builder.Services.AddTransient<IEmailSender<UsuarioIdentity>, EmailSender>` (lista parcial; o link mostra o corpo completo).

#### [IdentidadeEndpoints.MapearIdentidade](../../src/Finance.Api/Assistente/IdentidadeEndpoints.cs#L52)

Registra endpoints de autenticação do Identity e operações complementares, incluindo logout.

Assinatura: `public static void MapearIdentidade(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGroup("/api/assistente/auth").RequireRateLimiting`, `app.MapGroup`, `auth.AddEndpointFilter`, `context.HttpContext.GetEndpoint`, `.EndsWith`, `bool.TryParse`, `Results.BadRequest`, `next`, `Results.Problem`, `auth.MapIdentityApi<UsuarioIdentity>`, `auth.MapPost("/logout", async (HttpContext context, UserManager<UsuarioIdentity> users) => { var user = await users.GetUserAsync(context.User); if (user is null) return Results.Unauthorized(); var result = await users.UpdateSecurityStampAsync(user); return result.Succeeded ? Results.NoContent() : ProblemasAssistente.Interno(context); }).RequireAuthorization`, `auth.MapPost`, `users.GetUserAsync`, `Results.Unauthorized` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-8"></a>
## ObservacoesEndpoints.cs

Arquivo: [src/Finance.Api/Assistente/ObservacoesEndpoints.cs](../../src/Finance.Api/Assistente/ObservacoesEndpoints.cs)

Recebe envelopes da captura autenticada e traduz o resultado de importação para HTTP.

### `ObservacoesEndpoints` — classe

**Estado interno / constantes:**

- `private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };`

#### [ObservacoesEndpoints.MapearObservacoes](../../src/Finance.Api/Assistente/ObservacoesEndpoints.cs#L8)

Registra o endpoint que importa envelopes de observação.

Assinatura: `public static void MapearObservacoes(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapPost("/api/assistente/observacoes", async (HttpContext context, ImportacaoService service, CancellationToken ct) => { try { if (context.Request.ContentLength > 32768) throw new ImportacaoException(413); using var body = new MemoryStream(); var buffer = new byte[4096]; int read; while ((read = await context.Request.Body.ReadAsync(buffer, ct)) > 0) { if (body.Length + read > 32768) throw new ImportacaoException(413); body.Write(buffer, 0, read); } var envelope = JsonSerializer.Deserialize<EnvelopeObservacao>(body.ToArray(), Json) ?? throw new ImportacaoException(400); var result = await service.Importar(envelope, ct); return Results.Json(new { result.EventoId, result.ObservacaoId, result.Estado }, statusCode: result.Nova ? 201 : 200); } catch (JsonException) { return ProblemasAssistente.Erro(context, 400, "entrada_invalida", "Envelope invalido."); } catch (ImportacaoException ex) { return ProblemasAssistente.Erro(context, ex.Status, "importacao_rejeitada", "Confira autorizacao, origem e dados da observacao."); } }).RequireAuthorization`, `app.MapPost`, `context.Request.Body.ReadAsync`, `body.Write`, `JsonSerializer.Deserialize<EnvelopeObservacao>`, `body.ToArray`, `service.Importar`, `Results.Json`, `ProblemasAssistente.Erro`.

Rejeições explícitas no corpo: `throw new ImportacaoException(413);`; `throw new ImportacaoException(413);`.


<a id="arquivo-9"></a>
## OrigensEndpoints.cs

Arquivo: [src/Finance.Api/Assistente/OrigensEndpoints.cs](../../src/Finance.Api/Assistente/OrigensEndpoints.cs)

Expõe origens de captura e configuração de instalação/autorização por pessoa.

### `OrigensEndpoints` — classe

#### [OrigensEndpoints.MapearOrigens](../../src/Finance.Api/Assistente/OrigensEndpoints.cs#L8)

Registra consulta de origens e configuração de autorização da instalação.

Assinatura: `public static void MapearOrigens(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGroup("/api/assistente").RequireAuthorization`, `app.MapGroup`, `group.MapGet`, `Results.Ok`, `CatalogoOrigens.Pacotes.Select`, `Array.Empty<string>`, `group.MapPut`, `db.Pessoas.AnyAsync`, `ProblemasAssistente.Erro`, `db.Instalacoes.IgnoreQueryFilters().SingleOrDefaultAsync`, `db.Instalacoes.IgnoreQueryFilters`, `Results.Conflict`, `db.Instalacoes.Add`, `instalada.Configurar` (lista parcial; o link mostra o corpo completo).

### `EntradaInstalacao` — record (contrato de dados)

**Construtor primário / dados posicionais:** `EntradaInstalacao(string[] Origens, bool CapturaAtiva)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-10"></a>
## PerfilEndpoints.cs

Arquivo: [src/Finance.Api/Assistente/PerfilEndpoints.cs](../../src/Finance.Api/Assistente/PerfilEndpoints.cs)

Consulta e salva o perfil da pessoa autenticada.

### `PerfilEndpoints` — classe

#### [PerfilEndpoints.MapearPerfil](../../src/Finance.Api/Assistente/PerfilEndpoints.cs#L9)

Registra GET/PUT do perfil da pessoa autenticada.

Assinatura: `public static void MapearPerfil(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGroup("/api/assistente/perfil").RequireAuthorization`, `app.MapGroup`, `group.MapGet`, `db.Pessoas.SingleOrDefaultAsync`, `Results.NotFound`, `Results.Ok`, `group.MapPut`, `db.Pessoas.Add`, `perfil.AlterarNome`, `db.SaveChangesAsync`, `ProblemasAssistente.Erro`.

### `EntradaPerfil` — record (contrato de dados)

**Construtor primário / dados posicionais:** `EntradaPerfil(string NomeExibicao)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-11"></a>
## PluggyEndpoints.Categorias.cs

Arquivo: [src/Finance.Api/Assistente/PluggyEndpoints.Categorias.cs](../../src/Finance.Api/Assistente/PluggyEndpoints.Categorias.cs)

Parte de PluggyEndpoints: sugestão automática de categorias, enriquecimento por CNPJ e CRUD/reaplicação das regras por estabelecimento.

### `PluggyEndpoints` — classe

#### [PluggyEndpoints.MapearCategorias](../../src/Finance.Api/Assistente/PluggyEndpoints.Categorias.cs#L8)

Registra as rotas de sugestão de categorias, enriquecimento CNPJ e regras por estabelecimento.

Assinatura: `private static void MapearCategorias(RouteGroupBuilder grupo)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `grupo.MapPost`, `grupo.MapGet`, `grupo.MapDelete`.

#### [PluggyEndpoints.SugerirCategoriasAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Categorias.cs#L18)

POST /historico/categorias/sugerir: aplica o classificador às transações sem categoria e informa quantas foram classificadas.

Assinatura: `private static async Task<IResult> SugerirCategoriasAsync( AssistenteDbContext db, IPessoaAtual pessoa, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `NaoAutenticado`, `db.TransacoesOpenFinance .Where(x => x.PessoaId == pessoa.Id && x.CategoriaPessoal == null) .ToListAsync`, `db.TransacoesOpenFinance .Where`, `ClassificadorCategorias.Sugerir`, `transacao.SugerirCategoria`, `db.SaveChangesAsync`, `Results.Ok`.

#### [PluggyEndpoints.EnriquecerEstabelecimentosAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Categorias.cs#L37)

POST /historico/estabelecimentos/enriquecer: consulta CNPJs encontrados nas descrições (com cache) e informa quantos foram enriquecidos.

Assinatura: `private static async Task<IResult> EnriquecerEstabelecimentosAsync( AssistenteDbContext db, IPessoaAtual pessoa, EnriquecimentoCnpjService enriquecimento, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `NaoAutenticado`, `db.TransacoesOpenFinance .Where(x => x.PessoaId == pessoa.Id) .Select(x => x.Descricao) .Distinct() .ToListAsync`, `db.TransacoesOpenFinance .Where(x => x.PessoaId == pessoa.Id) .Select(x => x.Descricao) .Distinct`, `db.TransacoesOpenFinance .Where(x => x.PessoaId == pessoa.Id) .Select`, `db.TransacoesOpenFinance .Where`, `enriquecimento.ConsultarAsync`, `Results.Ok`.

#### [PluggyEndpoints.ListarRegrasCategoriaAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Categorias.cs#L56)

GET /historico/regras-categoria: lista as regras aprendidas da pessoa.

Assinatura: `private static async Task<IResult> ListarRegrasCategoriaAsync(AssistenteDbContext db, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.RegrasCategoriaEstabelecimento .OrderBy(x => x.ChaveEstabelecimento) .Select(x => new { id = x.Id, estabelecimento = x.ChaveEstabelecimento, categoria = x.Categoria }) .ToListAsync`, `db.RegrasCategoriaEstabelecimento .OrderBy(x => x.ChaveEstabelecimento) .Select`, `db.RegrasCategoriaEstabelecimento .OrderBy`, `Results.Ok`.

#### [PluggyEndpoints.ReaplicarRegrasCategoriaAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Categorias.cs#L66)

POST /historico/regras-categoria/reaplicar: aplica as regras às transações ainda sem categoria (carrega as regras uma única vez).

Assinatura: `private static async Task<IResult> ReaplicarRegrasCategoriaAsync( AssistenteDbContext db, IPessoaAtual pessoa, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.RegrasCategoriaEstabelecimento .ToDictionaryAsync`, `db.TransacoesOpenFinance .Where(x => x.PessoaId == pessoa.Id && x.CategoriaPessoal == null) .ToListAsync`, `db.TransacoesOpenFinance .Where`, `CategoriasPessoais.ChaveEstabelecimento`, `regras.TryGetValue`, `transacao.SugerirCategoria`, `db.SaveChangesAsync`, `Results.Ok`.

#### [PluggyEndpoints.ExcluirRegraCategoriaAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Categorias.cs#L84)

DELETE /historico/regras-categoria/{id}: remove uma regra da pessoa; regra de outra pessoa resulta em 404 pelo filtro global.

Assinatura: `private static async Task<IResult> ExcluirRegraCategoriaAsync(Guid id, AssistenteDbContext db, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.RegrasCategoriaEstabelecimento.SingleOrDefaultAsync`, `Results.NotFound`, `db.RegrasCategoriaEstabelecimento.Remove`, `db.SaveChangesAsync`, `Results.NoContent`.


<a id="arquivo-12"></a>
## PluggyEndpoints.Conexoes.cs

Arquivo: [src/Finance.Api/Assistente/PluggyEndpoints.Conexoes.cs](../../src/Finance.Api/Assistente/PluggyEndpoints.Conexoes.cs)

Parte de PluggyEndpoints: token do widget, registro/listagem/exclusão de conexões, sempre revalidando o dono do item no Pluggy.

### `PluggyEndpoints` — classe

#### [PluggyEndpoints.MapearConexoes](../../src/Finance.Api/Assistente/PluggyEndpoints.Conexoes.cs#L10)

Registra as rotas de token do widget e de conexões.

Assinatura: `private static void MapearConexoes(RouteGroupBuilder grupo)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `grupo.MapPost`, `grupo.MapGet`, `grupo.MapDelete`.

#### [PluggyEndpoints.CriarConnectTokenAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Conexoes.cs#L20)

POST /connect-token: pede ao Pluggy um token para abrir o widget, usando o ID da pessoa como clientUserId.

Assinatura: `private static async Task<IResult> CriarConnectTokenAsync( IPluggyClient pluggy, IPessoaAtual pessoa, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `NaoAutenticado`, `pluggy.CreateConnectTokenAsync`, `pessoa.Id.ToString`, `Results.Ok`, `PluggyIndisponivel`.

#### [PluggyEndpoints.ConsultarConexoesNoProvedorAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Conexoes.cs#L36)

GET /conexoes: lista no Pluggy os itens que pertencem à pessoa.

Assinatura: `private static async Task<IResult> ConsultarConexoesNoProvedorAsync( OpenFinanceService service, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `service.ConsultarConexoesAsync`, `Results.Ok`, `resultado.Connections.Select`, `PluggyIndisponivel`.

#### [PluggyEndpoints.RegistrarConexaoAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Conexoes.cs#L66)

POST /conexoes: valida no Pluggy que o item pertence à pessoa e grava/atualiza a conexão local.

Assinatura: `private static async Task<IResult> RegistrarConexaoAsync( RegistrarConexaoRequest request, AssistenteDbContext db, IPessoaAtual pessoa, IPluggyClient pluggy, PropriedadeOpenFinance propriedade, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `NaoAutenticado`, `string.IsNullOrWhiteSpace`, `request.ItemId.Trim`, `DadosInvalidos`, `pluggy.GetItemAsync`, `PluggyIndisponivel`, `propriedade.PertenceAPessoa`, `ProblemasAssistente.Erro`, `db.ConexoesOpenFinance.SingleOrDefaultAsync`, `Guid.NewGuid`, `db.ConexoesOpenFinance.Add`, `conexao.Atualizar`, `db.SaveChangesAsync`, `Results.Ok`.

#### [PluggyEndpoints.ListarConexoesSalvasAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Conexoes.cs#L112)

GET /conexoes-salvas: revalida cada conexão salva no provedor, atualiza nome/estado e devolve só as autorizadas.

Assinatura: `private static async Task<IResult> ListarConexoesSalvasAsync( AssistenteDbContext db, IPluggyClient pluggy, PropriedadeOpenFinance propriedade, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.ConexoesOpenFinance.ToListAsync`, `pluggy.GetItemAsync`, `PluggyIndisponivel`, `propriedade.PertenceAPessoa`, `autorizadas.Add`, `IdentificarInstituicaoAsync`, `conexao.Atualizar`, `db.SaveChangesAsync`, `Results.Ok`, `autorizadas .OrderBy(x => x.Instituicao) .Select`, `autorizadas .OrderBy`.

#### [PluggyEndpoints.IdentificarInstituicaoAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Conexoes.cs#L155)

Escolhe o nome exibido da instituição; se o conector tiver nome genérico, tenta o nome da primeira conta. Falha aqui só gera log.

Assinatura: `private static async Task<string?> IdentificarInstituicaoAsync( IPluggyClient pluggy, ConexaoOpenFinance conexao, PluggyItem item, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `EhNomeDoProvedor`, `pluggy.ListAccountsAsync`, `contas.Results .Select(x => x.MarketingName ?? x.Name) .FirstOrDefault`, `contas.Results .Select`, `string.IsNullOrWhiteSpace`, `RegistrarFalhaPluggy`.

#### [PluggyEndpoints.ListarConexoesLocaisAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Conexoes.cs#L175)

GET /conexoes-locais: lista as conexões gravadas sem consultar o provedor (resposta rápida para o app).

Assinatura: `private static async Task<IResult> ListarConexoesLocaisAsync( AssistenteDbContext db, IPessoaAtual pessoa, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.ConexoesOpenFinance .Where(x => x.PessoaId == pessoa.Id) .OrderBy(x => x.Instituicao) .Select(x => new { id = x.Id, instituicao = x.Instituicao, estado = x.Estado, criadaEm = x.CriadaEm, ultimaAtualizacao = x.UltimaAtualizacaoExterna }) .ToListAsync`, `db.ConexoesOpenFinance .Where(x => x.PessoaId == pessoa.Id) .OrderBy(x => x.Instituicao) .Select`, `db.ConexoesOpenFinance .Where(x => x.PessoaId == pessoa.Id) .OrderBy`, `db.ConexoesOpenFinance .Where`, `Results.Ok`.

#### [PluggyEndpoints.ExcluirConexaoAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Conexoes.cs#L194)

DELETE /conexoes/{id}: apaga conexão, contas e transações importadas numa única transação de banco.

Assinatura: `private static async Task<IResult> ExcluirConexaoAsync( Guid conexaoId, AssistenteDbContext db, IPessoaAtual pessoa, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.ConexoesOpenFinance.AnyAsync`, `NaoEncontrado`, `db.Database.BeginTransactionAsync`, `db.ContasOpenFinance.Where`, `contas.Select`, `db.TransacoesOpenFinance .Where(x => x.PessoaId == pessoa.Id && contasIds.Contains(x.ContaId)) .ExecuteDeleteAsync`, `db.TransacoesOpenFinance .Where`, `contasIds.Contains`, `contas.ExecuteDeleteAsync`, `db.ConexoesOpenFinance .Where(x => x.Id == conexaoId && x.PessoaId == pessoa.Id) .ExecuteDeleteAsync`, `db.ConexoesOpenFinance .Where`, `transacao.CommitAsync`, `Results.NoContent`.


<a id="arquivo-13"></a>
## PluggyEndpoints.cs

Arquivo: [src/Finance.Api/Assistente/PluggyEndpoints.cs](../../src/Finance.Api/Assistente/PluggyEndpoints.cs)

Ponto de entrada das rotas Open Finance: cria o grupo autenticado com o filtro de propriedade e delega para os arquivos parciais (Conexoes, Sincronizacao, Historico, Categorias). Também guarda os helpers de erro e os records de requisição.

### `PluggyEndpoints` — classe

#### [PluggyEndpoints.MapearPluggy](../../src/Finance.Api/Assistente/PluggyEndpoints.cs#L16)

Registra os nove endpoints Open Finance; as lambdas dentro do método são executadas a cada requisição correspondente.

Assinatura: `public static void MapearPluggy(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGroup("/api/assistente/open-finance") .RequireAuthorization() .AddEndpointFilter<PropriedadeOpenFinanceFilter>`, `app.MapGroup("/api/assistente/open-finance") .RequireAuthorization`, `app.MapGroup`, `MapearConexoes`, `MapearSincronizacao`, `MapearHistorico`, `MapearCategorias`.

#### [PluggyEndpoints.NaoAutenticado](../../src/Finance.Api/Assistente/PluggyEndpoints.cs#L28)

Atalho para a resposta 401 padronizada.

Assinatura: `private static IResult NaoAutenticado(HttpContext context)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ProblemasAssistente.Erro`.

#### [PluggyEndpoints.DadosInvalidos](../../src/Finance.Api/Assistente/PluggyEndpoints.cs#L31)

Atalho para a resposta 422 padronizada com a mensagem informada.

Assinatura: `private static IResult DadosInvalidos(HttpContext context, string mensagem)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ProblemasAssistente.Erro`.

#### [PluggyEndpoints.NaoEncontrado](../../src/Finance.Api/Assistente/PluggyEndpoints.cs#L34)

Atalho para a resposta 404 padronizada com a mensagem informada.

Assinatura: `private static IResult NaoEncontrado(HttpContext context, string mensagem)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ProblemasAssistente.Erro`.

#### [PluggyEndpoints.PluggyIndisponivel](../../src/Finance.Api/Assistente/PluggyEndpoints.cs#L40)

Registra a falha do provedor e devolve 503 com mensagem amigável.

Assinatura: `private static IResult PluggyIndisponivel( HttpContext context, PluggyDependencyException exception, string acao, object? recurso, string mensagemParaPessoa)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `RegistrarFalhaPluggy`, `ProblemasAssistente.Erro`.

#### [PluggyEndpoints.RegistrarFalhaPluggy](../../src/Finance.Api/Assistente/PluggyEndpoints.cs#L48)

Log estruturado da falha do Pluggy (ação, recurso, operação, status e correlação), sem dados pessoais.

Assinatura: `private static void RegistrarFalhaPluggy( HttpContext context, PluggyDependencyException exception, string acao, object? recurso)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `context.RequestServices.GetRequiredService<ILoggerFactory>() .CreateLogger("Finance.Pluggy") .LogWarning`, `context.RequestServices.GetRequiredService<ILoggerFactory>() .CreateLogger`, `context.RequestServices.GetRequiredService<ILoggerFactory>`, `.ToString`.

#### [PluggyEndpoints.EhNomeDoProvedor](../../src/Finance.Api/Assistente/PluggyEndpoints.cs#L66)

Identifica rótulos ausentes ou genéricos do provedor para tentar usar o nome da instituição.

Assinatura: `private static bool EhNomeDoProvedor(string? nome)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nome.Contains`, `nome.Equals`.

#### [PluggyEndpoints.MascararNumero](../../src/Finance.Api/Assistente/PluggyEndpoints.cs#L71)

Mostra só os quatro últimos caracteres do número da conta.

Assinatura: `private static string? MascararNumero(string? numero)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `numero.Trim`.

### `RegistrarConexaoRequest` — record (contrato de dados)

**Construtor primário / dados posicionais:** `RegistrarConexaoRequest(string ItemId, string? Instituicao = null, string? Estado = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `RevisarTransacaoRequest` — record (contrato de dados)

**Construtor primário / dados posicionais:** `RevisarTransacaoRequest( string Revisao, string? Categoria = null, string? DescricaoPessoal = null, bool? RequerConciliacao = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `HistoricoTransacoesQuery` — record (contrato de dados)

**Construtor primário / dados posicionais:** `HistoricoTransacoesQuery( int Pagina = 1, DateOnly? DataInicial = null, DateOnly? DataFinal = null, Guid? InstituicaoId = null, Guid? ContaId = null, string? Sentido = null, string? Revisao = null, string? Categoria = null, string? Busca = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [HistoricoTransacoesQuery.SentidoValido](../../src/Finance.Api/Assistente/PluggyEndpoints.cs#L98)

Aceita vazio, "entrada" ou "saida".

Assinatura: `public static bool SentidoValido(string? sentido)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`.

#### [HistoricoTransacoesQuery.RevisaoValida](../../src/Finance.Api/Assistente/PluggyEndpoints.cs#L101)

Aceita vazio ou um dos estados de revisão conhecidos.

Assinatura: `public static bool RevisaoValida(string? revisao)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`.


<a id="arquivo-14"></a>
## PluggyEndpoints.Historico.cs

Arquivo: [src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs)

Parte de PluggyEndpoints: opções de filtro, histórico paginado e resumos por categoria e por mês (ignora descartadas e transferências).

### `PluggyEndpoints` — classe

**Estado interno / constantes:**

- `private const int ItensPorPaginaHistorico = 25;`
- `private const string ObservacaoDadosImportados = "Dados importados; não representam saldo oficial. Transferências internas não entram no total.";`

#### [PluggyEndpoints.MapearHistorico](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs#L12)

Registra as rotas de histórico e resumos.

Assinatura: `private static void MapearHistorico(RouteGroupBuilder grupo)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `grupo.MapGet`.

#### [PluggyEndpoints.ListarOpcoesFiltroAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs#L24)

GET /historico/opcoes-filtro: instituições, contas e categorias que já possuem movimentações.

Assinatura: `private static async Task<IResult> ListarOpcoesFiltroAsync( AssistenteDbContext db, IPessoaAtual pessoa, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.ConexoesOpenFinance .Where(x => x.PessoaId == pessoa.Id && db.ContasOpenFinance.Any(a => a.ConexaoId == x.Id && db.TransacoesOpenFinance.Any(t => t.ContaId == a.Id))) .OrderBy(x => x.Instituicao) .Select(x => new { id = x.Id, nome = x.Instituicao ?? "Instituição conectada" }) .ToListAsync`, `db.ConexoesOpenFinance .Where(x => x.PessoaId == pessoa.Id && db.ContasOpenFinance.Any(a => a.ConexaoId == x.Id && db.TransacoesOpenFinance.Any(t => t.ContaId == a.Id))) .OrderBy(x => x.Instituicao) .Select`, `db.ConexoesOpenFinance .Where(x => x.PessoaId == pessoa.Id && db.ContasOpenFinance.Any(a => a.ConexaoId == x.Id && db.TransacoesOpenFinance.Any(t => t.ContaId == a.Id))) .OrderBy`, `db.ConexoesOpenFinance .Where`, `db.ContasOpenFinance.Any`, `db.TransacoesOpenFinance.Any`, `db.ContasOpenFinance .Where(x => x.PessoaId == pessoa.Id && db.TransacoesOpenFinance.Any(t => t.ContaId == x.Id)) .OrderBy(x => x.Nome) .Select(x => new { id = x.Id, conexaoId = x.ConexaoId, nome = x.Nome ?? "Conta", tipo = x.Tipo }) .ToListAsync`, `db.ContasOpenFinance .Where(x => x.PessoaId == pessoa.Id && db.TransacoesOpenFinance.Any(t => t.ContaId == x.Id)) .OrderBy(x => x.Nome) .Select`, `db.ContasOpenFinance .Where(x => x.PessoaId == pessoa.Id && db.TransacoesOpenFinance.Any(t => t.ContaId == x.Id)) .OrderBy`, `db.ContasOpenFinance .Where`, `db.TransacoesOpenFinance .Where(x => x.PessoaId == pessoa.Id && x.CategoriaPessoal != null) .Select(x => x.CategoriaPessoal!) .Distinct() .ToListAsync`, `db.TransacoesOpenFinance .Where(x => x.PessoaId == pessoa.Id && x.CategoriaPessoal != null) .Select(x => x.CategoriaPessoal!) .Distinct`, `db.TransacoesOpenFinance .Where(x => x.PessoaId == pessoa.Id && x.CategoriaPessoal != null) .Select`, `db.TransacoesOpenFinance .Where` (lista parcial; o link mostra o corpo completo).

#### [PluggyEndpoints.ConsultarHistoricoAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs#L53)

GET /historico/transacoes: valida filtros, monta a consulta com joins e devolve página de 25 itens com número de conta mascarado.

Assinatura: `private static async Task<IResult> ConsultarHistoricoAsync( [AsParameters] HistoricoTransacoesQuery request, AssistenteDbContext db, IPessoaAtual pessoa, TimeProvider clock, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `NaoAutenticado`, `DadosInvalidos`, `HistoricoTransacoesQuery.SentidoValido`, `HistoricoTransacoesQuery.RevisaoValida`, `DateOnly.FromDateTime`, `clock.GetUtcNow`, `hoje.AddDays`, `db.ConexoesOpenFinance .AnyAsync`, `NaoEncontrado`, `db.ContasOpenFinance .AnyAsync`, `CategoriasPessoais.Canonica`, `string.IsNullOrWhiteSpace`, `IntervaloUtc`, `consulta.Where` (lista parcial; o link mostra o corpo completo).

#### [PluggyEndpoints.ResumirPorCategoriaAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs#L146)

GET /historico/resumo-categorias: soma saídas por categoria no período/fonte/moeda, com percentual de cada uma.

Assinatura: `private static async Task<IResult> ResumirPorCategoriaAsync( DateOnly? dataInicial, DateOnly? dataFinal, Guid? contaId, string? fonte, string? moeda, AssistenteDbContext db, IPessoaAtual pessoa, TimeProvider clock, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `DateOnly.FromDateTime`, `clock.GetUtcNow`, `fim.AddMonths`, `DadosInvalidos`, `NormalizarFonte`, `IntervaloUtc`, `transacao.Tipo.ToUpper`, `ContaPertenceAPessoaAsync`, `NaoEncontrado`, `consulta.Where`, `TipoContaDaFonte`, `consulta.Select(x => x.transacao.Moeda).Distinct().OrderBy(x => x).ToListAsync`, `consulta.Select(x => x.transacao.Moeda).Distinct().OrderBy`, `consulta.Select(x => x.transacao.Moeda).Distinct` (lista parcial; o link mostra o corpo completo).

#### [PluggyEndpoints.ResumirPorMesAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs#L202)

GET /historico/resumo-mensal: entradas, saídas e resultado dos últimos N meses (1 a 24), preenchendo meses vazios com zero.

Assinatura: `private static async Task<IResult> ResumirPorMesAsync( int? meses, string? moeda, Guid? contaId, string? fonte, AssistenteDbContext db, IPessoaAtual pessoa, TimeProvider clock, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `DadosInvalidos`, `NormalizarFonte`, `db.TransacoesOpenFinance.Where`, `ContaPertenceAPessoaAsync`, `NaoEncontrado`, `transacoes.Where`, `TipoContaDaFonte`, `db.ContasOpenFinance .Where(x => x.PessoaId == pessoa.Id && x.Tipo == tipoConta) .Select`, `db.ContasOpenFinance .Where`, `contasDaFonte.Contains`, `transacoes.Select(x => x.Moeda).Distinct().OrderBy(x => x).ToListAsync`, `transacoes.Select(x => x.Moeda).Distinct().OrderBy`, `transacoes.Select(x => x.Moeda).Distinct`, `transacoes.Select` (lista parcial; o link mostra o corpo completo).

#### [PluggyEndpoints.IntervaloUtc](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs#L258)

Converte duas datas em intervalo UTC fechado no início e aberto no fim (dia seguinte 00:00).

Assinatura: `private static (DateTimeOffset Inicio, DateTimeOffset FimExclusivo) IntervaloUtc(DateOnly inicio, DateOnly fim)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `inicio.ToDateTime`, `fim.AddDays(1).ToDateTime`, `fim.AddDays`.

#### [PluggyEndpoints.NormalizarFonte](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs#L263)

Normaliza "contas"/"cartoes"/"todas" (padrão "contas"); devolve null se o valor não for reconhecido.

Assinatura: `private static string? NormalizarFonte(string? fonte)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `fonte.Trim().ToLowerInvariant`, `fonte.Trim`.

#### [PluggyEndpoints.TipoContaDaFonte](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs#L270)

Mapeia a fonte para o tipo de conta do Pluggy (BANK/CREDIT); null em "todas".

Assinatura: `private static string? TipoContaDaFonte(string fonte)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

#### [PluggyEndpoints.TentarEscolherMoeda](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs#L281)

Escolhe a moeda do resumo (pedida, senão BRL, senão a primeira) e falha se a pedida não existe nos dados.

Assinatura: `private static bool TentarEscolherMoeda(IReadOnlyList<string> disponiveis, string? pedida, out string? escolhida)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `disponiveis.FirstOrDefault`, `pedida.Trim().ToUpperInvariant`, `pedida.Trim`, `disponiveis.Contains`.

#### [PluggyEndpoints.ContaPertenceAPessoaAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Historico.cs#L289)

Confere se a conta existe e é da pessoa autenticada.

Assinatura: `private static Task<bool> ContaPertenceAPessoaAsync(AssistenteDbContext db, Guid contaId, Guid pessoaId, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.ContasOpenFinance.AnyAsync`.


<a id="arquivo-15"></a>
## PluggyEndpoints.Sincronizacao.cs

Arquivo: [src/Finance.Api/Assistente/PluggyEndpoints.Sincronizacao.cs](../../src/Finance.Api/Assistente/PluggyEndpoints.Sincronizacao.cs)

Parte de PluggyEndpoints: sincronização e listagem de contas e transações, e revisão de transação (que também aprende regra de categoria).

### `PluggyEndpoints` — classe

#### [PluggyEndpoints.MapearSincronizacao](../../src/Finance.Api/Assistente/PluggyEndpoints.Sincronizacao.cs#L11)

Registra as rotas de contas, transações e revisão.

Assinatura: `private static void MapearSincronizacao(RouteGroupBuilder grupo)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `grupo.MapPost`, `grupo.MapGet`, `grupo.MapPatch`.

#### [PluggyEndpoints.SincronizarContasAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Sincronizacao.cs#L20)

POST /conexoes/{id}/contas/sincronizar: importa/atualiza contas do item; resposta inconsistente do provedor aborta tudo.

Assinatura: `private static async Task<IResult> SincronizarContasAsync( Guid conexaoId, AssistenteDbContext db, IPluggyClient pluggy, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.ConexoesOpenFinance.SingleOrDefaultAsync`, `NaoEncontrado`, `pluggy.ListAccountsAsync`, `PluggyIndisponivel`, `db.ContasOpenFinance .Where(x => x.ConexaoId == conexao.Id) .ToDictionaryAsync`, `db.ContasOpenFinance .Where`, `string.IsNullOrWhiteSpace`, `atuais.TryGetValue`, `atual.Atualizar`, `db.ContasOpenFinance.Add`, `Guid.NewGuid`, `contasExternas.Results .Select(x => x.Name) .FirstOrDefault`, `contasExternas.Results .Select`, `EhNomeDoProvedor` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new PluggyDependencyException("Conta externa sem vínculo válido.");`.

#### [PluggyEndpoints.ListarContasAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Sincronizacao.cs#L72)

GET /conexoes/{id}/contas: contas importadas da conexão.

Assinatura: `private static async Task<IResult> ListarContasAsync( Guid conexaoId, AssistenteDbContext db, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.ConexoesOpenFinance.AnyAsync`, `NaoEncontrado`, `db.ContasOpenFinance .Where(x => x.ConexaoId == conexaoId) .OrderBy(x => x.Nome) .Select(x => new { id = x.Id, accountId = x.AccountId, tipo = x.Tipo, subtipo = x.Subtipo, numero = x.Numero, nome = x.Nome, nomeComercial = x.NomeComercial, saldo = x.Saldo, moeda = x.Moeda, atualizadaEm = x.AtualizadaEm }).ToListAsync`, `db.ContasOpenFinance .Where(x => x.ConexaoId == conexaoId) .OrderBy(x => x.Nome) .Select`, `db.ContasOpenFinance .Where(x => x.ConexaoId == conexaoId) .OrderBy`, `db.ContasOpenFinance .Where`, `Results.Ok`.

#### [PluggyEndpoints.SincronizarTransacoesAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Sincronizacao.cs#L102)

POST /contas/{id}/transacoes/sincronizar: lê todas as páginas, cria/atualiza transações e sugere categoria (regra aprendida → classificador). Falha no meio não grava nada.

Assinatura: `private static async Task<IResult> SincronizarTransacoesAsync( Guid contaId, AssistenteDbContext db, IPluggyClient pluggy, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.ContasOpenFinance.SingleOrDefaultAsync`, `NaoEncontrado`, `db.TransacoesOpenFinance .Where(x => x.ContaId == conta.Id) .ToDictionaryAsync`, `db.TransacoesOpenFinance .Where`, `db.RegrasCategoriaEstabelecimento .ToDictionaryAsync`, `atuais.Keys.ToHashSet`, `LeitorTransacoesPluggy.LerTodasAsync`, `string.IsNullOrWhiteSpace`, `string.Equals`, `atuais.TryGetValue`, `atual.Atualizar`, `atual.SugerirCategoria`, `SugerirCategoria`, `idsProcessados.Add` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new PluggyDependencyException("Transação externa incompleta ou de outra conta.");`.

#### [PluggyEndpoints.SugerirCategoria](../../src/Finance.Api/Assistente/PluggyEndpoints.Sincronizacao.cs#L156)

Categoria sugerida para a transação externa: primeiro a regra da pessoa para o estabelecimento, depois o classificador.

Assinatura: `private static string? SugerirCategoria(PluggyTransaction externa, IReadOnlyDictionary<string, string> regras)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `regras.GetValueOrDefault`, `CategoriasPessoais.ChaveEstabelecimento`, `ClassificadorCategorias.Sugerir`.

#### [PluggyEndpoints.ListarTransacoesAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Sincronizacao.cs#L163)

GET /contas/{id}/transacoes: transações da conta, com filtros opcionais de estado e revisão.

Assinatura: `private static async Task<IResult> ListarTransacoesAsync( Guid contaId, string? estado, string? revisao, AssistenteDbContext db, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `db.ContasOpenFinance.AnyAsync`, `NaoEncontrado`, `db.TransacoesOpenFinance.Where`, `string.IsNullOrWhiteSpace`, `consulta.Where`, `consulta .OrderByDescending(x => x.Data) .Select(x => new { id = x.Id, transactionId = x.TransactionId, data = x.Data, descricao = x.Descricao, valor = x.Valor, moeda = x.Moeda, estado = x.Estado, tipo = x.Tipo, categoria = x.CategoriaPessoal, descricaoPessoal = x.DescricaoPessoal, revisao = x.Revisao, requerConciliacao = x.RequerConciliacao, atualizadaEm = x.AtualizadaEm }).ToListAsync`, `consulta .OrderByDescending(x => x.Data) .Select`, `consulta .OrderByDescending`, `Results.Ok`.

#### [PluggyEndpoints.RevisarTransacaoAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Sincronizacao.cs#L204)

PATCH /transacoes/{id}/revisao: aplica revisão/categoria/descrição; se houver categoria, aprende regra para o estabelecimento.

Assinatura: `private static async Task<IResult> RevisarTransacaoAsync( Guid transacaoId, HttpRequest httpRequest, AssistenteDbContext db, IPessoaAtual pessoa, HttpContext context, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `httpRequest.ReadFromJsonAsync<RevisarTransacaoRequest>`, `DadosInvalidos`, `CategoriasPessoais.Canonica`, `string.IsNullOrWhiteSpace`, `db.TransacoesOpenFinance .SingleOrDefaultAsync`, `NaoEncontrado`, `transacao.Revisar`, `AprenderRegraCategoriaAsync`, `db.SaveChangesAsync`, `Results.Ok`.

#### [PluggyEndpoints.AprenderRegraCategoriaAsync](../../src/Finance.Api/Assistente/PluggyEndpoints.Sincronizacao.cs#L249)

Cria ou atualiza a regra (pessoa, estabelecimento) → categoria; ignora chaves com menos de 3 letras.

Assinatura: `private static async Task AprenderRegraCategoriaAsync( AssistenteDbContext db, Guid pessoaId, string descricao, string categoria, CancellationToken ct)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `CategoriasPessoais.ChaveEstabelecimento`, `db.RegrasCategoriaEstabelecimento .SingleOrDefaultAsync`, `db.RegrasCategoriaEstabelecimento.Add`, `Guid.NewGuid`, `regra.AtualizarCategoria`.


<a id="arquivo-16"></a>
## ProblemasAssistente.cs

Arquivo: [src/Finance.Api/Assistente/ProblemasAssistente.cs](../../src/Finance.Api/Assistente/ProblemasAssistente.cs)

Padroniza respostas de erro HTTP do modo pessoal sem expor detalhes internos.

### `ProblemasAssistente` — classe

#### [ProblemasAssistente.Erro](../../src/Finance.Api/Assistente/ProblemasAssistente.cs#L5)

Cria resposta padronizada de erro com status, código, mensagem e correlação.

Assinatura: `public static IResult Erro(HttpContext context, int status, string codigo, string detail)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Results.Problem`.

#### [ProblemasAssistente.Interno](../../src/Finance.Api/Assistente/ProblemasAssistente.cs#L9)

Produz resposta genérica de falha interna sem expor detalhes do servidor.

Assinatura: `public static IResult Interno(HttpContext context)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Results.Problem`.


<a id="arquivo-17"></a>
## PropriedadeOpenFinanceFilter.cs

Arquivo: [src/Finance.Api/Assistente/PropriedadeOpenFinanceFilter.cs](../../src/Finance.Api/Assistente/PropriedadeOpenFinanceFilter.cs)

Resolve conexão/conta/transação no escopo da pessoa e revalida seu dono externo antes de executar a rota.

### `PropriedadeOpenFinanceFilter` — classe

Herda/implementa: `: IEndpointFilter`.

#### [PropriedadeOpenFinanceFilter.InvokeAsync](../../src/Finance.Api/Assistente/PropriedadeOpenFinanceFilter.cs#L10)

Filtro que resolve a cadeia local transação→conta→conexão, valida dono no provedor e só então permite executar a rota.

Assinatura: `public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext invocation, EndpointFilterDelegate next)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `context.RequestServices.GetRequiredService<AssistenteDbContext>`, `context.Request.RouteValues.TryGetValue`, `Guid.Parse`, `conexao!.ToString`, `db.ConexoesOpenFinance.Where(x => x.Id == id).Select(x => x.ItemId).SingleOrDefaultAsync`, `db.ConexoesOpenFinance.Where(x => x.Id == id).Select`, `db.ConexoesOpenFinance.Where`, `conta!.ToString`, `(from a in db.ContasOpenFinance join c in db.ConexoesOpenFinance on a.ConexaoId equals c.Id where a.Id == id select c.ItemId).SingleOrDefaultAsync`, `transacao!.ToString`, `(from t in db.TransacoesOpenFinance join a in db.ContasOpenFinance on t.ContaId equals a.Id join c in db.ConexoesOpenFinance on a.ConexaoId equals c.Id where t.Id == id select c.ItemId).SingleOrDefaultAsync`, `ProblemasAssistente.Erro`, `context.RequestServices.GetRequiredService<IPluggyClient>().GetItemAsync`, `context.RequestServices.GetRequiredService<IPluggyClient>` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-18"></a>
## ProtecaoAssistente.cs

Arquivo: [src/Finance.Api/Assistente/ProtecaoAssistente.cs](../../src/Finance.Api/Assistente/ProtecaoAssistente.cs)

Configura proteção de dados e limites de requisição para o assistente.

### `ProtecaoAssistente` — classe

#### [ProtecaoAssistente.Registrar](../../src/Finance.Api/Assistente/ProtecaoAssistente.cs#L8)

Registra serviços/configuração no contêiner; a responsabilidade concreta está no nome da classe e chamadas abaixo.

Assinatura: `public static void Registrar(WebApplicationBuilder builder)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Path.Combine`, `Environment.GetFolderPath`, `Path.IsPathFullyQualified`, `Path.GetFullPath`, `Directory.Exists`, `File.Exists`, `Path.GetRelativePath`, `Path.IsPathRooted`, `relative.StartsWith`, `builder.Services.AddDataProtection() .SetApplicationName("Finance.Assistente") .PersistKeysToFileSystem`, `builder.Services.AddDataProtection() .SetApplicationName`, `builder.Services.AddDataProtection`, `OperatingSystem.IsWindows` (lista parcial; o link mostra o corpo completo).

Rejeições explícitas no corpo: `throw new InvalidOperationException("Assistente:KeyRingPath deve ser um caminho absoluto fora do repositorio.");`; `throw new InvalidOperationException("O keyring pessoal deve ficar fora do repositorio/aplicacao.");`.

#### [ProtecaoAssistente.ValidarConfiguracaoLinux](../../src/Finance.Api/Assistente/ProtecaoAssistente.cs#L40)

Fora do Windows, exige caminho absoluto existente e senha do certificado que protege o keyring do Data Protection.

Assinatura: `public static void ValidarConfiguracaoLinux(string? certificatePath, string? certificatePassword)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Path.IsPathFullyQualified`, `File.Exists`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Configure o certificado de protecao do keyring para executar o assistente fora do Windows.");`; `throw new InvalidOperationException("Assistente:KeyRingCertificatePath deve apontar para um certificado existente fora da aplicacao.");`.


<a id="arquivo-19"></a>
## RevisaoEndpoints.cs

Arquivo: [src/Finance.Api/Assistente/RevisaoEndpoints.cs](../../src/Finance.Api/Assistente/RevisaoEndpoints.cs)

Mapeia consulta e alterações de pendências/movimentações da captura, incluindo ETag e tradução de falhas.

### `RevisaoEndpoints` — classe

#### [RevisaoEndpoints.MapearRevisao](../../src/Finance.Api/Assistente/RevisaoEndpoints.cs#L24)

Registra endpoints de consulta, confirmação, correção, descarte e exclusão da captura.

Assinatura: `public static void MapearRevisao(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGroup("/api/assistente").RequireAuthorization`, `app.MapGroup`, `group.MapGet`, `Executar`, `query.Keys.Any`, `query.TryGetValue`, `ProblemasAssistente.Erro`, `int.TryParse`, `service.Listar`, `Results.Ok`, `service.DetalharPendencia`, `Etag`, `service.DetalharMovimento`, `group.MapPost` (lista parcial; o link mostra o corpo completo).

#### [RevisaoEndpoints.Etag](../../src/Finance.Api/Assistente/RevisaoEndpoints.cs#L51)

Formata a versão do registro para o cabeçalho HTTP ETag.

Assinatura: `private static string Etag(string versao)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

#### [RevisaoEndpoints.Executar](../../src/Finance.Api/Assistente/RevisaoEndpoints.cs#L52)

Executa a operação do componente, controlando recursos e/ou convertendo exceções conforme as chamadas e cláusulas do método.

Assinatura: `private static async Task<IResult> Executar(HttpContext context, Func<Task<IResult>> action)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `action`, `ProblemasAssistente.Erro`.

### `EntradaMovimento` — record (contrato de dados)

**Construtor primário / dados posicionais:** `EntradaMovimento(string Valor, string Moeda, string Tipo, string Data, string Categoria = "nao_identificada", string? Fonte = null, string? Descricao = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [EntradaMovimento.Converter](../../src/Finance.Api/Assistente/RevisaoEndpoints.cs#L14)

Converte os campos da entrada HTTP para os dados esperados pelo domínio.

Assinatura: `public DadosMovimentacao Converter()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ArgumentNullException.ThrowIfNull`, `ValorMonetarioTexto.ValidarFormato`, `ValorMonetarioTexto.ConverterExatamente`, `DateOnly.TryParseExact`, `nameof`.

Rejeições explícitas no corpo: `throw new ArgumentException("Data invalida.", nameof(Data));`.


<a id="arquivo-20"></a>
## ContaResponse.cs

Arquivo: [src/Finance.Api/Contracts/ContaResponse.cs](../../src/Finance.Api/Contracts/ContaResponse.cs)

Contrato HTTP de conta do laboratório: converte o estado armazenado para a resposta externa.

### `ContaResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ContaResponse(string Id, string Titular, string Saldo, string Moeda)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [ContaResponse.De](../../src/Finance.Api/Contracts/ContaResponse.cs#L8)

Cria um contrato/registro a partir de outro objeto, sem tornar a representação externa a entidade de negócio.

Assinatura: `public static ContaResponse De(Guid id, Conta conta)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `id.ToString`, `conta.Saldo.ToString`.


<a id="arquivo-21"></a>
## ExtratoResponse.cs

Arquivo: [src/Finance.Api/Contracts/ExtratoResponse.cs](../../src/Finance.Api/Contracts/ExtratoResponse.cs)

Contratos de extrato e movimento do laboratório, com formatação de dinheiro/data.

### `MovimentoResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `MovimentoResponse(string Id, string Tipo, string Valor, string OcorridaEm, string SaldoResultante)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ExtratoResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ExtratoResponse(string ContaId, string Moeda, string InicioAcompanhamento, bool HistoricoParcial, string SaldoReferencia, string? PosicaoId, string SaldoPosicao, IReadOnlyList<MovimentoResponse> Movimentos, string? ProximaPagina)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [ExtratoResponse.De](../../src/Finance.Api/Contracts/ExtratoResponse.cs#L9)

Cria um contrato/registro a partir de outro objeto, sem tornar a representação externa a entidade de negócio.

Assinatura: `public static ExtratoResponse De(ExtratoArmazenado e)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `e.ContaId.ToString`, `Data`, `Dinheiro`, `.ToString`, `e.Movimentos.Select(x => new MovimentoResponse(x.Id.ToString("D"), x.Movimento.Tipo == TipoMovimentacao.Deposito ? "deposito" : "saque", Dinheiro(x.Movimento.Valor), Data(x.Movimento.OcorridaEm), Dinheiro(x.Movimento.SaldoResultante))).ToArray`, `e.Movimentos.Select`, `x.Id.ToString`.

#### [ExtratoResponse.Dinheiro](../../src/Finance.Api/Contracts/ExtratoResponse.cs#L16)

Formata valor monetário no formato do contrato de extrato.

Assinatura: `private static string Dinheiro(decimal value)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `value.ToString`.

#### [ExtratoResponse.Data](../../src/Finance.Api/Contracts/ExtratoResponse.cs#L17)

Formata data no formato do contrato de extrato.

Assinatura: `private static string Data(DateTimeOffset value)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `value.ToUniversalTime().ToString`, `value.ToUniversalTime`.


<a id="arquivo-22"></a>
## ListagemContasResponse.cs

Arquivo: [src/Finance.Api/Contracts/ListagemContasResponse.cs](../../src/Finance.Api/Contracts/ListagemContasResponse.cs)

Contrato de listagem paginada das contas fictícias.

### `VerificacaoContaResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `VerificacaoContaResponse(string Id, bool CorrespondeBusca)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ListagemContasResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ListagemContasResponse(string Busca, int Pagina, IReadOnlyList<ContaResponse> Contas, string? ProximaPagina, VerificacaoContaResponse? Verificacao)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [ListagemContasResponse.De](../../src/Finance.Api/Contracts/ListagemContasResponse.cs#L12)

Cria um contrato/registro a partir de outro objeto, sem tornar a representação externa a entidade de negócio.

Assinatura: `public static ListagemContasResponse De(PaginaContasArmazenada pagina)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `LeitorListagemContas.Invalida`, `(pagina.Pagina + 1).ToString`, `pagina.Verificacao.Id.ToString`, `QueryHelpers.AddQueryString`, `pagina.Contas.Select(x => ContaResponse.De(x.Id, x.Conta)).ToArray`, `pagina.Contas.Select`, `ContaResponse.De`, `v.Id.ToString`.

Rejeições explícitas no corpo: `throw LeitorListagemContas.Invalida();`.


<a id="arquivo-23"></a>
## ContasEndpoints.cs

Arquivo: [src/Finance.Api/Endpoints/ContasEndpoints.cs](../../src/Finance.Api/Endpoints/ContasEndpoints.cs)

Rotas do laboratório para criar/consultar conta e depositar/sacar; não movimentam bancos reais.

### `ContasEndpoints` — classe

#### [ContasEndpoints.MapearContas](../../src/Finance.Api/Endpoints/ContasEndpoints.cs#L11)

Registra criar/consultar/depositar/sacar no modo laboratório.

Assinatura: `public static void MapearContas(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapPost`, `Executar`, `LeitorRequisicao.LerCampo`, `contas.CriarAsync`, `Results.Created`, `ProblemasHttp.TitularInvalido`, `app.MapGet`, `contas.ConsultarAsync`, `LeitorRequisicao.LerId`, `ProblemasHttp.NaoEncontrada`, `Results.Ok`, `ValorMonetarioTexto.ValidarFormato`, `ExecutarMovimento`, `contas.MovimentarAsync`.

#### [ContasEndpoints.ExecutarMovimento](../../src/Finance.Api/Endpoints/ContasEndpoints.cs#L51)

Lê e valida a operação monetária recebida e chama o serviço do laboratório.

Assinatura: `private static async Task<IResult> ExecutarMovimento(Func<Task<ContaResponse?>> movimento)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `movimento`, `ProblemasHttp.NaoEncontrada`, `Results.Ok`, `ProblemasHttp.Criar`.

#### [ContasEndpoints.Executar](../../src/Finance.Api/Endpoints/ContasEndpoints.cs#L80)

Executa a operação do componente, controlando recursos e/ou convertendo exceções conforme as chamadas e cláusulas do método.

Assinatura: `private static async Task<IResult> Executar(Func<Task<IResult>> operacao)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `operacao`, `erro.Resultado`.


<a id="arquivo-24"></a>
## ExtratosEndpoints.cs

Arquivo: [src/Finance.Api/Endpoints/ExtratosEndpoints.cs](../../src/Finance.Api/Endpoints/ExtratosEndpoints.cs)

Rota de consulta do extrato do laboratório, com validação e continuação.

### `ExtratosEndpoints` — classe

#### [ExtratosEndpoints.MapearExtratos](../../src/Finance.Api/Endpoints/ExtratosEndpoints.cs#L9)

Registra consulta do extrato fictício.

Assinatura: `public static void MapearExtratos(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGet`, `LeitorRequisicao.LerId`, `LeitorExtrato.Ler`, `extratos.ConsultarAsync`, `ProblemasHttp.NaoEncontrada`, `Results.Ok`, `ExtratoResponse.De`, `erro.Resultado`, `ProblemasHttp.Criar`.


<a id="arquivo-25"></a>
## ListagemContasEndpoints.cs

Arquivo: [src/Finance.Api/Endpoints/ListagemContasEndpoints.cs](../../src/Finance.Api/Endpoints/ListagemContasEndpoints.cs)

Rota de pesquisa/listagem das contas fictícias.

### `ListagemContasEndpoints` — classe

#### [ListagemContasEndpoints.MapearListagemContas](../../src/Finance.Api/Endpoints/ListagemContasEndpoints.cs#L10)

Registra busca e paginação de contas fictícias.

Assinatura: `public static void MapearListagemContas(this WebApplication app)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `app.MapGet`, `LeitorListagemContas.Ler`, `listagem.ConsultarAsync`, `Results.Ok`, `ListagemContasResponse.De`, `e.Resultado`.


<a id="arquivo-26"></a>
## ProblemasHttp.cs

Arquivo: [src/Finance.Api/Errors/ProblemasHttp.cs](../../src/Finance.Api/Errors/ProblemasHttp.cs)

Erros padronizados do laboratório e exceção de requisição inválida.

### `ProblemasHttp` — classe

#### [ProblemasHttp.Criar](../../src/Finance.Api/Errors/ProblemasHttp.cs#L5)

Monta o objeto de erro HTTP com o status e detalhes permitidos.

Assinatura: `public static IResult Criar(int status, string codigo, string titulo, string detalhe)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Results.Problem`.

#### [ProblemasHttp.PersistenciaIndisponivel](../../src/Finance.Api/Errors/ProblemasHttp.cs#L9)

Retorna erro controlado de dependência SQL indisponível.

Assinatura: `public static IResult PersistenciaIndisponivel()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Criar`.

#### [ProblemasHttp.ConcorrenciaPersistente](../../src/Finance.Api/Errors/ProblemasHttp.cs#L12)

Retorna erro de operação que não venceu conflitos concorrentes.

Assinatura: `public static IResult ConcorrenciaPersistente()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Criar`.

#### [ProblemasHttp.Interno](../../src/Finance.Api/Errors/ProblemasHttp.cs#L15)

Produz resposta genérica de falha interna sem expor detalhes do servidor.

Assinatura: `public static IResult Interno()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Criar`.

#### [ProblemasHttp.NaoEncontrada](../../src/Finance.Api/Errors/ProblemasHttp.cs#L18)

Retorna erro de conta não encontrada no laboratório.

Assinatura: `public static IResult NaoEncontrada()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Criar`.

#### [ProblemasHttp.TitularInvalido](../../src/Finance.Api/Errors/ProblemasHttp.cs#L21)

Retorna erro para titular que viola o contrato.

Assinatura: `public static IResult TitularInvalido()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Criar`.

#### [ProblemasHttp.Entrada](../../src/Finance.Api/Errors/ProblemasHttp.cs#L24)

Traduz uma falha de entrada para resposta HTTP.

Assinatura: `public static RequisicaoInvalidaException Entrada(string codigo, string detalhe, int status = 400)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

### `RequisicaoInvalidaException` — classe

Herda/implementa: `: Exception(detalhe)`.

**Construtor primário / dados posicionais:** `RequisicaoInvalidaException(int status, string codigo, string detalhe)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [RequisicaoInvalidaException.Resultado](../../src/Finance.Api/Errors/ProblemasHttp.cs#L32)

Obtém o resultado HTTP associado à exceção de requisição inválida.

Assinatura: `public IResult Resultado()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ProblemasHttp.Criar`.


<a id="arquivo-27"></a>
## Program.cs

Arquivo: [src/Finance.Api/Program.cs](../../src/Finance.Api/Program.cs)

Ponto de entrada da API: lê configuração, registra dependências, monta middleware, registra rotas e inicia o servidor. O corpo está em instruções de nível superior.

### `Program` — classe

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-28"></a>
## AssemblyInfo.cs

Arquivo: [src/Finance.Api/Properties/AssemblyInfo.cs](../../src/Finance.Api/Properties/AssemblyInfo.cs)

Atributos do assembly; não contém uma classe de negócio nem um fluxo executável próprio.

Este arquivo contém atributos ou código sem declaração própria de tipo.


<a id="arquivo-29"></a>
## LeitorExtrato.cs

Arquivo: [src/Finance.Api/Serialization/LeitorExtrato.cs](../../src/Finance.Api/Serialization/LeitorExtrato.cs)

Lê e valida os parâmetros da consulta de extrato do laboratório.

### `LeitorExtrato` — classe

#### [LeitorExtrato.Ler](../../src/Finance.Api/Serialization/LeitorExtrato.cs#L6)

Lê e interpreta os dados do contrato/componente; parâmetros e chamadas abaixo mostram a fonte exata.

Assinatura: `public static ContinuacaoExtrato? Ler(IQueryCollection query)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `query.Keys.Any`, `query.TryGetValue`, `Guid.TryParseExact`, `ProblemasHttp.Entrada`.

Rejeições explícitas no corpo: `throw ProblemasHttp.Entrada("parametro_extrato_invalido", "Informe posicao e antes válidos, juntos e sem parâmetros adicionais.");`.


<a id="arquivo-30"></a>
## LeitorListagemContas.cs

Arquivo: [src/Finance.Api/Serialization/LeitorListagemContas.cs](../../src/Finance.Api/Serialization/LeitorListagemContas.cs)

Lê/valida busca, paginação e verificação de ID da listagem de contas.

### `LeitorListagemContas` — classe

#### [LeitorListagemContas.Ler](../../src/Finance.Api/Serialization/LeitorListagemContas.cs#L9)

Lê e interpreta os dados do contrato/componente; parâmetros e chamadas abaixo mostram a fonte exata.

Assinatura: `public static ConsultaContas Ler(IQueryCollection query)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Invalida`, `query["busca"].ToString().Trim`, `query["busca"].ToString`, `busca.Contains`, `query.ContainsKey`, `query["pagina"].ToString`, `texto.Any`, `int.TryParse`, `query["verificarId"].ToString`, `Guid.TryParseExact`.

Rejeições explícitas no corpo: `throw Invalida();`; `throw Invalida();`; `throw Invalida();`; `throw Invalida();`.

#### [LeitorListagemContas.Invalida](../../src/Finance.Api/Serialization/LeitorListagemContas.cs#L36)

Constrói a falha de parâmetros inválidos da listagem.

Assinatura: `internal static RequisicaoInvalidaException Invalida()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ProblemasHttp.Entrada`.


<a id="arquivo-31"></a>
## LeitorRequisicao.cs

Arquivo: [src/Finance.Api/Serialization/LeitorRequisicao.cs](../../src/Finance.Api/Serialization/LeitorRequisicao.cs)

Valida o corpo JSON e os identificadores aceitos pelas rotas do laboratório.

### `LeitorRequisicao` — classe

#### [LeitorRequisicao.LerCampo](../../src/Finance.Api/Serialization/LeitorRequisicao.cs#L9)

Lê o campo permitido do JSON e rejeita estruturas/formatos inválidos.

Assinatura: `public static async Task<string> LerCampo(HttpRequest request, string campo)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `MediaTypeHeaderValue.TryParse`, `string.Equals`, `media.Parameters.Any`, `.Trim`, `ProblemasHttp.Entrada`, `JsonDocument.ParseAsync`, `document.RootElement.EnumerateObject().ToArray`, `document.RootElement.EnumerateObject`, `propriedades.Any`, `document.RootElement.TryGetProperty`, `value.GetString`.

Rejeições explícitas no corpo: `throw ProblemasHttp.Entrada("tipo_conteudo_invalido", "Use application/json com codificação UTF-8.", 415);`; `throw ProblemasHttp.Entrada("requisicao_invalida", "O corpo deve conter um objeto JSON válido.");`; `throw ProblemasHttp.Entrada("requisicao_invalida", "O corpo deve ser um objeto JSON.");`; `throw ProblemasHttp.Entrada("requisicao_invalida", "Há campos desconhecidos ou repetidos na solicitação.");`; `throw ProblemasHttp.Entrada(campo == "titular" ? "titular_invalido" : "valor_invalido", $"O campo {campo} é obrigatório e deve ser texto.");`.

#### [LeitorRequisicao.LerId](../../src/Finance.Api/Serialization/LeitorRequisicao.cs#L44)

Valida e converte o identificador da rota.

Assinatura: `public static Guid LerId(string id)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Guid.TryParseExact`, `ProblemasHttp.Entrada`.

Rejeições explícitas no corpo: `throw ProblemasHttp.Entrada("identificador_invalido", "Use um identificador de conta válido com hífens.");`.


<a id="arquivo-32"></a>
## ValorMonetarioTexto.cs

Arquivo: [src/Finance.Api/Serialization/ValorMonetarioTexto.cs](../../src/Finance.Api/Serialization/ValorMonetarioTexto.cs)

Interpreta valores monetários textuais sem arredondamento silencioso no contrato do laboratório.

### `ValorMonetarioTexto` — classe

#### [ValorMonetarioTexto.ValidarFormato](../../src/Finance.Api/Serialization/ValorMonetarioTexto.cs#L9)

Valida a sintaxe textual do dinheiro antes da conversão numérica.

Assinatura: `public static void ValidarFormato(string texto)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Regex.IsMatch`, `ProblemasHttp.Entrada`.

Rejeições explícitas no corpo: `throw ProblemasHttp.Entrada("valor_invalido", "Informe o valor como texto decimal, com ponto e sem separador de milhar.");`.

#### [ValorMonetarioTexto.ConverterExatamente](../../src/Finance.Api/Serialization/ValorMonetarioTexto.cs#L16)

Converte o texto em decimal somente se o valor puder ser representado exatamente.

Assinatura: `public static decimal ConverterExatamente(string texto)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `decimal.TryParse`, `Normalizar`, `valor.ToString`, `ProblemasHttp.Entrada`.

Rejeições explícitas no corpo: `throw ProblemasHttp.Entrada("valor_invalido", "O valor informado não pode ser representado exatamente.");`.

#### [ValorMonetarioTexto.Normalizar](../../src/Finance.Api/Serialization/ValorMonetarioTexto.cs#L27)

Remove espaços/normaliza representação e aplica os limites definidos no componente.

Assinatura: `private static string Normalizar(string texto)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `texto.StartsWith`, `(negativo ? texto[1..] : texto).Split`, `partes[0].TrimStart`, `partes[1].TrimEnd`.


<a id="arquivo-33"></a>
## ContasService.cs

Arquivo: [src/Finance.Api/Services/ContasService.cs](../../src/Finance.Api/Services/ContasService.cs)

Fachada da API que encaminha operações do laboratório para persistência.

### `ContasService` — classe

**Construtor primário / dados posicionais:** `ContasService(ContasSqlServer contas)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [ContasService.CriarAsync](../../src/Finance.Api/Services/ContasService.cs#L8)

Cria uma conta fictícia e persiste seu estado inicial.

Assinatura: `public async Task<ContaResponse> CriarAsync(string titular, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `contas.CriarAsync`, `ContaResponse.De`.

#### [ContasService.ConsultarAsync](../../src/Finance.Api/Services/ContasService.cs#L13)

Consulta dados no componente indicado; nos serviços SQL executa a leitura, na fachada delega para persistência.

Assinatura: `public async Task<ContaResponse?> ConsultarAsync(Guid id, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `contas.ConsultarAsync`, `ContaResponse.De`.

#### [ContasService.MovimentarAsync](../../src/Finance.Api/Services/ContasService.cs#L18)

Executa depósito/saque fictício preservando saldo e histórico conforme concorrência e validação.

Assinatura: `public async Task<ContaResponse?> MovimentarAsync(Guid id, string valor, bool saque, CancellationToken cancellationToken)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `contas.MovimentarAsync`, `ValorMonetarioTexto.ConverterExatamente`, `ContaResponse.De`.

