# Catálogo: Finance.Android

Revisão do código: 12/12/2026. [Índice](README.md) · [Guia explicado](../entenda-o-winnie.md).

Cada entrada aponta ao arquivo original. Assinaturas, membros e chamadas foram extraídos da sintaxe C# (Roslyn); as explicações descrevem o papel dos componentes. Chamadas listadas não representam necessariamente ordem de execução: podem estar em ramos, lambdas ou condições. `public` é acesso externo; `private` restringe ao tipo; `protected` permite classes derivadas.

- [AppServices.cs](#arquivo-1)
- [Capture/CaptureState.cs](#arquivo-2)
- [Capture/FinanceNotificationListener.cs](#arquivo-3)
- [MainActivity.cs](#arquivo-4)
- [Persistence/SqliteQueue.cs](#arquivo-5)
- [Preferences/DisplayPreferencesStore.cs](#arquivo-6)
- [Screens/CategoryAnalysisActivity.cs](#arquivo-7)
- [Screens/CategoryRulesActivity.cs](#arquivo-8)
- [Screens/ConnectOpenFinanceActivity.cs](#arquivo-9)
- [Screens/DashboardActivity.cs](#arquivo-10)
- [Screens/HistoryActivity.cs](#arquivo-11)
- [Screens/LoginActivity.cs](#arquivo-12)
- [Screens/OpenFinanceActivity.cs](#arquivo-13)
- [Screens/PasswordRecoveryActivity.cs](#arquivo-14)
- [Screens/PreferencesActivity.cs](#arquivo-15)
- [Screens/ProfileActivity.cs](#arquivo-16)
- [Screens/ReviewActivity.cs](#arquivo-17)
- [Screens/ScreenBase.cs](#arquivo-18)
- [Screens/SignUpActivity.cs](#arquivo-19)
- [Screens/SourcesActivity.cs](#arquivo-20)
- [Screens/TransactionDetailActivity.cs](#arquivo-21)
- [Security/ProtectedCredentials.cs](#arquivo-22)
- [Sync/UploadJobService.cs](#arquivo-23)

<a id="arquivo-1"></a>
## AppServices.cs

Arquivo: [src/Finance.Android/AppServices.cs](../../src/Finance.Android/AppServices.cs)

Monta a sessão e o cliente HTTP compartilhados pelo app; a URL atual aponta para HTTPS local na porta 5081.

### `AppServices` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Session](../../src/Finance.Android/AppServices.cs#L6) | `public static Session Session { get; } = new(new ProtectedCredentials(Application.Context));` |
| [Api](../../src/Finance.Android/AppServices.cs#L7) | `public static AssistantClient Api { get; } = new(new HttpClient(new Xamarin.Android.Net.AndroidMessageHandler()) { BaseAddress = new Uri("https://localhost:5081/api/assistant/"), Timeout = TimeSpan.FromSeconds(30) }, Session);` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-2"></a>
## CaptureState.cs

Arquivo: [src/Finance.Android/Capture/CaptureState.cs](../../src/Finance.Android/Capture/CaptureState.cs)

Controla usuário, instalação, bancos escolhidos e permissão da captura legada em preferências Android.

### `CaptureState` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Prefs](../../src/Finance.Android/Capture/CaptureState.cs#L7) | `private static ISharedPreferences Prefs => Application.Context.GetSharedPreferences("captura", FileCreationMode.Private)!;` |
| [Person](../../src/Finance.Android/Capture/CaptureState.cs#L8) | `public static string Person => Prefs.GetString("pessoa", "")!;` |
| [Installation](../../src/Finance.Android/Capture/CaptureState.cs#L9) | `public static string Installation => Prefs.GetString("instalacao_" + Person, "")!;` |
| [Sources](../../src/Finance.Android/Capture/CaptureState.cs#L10) | `public static string Sources => Prefs.GetString("origens_" + Person, "")!;` |
| [IsActive](../../src/Finance.Android/Capture/CaptureState.cs#L11) | `public static bool IsActive => Prefs.GetBoolean("ativa", false);` |
| [Error](../../src/Finance.Android/Capture/CaptureState.cs#L12) | `public static string Error { get => Prefs.GetString("erro", "")!; set => Prefs.Edit()!.PutString("erro", value)!.Commit(); }` |
| [IsAllowed](../../src/Finance.Android/Capture/CaptureState.cs#L13) | `public static bool IsAllowed { get { var component = new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(FinanceNotificationListener))); if (OperatingSystem.IsAndroidVersionAtLeast(27)) return ((Notificatio… (ver código)` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `public static readonly IReadOnlyDictionary<string, string> Packages = new Dictionary<string, string> { ["nubank"] = "com.nu.production", ["itau"] = "com.itau", ["bradesco"] = "com.bradesco" };`

#### [CaptureState.Identify](../../src/Finance.Android/Capture/CaptureState.cs#L24)

Associa a captura à pessoa e cria o identificador de instalação local quando necessário; troca de pessoa pausa a captura.

Assinatura: `public static void Identify(string person)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Pause`, `Prefs.Edit()!.PutString`, `Prefs.Edit`, `string.IsNullOrEmpty`, `Prefs.GetString`, `editor.PutString`, `Guid.NewGuid().ToString`, `Guid.NewGuid`, `editor.Commit`.

#### [CaptureState.Authorize](../../src/Finance.Android/Capture/CaptureState.cs#L31)

Persiste as origens escolhidas e ativa a captura local.

Assinatura: `public static void Authorize(string[] sources)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Prefs.Edit()!.PutString("origens_" + Person, string.Join(",", sources))!.PutBoolean("ativa", true)!.Commit`, `Prefs.Edit()!.PutString("origens_" + Person, string.Join(",", sources))!.PutBoolean`, `Prefs.Edit()!.PutString`, `Prefs.Edit`, `string.Join`.

#### [CaptureState.Pause](../../src/Finance.Android/Capture/CaptureState.cs#L32)

Desativa a captura em preferências sem apagar o histórico remoto.

Assinatura: `public static void Pause()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Prefs.Edit()!.PutBoolean("ativa", false)!.Commit`, `Prefs.Edit()!.PutBoolean`, `Prefs.Edit`.

#### [CaptureState.CanCapture](../../src/Finance.Android/Capture/CaptureState.cs#L33)

Verifica se há autorização, pessoa, permissão Android e sessão para capturar.

Assinatura: `public static bool CanCapture()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrEmpty`.


<a id="arquivo-3"></a>
## FinanceNotificationListener.cs

Arquivo: [src/Finance.Android/Capture/FinanceNotificationListener.cs](../../src/Finance.Android/Capture/FinanceNotificationListener.cs)

Recebe callbacks do Android para notificações; filtra a captura autorizada e encaminha ocorrências à fila.

### `FinanceNotificationListener` — classe

Herda/implementa: `: NotificationListenerService`.

**Estado interno / constantes:**

- `private bool connected;`

#### [FinanceNotificationListener.OnListenerConnected](../../src/Finance.Android/Capture/FinanceNotificationListener.cs#L11)

Reage à conexão do listener nativo para atualizar o estado de captura.

Assinatura: `public override void OnListenerConnected()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnListenerConnected`.

#### [FinanceNotificationListener.OnListenerDisconnected](../../src/Finance.Android/Capture/FinanceNotificationListener.cs#L12)

Reage à desconexão do listener nativo.

Assinatura: `public override void OnListenerDisconnected()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `CaptureState.Pause`, `base.OnListenerDisconnected`.

#### [FinanceNotificationListener.OnNotificationPosted](../../src/Finance.Android/Capture/FinanceNotificationListener.cs#L13)

Recebe a notificação publicada/atualizada e decide se deve colocá-la na fila.

Assinatura: `public override void OnNotificationPosted(StatusBarNotification? sbn)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `CaptureState.CanCapture`, `CaptureState.Packages.FirstOrDefault`, `CaptureState.Sources.Split(',').Contains`, `CaptureState.Sources.Split`, `.GetCharSequence`, `.ToString`, `(title + " " + text).ToLowerInvariant`, `normal.Contains`, `queue.Receive`, `Sync.UploadJobService.Schedule`.

#### [FinanceNotificationListener.OnNotificationRemoved](../../src/Finance.Android/Capture/FinanceNotificationListener.cs#L29)

Trata a remoção da ocorrência da notificação no Android.

Assinatura: `public override void OnNotificationRemoved(StatusBarNotification? sbn)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `CaptureState.CanCapture`, `CaptureState.Packages.Values.Contains`, `queue.RemoveOccurrence`.


<a id="arquivo-4"></a>
## MainActivity.cs

Arquivo: [src/Finance.Android/MainActivity.cs](../../src/Finance.Android/MainActivity.cs)

Ponto de entrada Android; encaminha a pessoa para a tela apropriada.

### `MainActivity` — classe

Herda/implementa: `: Screens.LoginActivity`.

#### [MainActivity.OnCreate](../../src/Finance.Android/MainActivity.cs#L5)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Open<Screens.DashboardActivity>`, `Finish`.


<a id="arquivo-5"></a>
## SqliteQueue.cs

Arquivo: [src/Finance.Android/Persistence/SqliteQueue.cs](../../src/Finance.Android/Persistence/SqliteQueue.cs)

Banco SQLite no aparelho para guardar e reenviar observações; separa ocorrências, fila e reconhecimento de entrega.

### `SqliteQueue` — classe

Herda/implementa: `: SQLiteOpenHelper`.

#### [SqliteQueue.SqliteQueue](../../src/Finance.Android/Persistence/SqliteQueue.cs#L12)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public SqliteQueue()`.

#### [SqliteQueue.OnCreate](../../src/Finance.Android/Persistence/SqliteQueue.cs#L13)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `public override void OnCreate(SQLiteDatabase? db)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `db!.ExecSQL`.

#### [SqliteQueue.OnUpgrade](../../src/Finance.Android/Persistence/SqliteQueue.cs#L14)

Define o tratamento da mudança de versão do banco SQLite.

Assinatura: `public override void OnUpgrade(SQLiteDatabase? db, int oldVersion, int newVersion)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

#### [SqliteQueue.Receive](../../src/Finance.Android/Persistence/SqliteQueue.cs#L15)

Processa uma ocorrência recebida e sua identidade; no armazenamento, adiciona o envelope à fila protegida.

Assinatura: `public void Receive(string bank, string package, string key, long post, string title, string text)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `CaptureState.CanCapture`, `Convert.ToHexString`, `SHA256.HashData`, `Encoding.UTF8.GetBytes`, `db.BeginTransaction`, `db.RawQuery`, `c.MoveToFirst`, `Guid.Parse`, `c.GetString`, `c.GetLong`, `DateTimeOffset.Parse`, `c.GetInt`, `c.IsNull`, `NotificationIdentity.Receive` (lista parcial; o link mostra o corpo completo).

#### [SqliteQueue.CountPending](../../src/Finance.Android/Persistence/SqliteQueue.cs#L38)

Conta itens pendentes da pessoa na fila local.

Assinatura: `public int CountPending(string person)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ReadableDatabase!.RawQuery`, `c.MoveToFirst`, `c.GetInt`.

#### [SqliteQueue.RemoveOccurrence](../../src/Finance.Android/Persistence/SqliteQueue.cs#L42)

Remove o vínculo local da ocorrência para distinguir uma futura notificação nova.

Assinatura: `public void RemoveOccurrence(string key)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `v.Put`, `WritableDatabase!.Update`.

#### [SqliteQueue.Next](../../src/Finance.Android/Persistence/SqliteQueue.cs#L44)

Obtém o próximo item da fila elegível para a pessoa informada.

Assinatura: `public (string Id, JsonElement Payload)? Next(string person)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ReadableDatabase!.RawQuery`, `c.MoveToFirst`, `Encoding.UTF8.GetString`, `Vault.Open`, `Convert.FromBase64String`, `c.GetString`, `NotificationEnvelope.WithCurrentNames`, `JsonSerializer.Deserialize<JsonElement>`.

#### [SqliteQueue.Acknowledge](../../src/Finance.Android/Persistence/SqliteQueue.cs#L52)

Registra/remove o item confirmado pelo servidor para não reenviá-lo como pendente.

Assinatura: `public void Acknowledge(string person, string id)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `v.PutNull`, `v.Put`, `WritableDatabase!.Update`.

#### [SqliteQueue.Discard](../../src/Finance.Android/Persistence/SqliteQueue.cs#L57)

Descarta o item/observação solicitado segundo o escopo e validações do componente.

Assinatura: `public void Discard(string person)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `v.PutNull`, `v.Put`, `WritableDatabase!.Update`.


<a id="arquivo-6"></a>
## DisplayPreferencesStore.cs

Arquivo: [src/Finance.Android/Preferences/DisplayPreferencesStore.cs](../../src/Finance.Android/Preferences/DisplayPreferencesStore.cs)

Preferências visuais por pessoa: ocultação de valores, tema e última seção.

### `DisplayPreferencesStore` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [HideValues](../../src/Finance.Android/Preferences/DisplayPreferencesStore.cs#L20) | `public bool HideValues => _preferences.GetBoolean(HideValuesKey, false);` |
| [Theme](../../src/Finance.Android/Preferences/DisplayPreferencesStore.cs#L21) | `public string Theme => _preferences.GetString(ThemeKey, "escuro") ?? "escuro";` |
| [LastSection](../../src/Finance.Android/Preferences/DisplayPreferencesStore.cs#L22) | `public string LastSection => _preferences.GetString(LastSectionKey, "overview") ?? "overview";` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `private const string FileName = "winnie_display_preferences";`
- `private const string HideValuesKey = "ocultarValores";`
- `private const string ThemeKey = "tema";`
- `private const string LastSectionKey = "ultimaSecao";`
- `private readonly ISharedPreferences _preferences;`

#### [DisplayPreferencesStore.DisplayPreferencesStore](../../src/Finance.Android/Preferences/DisplayPreferencesStore.cs#L14)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public DisplayPreferencesStore(Context context)`.

Operações/dependências chamadas: `context.GetSharedPreferences`.

#### [DisplayPreferencesStore.SaveHideValues](../../src/Finance.Android/Preferences/DisplayPreferencesStore.cs#L24)

Persiste a escolha de esconder valores monetários na interface.

Assinatura: `public void SaveHideValues(bool amount)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `_preferences.Edit`, `.PutBoolean`, `.Apply`.

#### [DisplayPreferencesStore.SaveTheme](../../src/Finance.Android/Preferences/DisplayPreferencesStore.cs#L27)

Persiste a preferência de tema.

Assinatura: `public void SaveTheme(string theme)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `_preferences.Edit`, `.PutString`, `.Apply`.

Rejeições explícitas no corpo: `throw new ArgumentException("O tema deve ser informado.", nameof(theme));`.

#### [DisplayPreferencesStore.SaveLastSection](../../src/Finance.Android/Preferences/DisplayPreferencesStore.cs#L34)

Persiste qual seção foi escolhida por último.

Assinatura: `public void SaveLastSection(string section)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `_preferences.Edit`, `.PutString`, `.Apply`.

Rejeições explícitas no corpo: `throw new ArgumentException("A seção deve ser informada.", nameof(section));`.

#### [DisplayPreferencesStore.Clear](../../src/Finance.Android/Preferences/DisplayPreferencesStore.cs#L41)

Remove o estado armazenado sob responsabilidade deste componente, por exemplo tokens ou preferências da pessoa.

Assinatura: `public void Clear()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `_preferences.Edit`, `.Clear`, `.Apply`.


<a id="arquivo-7"></a>
## CategoryAnalysisActivity.cs

Arquivo: [src/Finance.Android/Screens/CategoryAnalysisActivity.cs](../../src/Finance.Android/Screens/CategoryAnalysisActivity.cs)

Tela de análise de despesas por categoria: escolhe período, fonte (contas/cartões/conta específica) e moeda; consome /history/category-summary.

### `CategoryAnalysisActivity` — classe

Herda/implementa: `: ScreenBase`.

**Estado interno / constantes:**

- `private readonly List<(string Id, string Name, string Type)> _allAccounts = [];`
- `private string _source = "accounts";`
- `private DateOnly? _startDate, _endDate;`
- `private Spinner? _account;`
- `private TextView? _period;`
- `private int _resultsStart;`

#### [CategoryAnalysisActivity.OnCreate](../../src/Finance.Android/Screens/CategoryAnalysisActivity.cs#L19)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `SetUpScreen`, `Start`.

#### [CategoryAnalysisActivity.Start](../../src/Finance.Android/Screens/CategoryAnalysisActivity.cs#L26)

Carrega as opções da tela (filtros, contas) e a primeira consulta, mostrando falhas no status.

Assinatura: `private async Task Start()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `_allAccounts.Clear`, `data.GetProperty("accounts").EnumerateArray`, `data.GetProperty`, `_allAccounts.Add`, `item.GetProperty("id").GetString`, `item.GetProperty`, `item.GetProperty("name").GetString`, `item.GetProperty("type").GetString`, `BuildScreen`, `Reload`, `Finance.Mobile.Core.Presentation.FailureMessage.Of`.

#### [CategoryAnalysisActivity.BuildScreen](../../src/Finance.Android/Screens/CategoryAnalysisActivity.cs#L44)

Monta os controles da tela de análise (período, fonte, moeda).

Assinatura: `private void BuildScreen()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `SetUpScreen`, `AddButton`, `BuildScreen`, `Reload`, `AddSection`, `DateOnly.FromDateTime`, `_endDate.Value.AddDays`, `UpdatePeriod`, `AddText`, `DescribePeriod`, `PickDate`, `SourceAccounts().ToArray`, `SourceAccounts`, `AddSelect` (lista parcial; o link mostra o corpo completo).

#### [CategoryAnalysisActivity.SourceAccounts](../../src/Finance.Android/Screens/CategoryAnalysisActivity.cs#L77)

Contas da fonte escolhida: cartões (CREDIT) ou contas bancárias (BANK).

Assinatura: `private IEnumerable<(string Id, string Name, string Type)> SourceAccounts()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `_allAccounts.Where`, `string.Equals`.

#### [CategoryAnalysisActivity.PickDate](../../src/Finance.Android/Screens/CategoryAnalysisActivity.cs#L81)

Abre o seletor de data do Android e guarda a data escolhida.

Assinatura: `private Task PickDate(bool isStart)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `DateOnly.FromDateTime`, `new DatePickerDialog(this, async (_, args) => { var chosen = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth); if (isStart) _startDate = chosen; else _endDate = chosen; UpdatePeriod(); await Reload(); }, reference.Year, reference.Month - 1, reference.Day).Show`, `UpdatePeriod`, `Reload`.

#### [CategoryAnalysisActivity.UpdatePeriod](../../src/Finance.Android/Screens/CategoryAnalysisActivity.cs#L95)

Atualiza o texto do período escolhido na tela.

Assinatura: `private void UpdatePeriod()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `DescribePeriod`.

#### [CategoryAnalysisActivity.DescribePeriod](../../src/Finance.Android/Screens/CategoryAnalysisActivity.cs#L100)

Texto do período ("últimos 30 dias" ou "início a hoje" com as datas escolhidas).

Assinatura: `private string DescribePeriod()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `.ToString`.

#### [CategoryAnalysisActivity.Reload](../../src/Finance.Android/Screens/CategoryAnalysisActivity.cs#L104)

Consulta de novo o resumo por categoria com os filtros atuais.

Assinatura: `private async Task Reload()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `ContentLayout.RemoveViewAt`, `parameters.Add`, `_startDate.Value.ToString`, `_endDate.Value.ToString`, `SourceAccounts().ToArray`, `SourceAccounts`, `AppServices.Api.Send`, `string.Join`, `data.GetProperty("currency").GetString`, `data.GetProperty`, `data.GetProperty("categories").EnumerateArray`, `AssistantLabels.Category`, `category.GetProperty("category").GetString`, `category.GetProperty` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-8"></a>
## CategoryRulesActivity.cs

Arquivo: [src/Finance.Android/Screens/CategoryRulesActivity.cs](../../src/Finance.Android/Screens/CategoryRulesActivity.cs)

Lista as regras de categoria aprendidas por estabelecimento; permite remover uma regra ou reaplicá-las às movimentações sem categoria.

### `CategoryRulesActivity` — classe

Herda/implementa: `: ScreenBase`.

#### [CategoryRulesActivity.OnCreate](../../src/Finance.Android/Screens/CategoryRulesActivity.cs#L9)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Load`.

#### [CategoryRulesActivity.Load](../../src/Finance.Android/Screens/CategoryRulesActivity.cs#L10)

Busca os dados usados pela tela e refaz sua apresentação; trata falhas conforme o corpo do método.

Assinatura: `private async Task Load()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SetUpScreen`, `AddButton`, `AppServices.Api.Send`, `data.GetProperty("rules").EnumerateArray`, `data.GetProperty`, `rule.GetProperty("id").GetString`, `rule.GetProperty`, `rule.GetProperty("merchant").GetString`, `AssistantLabels.Category`, `rule.GetProperty("category").GetString`, `Load`.

#### [CategoryRulesActivity.Reapply](../../src/Finance.Android/Screens/CategoryRulesActivity.cs#L21)

Pede à API para reaplicar as regras às transações sem categoria e mostra quantas foram classificadas.

Assinatura: `private async Task Reapply()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `r.GetProperty("applied").GetInt32`, `r.GetProperty`.


<a id="arquivo-9"></a>
## ConnectOpenFinanceActivity.cs

Arquivo: [src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs)

Hospeda o widget Pluggy em WebView, recebe callbacks e envia o item conectado para validação na API.

### `ConnectOpenFinanceActivity` — classe

Herda/implementa: `: Activity`.

**Estado interno / constantes:**

- `private WebView? _webView;`
- `private string? _itemIdInProgress;`

#### [ConnectOpenFinanceActivity.OnCreate](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L15)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override async void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `.SetFlags`, `SetContentView`, `Finance.Android.AppServices.Api.Send`, `response.Data.GetProperty("accessToken").GetString`, `response.Data.GetProperty`, `string.IsNullOrWhiteSpace`, `.SetAcceptCookie`, `.SetAcceptThirdPartyCookies`, `_webView.SetWebViewClient`, `_webView.SetWebChromeClient`, `_webView.AddJavascriptInterface`, `_webView.LoadDataWithBaseURL`, `CreatePage`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("A API não devolveu um Connect Token.");`.

Estado atribuído diretamente: `Text`.

#### [ConnectOpenFinanceActivity.OnDestroy](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L65)

Libera recursos da tela/WebView ao ser destruída pelo Android.

Assinatura: `protected override void OnDestroy()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `.Destroy`, `base.OnDestroy`.

#### [ConnectOpenFinanceActivity.CreatePage](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L72)

Monta o HTML/JavaScript que hospeda o widget Pluggy dentro da WebView.

Assinatura: `private string CreatePage(string connectToken)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `JsonSerializer.Serialize`.

#### [ConnectOpenFinanceActivity.SaveConnectionAsync](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L144)

Envia o item retornado pelo widget para o servidor verificar propriedade e registrar a conexão.

Assinatura: `private async Task SaveConnectionAsync(string itemId)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Log.Error`, `Log.Debug`, `Finance.Android.AppServices.Api.Send`, `RunOnUiThread`, `Toast.MakeText`, `.Show`, `Finish`, `exception.GetType`.

#### [ConnectOpenFinanceActivity.ReportFailure](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L176)

Apresenta uma falha do fluxo de conexão ao usuário.

Assinatura: `private void ReportFailure(string message)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Log.Error`, `RunOnUiThread`, `Toast.MakeText`, `.Show`.

#### [ConnectOpenFinanceActivity.TrySaveItem](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L182)

Tenta recuperar e encaminhar o identificador de item produzido pelo widget.

Assinatura: `private bool TrySaveItem(string itemId)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `SaveConnectionAsync`.

#### [ConnectOpenFinanceActivity.ReadParameter](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L191)

Extrai um parâmetro de callback/URL usado no fluxo da WebView.

Assinatura: `private static string? ReadParameter(Uri uri, string name)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `uri.Query.TrimStart('?').Split`, `uri.Query.TrimStart`, `excerpt.Split`, `string.Equals`, `Uri.UnescapeDataString`, `parts[1].Replace`.

### `WidgetBridge` — classe

Herda/implementa: `: Java.Lang.Object`.

**Construtor primário / dados posicionais:** `WidgetBridge(ConnectOpenFinanceActivity activity)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [WidgetBridge.ConnectionCreated](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L129)

Callback JavaScript que informa o item conectado à Activity.

Assinatura: `public async void ConnectionCreated(string itemId)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `activity.SaveConnectionAsync`.

#### [WidgetBridge.Closed](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L134)

Callback de encerramento do widget.

Assinatura: `public void Closed()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `activity.RunOnUiThread`.

#### [WidgetBridge.Failed](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L139)

Callback que comunica erro do widget à tela.

Assinatura: `public void Failed(string message)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `activity.ReportFailure`.

### `WidgetWebViewClient` — classe

Herda/implementa: `: WebViewClient`.

**Construtor primário / dados posicionais:** `WidgetWebViewClient(ConnectOpenFinanceActivity activity)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [WidgetWebViewClient.OnPageStarted](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L204)

Acompanha o início da navegação da WebView.

Assinatura: `public override void OnPageStarted(WebView? view, string? url, global::Android.Graphics.Bitmap? favicon)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnPageStarted`, `Uri.TryCreate`, `callbackUri.AbsolutePath.Equals`, `ReadParameter`, `string.IsNullOrWhiteSpace`, `Log.Debug`, `activity.TrySaveItem`.

#### [WidgetWebViewClient.ShouldOverrideUrlLoading](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L219)

Decide como tratar uma URL solicitada pela WebView, incluindo callbacks do fluxo.

Assinatura: `public override bool ShouldOverrideUrlLoading(WebView? view, IWebResourceRequest? request)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `.ToString`, `DetectCallback`, `base.ShouldOverrideUrlLoading`.

#### [WidgetWebViewClient.DetectCallback](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L227)

Reconhece informações de retorno na URL da navegação.

Assinatura: `private void DetectCallback(string url)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Uri.TryCreate`, `callbackUri.AbsolutePath.Equals`, `ReadParameter`, `string.IsNullOrWhiteSpace`, `activity.TrySaveItem`.

#### [WidgetWebViewClient.OnReceivedError](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L237)

Apresenta falha de carregamento da WebView.

Assinatura: `public override void OnReceivedError( WebView? view, IWebResourceRequest? request, WebResourceError? error)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnReceivedError`, `Log.Error`, `activity.RunOnUiThread`, `Toast.MakeText`, `.Show`.

#### [WidgetWebViewClient.OnPageFinished](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L252)

Executa o acompanhamento necessário depois de carregar a página.

Assinatura: `public override void OnPageFinished(WebView? view, string? url)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnPageFinished`, `Log.Debug`, `.EvaluateJavascript`.

### `WidgetChromeClient` — classe

Herda/implementa: `: WebChromeClient`.

#### [WidgetChromeClient.OnConsoleMessage](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L264)

Trata mensagens de console do conteúdo web no componente Android.

Assinatura: `public override bool OnConsoleMessage(ConsoleMessage? consoleMessage)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Log.Error`, `consoleMessage.Message`, `consoleMessage.SourceId`, `consoleMessage.LineNumber`.

### `JavascriptValueCallback` — classe

Herda/implementa: `: Java.Lang.Object, IValueCallback`.

#### [JavascriptValueCallback.OnReceiveValue](../../src/Finance.Android/Screens/ConnectOpenFinanceActivity.cs#L275)

Recebe o resultado de execução JavaScript na WebView.

Assinatura: `public void OnReceiveValue(Java.Lang.Object? value)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Log.Debug`.


<a id="arquivo-10"></a>
## DashboardActivity.cs

Arquivo: [src/Finance.Android/Screens/DashboardActivity.cs](../../src/Finance.Android/Screens/DashboardActivity.cs)

Tela principal: carrega/sincroniza dados, monta um snapshot, desenha saldos/cartões e oferece navegação.

### `DashboardActivity` — classe

Herda/implementa: `: ScreenBase`.

**Estado interno / constantes:**

- `private DashboardSnapshot? _snapshot;`
- `private DisplayPreferencesStore? _preferences;`
- `private readonly DashboardSyncService _syncService = new(AppServices.Api);`
- `private readonly List<FlowSource> _flowSources = [];`
- `private Guid? _selectedFlowSource;`
- `private string _flowMode = "accounts";`
- `private bool _syncing;`
- `private int _dataIndex;`
- `private bool _dashboardBuilt;`

#### [DashboardActivity.OnCreate](../../src/Finance.Android/Screens/DashboardActivity.cs#L24)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Load`.

#### [DashboardActivity.OnResume](../../src/Finance.Android/Screens/DashboardActivity.cs#L31)

Atualiza o estado quando a tela volta ao primeiro plano; pode disparar uma nova carga.

Assinatura: `protected override void OnResume()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnResume`, `Load`.

#### [DashboardActivity.Load](../../src/Finance.Android/Screens/DashboardActivity.cs#L38)

Busca os dados usados pela tela e refaz sua apresentação; trata falhas conforme o corpo do método.

Assinatura: `private async Task Load(bool shouldSync = false)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SetUpDashboard`, `DashboardButton`, `Load`, `Open<ConnectOpenFinanceActivity>`, `Open<OpenFinanceActivity>`, `Open<ReviewActivity>`, `Open<ProfileActivity>`, `quickActions.AddView`, `Dp`, `ContentLayout.AddView`, `actions.AddView`, `_syncService.SynchronizeAsync`, `AppServices.Api.Send`, `_flowSources.Clear` (lista parcial; o link mostra o corpo completo).

#### [DashboardActivity.Render](../../src/Finance.Android/Screens/DashboardActivity.cs#L166)

Transforma o snapshot em controles e mensagens visíveis; não consulta diretamente o SQL Server.

Assinatura: `private void Render(DashboardSnapshot snapshot, IReadOnlyList<MonthlyFlow>? monthlyFlow = null)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ContentLayout.RemoveViewAt`, `DashboardCard`, `Color.Rgb`, `summary.SetPadding`, `Dp`, `DashboardValue`, `FormatAmount`, `summary.AddView`, `DashboardText`, `AddIndicator`, `snapshot.Accounts.Count.ToString`, `snapshot.Cards.Count.ToString`, `snapshot.Pending.Total.ToString`, `itemsSummary.AddView` (lista parcial; o link mostra o corpo completo).

#### [DashboardActivity.LoadMonthlyFlow](../../src/Finance.Android/Screens/DashboardActivity.cs#L208)

Busca o resumo mensal de entradas e saídas para o card do dashboard.

Assinatura: `private async Task<IReadOnlyList<MonthlyFlow>> LoadMonthlyFlow(Guid? accountId, string mode)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `data.GetProperty("currency").GetString`, `data.GetProperty`, `data.GetProperty("summary").EnumerateArray().Select(item => new MonthlyFlow( item.GetProperty("month").GetString() ?? "", item.GetProperty("inflows").GetDecimal(), item.GetProperty("outflows").GetDecimal(), currency)).ToArray`, `data.GetProperty("summary").EnumerateArray().Select`, `data.GetProperty("summary").EnumerateArray`, `item.GetProperty("month").GetString`, `item.GetProperty`, `item.GetProperty("inflows").GetDecimal`, `item.GetProperty("outflows").GetDecimal`.

#### [DashboardActivity.RenderMonthlyFlow](../../src/Finance.Android/Screens/DashboardActivity.cs#L229)

Desenha o card de fluxo mensal da fonte escolhida (contas, cartões ou uma conta).

Assinatura: `private void RenderMonthlyFlow(IReadOnlyList<MonthlyFlow> flow)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `_flowSources.FirstOrDefault`, `DashboardCard`, `Color.Rgb`, `selectSource.SetAllCaps`, `selectSource.SetTextColor`, `Background`, `OpenSourcePicker`, `card.AddView`, `Dp`, `flow.Max`, `Math.Max`, `DateTime.ParseExact(item.Month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture) .ToString`, `DateTime.ParseExact`, `CultureInfo.GetCultureInfo` (lista parcial; o link mostra o corpo completo).

#### [DashboardActivity.OpenSourcePicker](../../src/Finance.Android/Screens/DashboardActivity.cs#L264)

Abre a escolha da fonte do fluxo mensal: todas as contas bancárias, todos os cartões ou uma conta específica.

Assinatura: `private void OpenSourcePicker()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `_flowSources.OrderByDescending(x => x.IsBankAccount).ThenBy(x => x.DisplayName).ToArray`, `_flowSources.OrderByDescending(x => x.IsBankAccount).ThenBy`, `_flowSources.OrderByDescending`, `new[] { "Fluxo de caixa (todas as contas bancárias)", "Gastos no cartão (todos os cartões)" } .Concat(sources.Select(x => x.DisplayName)).ToArray`, `new[] { "Fluxo de caixa (todas as contas bancárias)", "Gastos no cartão (todos os cartões)" } .Concat`, `sources.Select`, `Array.FindIndex`, `builder.SetTitle("Fonte do fluxo mensal")! .SetSingleChoiceItems(options, Math.Max(0, selected), (_, args) => { _selectedFlowSource = args.Which < 2 ? null : sources[args.Which - 2].Id; _flowMode = args.Which == 1 ? "cards" : "accounts"; dialog?.Dismiss(); _ = RefreshMonthlyFlow(); })! .SetNegativeButton`, `builder.SetTitle("Fonte do fluxo mensal")! .SetSingleChoiceItems`, `builder.SetTitle`, `Math.Max`, `.Dismiss`, `RefreshMonthlyFlow`, `builder.Create` (lista parcial; o link mostra o corpo completo).

#### [DashboardActivity.RefreshMonthlyFlow](../../src/Finance.Android/Screens/DashboardActivity.cs#L288)

Recarrega só o card de fluxo mensal depois de trocar a fonte.

Assinatura: `private async Task RefreshMonthlyFlow()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `LoadMonthlyFlow`, `Render`.

#### [DashboardActivity.AddFlow](../../src/Finance.Android/Screens/DashboardActivity.cs#L296)

Acrescenta uma linha de entrada/saída com valor e barra proporcional ao card.

Assinatura: `private void AddFlow(LinearLayout card, string label, decimal amount, decimal largestAmount, Color color, string currency)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `header.AddView`, `DashboardText`, `Color.Rgb`, `FormatAmount`, `card.AddView`, `row.SetPadding`, `Dp`, `Math.Max`, `Background`, `row.AddView`.

#### [DashboardActivity.AddIndicator](../../src/Finance.Android/Screens/DashboardActivity.cs#L312)

Acrescenta um indicador visual de estado/quantidade ao dashboard.

Assinatura: `private void AddIndicator(LinearLayout container, string label, string amount, Color color)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `block.SetPadding`, `Dp`, `block.AddView`, `DashboardText`, `Color.Rgb`, `DashboardValue`, `container.AddView`.

#### [DashboardActivity.AddRow](../../src/Finance.Android/Screens/DashboardActivity.cs#L321)

Acrescenta uma linha de informação à apresentação.

Assinatura: `private void AddRow(LinearLayout card, string title, string amount, Color color)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `row.SetGravity`, `row.SetPadding`, `Dp`, `row.AddView`, `DashboardText`, `Color.Rgb`, `amountView.SetTypeface`, `card.AddView`.

#### [DashboardActivity.FormatAmount](../../src/Finance.Android/Screens/DashboardActivity.cs#L334)

Produz o texto monetário apresentado pela tela, considerando preferências locais.

Assinatura: `private string FormatAmount(decimal amount, string currency)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `amount.ToString`, `CultureInfo.GetCultureInfo`.

#### [DashboardActivity.InstitutionName](../../src/Finance.Android/Screens/DashboardActivity.cs#L339)

Normaliza o nome para exibição e substitui rótulos ausentes/genéricos do provedor.

Assinatura: `private static string InstitutionName(string? name)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `name.Contains`, `name.Trim`.

#### [DashboardActivity.RenderAmounts](../../src/Finance.Android/Screens/DashboardActivity.cs#L344)

Mostra os valores agrupados usados pelo dashboard.

Assinatura: `private void RenderAmounts(string title, IReadOnlyList<AccountSummary> accounts, Color color)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `DashboardCard`, `accounts.Take`, `DashboardAggregator.Mask`, `AddRow`, `FormatAmount`, `card.AddView`, `DashboardText`, `Color.Rgb`.

#### [DashboardActivity.DashboardButton](../../src/Finance.Android/Screens/DashboardActivity.cs#L357)

Cria um botão do dashboard e associa a ação assíncrona.

Assinatura: `private Button DashboardButton(string text, Func<Task> act)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `button.SetAllCaps`, `button.SetTextColor`, `Color.Rgb`, `button.SetMinHeight`, `Dp`, `global::Android.Content.Res.ColorStateList.ValueOf`, `Color.Argb`, `Background`, `button.PerformHapticFeedback`, `act`.

#### [DashboardActivity.OpenMenu](../../src/Finance.Android/Screens/DashboardActivity.cs#L370)

Abre as opções de navegação disponíveis no dashboard.

Assinatura: `private void OpenMenu()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `builder.SetTitle`, `builder.SetItems`, `OpenSubmenu`, `Open<ConnectOpenFinanceActivity>`, `Open<OpenFinanceActivity>`, `Open<HistoricoActivity>`, `Open<CategoryAnalysisActivity>`, `Open<ReviewActivity>`, `Open<CategoryRulesActivity>`, `Open<SourcesActivity>`, `Open<ProfileActivity>`, `Open<PreferencesActivity>`, `SignOut`, `builder.SetNegativeButton` (lista parcial; o link mostra o corpo completo).

#### [DashboardActivity.OpenSubmenu](../../src/Finance.Android/Screens/DashboardActivity.cs#L393)

Abre um diálogo com opções e executa a ação escolhida.

Assinatura: `private void OpenSubmenu(string title, string[] options, Action[] actions)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `builder.SetTitle`, `builder.SetItems`, `actions[index]`, `builder.SetNegativeButton`, `OpenMenu`, `builder.Show`.

#### [DashboardActivity.SignOut](../../src/Finance.Android/Screens/DashboardActivity.cs#L407)

Encerra sessão ou coordena a saída da tela; veja chamadas para limpeza local e revogação.

Assinatura: `private void SignOut()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Capture.CaptureState.Pause`, `.Clear`, `AppServices.Api.SignOut`, `OpenLogin`.

### `MonthlyFlow` — record (contrato de dados)

**Construtor primário / dados posicionais:** `MonthlyFlow(string Month, decimal Inflows, decimal Outflows, string Currency)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Net](../../src/Finance.Android/Screens/DashboardActivity.cs#L418) | `public decimal Net => Inflows - Outflows;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `FlowSource` — record (contrato de dados)

**Construtor primário / dados posicionais:** `FlowSource(Guid Id, string Institution, string Name, string Type)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [IsBankAccount](../../src/Finance.Android/Screens/DashboardActivity.cs#L423) | `public bool IsBankAccount => string.Equals(Type, "BANK", StringComparison.OrdinalIgnoreCase);` |
| [IsCard](../../src/Finance.Android/Screens/DashboardActivity.cs#L424) | `public bool IsCard => string.Equals(Type, "CREDIT", StringComparison.OrdinalIgnoreCase);` |
| [DisplayName](../../src/Finance.Android/Screens/DashboardActivity.cs#L425) | `public string DisplayName => $"{Institution} · {Name}";` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-11"></a>
## HistoryActivity.cs

Arquivo: [src/Finance.Android/Screens/HistoryActivity.cs](../../src/Finance.Android/Screens/HistoryActivity.cs)

Histórico paginado de movimentações Open Finance com filtros (data, instituição, conta, sentido, categoria, busca) e ações de sugerir categorias e enriquecer CNPJ.

### `HistoricoActivity` — classe

Herda/implementa: `: ScreenBase`.

**Estado interno / constantes:**

- `private readonly List<(string Id, string Name)> _institutions = [];`
- `private readonly List<(string Id, string Name)> _accounts = [];`
- `private readonly List<string> _categories = [];`
- `private EditText? _search;`
- `private DateOnly? _selectedStartDate, _selectedEndDate;`
- `private TextView? _startDateLabel, _endDateLabel;`
- `private Spinner? _institution, _account, _direction, _review, _category;`
- `private int _page = 1;`
- `private int _resultsStart;`
- `private bool _refreshOnReturn;`

#### [HistoricoActivity.OnCreate](../../src/Finance.Android/Screens/HistoryActivity.cs#L22)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Start`.

#### [HistoricoActivity.OnResume](../../src/Finance.Android/Screens/HistoryActivity.cs#L28)

Atualiza o estado quando a tela volta ao primeiro plano; pode disparar uma nova carga.

Assinatura: `protected override void OnResume()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnResume`, `Start`.

#### [HistoricoActivity.Start](../../src/Finance.Android/Screens/HistoryActivity.cs#L38)

Carrega as opções da tela (filtros, contas) e a primeira consulta, mostrando falhas no status.

Assinatura: `private async Task Start()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SetUpScreen`, `LoadOptions`, `BuildFilters`, `LoadPage`, `Finance.Mobile.Core.Presentation.FailureMessage.Of`.

#### [HistoricoActivity.LoadOptions](../../src/Finance.Android/Screens/HistoryActivity.cs#L47)

Busca as opções de filtro (instituições, contas, categorias) do histórico.

Assinatura: `private async Task LoadOptions()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `_institutions.Clear`, `_accounts.Clear`, `_categories.Clear`, `AppServices.Api.Send`, `data.GetProperty("institutions").EnumerateArray`, `data.GetProperty`, `_institutions.Add`, `item.GetProperty("id").GetString`, `item.GetProperty`, `item.GetProperty("name").GetString`, `data.GetProperty("accounts").EnumerateArray`, `_accounts.Add`, `data.GetProperty("categories").EnumerateArray`, `_categories.Add` (lista parcial; o link mostra o corpo completo).

#### [HistoricoActivity.BuildFilters](../../src/Finance.Android/Screens/HistoryActivity.cs#L56)

Monta os campos de filtro do histórico e os botões de ação.

Assinatura: `private void BuildFilters()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `AddButton`, `Open<CategoryAnalysisActivity>`, `AddField`, `AddText`, `PickDate`, `AddSelect`, `_institutions.Select`, `_accounts.Select`, `AssistantLabels.Reviews.Select`, `_categories.Select`, `LoadPage`, `ClearFilters`.

#### [HistoricoActivity.ClearFilters](../../src/Finance.Android/Screens/HistoryActivity.cs#L79)

Volta os filtros do histórico aos valores padrão.

Assinatura: `private void ClearFilters()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `_institution!.SetSelection`, `_account!.SetSelection`, `_direction!.SetSelection`, `_review!.SetSelection`, `.SetSelection`.

#### [HistoricoActivity.SuggestCategories](../../src/Finance.Android/Screens/HistoryActivity.cs#L87)

Pede à API para sugerir categorias às transações sem categoria e recarrega a lista.

Assinatura: `private async Task SuggestCategories()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `data.GetProperty("classified").GetInt32`, `data.GetProperty`, `Start`, `Finance.Mobile.Core.Presentation.FailureMessage.Of`.

#### [HistoricoActivity.EnrichMerchants](../../src/Finance.Android/Screens/HistoryActivity.cs#L100)

Pede à API para enriquecer estabelecimentos por CNPJ e recarrega a lista.

Assinatura: `private async Task EnrichMerchants()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `data.GetProperty("enriched").GetInt32`, `data.GetProperty`, `data.GetProperty("analyzed").GetInt32`, `Finance.Mobile.Core.Presentation.FailureMessage.Of`.

#### [HistoricoActivity.LoadPage](../../src/Finance.Android/Screens/HistoryActivity.cs#L112)

Consulta uma página do histórico com os filtros atuais e desenha os resultados.

Assinatura: `private async Task LoadPage()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `RemoveResults`, `AppServices.Api.Send`, `BuildUrl`, `data.GetProperty`, `data.GetProperty("total").GetInt32`, `data.GetProperty("page").GetInt32`, `filters.GetProperty("startDate").GetString`, `filters.GetProperty`, `filters.GetProperty("endDate").GetString`, `data.GetProperty("transactions").EnumerateArray().ToArray`, `data.GetProperty("transactions").EnumerateArray`, `AddText`, `t.GetProperty("date").GetDateTimeOffset().ToLocalTime`, `t.GetProperty("date").GetDateTimeOffset` (lista parcial; o link mostra o corpo completo).

#### [HistoricoActivity.RemoveResults](../../src/Finance.Android/Screens/HistoryActivity.cs#L151)

Remove da tela os resultados anteriores, mantendo os filtros.

Assinatura: `private void RemoveResults()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ContentLayout.RemoveViewAt`.

#### [HistoricoActivity.OpenDetail](../../src/Finance.Android/Screens/HistoryActivity.cs#L153)

Abre o detalhe da transação escolhida.

Assinatura: `private void OpenDetail(System.Text.Json.JsonElement transaction, DateTimeOffset date, string description, decimal amount, string currency, string account, string institution)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `new global::Android.Content.Intent().SetClassName`, `intent.PutExtra`, `transaction.GetProperty("id").GetString`, `transaction.GetProperty`, `date.ToString`, `transaction.GetProperty("description").GetString`, `transaction.GetProperty("personalDescription").GetString`, `amount.ToString`, `CultureInfo.GetCultureInfo`, `transaction.GetProperty("category").GetString`, `transaction.GetProperty("review").GetString`, `transaction.GetProperty("needsReconciliation").GetBoolean`, `transaction.GetProperty("internalMovementType").GetString`, `StartActivity`.

#### [HistoricoActivity.PickDate](../../src/Finance.Android/Screens/HistoryActivity.cs#L169)

Abre o seletor de data do Android e guarda a data escolhida.

Assinatura: `private Task PickDate(bool isStart)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `DateOnly.FromDateTime`, `new DatePickerDialog(this, (_, args) => { var chosen = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth); if (isStart) { _selectedStartDate = chosen; _startDateLabel!.Text = "Data inicial: " + chosen.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture); } else { _selectedEndDate = chosen; _endDateLabel!.Text = "Data final: " + chosen.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture); } }, reference.Year, reference.Month - 1, reference.Day).Show`, `chosen.ToString`.

#### [HistoricoActivity.BuildUrl](../../src/Finance.Android/Screens/HistoryActivity.cs#L190)

Monta a query string do histórico a partir dos filtros preenchidos.

Assinatura: `private string BuildUrl()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Add`, `_selectedStartDate.Value.ToString`, `_selectedEndDate.Value.ToString`, `string.Join`, `string.IsNullOrWhiteSpace`, `p.Add`, `Uri.EscapeDataString`, `amount.Trim`.

### Funções locais

São auxiliares declarados dentro de outro método/fluxo, não endpoints independentes.

- [Add](../../src/Finance.Android/Screens/HistoryActivity.cs#L201): `void Add(string name, string? amount)`. Auxilia o fluxo que a contém; consulte o corpo no link para a regra específica.

<a id="arquivo-12"></a>
## LoginActivity.cs

Arquivo: [src/Finance.Android/Screens/LoginActivity.cs](../../src/Finance.Android/Screens/LoginActivity.cs)

Tela de login, com navegação para cadastro e recuperação.

### `LoginActivity` — classe

Herda/implementa: `: ScreenBase`.

#### [LoginActivity.OnCreate](../../src/Finance.Android/Screens/LoginActivity.cs#L6)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `SetUpScreen`, `AddEmailField`, `AddField`, `AddButton`, `Required`, `Capture.CaptureState.Pause`, `AppServices.Api.SignIn`, `email.Text!.Trim`, `Open<DashboardActivity>`, `Finish`, `Open<SignUpActivity>`, `Open<PasswordRecoveryActivity>`, `AddText`.


<a id="arquivo-13"></a>
## OpenFinanceActivity.cs

Arquivo: [src/Finance.Android/Screens/OpenFinanceActivity.cs](../../src/Finance.Android/Screens/OpenFinanceActivity.cs)

Navega por conexões, contas e transações. A listagem visual de transações é limitada às 100 mais recentes.

### `OpenFinanceActivity` — classe

Herda/implementa: `: ScreenBase`.

#### [OpenFinanceActivity.OnCreate](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L10)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `LoadConnections`.

#### [OpenFinanceActivity.LoadConnections](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L16)

Coordena a carga e apresentação das conexões na tela Open Finance.

Assinatura: `private async Task LoadConnections()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SetUpScreen`, `Open<DashboardActivity>`, `Finish`, `AddButton`, `LoadConnectionData`.

#### [OpenFinanceActivity.LoadConnectionData](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L25)

Busca os dados das conexões para construir a navegação por instituição.

Assinatura: `private async Task LoadConnectionData()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `response.Data.EnumerateArray().ToArray`, `response.Data.EnumerateArray`, `AddText`, `connection.GetProperty("id").GetString`, `connection.GetProperty`, `string.IsNullOrWhiteSpace`, `GetInstitutionName`, `InstitutionName`, `connection.GetProperty("institution").GetString`, `connection.GetProperty("status").GetString`, `AddButton`, `ReadableStatus`, `ShowAccounts`.

#### [OpenFinanceActivity.ShowAccounts](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L61)

Monta a apresentação das contas de uma conexão selecionada.

Assinatura: `private async Task ShowAccounts(string connectionId, string institution)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SetUpScreen`, `AddButton`, `AppServices.Api.Send`, `ShowAccounts`, `ConfirmRemoval`, `response.Data.GetProperty("accounts").EnumerateArray().ToArray`, `response.Data.GetProperty("accounts").EnumerateArray`, `response.Data.GetProperty`, `AddText`, `account.GetProperty("id").GetString`, `account.GetProperty`, `string.IsNullOrWhiteSpace`, `account.GetProperty("name").GetString`, `account.GetProperty("balance").GetDecimal` (lista parcial; o link mostra o corpo completo).

#### [OpenFinanceActivity.ConfirmRemoval](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L97)

Pede confirmação antes de remover a conexão (a autorização no banco não é revogada).

Assinatura: `private Task ConfirmRemoval(string connectionId, string institution)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `builder.SetTitle("Remover conexão?")! .SetMessage($"A conexão com {institution}, suas contas e transações importadas serão removidas apenas do Winnie. A autorização no banco não será revogada automaticamente.")! .SetNegativeButton("Cancelar", (_, _) => { })! .SetPositiveButton`, `builder.SetTitle("Remover conexão?")! .SetMessage($"A conexão com {institution}, suas contas e transações importadas serão removidas apenas do Winnie. A autorização no banco não será revogada automaticamente.")! .SetNegativeButton`, `builder.SetTitle("Remover conexão?")! .SetMessage`, `builder.SetTitle`, `RemoveConnection`, `builder.Show`.

#### [OpenFinanceActivity.RemoveConnection](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L108)

Apaga a conexão na API e recarrega a lista.

Assinatura: `private async Task RemoveConnection(string connectionId)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `LoadConnections`.

#### [OpenFinanceActivity.ShowTransactions](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L116)

Prepara a tela de transações de uma conta selecionada.

Assinatura: `private async Task ShowTransactions(string accountId, string accountName, int page = 1, string? notice = null)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `SetUpScreen`, `AddButton`, `AppServices.Api.Send`, `result.Data.GetProperty("imported").GetInt32`, `result.Data.GetProperty`, `ShowTransactions`, `LoadTransactions`.

#### [OpenFinanceActivity.LoadTransactions](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L131)

Consulta transações no backend e exibe até 100 registros na tela atual.

Assinatura: `private async Task LoadTransactions(string accountId, string accountName, int page, string? notice)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `data.GetProperty("transactions").EnumerateArray().ToArray`, `data.GetProperty("transactions").EnumerateArray`, `data.GetProperty`, `AddText`, `data.GetProperty("total").GetInt32`, `transaction.GetProperty("date").GetDateTimeOffset().ToLocalTime`, `transaction.GetProperty("date").GetDateTimeOffset`, `transaction.GetProperty`, `transaction.GetProperty("description").GetString`, `transaction.GetProperty("amount").GetDecimal`, `transaction.GetProperty("currency").GetString`, `AssistantLabels.Review`, `transaction.GetProperty("review").GetString` (lista parcial; o link mostra o corpo completo).

#### [OpenFinanceActivity.InstitutionName](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L161)

Normaliza o nome para exibição e substitui rótulos ausentes/genéricos do provedor.

Assinatura: `private static string InstitutionName(string? name)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `name.Contains`, `name.Trim`.

#### [OpenFinanceActivity.ReadableStatus](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L169)

Converte códigos externos conhecidos em rótulos compreensíveis.

Assinatura: `private static string ReadableStatus(string state)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `state.Equals`, `AssistantLabels.Describe`.

#### [OpenFinanceActivity.GetInstitutionName](../../src/Finance.Android/Screens/OpenFinanceActivity.cs#L175)

Tenta melhorar o nome da instituição usando os dados de suas contas.

Assinatura: `private async Task<string> GetInstitutionName(string connectionId, string fallback)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `response.Data.GetProperty("accounts").EnumerateArray().FirstOrDefault`, `response.Data.GetProperty("accounts").EnumerateArray`, `response.Data.GetProperty`, `InstitutionName`, `account.GetProperty("marketingName").GetString`, `account.GetProperty`, `account.GetProperty("name").GetString`.


<a id="arquivo-14"></a>
## PasswordRecoveryActivity.cs

Arquivo: [src/Finance.Android/Screens/PasswordRecoveryActivity.cs](../../src/Finance.Android/Screens/PasswordRecoveryActivity.cs)

Tela de recuperação do acesso e definição de nova senha.

### `PasswordRecoveryActivity` — classe

Herda/implementa: `: ScreenBase`.

#### [PasswordRecoveryActivity.OnCreate](../../src/Finance.Android/Screens/PasswordRecoveryActivity.cs#L6)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `SetUpScreen`, `AddEmailField`, `AddButton`, `Required`, `AppServices.Api.Send`, `email.Text!.Trim`, `AddSection`, `AddField`, `AddText`, `code.Text!.Trim`, `Finish`, `new AlertDialog.Builder(this).SetTitle("Remover acesso local?")! .SetMessage("Isso não exclui seu cadastro nem revoga sessões no servidor.")! .SetNegativeButton("Cancelar", (_, _) => { })! .SetPositiveButton("Remover", (_, _) => { Capture.CaptureState.Pause(); new Security.ProtectedCredentials(Application.Context).Clear(); Status.Text = "Acesso local removido. Entre novamente."; })!.Show`, `new AlertDialog.Builder(this).SetTitle("Remover acesso local?")! .SetMessage("Isso não exclui seu cadastro nem revoga sessões no servidor.")! .SetNegativeButton("Cancelar", (_, _) => { })! .SetPositiveButton` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-15"></a>
## PreferencesActivity.cs

Arquivo: [src/Finance.Android/Screens/PreferencesActivity.cs](../../src/Finance.Android/Screens/PreferencesActivity.cs)

Tela de preferências de privacidade/aparência armazenadas localmente.

### `PreferencesActivity` — classe

Herda/implementa: `: ScreenBase`.

#### [PreferencesActivity.OnCreate](../../src/Finance.Android/Screens/PreferencesActivity.cs#L8)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `SetUpScreen`, `AddSection`, `hide.SetMinHeight`, `Dp`, `ContentLayout.AddView`, `store.SaveHideValues`, `AddText("O tema escuro será aplicado às telas principais.").SetTextColor`, `AddText`, `global::Android.Graphics.Color.Rgb`, `AddButton`, `store.SaveTheme`, `store.Clear`, `Capture.CaptureState.Pause` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `Text`, `Checked`, `TextSize`.


<a id="arquivo-16"></a>
## ProfileActivity.cs

Arquivo: [src/Finance.Android/Screens/ProfileActivity.cs](../../src/Finance.Android/Screens/ProfileActivity.cs)

Tela que carrega/altera o nome do perfil e oferece navegação para outras áreas.

### `ProfileActivity` — classe

Herda/implementa: `: ScreenBase`.

#### [ProfileActivity.OnCreate](../../src/Finance.Android/Screens/ProfileActivity.cs#L7)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `SetUpScreen`, `AddSection`, `AddField`, `LoadProfile`, `AddButton`, `AppServices.Api.Send`, `r.Data.GetProperty("displayName").GetString`, `r.Data.GetProperty`, `Open<ReviewActivity>`, `Open<CategoryRulesActivity>`, `Open<SourcesActivity>`, `Open<ConnectOpenFinanceActivity>`, `Open<OpenFinanceActivity>` (lista parcial; o link mostra o corpo completo).

#### [ProfileActivity.LoadProfile](../../src/Finance.Android/Screens/ProfileActivity.cs#L35)

Consulta o perfil autenticado para preencher o nome e identificar a pessoa nas preferências locais.

Assinatura: `private async Task LoadProfile(EditText name)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `response.Data.GetProperty("displayName").GetString`, `response.Data.GetProperty`.


<a id="arquivo-17"></a>
## ReviewActivity.cs

Arquivo: [src/Finance.Android/Screens/ReviewActivity.cs](../../src/Finance.Android/Screens/ReviewActivity.cs)

Tela de pendências de notificações e formulário de confirmação/correção; não é uma revisão unificada de Open Finance.

### `ReviewActivity` — classe

Herda/implementa: `: ScreenBase`.

**Estado interno / constantes:**

- `private int page = 1;`

#### [ReviewActivity.OnCreate](../../src/Finance.Android/Screens/ReviewActivity.cs#L9)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `ShowList`.

#### [ReviewActivity.ShowList](../../src/Finance.Android/Screens/ReviewActivity.cs#L10)

Prepara a tela/lista de pendências da captura.

Assinatura: `private void ShowList()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `SetUpScreen`, `AddButton`, `Finish`.

#### [ReviewActivity.Load](../../src/Finance.Android/Screens/ReviewActivity.cs#L16)

Busca os dados usados pela tela e refaz sua apresentação; trata falhas conforme o corpo do método.

Assinatura: `private async Task Load()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `r.Data.GetProperty("items").EnumerateArray().ToArray`, `r.Data.GetProperty("items").EnumerateArray`, `r.Data.GetProperty`, `ShowList`, `item.GetProperty("id").GetString`, `item.GetProperty`, `AddButton`, `item.GetProperty("bank").GetString`, `item.GetProperty("localReceivedDate").GetString`, `ShowDetail`, `Load`.

#### [ReviewActivity.ShowDetail](../../src/Finance.Android/Screens/ReviewActivity.cs#L30)

Carrega e monta o formulário de uma pendência para revisão.

Assinatura: `private async Task ShowDetail(string id, bool confirmed)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`, `SetUpScreen`, `AddText`, `d.GetProperty("text").GetString`, `d.GetProperty`, `AssistantLabels.Describe`, `d.GetProperty("reason").GetString`, `d.GetProperty("confirmation").GetString`, `d.GetProperty("dateSource").GetString`, `AddSection`, `AddField`, `d.GetProperty("type").GetString`, `directions.ToList().FindIndex`, `directions.ToList` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-18"></a>
## ScreenBase.cs

Arquivo: [src/Finance.Android/Screens/ScreenBase.cs](../../src/Finance.Android/Screens/ScreenBase.cs)

Base visual das Activities: layouts, textos, campos, seleção, botões, erros e navegação. As telas são construídas em C#.

### `ScreenBase` — classe

Herda/implementa: `: Activity`.

**Estado interno / constantes:**

- `protected LinearLayout ContentLayout = null!;`
- `protected TextView Status = null!;`
- `protected bool Busy;`
- `private static readonly Color PageBackground = Color.Rgb(11, 16, 32);`
- `private static readonly Color CardBackground = Color.Rgb(22, 29, 48);`
- `private static readonly Color ElevatedBackground = Color.Rgb(31, 41, 67);`
- `private static readonly Color Border = Color.Rgb(56, 69, 104);`
- `private static readonly Color Ink = Color.Rgb(237, 240, 255);`
- `private static readonly Color SecondaryText = Color.Rgb(174, 185, 214);`
- `private static readonly Color Accent = Color.Rgb(124, 92, 255);`
- `private static readonly Color Green = Color.Rgb(67, 213, 159);`

#### [ScreenBase.Dp](../../src/Finance.Android/Screens/ScreenBase.cs#L24)

Converte uma medida em dp para pixels de acordo com a densidade da tela.

Assinatura: `protected int Dp(int amount)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

#### [ScreenBase.Background](../../src/Finance.Android/Screens/ScreenBase.cs#L26)

Cria drawable com cor, borda e cantos usado nos controles.

Assinatura: `protected GradientDrawable Background(Color color, Color border)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `background.SetColor`, `background.SetCornerRadius`, `Dp`, `background.SetStroke`.

#### [ScreenBase.Spacing](../../src/Finance.Android/Screens/ScreenBase.cs#L35)

Cria parâmetros de layout com margens verticais.

Assinatura: `private LinearLayout.LayoutParams Spacing(int top, int background)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Dp`.

#### [ScreenBase.SetUpScreen](../../src/Finance.Android/Screens/ScreenBase.cs#L39)

Cria a estrutura compartilhada da tela, título, descrição, rolagem e área de status.

Assinatura: `protected void SetUpScreen(string title, string description, Action? back = null)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `.SetFlags`, `ContentLayout.SetPadding`, `Dp`, `ContentLayout.SetBackgroundColor`, `scroll.AddView`, `SetContentView`, `header.SetGravity`, `header.AddView`, `Brand`, `heading.SetTypeface`, `heading.SetTextColor`, `backButton.SetAllCaps`, `backButton.SetTextColor`, `Background` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `ContentLayout`, `Text`, `TextSize`, `ContentDescription`, `Status`.

#### [ScreenBase.SetUpDashboard](../../src/Finance.Android/Screens/ScreenBase.cs#L80)

Cria a estrutura visual específica do dashboard e seu cabeçalho/menu.

Assinatura: `protected void SetUpDashboard(string title, string description, Action? menu = null)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `.SetFlags`, `ContentLayout.SetPadding`, `Dp`, `ContentLayout.SetBackgroundColor`, `scroll.AddView`, `SetContentView`, `header.SetGravity`, `header.AddView`, `Brand`, `heading.SetTypeface`, `heading.SetTextColor`, `menuButton.SetAllCaps`, `menuButton.SetTextColor`, `Background` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `ContentLayout`, `Status`.

#### [ScreenBase.DashboardCard](../../src/Finance.Android/Screens/ScreenBase.cs#L119)

Cria contêiner visual de um cartão do dashboard.

Assinatura: `protected LinearLayout DashboardCard(string title, string? detail = null, Color? accent = null)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `card.SetPadding`, `Dp`, `Background`, `DashboardText`, `title.ToUpperInvariant`, `heading.SetTypeface`, `card.AddView`, `string.IsNullOrWhiteSpace`, `ContentLayout.AddView`, `Spacing`.

#### [ScreenBase.DashboardText](../../src/Finance.Android/Screens/ScreenBase.cs#L133)

Cria texto com estilo usado no dashboard.

Assinatura: `protected TextView DashboardText(string text, float size, Color color)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `view.SetTextColor`, `view.SetPadding`, `Dp`.

#### [ScreenBase.DashboardValue](../../src/Finance.Android/Screens/ScreenBase.cs#L141)

Cria controle para destaque de valor no dashboard.

Assinatura: `protected void DashboardValue(LinearLayout card, string amount, Color color = default)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `DashboardText`, `view.SetTypeface`, `card.AddView`.

#### [ScreenBase.AddText](../../src/Finance.Android/Screens/ScreenBase.cs#L150)

Acrescenta um rótulo de texto à tela.

Assinatura: `protected TextView AddText(string text)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `view.SetTextColor`, `view.SetPadding`, `Dp`, `ContentLayout.AddView`, `Spacing`.

#### [ScreenBase.AddSection](../../src/Finance.Android/Screens/ScreenBase.cs#L159)

Acrescenta título/separação visual de seção.

Assinatura: `protected void AddSection(string title, string? description = null)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `AddText`, `heading.SetTypeface`, `Spacing`, `AddText(description).SetTextColor`.

#### [ScreenBase.AddField](../../src/Finance.Android/Screens/ScreenBase.cs#L168)

Cria entrada de texto com rótulo e configuração de teclado.

Assinatura: `protected EditText AddField(string hint, bool password = false)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `AddText`, `label.SetTypeface`, `View.GenerateViewId`, `field.SetTextColor`, `field.SetHintTextColor`, `field.SetMinHeight`, `Dp`, `field.SetPadding`, `Background`, `ContentLayout.AddView`, `Spacing`.

Estado atribuído diretamente: `Id`, `InputType`.

#### [ScreenBase.AddEmailField](../../src/Finance.Android/Screens/ScreenBase.cs#L189)

Cria campo configurado para email.

Assinatura: `protected EditText AddEmailField()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `AddField`.

#### [ScreenBase.Required](../../src/Finance.Android/Screens/ScreenBase.cs#L196)

Valida preenchimento antes de enviar a operação.

Assinatura: `protected bool Required(EditText field, string message)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `field.RequestFocus`.

#### [ScreenBase.AddSelect](../../src/Finance.Android/Screens/ScreenBase.cs#L206)

Cria um seletor que associa opções visuais aos valores usados no contrato.

Assinatura: `protected Spinner AddSelect(string title, string[] labels, int selected)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `AddText`, `View.GenerateViewId`, `adapter.SetDropDownViewResource`, `spinner.SetMinimumHeight`, `Dp`, `Background`, `spinner.SetSelection`, `ContentLayout.AddView`, `Spacing`.

#### [ScreenBase.AddButton](../../src/Finance.Android/Screens/ScreenBase.cs#L221)

Cria botão com tratamento de clique assíncrono, estado e falhas.

Assinatura: `protected Button AddButton(string text, Func<Task> action, ButtonStyle style = ButtonStyle.Secondary)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Color.Rgb`, `button.SetAllCaps`, `button.SetMinHeight`, `Dp`, `button.SetPadding`, `button.SetTextColor`, `states.AddState`, `Background`, `Array.Empty<int>`, `global::Android.Content.Res.ColorStateList.ValueOf`, `Color.Argb`, `ContentLayout.AddView`, `Spacing`, `button.PerformHapticFeedback` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `Busy`.

#### [ScreenBase.Open](../../src/Finance.Android/Screens/ScreenBase.cs#L249)

Recupera o conteúdo protegido; em ScreenBase é a navegação genérica para outra Activity.

Assinatura: `protected void Open<T>()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `StartActivity`, `new global::Android.Content.Intent().SetClassName`.

#### [ScreenBase.OpenLogin](../../src/Finance.Android/Screens/ScreenBase.cs#L250)

Redireciona para o fluxo de acesso/login.

Assinatura: `protected void OpenLogin()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `new global::Android.Content.Intent().SetClassName`, `intent.SetFlags`, `StartActivity`, `Finish`.

#### [ScreenBase.Brand](../../src/Finance.Android/Screens/ScreenBase.cs#L257)

Cria o selo "W" da marca usado no cabeçalho.

Assinatura: `private TextView Brand()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `brand.SetTypeface`, `brand.SetTextColor`, `Background`.

### `ButtonStyle` — enum (opções nomeadas)

Valores: `Secondary`, `Primary`, `Destructive`.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-19"></a>
## SignUpActivity.cs

Arquivo: [src/Finance.Android/Screens/SignUpActivity.cs](../../src/Finance.Android/Screens/SignUpActivity.cs)

Tela de criação do cadastro Winnie e reenvio de confirmação de email.

### `SignUpActivity` — classe

Herda/implementa: `: ScreenBase`.

#### [SignUpActivity.OnCreate](../../src/Finance.Android/Screens/SignUpActivity.cs#L6)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `SetUpScreen`, `AddEmailField`, `AddText`, `AddField`, `AddButton`, `Required`, `AppServices.Api.Send`, `email.Text!.Trim`, `Finish`.


<a id="arquivo-20"></a>
## SourcesActivity.cs

Arquivo: [src/Finance.Android/Screens/SourcesActivity.cs](../../src/Finance.Android/Screens/SourcesActivity.cs)

Tela legada de autorização da captura, escolha de bancos, permissão do listener e estado da fila.

### `SourcesActivity` — classe

Herda/implementa: `: ScreenBase`.

#### [SourcesActivity.OnCreate](../../src/Finance.Android/Screens/SourcesActivity.cs#L11)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `SetUpScreen`, `AddText`, `AddSection`, `PackageManager!.GetApplicationInfo`, `CaptureState.Sources.Split(',').Contains`, `CaptureState.Sources.Split`, `checks.Add`, `ContentLayout.AddView`, `AddButton`, `StartActivity`, `AppServices.Api.Send`, `CaptureState.Identify`, `profile.Data.GetProperty("id").GetString` (lista parcial; o link mostra o corpo completo).

#### [SourcesActivity.OnResume](../../src/Finance.Android/Screens/SourcesActivity.cs#L50)

Atualiza o estado quando a tela volta ao primeiro plano; pode disparar uma nova carga.

Assinatura: `protected override void OnResume()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnResume`, `CaptureState.Pause`.


<a id="arquivo-21"></a>
## TransactionDetailActivity.cs

Arquivo: [src/Finance.Android/Screens/TransactionDetailActivity.cs](../../src/Finance.Android/Screens/TransactionDetailActivity.cs)

Detalhe de uma movimentação importada: permite escolher categoria, descrição pessoal e estado de revisão (PATCH /transactions/{id}/review).

### `TransactionDetailActivity` — classe

Herda/implementa: `: ScreenBase`.

**Estado interno / constantes:**

- `private static readonly IReadOnlyList<LabeledOption> Categories = AssistantLabels.OpenFinanceCategories;`
- `private static readonly IReadOnlyList<LabeledOption> Reviews = AssistantLabels.Reviews;`
- `private string _id = "";`
- `private Spinner? _category;`
- `private EditText? _personalDescription;`
- `private Spinner? _review, _reconciliation;`

#### [TransactionDetailActivity.OnCreate](../../src/Finance.Android/Screens/TransactionDetailActivity.cs#L18)

Inicializa o componente. Em Activity monta os controles e liga eventos; em SqliteQueue cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `.GetStringExtra`, `SetUpScreen`, `string.IsNullOrWhiteSpace`, `AddText`, `AddButton`, `Categories.ToList().FindIndex`, `Categories.ToList`, `AddSelect`, `Categories.Select`, `AddField`, `Reviews.Select(x => x.Label).ToArray`, `Reviews.Select`, `AssistantLabels.IndexOf` (lista parcial; o link mostra o corpo completo).

#### [TransactionDetailActivity.UndoInternalMovement](../../src/Finance.Android/Screens/TransactionDetailActivity.cs#L54)

Pede à API para desfazer a marcação de movimentação interna; a transação volta aos totais.

Assinatura: `private async Task UndoInternalMovement()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Send`.

#### [TransactionDetailActivity.Save](../../src/Finance.Android/Screens/TransactionDetailActivity.cs#L60)

Persiste os dados sob responsabilidade deste componente; em ReviewService também traduz conflitos de concorrência.

Assinatura: `private async Task Save()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `_personalDescription.Text.Trim`, `AppServices.Api.Send`.


<a id="arquivo-22"></a>
## ProtectedCredentials.cs

Arquivo: [src/Finance.Android/Security/ProtectedCredentials.cs](../../src/Finance.Android/Security/ProtectedCredentials.cs)

Armazena tokens protegidos no Android. Cofre usa Android Keystore e criptografia para proteger/abrir o conteúdo.

### `ProtectedCredentials` — classe

Herda/implementa: `: ITokenStore`.

**Construtor primário / dados posicionais:** `ProtectedCredentials(Context context)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private readonly string filePath = Path.Combine(context.FilesDir!.AbsolutePath, "sessao.cifrada");`

#### [ProtectedCredentials.Read](../../src/Finance.Android/Security/ProtectedCredentials.cs#L13)

Lê e interpreta os dados do contrato/componente; parâmetros e chamadas abaixo mostram a fonte exata.

Assinatura: `public Tokens? Read()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `File.Exists`, `JsonSerializer.Deserialize<Tokens>`, `Encoding.UTF8.GetString`, `Vault.Open`, `File.ReadAllBytes`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Credenciais locais indisponiveis. Encerre a sessao local e entre novamente.");`.

#### [ProtectedCredentials.Save](../../src/Finance.Android/Security/ProtectedCredentials.cs#L20)

Persiste os dados sob responsabilidade deste componente; em ReviewService também traduz conflitos de concorrência.

Assinatura: `public void Save(Tokens tokens)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Vault.Encrypt`, `Encoding.UTF8.GetBytes`, `JsonSerializer.Serialize`, `File.WriteAllBytes`, `File.Move`.

#### [ProtectedCredentials.Clear](../../src/Finance.Android/Security/ProtectedCredentials.cs#L25)

Remove o estado armazenado sob responsabilidade deste componente, por exemplo tokens ou preferências da pessoa.

Assinatura: `public void Clear()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `File.Exists`, `File.Delete`.

### `Vault` — classe

**Estado interno / constantes:**

- `private static readonly object gate = new();`

#### [Vault.Key](../../src/Finance.Android/Security/ProtectedCredentials.cs#L30)

Obtém/cria a chave de proteção no Android Keystore.

Assinatura: `private static IKey Key(string alias, bool create)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `KeyStore.GetInstance`, `store.Load`, `store.ContainsAlias`, `KeyGenerator.GetInstance`, `generator.Init`, `new KeyGenParameterSpec.Builder(alias, KeyStorePurpose.Encrypt \| KeyStorePurpose.Decrypt) .SetBlockModes(KeyProperties.BlockModeGcm).SetEncryptionPaddings(KeyProperties.EncryptionPaddingNone).Build`, `new KeyGenParameterSpec.Builder(alias, KeyStorePurpose.Encrypt \| KeyStorePurpose.Decrypt) .SetBlockModes(KeyProperties.BlockModeGcm).SetEncryptionPaddings`, `new KeyGenParameterSpec.Builder(alias, KeyStorePurpose.Encrypt \| KeyStorePurpose.Decrypt) .SetBlockModes`, `generator.GenerateKey`, `store.GetKey`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Chave local perdida. Nao e possivel abrir os dados.");`.

#### [Vault.Encrypt](../../src/Finance.Android/Security/ProtectedCredentials.cs#L43)

Criptografa o texto antes de armazená-lo no aparelho.

Assinatura: `public static byte[] Encrypt(byte[] text, string alias)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Cipher.GetInstance`, `cipher.Init`, `Key`, `cipher.GetIV()!.Concat(cipher.DoFinal(text)!).ToArray`, `cipher.GetIV()!.Concat`, `cipher.GetIV`, `cipher.DoFinal`.

#### [Vault.Open](../../src/Finance.Android/Security/ProtectedCredentials.cs#L52)

Recupera o conteúdo protegido; em ScreenBase é a navegação genérica para outra Activity.

Assinatura: `public static byte[] Open(byte[] data, string alias)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Cipher.GetInstance`, `cipher.Init`, `Key`, `cipher.DoFinal`.

Rejeições explícitas no corpo: `throw new ArgumentException("Conteudo cifrado invalido.");`.


<a id="arquivo-23"></a>
## UploadJobService.cs

Arquivo: [src/Finance.Android/Sync/UploadJobService.cs](../../src/Finance.Android/Sync/UploadJobService.cs)

Trabalho Android que envia a fila de notificações, respeita sessão, retentativas e respostas HTTP.

### `UploadJobService` — classe

Herda/implementa: `: JobService`.

**Estado interno / constantes:**

- `private static readonly SemaphoreSlim gate = new(1, 1);`

#### [UploadJobService.Schedule](../../src/Finance.Android/Sync/UploadJobService.cs#L11)

Solicita ao JobScheduler uma tentativa futura de envio com rede e atraso mínimo.

Assinatura: `public static void Schedule(long delay = 30000)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Application.Context.GetSystemService`, `new JobInfo.Builder(6006, new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(UploadJobService)))) .SetRequiredNetworkType(NetworkType.Any)!.SetMinimumLatency(delay)!.SetPersisted(true)!.Build`, `new JobInfo.Builder(6006, new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(UploadJobService)))) .SetRequiredNetworkType(NetworkType.Any)!.SetMinimumLatency(delay)!.SetPersisted`, `new JobInfo.Builder(6006, new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(UploadJobService)))) .SetRequiredNetworkType(NetworkType.Any)!.SetMinimumLatency`, `new JobInfo.Builder(6006, new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(UploadJobService)))) .SetRequiredNetworkType`, `Java.Lang.Class.FromType`, `scheduler.Schedule`.

#### [UploadJobService.OnStartJob](../../src/Finance.Android/Sync/UploadJobService.cs#L18)

Inicia envio em segundo plano e informa ao Android a conclusão/reagendamento.

Assinatura: `public override bool OnStartJob(JobParameters? args)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Task.Run`, `Send`, `JobFinished`, `CaptureState.CanCapture`, `Schedule`, `NextDelay`.

#### [UploadJobService.NextDelay](../../src/Finance.Android/Sync/UploadJobService.cs#L22)

Calcula espera crescente entre retentativas com limite máximo.

Assinatura: `private static long NextDelay()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Application.Context.GetSharedPreferences`, `Math.Min`, `p.GetInt`, `p.Edit()!.PutInt("tentativa", attempt)!.Commit`, `p.Edit()!.PutInt`, `p.Edit`.

#### [UploadJobService.OnStopJob](../../src/Finance.Android/Sync/UploadJobService.cs#L29)

Informa ao Android como tratar a interrupção do trabalho.

Assinatura: `public override bool OnStopJob(JobParameters? args)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

#### [UploadJobService.Send](../../src/Finance.Android/Sync/UploadJobService.cs#L30)

Envia os dados pelo transporte deste componente: HTTP no cliente móvel, SMTP no EmailSender ou fila no JobService.

Assinatura: `public static async Task<bool> Send()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `gate.WaitAsync`, `CaptureState.CanCapture`, `AppServices.Api.Send`, `profile.Data.GetProperty("id").GetString`, `profile.Data.GetProperty`, `CaptureState.Pause`, `queue.Next`, `Application.Context.GetSharedPreferences("envio", FileCreationMode.Private)!.Edit()!.PutInt("tentativa", 0)!.Commit`, `Application.Context.GetSharedPreferences("envio", FileCreationMode.Private)!.Edit()!.PutInt`, `Application.Context.GetSharedPreferences("envio", FileCreationMode.Private)!.Edit`, `Application.Context.GetSharedPreferences`, `queue.Acknowledge`, `Schedule`, `Math.Max` (lista parcial; o link mostra o corpo completo).

