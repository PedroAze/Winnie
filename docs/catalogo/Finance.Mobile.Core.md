# Catálogo: Finance.Mobile.Core

Revisão do código: 12/12/2026. [Índice](README.md) · [Guia explicado](../entenda-o-winnie.md).

Cada entrada aponta ao arquivo original. Assinaturas, membros e chamadas foram extraídos da sintaxe C# (Roslyn); as explicações descrevem o papel dos componentes. Chamadas listadas não representam necessariamente ordem de execução: podem estar em ramos, lambdas ou condições. `public` é acesso externo; `private` restringe ao tipo; `protected` permite classes derivadas.

- [Api/AssistantClient.cs](#arquivo-1)
- [Api/Session.cs](#arquivo-2)
- [Capture/NotificationEnvelope.cs](#arquivo-3)
- [Capture/NotificationIdentity.cs](#arquivo-4)
- [Presentation/AssistantLabels.cs](#arquivo-5)
- [Presentation/DashboardAggregator.cs](#arquivo-6)
- [Presentation/DashboardModels.cs](#arquivo-7)
- [Presentation/DashboardSyncService.cs](#arquivo-8)
- [Presentation/FailureMessage.cs](#arquivo-9)
- [Presentation/TypedAmount.cs](#arquivo-10)

<a id="arquivo-1"></a>
## AssistantClient.cs

Arquivo: [src/Finance.Mobile.Core/Api/AssistantClient.cs](../../src/Finance.Mobile.Core/Api/AssistantClient.cs)

Cliente HTTP portátil do Android: JSON, token, renovação, proteção contra troca de sessão e falhas HTTP.

### `ApiFailure` — classe

Herda/implementa: `: Exception(status switch { HttpStatusCode.Unauthorized => "Entre novamente. Confira a senha e a confirmacao do email.", HttpStatusCode.TooManyRequests => "Muitas tentativas. Aguarde um minuto.", HttpStatusCode.PreconditionFailed => "Registro alterado. Recarregue antes de salvar.", HttpStatusCode.ServiceUnavailable => "Servico indisponivel. Verifique a API e o email local.", _ => "Nao foi possivel concluir. Confira os campos informados." })`.

**Construtor primário / dados posicionais:** `ApiFailure(HttpStatusCode status, TimeSpan? retryAfter = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Status](../../src/Finance.Mobile.Core/Api/AssistantClient.cs#L14) | `public HttpStatusCode Status { get; } = status;` |
| [RetryAfter](../../src/Finance.Mobile.Core/Api/AssistantClient.cs#L14) | `public TimeSpan? RetryAfter { get; } = retryAfter;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ApiResponse` — record (contrato de dados)

**Construtor primário / dados posicionais:** `ApiResponse(JsonElement Data, string? ETag)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `AssistantClient` — classe

**Construtor primário / dados posicionais:** `AssistantClient(HttpClient http, Session session)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private readonly SemaphoreSlim renewal = new(1, 1);`

#### [AssistantClient.Send](../../src/Finance.Mobile.Core/Api/AssistantClient.cs#L19)

Envia os dados pelo transporte deste componente: HTTP no cliente móvel, SMTP no EmailSender ou fila no JobService.

Assinatura: `public async Task<ApiResponse> Send(HttpMethod method, string route, object? body = null, bool authenticated = true, string? etag = null)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SendRequest`, `response.Dispose`, `renewal.WaitAsync`, `refresh.Content.ReadFromJsonAsync<Tokens>`, `session.Renew`, `renewal.Release`, `response.Content.ReadAsStringAsync`, `string.IsNullOrWhiteSpace`, `JsonSerializer.Deserialize<JsonElement>`, `.ToString`.

Rejeições explícitas no corpo: `throw new ApiFailure(HttpStatusCode.Unauthorized);`; `throw new ApiFailure(HttpStatusCode.Unauthorized);`; `throw new ApiFailure(refresh.StatusCode);`; `throw new ApiFailure(HttpStatusCode.Unauthorized);`; `throw new ApiFailure(HttpStatusCode.Unauthorized);`.

#### [AssistantClient.SignIn](../../src/Finance.Mobile.Core/Api/AssistantClient.cs#L55)

Estabelece uma sessão; no cliente chama o login HTTP, na Session valida e guarda tokens.

Assinatura: `public async Task SignIn(string email, string password)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Send`, `session.SignIn`, `response.Data.GetProperty("accessToken").GetString`, `response.Data.GetProperty`, `response.Data.GetProperty("refreshToken").GetString`.

#### [AssistantClient.SignOut](../../src/Finance.Mobile.Core/Api/AssistantClient.cs#L60)

Encerra sessão ou coordena a saída da tela; veja chamadas para limpeza local e revogação.

Assinatura: `public Task SignOut()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `session.SignOut`, `SendRequest`.

Rejeições explícitas no corpo: `throw new HttpRequestException("Revogacao nao confirmada.");`.

#### [AssistantClient.SendRequest](../../src/Finance.Mobile.Core/Api/AssistantClient.cs#L65)

Monta requisição com JSON, token e ETag quando necessário.

Assinatura: `private Task<HttpResponseMessage> SendRequest(HttpMethod method, string route, object? body, Tokens? tokens, string? etag)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `JsonContent.Create`, `request.Headers.TryAddWithoutValidation`, `Execute`.

#### [AssistantClient.Execute](../../src/Finance.Mobile.Core/Api/AssistantClient.cs#L73)

Executa a operação do componente, controlando recursos e/ou convertendo exceções conforme as chamadas e cláusulas do método.

Assinatura: `private async Task<HttpResponseMessage> Execute(HttpRequestMessage request)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `http.SendAsync`.


<a id="arquivo-2"></a>
## Session.cs

Arquivo: [src/Finance.Mobile.Core/Api/Session.cs](../../src/Finance.Mobile.Core/Api/Session.cs)

Tokens e ciclo da sessão local; abstrai o armazenamento por ITokenStore.

### `Tokens` — record (contrato de dados)

**Construtor primário / dados posicionais:** `Tokens(string AccessToken, string RefreshToken)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ITokenStore` — interface (contrato de implementação)

#### [ITokenStore.Read](../../src/Finance.Mobile.Core/Api/Session.cs#L3)

Lê e interpreta os dados do contrato/componente; parâmetros e chamadas abaixo mostram a fonte exata.

Assinatura: `Tokens? Read()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

#### [ITokenStore.Save](../../src/Finance.Mobile.Core/Api/Session.cs#L3)

Persiste os dados sob responsabilidade deste componente; em ReviewService também traduz conflitos de concorrência.

Assinatura: `void Save(Tokens tokens)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

#### [ITokenStore.Clear](../../src/Finance.Mobile.Core/Api/Session.cs#L3)

Remove o estado armazenado sob responsabilidade deste componente, por exemplo tokens ou preferências da pessoa.

Assinatura: `void Clear()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

### `Session` — classe

**Construtor primário / dados posicionais:** `Session(ITokenStore tokenStore)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Current](../../src/Finance.Mobile.Core/Api/Session.cs#L6) | `public Tokens? Current => tokenStore.Read();` |
| [Generation](../../src/Finance.Mobile.Core/Api/Session.cs#L7) | `public long Generation { get; private set; }` |
| [RevocationPending](../../src/Finance.Mobile.Core/Api/Session.cs#L9) | `public bool RevocationPending { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Session.Renew](../../src/Finance.Mobile.Core/Api/Session.cs#L8)

Troca tokens apenas se a sessão original ainda for a atual.

Assinatura: `public bool Renew(Tokens previous, Tokens replacement)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `tokenStore.Save`.

#### [Session.SignIn](../../src/Finance.Mobile.Core/Api/Session.cs#L10)

Estabelece uma sessão; no cliente chama o login HTTP, na Session valida e guarda tokens.

Assinatura: `public void SignIn(Tokens tokens)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `tokenStore.Save`.

Rejeições explícitas no corpo: `throw new ArgumentException("Credenciais incompletas.", nameof(tokens));`.

#### [Session.SignOut](../../src/Finance.Mobile.Core/Api/Session.cs#L16)

Encerra sessão ou coordena a saída da tela; veja chamadas para limpeza local e revogação.

Assinatura: `public async Task SignOut(Func<Tokens, Task> revoke)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `tokenStore.Clear`, `revoke`.


<a id="arquivo-3"></a>
## NotificationEnvelope.cs

Arquivo: [src/Finance.Mobile.Core/Capture/NotificationEnvelope.cs](../../src/Finance.Mobile.Core/Capture/NotificationEnvelope.cs)

Envelope da notificação guardado na fila do aparelho; renomeia ao ler os campos gravados em português antes do refactor 4b.

### `NotificationEnvelope` — classe

**Estado interno / constantes:**

- `private static readonly Dictionary<string, string> OldNames = new(StringComparer.Ordinal) { ["eventoId"] = "eventId", ["instalacaoId"] = "installationId", ["banco"] = "bank", ["pacote"] = "packag…`

#### [NotificationEnvelope.WithCurrentNames](../../src/Finance.Mobile.Core/Capture/NotificationEnvelope.cs#L30)

Renomeia os campos de um envelope gravado antes do 4b para os nomes atuais, sem mexer nos valores.

Assinatura: `public static JsonElement WithCurrentNames(JsonElement envelope)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `envelope.EnumerateObject`, `OldNames.GetValueOrDefault`, `JsonNode.Parse`, `field.Value.GetRawText`, `JsonSerializer.SerializeToElement`.


<a id="arquivo-4"></a>
## NotificationIdentity.cs

Arquivo: [src/Finance.Mobile.Core/Capture/NotificationIdentity.cs](../../src/Finance.Mobile.Core/Capture/NotificationIdentity.cs)

Identifica ocorrências de notificações para distinguir reentrega de um novo evento.

### `Occurrence` — record (contrato de dados)

**Construtor primário / dados posicionais:** `Occurrence(Guid EventId, long PostTime, string Hash, DateTimeOffset FirstReceivedAt, bool Removed, Guid? Related)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `NotificationIdentity` — classe

#### [NotificationIdentity.Receive](../../src/Finance.Mobile.Core/Capture/NotificationIdentity.cs#L5)

Processa uma ocorrência recebida e sua identidade; no armazenamento, adiciona o envelope à fila protegida.

Assinatura: `public static Occurrence Receive(Occurrence? previous, long postTime, string hash, DateTimeOffset now)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Guid.NewGuid`.


<a id="arquivo-5"></a>
## AssistantLabels.cs

Arquivo: [src/Finance.Mobile.Core/Presentation/AssistantLabels.cs](../../src/Finance.Mobile.Core/Presentation/AssistantLabels.cs)

Rótulos em português para os códigos em inglês que a API grava (categorias, sentido, estados); a tela nunca envia rótulo no lugar de código.

### `LabeledOption` — record (contrato de dados)

**Construtor primário / dados posicionais:** `LabeledOption(string Code, string Label)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `AssistantLabels` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [OpenFinanceCategories](../../src/Finance.Mobile.Core/Presentation/AssistantLabels.cs#L15) | `public static IReadOnlyList<LabeledOption> OpenFinanceCategories { get; } = [ new("food", "Alimentação"), new("housing", "Moradia"), new("transport", "Transporte"), new("health", "Saúde"), new("education", "Educação"), new("l… (ver código)` |
| [PersonalCategories](../../src/Finance.Mobile.Core/Presentation/AssistantLabels.cs#L24) | `public static IReadOnlyList<LabeledOption> PersonalCategories { get; } = [ new("unidentified", "Não identificada"), new("food", "Alimentação"), new("housing", "Moradia"), new("transport", "Transporte"), new("health", "Saúde")… (ver código)` |
| [Reviews](../../src/Finance.Mobile.Core/Presentation/AssistantLabels.cs#L32) | `public static IReadOnlyList<LabeledOption> Reviews { get; } = [ new("pending", "Pendente"), new("confirmed", "Confirmada"), new("discarded", "Descartada"), new("needs_reconciliation", "Requer conciliação"), ];` |
| [Directions](../../src/Finance.Mobile.Core/Presentation/AssistantLabels.cs#L38) | `public static IReadOnlyList<LabeledOption> Directions { get; } = [new("inflow", "Entrada"), new("outflow", "Saída")];` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `public const string Uncategorized = "Sem categoria";`
- `private static readonly Dictionary<string, string> Others = new(StringComparer.Ordinal) { // Motivos e formas de confirmação das notificações capturadas. ["unsupported_format"] = "Formato ainda n…`

#### [AssistantLabels.Category](../../src/Finance.Mobile.Core/Presentation/AssistantLabels.cs#L54)

Rótulo em português de uma categoria (Open Finance ou pessoal); código desconhecido aparece como veio.

Assinatura: `public static string Category(string? code)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Label`.

#### [AssistantLabels.Review](../../src/Finance.Mobile.Core/Presentation/AssistantLabels.cs#L59)

Rótulo em português de um estado de revisão.

Assinatura: `public static string Review(string? code)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Label`.

#### [AssistantLabels.Describe](../../src/Finance.Mobile.Core/Presentation/AssistantLabels.cs#L62)

Rótulo de motivo, confirmação, procedência da data ou estado; código desconhecido aparece como veio.

Assinatura: `public static string Describe(string? code)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Others.TryGetValue`.

#### [AssistantLabels.IndexOf](../../src/Finance.Mobile.Core/Presentation/AssistantLabels.cs#L66)

Posição do código na lista de opções, para pré-selecionar o seletor da tela.

Assinatura: `public static int IndexOf(IReadOnlyList<LabeledOption> options, string? code)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.Equals`.

#### [AssistantLabels.Label](../../src/Finance.Mobile.Core/Presentation/AssistantLabels.cs#L73)

Procura o rótulo de um código numa lista de opções.

Assinatura: `private static string? Label(IReadOnlyList<LabeledOption> options, string? code)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `options.FirstOrDefault`, `string.Equals`.


<a id="arquivo-6"></a>
## DashboardAggregator.cs

Arquivo: [src/Finance.Mobile.Core/Presentation/DashboardAggregator.cs](../../src/Finance.Mobile.Core/Presentation/DashboardAggregator.cs)

Separa contas bancárias/cartões, calcula totais por moeda e mascara identificadores.

### `DashboardAggregator` — classe

#### [DashboardAggregator.Create](../../src/Finance.Mobile.Core/Presentation/DashboardAggregator.cs#L5)

Monta o objeto de erro HTTP com o status e detalhes permitidos.

Assinatura: `public static DashboardSnapshot Create( IEnumerable<AccountSummary> accounts, int pendingCount, SyncState state, DateTimeOffset? updatedAt, string? warning = null)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `accounts.ToArray`, `all .Where(x => string.Equals(x.Type, "BANK", StringComparison.OrdinalIgnoreCase)) .ToArray`, `all .Where`, `string.Equals`, `all .Where(x => string.Equals(x.Type, "CREDIT", StringComparison.OrdinalIgnoreCase)) .ToArray`, `bankAccounts .GroupBy(x => x.Currency, StringComparer.OrdinalIgnoreCase) .Select(x => new MoneySummary(x.Key, x.Sum(item => item.Balance))) .ToArray`, `bankAccounts .GroupBy(x => x.Currency, StringComparer.OrdinalIgnoreCase) .Select`, `bankAccounts .GroupBy`, `x.Sum`.

#### [DashboardAggregator.Mask](../../src/Finance.Mobile.Core/Presentation/DashboardAggregator.cs#L34)

Oculta o início do número e mantém até os quatro caracteres finais.

Assinatura: `public static string Mask(string? value)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `value.Trim`.


<a id="arquivo-7"></a>
## DashboardModels.cs

Arquivo: [src/Finance.Mobile.Core/Presentation/DashboardModels.cs](../../src/Finance.Mobile.Core/Presentation/DashboardModels.cs)

Records de apresentação e estados Empty/Available/Partial/Unavailable/Stale para o dashboard.

### `SyncState` — enum (opções nomeadas)

Valores: `Empty`, `Available`, `Partial`, `Unavailable`, `Stale`.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `AccountSummary` — record (contrato de dados)

**Construtor primário / dados posicionais:** `AccountSummary( string Institution, string Type, string Name, string MaskedNumber, decimal Balance, string Currency, DateTimeOffset? UpdatedAt)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `MoneySummary` — record (contrato de dados)

**Construtor primário / dados posicionais:** `MoneySummary(string Currency, decimal Total)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PendingSummary` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PendingSummary(int Total, string Label)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `DashboardSnapshot` — record (contrato de dados)

**Construtor primário / dados posicionais:** `DashboardSnapshot( IReadOnlyList<AccountSummary> Accounts, IReadOnlyList<AccountSummary> Cards, IReadOnlyList<MoneySummary> Totals, PendingSummary Pending, SyncState State, DateTimeOffset? UpdatedAt, string? Warning = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-8"></a>
## DashboardSyncService.cs

Arquivo: [src/Finance.Mobile.Core/Presentation/DashboardSyncService.cs](../../src/Finance.Mobile.Core/Presentation/DashboardSyncService.cs)

Coordena sincronização por conexão/conta no núcleo portátil; acumula importações e falhas sem parar nas primeiras contas malsucedidas.

### `SyncSourceResult` — record (contrato de dados)

**Construtor primário / dados posicionais:** `SyncSourceResult( string Source, int NewTransactions, bool Succeeded, string? Error = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `DashboardSyncResult` — record (contrato de dados)

**Construtor primário / dados posicionais:** `DashboardSyncResult( IReadOnlyList<SyncSourceResult> Sources)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [NewTransactions](../../src/Finance.Mobile.Core/Presentation/DashboardSyncService.cs#L15) | `public int NewTransactions => Sources.Sum(x => x.NewTransactions);` |
| [Failures](../../src/Finance.Mobile.Core/Presentation/DashboardSyncService.cs#L16) | `public int Failures => Sources.Count(x => !x.Succeeded);` |
| [Succeeded](../../src/Finance.Mobile.Core/Presentation/DashboardSyncService.cs#L17) | `public bool Succeeded => Sources.Count > 0 && Failures == 0;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `DashboardSyncService` — classe

**Construtor primário / dados posicionais:** `DashboardSyncService(AssistantClient api)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [DashboardSyncService.SynchronizeAsync](../../src/Finance.Mobile.Core/Presentation/DashboardSyncService.cs#L22)

Percorre conexões/contas, sincroniza cada uma, preserva contagens de sucesso e continua após falhas individuais.

Assinatura: `public async Task<DashboardSyncResult> SynchronizeAsync(CancellationToken cancellationToken = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `api.Send`, `connections.Data.EnumerateArray`, `cancellationToken.ThrowIfCancellationRequested`, `connection.GetProperty("id").GetString`, `connection.GetProperty`, `string.IsNullOrWhiteSpace`, `connection.GetProperty("institution").GetString`, `accounts.Data.GetProperty("accounts").EnumerateArray`, `accounts.Data.GetProperty`, `account.GetProperty("id").GetString`, `account.GetProperty`, `transactions.Data.TryGetProperty`, `cursor.GetString`, `count.GetInt32` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-9"></a>
## FailureMessage.cs

Arquivo: [src/Finance.Mobile.Core/Presentation/FailureMessage.cs](../../src/Finance.Mobile.Core/Presentation/FailureMessage.cs)

Traduz exceções da API/rede em mensagens curtas para a pessoa (sessão expirada, sem conexão, erro genérico).

### `FailureMessage` — classe

**Estado interno / constantes:**

- `public const string Offline = "Sem conexão com a API. Confira se a API está em execução no PC e se o celular está conectado ao PC pelo ADB (USB ou depuração sem fio) com a ponte ativa.";`
- `public const string SessionExpired = "Sua sessão expirou. Entre novamente para continuar.";`

#### [FailureMessage.Of](../../src/Finance.Mobile.Core/Presentation/FailureMessage.cs#L11)

Converte uma exceção em mensagem curta para a pessoa (sessão expirada, sem conexão ou mensagem da API).

Assinatura: `public static string Of(Exception exception)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.


<a id="arquivo-10"></a>
## TypedAmount.cs

Arquivo: [src/Finance.Mobile.Core/Presentation/TypedAmount.cs](../../src/Finance.Mobile.Core/Presentation/TypedAmount.cs)

Converte entrada monetária da tela com vírgula/ponto e valida precisão sem usar double.

### `TypedAmount` — classe

#### [TypedAmount.TryParse](../../src/Finance.Mobile.Core/Presentation/TypedAmount.cs#L8)

Tenta interpretar entrada monetária da tela e retorna sucesso/valor ou mensagem sem arredondar silenciosamente.

Assinatura: `public static bool TryParse(string? text, out string amount)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `.Trim().Replace`, `.Trim`, `Regex.IsMatch`, `input.Split`, `parts[0].TrimStart`, `parts[1].PadRight`, `decimal.TryParse`, `number.ToString`.

