# Catálogo: Finance.Mobile.Core

Revisão do código: 05/12/2026. [Índice](README.md) · [Guia explicado](../entenda-o-winnie.md).

Cada entrada aponta ao arquivo original. Assinaturas, membros e chamadas foram extraídos da sintaxe C# (Roslyn); as explicações descrevem o papel dos componentes. Chamadas listadas não representam necessariamente ordem de execução: podem estar em ramos, lambdas ou condições. `public` é acesso externo; `private` restringe ao tipo; `protected` permite classes derivadas.

- [Api/ClienteAssistente.cs](#arquivo-1)
- [Api/Sessao.cs](#arquivo-2)
- [Apresentacao/DashboardAggregator.cs](#arquivo-3)
- [Apresentacao/DashboardModels.cs](#arquivo-4)
- [Apresentacao/DashboardSyncService.cs](#arquivo-5)
- [Apresentacao/MensagemDeFalha.cs](#arquivo-6)
- [Apresentacao/ValorDigitado.cs](#arquivo-7)
- [Captura/IdentidadeObservacao.cs](#arquivo-8)

<a id="arquivo-1"></a>
## ClienteAssistente.cs

Arquivo: [src/Finance.Mobile.Core/Api/ClienteAssistente.cs](../../src/Finance.Mobile.Core/Api/ClienteAssistente.cs)

Cliente HTTP portátil do Android: JSON, token, renovação, proteção contra troca de sessão e falhas HTTP.

### `FalhaApi` — classe

Herda/implementa: `: Exception(status switch { HttpStatusCode.Unauthorized => "Entre novamente. Confira a senha e a confirmacao do email.", HttpStatusCode.TooManyRequests => "Muitas tentativas. Aguarde um minuto.", HttpStatusCode.PreconditionFailed => "Registro alterado. Recarregue antes de salvar.", HttpStatusCode.ServiceUnavailable => "Servico indisponivel. Verifique a API e o email local.", _ => "Nao foi possivel concluir. Confira os campos informados." })`.

**Construtor primário / dados posicionais:** `FalhaApi(HttpStatusCode status, TimeSpan? retryAfter = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Status](../../src/Finance.Mobile.Core/Api/ClienteAssistente.cs#L14) | `public HttpStatusCode Status { get; } = status;` |
| [RetryAfter](../../src/Finance.Mobile.Core/Api/ClienteAssistente.cs#L14) | `public TimeSpan? RetryAfter { get; } = retryAfter;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `RespostaApi` — record (contrato de dados)

**Construtor primário / dados posicionais:** `RespostaApi(JsonElement Dados, string? ETag)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ClienteAssistente` — classe

**Construtor primário / dados posicionais:** `ClienteAssistente(HttpClient http, Sessao sessao)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private readonly SemaphoreSlim renovacao = new(1, 1);`

#### [ClienteAssistente.Enviar](../../src/Finance.Mobile.Core/Api/ClienteAssistente.cs#L19)

Envia os dados pelo transporte deste componente: HTTP no cliente móvel, SMTP no EmailSender ou fila no JobService.

Assinatura: `public async Task<RespostaApi> Enviar(HttpMethod method, string rota, object? body = null, bool autenticado = true, string? etag = null)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Requisitar`, `response.Dispose`, `renovacao.WaitAsync`, `refresh.Content.ReadFromJsonAsync<Tokens>`, `sessao.Renovar`, `renovacao.Release`, `response.Content.ReadAsStringAsync`, `string.IsNullOrWhiteSpace`, `JsonSerializer.Deserialize<JsonElement>`, `.ToString`.

Rejeições explícitas no corpo: `throw new FalhaApi(HttpStatusCode.Unauthorized);`; `throw new FalhaApi(HttpStatusCode.Unauthorized);`; `throw new FalhaApi(refresh.StatusCode);`; `throw new FalhaApi(HttpStatusCode.Unauthorized);`; `throw new FalhaApi(HttpStatusCode.Unauthorized);`.

#### [ClienteAssistente.Entrar](../../src/Finance.Mobile.Core/Api/ClienteAssistente.cs#L55)

Estabelece uma sessão; no cliente chama o login HTTP, na Sessao valida e guarda tokens.

Assinatura: `public async Task Entrar(string email, string password)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Enviar`, `sessao.Entrar`, `response.Dados.GetProperty("accessToken").GetString`, `response.Dados.GetProperty`, `response.Dados.GetProperty("refreshToken").GetString`.

#### [ClienteAssistente.Sair](../../src/Finance.Mobile.Core/Api/ClienteAssistente.cs#L60)

Encerra sessão ou coordena a saída da tela; veja chamadas para limpeza local e revogação.

Assinatura: `public Task Sair()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `sessao.Sair`, `Requisitar`.

Rejeições explícitas no corpo: `throw new HttpRequestException("Revogacao nao confirmada.");`.

#### [ClienteAssistente.Requisitar](../../src/Finance.Mobile.Core/Api/ClienteAssistente.cs#L65)

Monta requisição com JSON, token e ETag quando necessário.

Assinatura: `private Task<HttpResponseMessage> Requisitar(HttpMethod method, string rota, object? body, Tokens? tokens, string? etag)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `JsonContent.Create`, `request.Headers.TryAddWithoutValidation`, `Executar`.

#### [ClienteAssistente.Executar](../../src/Finance.Mobile.Core/Api/ClienteAssistente.cs#L73)

Executa a operação do componente, controlando recursos e/ou convertendo exceções conforme as chamadas e cláusulas do método.

Assinatura: `private async Task<HttpResponseMessage> Executar(HttpRequestMessage request)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `http.SendAsync`.


<a id="arquivo-2"></a>
## Sessao.cs

Arquivo: [src/Finance.Mobile.Core/Api/Sessao.cs](../../src/Finance.Mobile.Core/Api/Sessao.cs)

Tokens e ciclo da sessão local; abstrai o armazenamento por ICredenciais.

### `Tokens` — record (contrato de dados)

**Construtor primário / dados posicionais:** `Tokens(string AccessToken, string RefreshToken)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `ICredenciais` — interface (contrato de implementação)

#### [ICredenciais.Ler](../../src/Finance.Mobile.Core/Api/Sessao.cs#L3)

Lê e interpreta os dados do contrato/componente; parâmetros e chamadas abaixo mostram a fonte exata.

Assinatura: `Tokens? Ler()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

#### [ICredenciais.Salvar](../../src/Finance.Mobile.Core/Api/Sessao.cs#L3)

Persiste os dados sob responsabilidade deste componente; em RevisaoService também traduz conflitos de concorrência.

Assinatura: `void Salvar(Tokens tokens)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

#### [ICredenciais.Limpar](../../src/Finance.Mobile.Core/Api/Sessao.cs#L3)

Remove o estado armazenado sob responsabilidade deste componente, por exemplo tokens ou preferências da pessoa.

Assinatura: `void Limpar()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.

### `Sessao` — classe

**Construtor primário / dados posicionais:** `Sessao(ICredenciais credenciais)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Atual](../../src/Finance.Mobile.Core/Api/Sessao.cs#L6) | `public Tokens? Atual => credenciais.Ler();` |
| [Geracao](../../src/Finance.Mobile.Core/Api/Sessao.cs#L7) | `public long Geracao { get; private set; }` |
| [RevogacaoPendente](../../src/Finance.Mobile.Core/Api/Sessao.cs#L9) | `public bool RevogacaoPendente { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Sessao.Renovar](../../src/Finance.Mobile.Core/Api/Sessao.cs#L8)

Troca tokens apenas se a sessão original ainda for a atual.

Assinatura: `public bool Renovar(Tokens anterior, Tokens novo)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `credenciais.Salvar`.

#### [Sessao.Entrar](../../src/Finance.Mobile.Core/Api/Sessao.cs#L10)

Estabelece uma sessão; no cliente chama o login HTTP, na Sessao valida e guarda tokens.

Assinatura: `public void Entrar(Tokens tokens)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `credenciais.Salvar`.

Rejeições explícitas no corpo: `throw new ArgumentException("Credenciais incompletas.", nameof(tokens));`.

#### [Sessao.Sair](../../src/Finance.Mobile.Core/Api/Sessao.cs#L16)

Encerra sessão ou coordena a saída da tela; veja chamadas para limpeza local e revogação.

Assinatura: `public async Task Sair(Func<Tokens, Task> revogar)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `credenciais.Limpar`, `revogar`.


<a id="arquivo-3"></a>
## DashboardAggregator.cs

Arquivo: [src/Finance.Mobile.Core/Apresentacao/DashboardAggregator.cs](../../src/Finance.Mobile.Core/Apresentacao/DashboardAggregator.cs)

Separa contas bancárias/cartões, calcula totais por moeda e mascara identificadores.

### `DashboardAggregator` — classe

#### [DashboardAggregator.Create](../../src/Finance.Mobile.Core/Apresentacao/DashboardAggregator.cs#L5)

Agrupa contas por tipo/moeda e cria snapshot do dashboard sem somar cartões ao dinheiro disponível.

Assinatura: `public static DashboardSnapshot Create( IEnumerable<AccountSummary> accounts, int pendingCount, SyncState state, DateTimeOffset? updatedAt, string? warning = null)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `accounts.ToArray`, `all .Where(x => string.Equals(x.Type, "BANK", StringComparison.OrdinalIgnoreCase)) .ToArray`, `all .Where`, `string.Equals`, `all .Where(x => string.Equals(x.Type, "CREDIT", StringComparison.OrdinalIgnoreCase)) .ToArray`, `bankAccounts .GroupBy(x => x.Currency, StringComparer.OrdinalIgnoreCase) .Select(x => new MoneySummary(x.Key, x.Sum(item => item.Balance))) .ToArray`, `bankAccounts .GroupBy(x => x.Currency, StringComparer.OrdinalIgnoreCase) .Select`, `bankAccounts .GroupBy`, `x.Sum`.

#### [DashboardAggregator.Mask](../../src/Finance.Mobile.Core/Apresentacao/DashboardAggregator.cs#L34)

Oculta o início do número e mantém até os quatro caracteres finais.

Assinatura: `public static string Mask(string? value)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `value.Trim`.


<a id="arquivo-4"></a>
## DashboardModels.cs

Arquivo: [src/Finance.Mobile.Core/Apresentacao/DashboardModels.cs](../../src/Finance.Mobile.Core/Apresentacao/DashboardModels.cs)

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


<a id="arquivo-5"></a>
## DashboardSyncService.cs

Arquivo: [src/Finance.Mobile.Core/Apresentacao/DashboardSyncService.cs](../../src/Finance.Mobile.Core/Apresentacao/DashboardSyncService.cs)

Coordena sincronização por conexão/conta no núcleo portátil; acumula importações e falhas sem parar nas primeiras contas malsucedidas.

### `SyncSourceResult` — record (contrato de dados)

**Construtor primário / dados posicionais:** `SyncSourceResult( string Source, int NewTransactions, bool Succeeded, string? Error = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `DashboardSyncResult` — record (contrato de dados)

**Construtor primário / dados posicionais:** `DashboardSyncResult( IReadOnlyList<SyncSourceResult> Sources)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [NewTransactions](../../src/Finance.Mobile.Core/Apresentacao/DashboardSyncService.cs#L15) | `public int NewTransactions => Sources.Sum(x => x.NewTransactions);` |
| [Failures](../../src/Finance.Mobile.Core/Apresentacao/DashboardSyncService.cs#L16) | `public int Failures => Sources.Count(x => !x.Succeeded);` |
| [Succeeded](../../src/Finance.Mobile.Core/Apresentacao/DashboardSyncService.cs#L17) | `public bool Succeeded => Sources.Count > 0 && Failures == 0;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `DashboardSyncService` — classe

**Construtor primário / dados posicionais:** `DashboardSyncService(ClienteAssistente api)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [DashboardSyncService.SynchronizeAsync](../../src/Finance.Mobile.Core/Apresentacao/DashboardSyncService.cs#L22)

Percorre conexões/contas, sincroniza cada uma, preserva contagens de sucesso e continua após falhas individuais.

Assinatura: `public async Task<DashboardSyncResult> SynchronizeAsync(CancellationToken cancellationToken = default)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `api.Enviar`, `connections.Dados.EnumerateArray`, `cancellationToken.ThrowIfCancellationRequested`, `connection.GetProperty("id").GetString`, `connection.GetProperty`, `string.IsNullOrWhiteSpace`, `connection.GetProperty("instituicao").GetString`, `accounts.Dados.GetProperty("contas").EnumerateArray`, `accounts.Dados.GetProperty`, `account.GetProperty("id").GetString`, `account.GetProperty`, `transactions.Dados.TryGetProperty`, `cursor.GetString`, `count.GetInt32` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-6"></a>
## MensagemDeFalha.cs

Arquivo: [src/Finance.Mobile.Core/Apresentacao/MensagemDeFalha.cs](../../src/Finance.Mobile.Core/Apresentacao/MensagemDeFalha.cs)

Traduz exceções da API/rede em mensagens curtas para a pessoa (sessão expirada, sem conexão, erro genérico).

### `MensagemDeFalha` — classe

**Estado interno / constantes:**

- `public const string SemConexao = "Sem conexão com a API. Confira se a API está em execução no PC e se o celular está conectado ao PC pelo ADB (USB ou depuração sem fio) com a ponte ativa.";`
- `public const string SessaoExpirada = "Sua sessão expirou. Entre novamente para continuar.";`

#### [MensagemDeFalha.Para](../../src/Finance.Mobile.Core/Apresentacao/MensagemDeFalha.cs#L11)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `public static string Para(Exception exception)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.


<a id="arquivo-7"></a>
## ValorDigitado.cs

Arquivo: [src/Finance.Mobile.Core/Apresentacao/ValorDigitado.cs](../../src/Finance.Mobile.Core/Apresentacao/ValorDigitado.cs)

Converte entrada monetária da tela com vírgula/ponto e valida precisão sem usar double.

### `ValorDigitado` — classe

#### [ValorDigitado.TentarConverter](../../src/Finance.Mobile.Core/Apresentacao/ValorDigitado.cs#L8)

Tenta interpretar entrada monetária da tela e retorna sucesso/valor ou mensagem sem arredondar silenciosamente.

Assinatura: `public static bool TentarConverter(string? texto, out string valor)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `.Trim().Replace`, `.Trim`, `Regex.IsMatch`, `entrada.Split`, `partes[0].TrimStart`, `partes[1].PadRight`, `decimal.TryParse`, `numero.ToString`.


<a id="arquivo-8"></a>
## IdentidadeObservacao.cs

Arquivo: [src/Finance.Mobile.Core/Captura/IdentidadeObservacao.cs](../../src/Finance.Mobile.Core/Captura/IdentidadeObservacao.cs)

Identifica ocorrências de notificações para distinguir reentrega de um novo evento.

### `Ocorrencia` — record (contrato de dados)

**Construtor primário / dados posicionais:** `Ocorrencia(Guid EventoId, long PostTime, string Hash, DateTimeOffset PrimeiroRecebimento, bool Removida, Guid? Relacionado)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `IdentidadeObservacao` — classe

#### [IdentidadeObservacao.Receber](../../src/Finance.Mobile.Core/Captura/IdentidadeObservacao.cs#L5)

Processa uma ocorrência recebida e sua identidade; no armazenamento, adiciona o envelope à fila protegida.

Assinatura: `public static Ocorrencia Receber(Ocorrencia? anterior, long postTime, string hash, DateTimeOffset agora)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Guid.NewGuid`.

