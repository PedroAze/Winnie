# Catálogo: Finance.Android

Revisão do código: 05/12/2026. [Índice](README.md) · [Guia explicado](../entenda-o-winnie.md).

Cada entrada aponta ao arquivo original. Assinaturas, membros e chamadas foram extraídos da sintaxe C# (Roslyn); as explicações descrevem o papel dos componentes. Chamadas listadas não representam necessariamente ordem de execução: podem estar em ramos, lambdas ou condições. `public` é acesso externo; `private` restringe ao tipo; `protected` permite classes derivadas.

- [AppServices.cs](#arquivo-1)
- [Captura/EstadoCaptura.cs](#arquivo-2)
- [Captura/FinanceNotificationListener.cs](#arquivo-3)
- [MainActivity.cs](#arquivo-4)
- [Persistencia/FilaSqlite.cs](#arquivo-5)
- [Preferencias/DisplayPreferencesStore.cs](#arquivo-6)
- [Seguranca/CredenciaisProtegidas.cs](#arquivo-7)
- [Sincronizacao/EnvioJobService.cs](#arquivo-8)
- [Telas/AcessoActivity.cs](#arquivo-9)
- [Telas/AnaliseCategoriasActivity.cs](#arquivo-10)
- [Telas/CadastroActivity.cs](#arquivo-11)
- [Telas/ConectarOpenFinanceActivity.cs](#arquivo-12)
- [Telas/DashboardActivity.cs](#arquivo-13)
- [Telas/DetalheMovimentacaoActivity.cs](#arquivo-14)
- [Telas/HistoricoActivity.cs](#arquivo-15)
- [Telas/OpenFinanceActivity.cs](#arquivo-16)
- [Telas/OrigensActivity.cs](#arquivo-17)
- [Telas/PerfilActivity.cs](#arquivo-18)
- [Telas/PreferenciasActivity.cs](#arquivo-19)
- [Telas/RecuperacaoActivity.cs](#arquivo-20)
- [Telas/RegrasCategoriaActivity.cs](#arquivo-21)
- [Telas/RevisaoActivity.cs](#arquivo-22)
- [Telas/TelaBase.cs](#arquivo-23)

<a id="arquivo-1"></a>
## AppServices.cs

Arquivo: [src/Finance.Android/AppServices.cs](../../src/Finance.Android/AppServices.cs)

Monta a sessão e o cliente HTTP compartilhados pelo app; a URL atual aponta para HTTPS local na porta 5081.

### `AppServices` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Sessao](../../src/Finance.Android/AppServices.cs#L6) | `public static Sessao Sessao { get; } = new(new CredenciaisProtegidas(Application.Context));` |
| [Api](../../src/Finance.Android/AppServices.cs#L7) | `public static ClienteAssistente Api { get; } = new(new HttpClient(new Xamarin.Android.Net.AndroidMessageHandler()) { BaseAddress = new Uri("https://localhost:5081/api/assistente/"), Timeout = TimeSpan.FromSeconds(30) }, Sessao);` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-2"></a>
## EstadoCaptura.cs

Arquivo: [src/Finance.Android/Captura/EstadoCaptura.cs](../../src/Finance.Android/Captura/EstadoCaptura.cs)

Controla usuário, instalação, bancos escolhidos e permissão da captura legada em preferências Android.

### `EstadoCaptura` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Prefs](../../src/Finance.Android/Captura/EstadoCaptura.cs#L7) | `private static ISharedPreferences Prefs => Application.Context.GetSharedPreferences("captura", FileCreationMode.Private)!;` |
| [Pessoa](../../src/Finance.Android/Captura/EstadoCaptura.cs#L8) | `public static string Pessoa => Prefs.GetString("pessoa", "")!;` |
| [Instalacao](../../src/Finance.Android/Captura/EstadoCaptura.cs#L9) | `public static string Instalacao => Prefs.GetString("instalacao_" + Pessoa, "")!;` |
| [Origens](../../src/Finance.Android/Captura/EstadoCaptura.cs#L10) | `public static string Origens => Prefs.GetString("origens_" + Pessoa, "")!;` |
| [Ativa](../../src/Finance.Android/Captura/EstadoCaptura.cs#L11) | `public static bool Ativa => Prefs.GetBoolean("ativa", false);` |
| [Erro](../../src/Finance.Android/Captura/EstadoCaptura.cs#L12) | `public static string Erro { get => Prefs.GetString("erro", "")!; set => Prefs.Edit()!.PutString("erro", value)!.Commit(); }` |
| [Permitida](../../src/Finance.Android/Captura/EstadoCaptura.cs#L13) | `public static bool Permitida { get { var component = new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(FinanceNotificationListener))); if (OperatingSystem.IsAndroidVersionAtLeast(27)) return ((Notificatio… (ver código)` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `public static readonly IReadOnlyDictionary<string, string> Pacotes = new Dictionary<string, string> { ["nubank"] = "com.nu.production", ["itau"] = "com.itau", ["bradesco"] = "com.bradesco" };`

#### [EstadoCaptura.Identificar](../../src/Finance.Android/Captura/EstadoCaptura.cs#L24)

Associa a captura à pessoa e cria o identificador de instalação local quando necessário; troca de pessoa pausa a captura.

Assinatura: `public static void Identificar(string pessoa)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Pausar`, `Prefs.Edit()!.PutString`, `Prefs.Edit`, `string.IsNullOrEmpty`, `Prefs.GetString`, `editor.PutString`, `Guid.NewGuid().ToString`, `Guid.NewGuid`, `editor.Commit`.

#### [EstadoCaptura.Autorizar](../../src/Finance.Android/Captura/EstadoCaptura.cs#L31)

Persiste as origens escolhidas e ativa a captura local.

Assinatura: `public static void Autorizar(string[] origens)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Prefs.Edit()!.PutString("origens_" + Pessoa, string.Join(",", origens))!.PutBoolean("ativa", true)!.Commit`, `Prefs.Edit()!.PutString("origens_" + Pessoa, string.Join(",", origens))!.PutBoolean`, `Prefs.Edit()!.PutString`, `Prefs.Edit`, `string.Join`.

#### [EstadoCaptura.Pausar](../../src/Finance.Android/Captura/EstadoCaptura.cs#L32)

Desativa a captura em preferências sem apagar o histórico remoto.

Assinatura: `public static void Pausar()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Prefs.Edit()!.PutBoolean("ativa", false)!.Commit`, `Prefs.Edit()!.PutBoolean`, `Prefs.Edit`.

#### [EstadoCaptura.PodeCapturar](../../src/Finance.Android/Captura/EstadoCaptura.cs#L33)

Verifica se há autorização, pessoa, permissão Android e sessão para capturar.

Assinatura: `public static bool PodeCapturar()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrEmpty`.


<a id="arquivo-3"></a>
## FinanceNotificationListener.cs

Arquivo: [src/Finance.Android/Captura/FinanceNotificationListener.cs](../../src/Finance.Android/Captura/FinanceNotificationListener.cs)

Recebe callbacks do Android para notificações; filtra a captura autorizada e encaminha ocorrências à fila.

### `FinanceNotificationListener` — classe

Herda/implementa: `: NotificationListenerService`.

**Estado interno / constantes:**

- `private bool conectado;`

#### [FinanceNotificationListener.OnListenerConnected](../../src/Finance.Android/Captura/FinanceNotificationListener.cs#L11)

Reage à conexão do listener nativo para atualizar o estado de captura.

Assinatura: `public override void OnListenerConnected()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnListenerConnected`.

#### [FinanceNotificationListener.OnListenerDisconnected](../../src/Finance.Android/Captura/FinanceNotificationListener.cs#L12)

Reage à desconexão do listener nativo.

Assinatura: `public override void OnListenerDisconnected()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `EstadoCaptura.Pausar`, `base.OnListenerDisconnected`.

#### [FinanceNotificationListener.OnNotificationPosted](../../src/Finance.Android/Captura/FinanceNotificationListener.cs#L13)

Recebe a notificação publicada/atualizada e decide se deve colocá-la na fila.

Assinatura: `public override void OnNotificationPosted(StatusBarNotification? sbn)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `EstadoCaptura.PodeCapturar`, `EstadoCaptura.Pacotes.FirstOrDefault`, `EstadoCaptura.Origens.Split(',').Contains`, `EstadoCaptura.Origens.Split`, `.GetCharSequence`, `.ToString`, `(titulo + " " + texto).ToLowerInvariant`, `normal.Contains`, `fila.Receber`, `Sincronizacao.EnvioJobService.Agendar`.

#### [FinanceNotificationListener.OnNotificationRemoved](../../src/Finance.Android/Captura/FinanceNotificationListener.cs#L29)

Trata a remoção da ocorrência da notificação no Android.

Assinatura: `public override void OnNotificationRemoved(StatusBarNotification? sbn)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `EstadoCaptura.PodeCapturar`, `EstadoCaptura.Pacotes.Values.Contains`, `fila.RemoverOcorrencia`.


<a id="arquivo-4"></a>
## MainActivity.cs

Arquivo: [src/Finance.Android/MainActivity.cs](../../src/Finance.Android/MainActivity.cs)

Ponto de entrada Android; encaminha a pessoa para a tela apropriada.

### `MainActivity` — classe

Herda/implementa: `: Telas.AcessoActivity`.

#### [MainActivity.OnCreate](../../src/Finance.Android/MainActivity.cs#L5)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Abrir<Telas.DashboardActivity>`, `Finish`.


<a id="arquivo-5"></a>
## FilaSqlite.cs

Arquivo: [src/Finance.Android/Persistencia/FilaSqlite.cs](../../src/Finance.Android/Persistencia/FilaSqlite.cs)

Banco SQLite no aparelho para guardar e reenviar observações; separa ocorrências, fila e reconhecimento de entrega.

### `FilaSqlite` — classe

Herda/implementa: `: SQLiteOpenHelper`.

#### [FilaSqlite.FilaSqlite](../../src/Finance.Android/Persistencia/FilaSqlite.cs#L12)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public FilaSqlite()`.

#### [FilaSqlite.OnCreate](../../src/Finance.Android/Persistencia/FilaSqlite.cs#L13)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `public override void OnCreate(SQLiteDatabase? db)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `db!.ExecSQL`.

#### [FilaSqlite.OnUpgrade](../../src/Finance.Android/Persistencia/FilaSqlite.cs#L14)

Define o tratamento da mudança de versão do banco SQLite.

Assinatura: `public override void OnUpgrade(SQLiteDatabase? db, int oldVersion, int newVersion)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

#### [FilaSqlite.Receber](../../src/Finance.Android/Persistencia/FilaSqlite.cs#L15)

Processa uma ocorrência recebida e sua identidade; no armazenamento, adiciona o envelope à fila protegida.

Assinatura: `public void Receber(string banco, string pacote, string chave, long post, string titulo, string texto)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `EstadoCaptura.PodeCapturar`, `Convert.ToHexString`, `SHA256.HashData`, `Encoding.UTF8.GetBytes`, `db.BeginTransaction`, `db.RawQuery`, `c.MoveToFirst`, `Guid.Parse`, `c.GetString`, `c.GetLong`, `DateTimeOffset.Parse`, `c.GetInt`, `c.IsNull`, `IdentidadeObservacao.Receber` (lista parcial; o link mostra o corpo completo).

#### [FilaSqlite.Contar](../../src/Finance.Android/Persistencia/FilaSqlite.cs#L38)

Conta itens pendentes da pessoa na fila local.

Assinatura: `public int Contar(string pessoa)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ReadableDatabase!.RawQuery`, `c.MoveToFirst`, `c.GetInt`.

#### [FilaSqlite.RemoverOcorrencia](../../src/Finance.Android/Persistencia/FilaSqlite.cs#L42)

Remove o vínculo local da ocorrência para distinguir uma futura notificação nova.

Assinatura: `public void RemoverOcorrencia(string chave)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `v.Put`, `WritableDatabase!.Update`.

#### [FilaSqlite.Proximo](../../src/Finance.Android/Persistencia/FilaSqlite.cs#L44)

Obtém o próximo item da fila elegível para a pessoa informada.

Assinatura: `public (string Id, JsonElement Payload)? Proximo(string pessoa)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ReadableDatabase!.RawQuery`, `c.MoveToFirst`, `Encoding.UTF8.GetString`, `Cofre.Abrir`, `Convert.FromBase64String`, `c.GetString`, `JsonSerializer.Deserialize<JsonElement>`.

#### [FilaSqlite.Reconhecer](../../src/Finance.Android/Persistencia/FilaSqlite.cs#L51)

Registra/remove o item confirmado pelo servidor para não reenviá-lo como pendente.

Assinatura: `public void Reconhecer(string pessoa, string id)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `v.PutNull`, `v.Put`, `WritableDatabase!.Update`.

#### [FilaSqlite.Descartar](../../src/Finance.Android/Persistencia/FilaSqlite.cs#L56)

Descarta o item/observação solicitado segundo o escopo e validações do componente.

Assinatura: `public void Descartar(string pessoa)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `v.PutNull`, `v.Put`, `WritableDatabase!.Update`.


<a id="arquivo-6"></a>
## DisplayPreferencesStore.cs

Arquivo: [src/Finance.Android/Preferencias/DisplayPreferencesStore.cs](../../src/Finance.Android/Preferencias/DisplayPreferencesStore.cs)

Preferências visuais por pessoa: ocultação de valores, tema e última seção.

### `DisplayPreferencesStore` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [OcultarValores](../../src/Finance.Android/Preferencias/DisplayPreferencesStore.cs#L20) | `public bool OcultarValores => _preferences.GetBoolean(ChaveOcultarValores, false);` |
| [Tema](../../src/Finance.Android/Preferencias/DisplayPreferencesStore.cs#L21) | `public string Tema => _preferences.GetString(ChaveTema, "escuro") ?? "escuro";` |
| [UltimaSecao](../../src/Finance.Android/Preferencias/DisplayPreferencesStore.cs#L22) | `public string UltimaSecao => _preferences.GetString(ChaveUltimaSecao, "overview") ?? "overview";` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `private const string NomeArquivo = "winnie_display_preferences";`
- `private const string ChaveOcultarValores = "ocultarValores";`
- `private const string ChaveTema = "tema";`
- `private const string ChaveUltimaSecao = "ultimaSecao";`
- `private readonly ISharedPreferences _preferences;`

#### [DisplayPreferencesStore.DisplayPreferencesStore](../../src/Finance.Android/Preferencias/DisplayPreferencesStore.cs#L14)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public DisplayPreferencesStore(Context context)`.

Operações/dependências chamadas: `context.GetSharedPreferences`.

#### [DisplayPreferencesStore.SalvarOcultarValores](../../src/Finance.Android/Preferencias/DisplayPreferencesStore.cs#L24)

Persiste a escolha de esconder valores monetários na interface.

Assinatura: `public void SalvarOcultarValores(bool valor)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `_preferences.Edit`, `.PutBoolean`, `.Apply`.

#### [DisplayPreferencesStore.SalvarTema](../../src/Finance.Android/Preferencias/DisplayPreferencesStore.cs#L27)

Persiste a preferência de tema.

Assinatura: `public void SalvarTema(string tema)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `_preferences.Edit`, `.PutString`, `.Apply`.

Rejeições explícitas no corpo: `throw new ArgumentException("O tema deve ser informado.", nameof(tema));`.

#### [DisplayPreferencesStore.SalvarUltimaSecao](../../src/Finance.Android/Preferencias/DisplayPreferencesStore.cs#L34)

Persiste qual seção foi escolhida por último.

Assinatura: `public void SalvarUltimaSecao(string secao)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nameof`, `_preferences.Edit`, `.PutString`, `.Apply`.

Rejeições explícitas no corpo: `throw new ArgumentException("A seção deve ser informada.", nameof(secao));`.

#### [DisplayPreferencesStore.Limpar](../../src/Finance.Android/Preferencias/DisplayPreferencesStore.cs#L41)

Remove o estado armazenado sob responsabilidade deste componente, por exemplo tokens ou preferências da pessoa.

Assinatura: `public void Limpar()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `_preferences.Edit`, `.Clear`, `.Apply`.


<a id="arquivo-7"></a>
## CredenciaisProtegidas.cs

Arquivo: [src/Finance.Android/Seguranca/CredenciaisProtegidas.cs](../../src/Finance.Android/Seguranca/CredenciaisProtegidas.cs)

Armazena tokens protegidos no Android. Cofre usa Android Keystore e criptografia para proteger/abrir o conteúdo.

### `CredenciaisProtegidas` — classe

Herda/implementa: `: ICredenciais`.

**Construtor primário / dados posicionais:** `CredenciaisProtegidas(Context context)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Estado interno / constantes:**

- `private readonly string arquivo = Path.Combine(context.FilesDir!.AbsolutePath, "sessao.cifrada");`

#### [CredenciaisProtegidas.Ler](../../src/Finance.Android/Seguranca/CredenciaisProtegidas.cs#L13)

Lê e interpreta os dados do contrato/componente; parâmetros e chamadas abaixo mostram a fonte exata.

Assinatura: `public Tokens? Ler()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `File.Exists`, `JsonSerializer.Deserialize<Tokens>`, `Encoding.UTF8.GetString`, `Cofre.Abrir`, `File.ReadAllBytes`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Credenciais locais indisponiveis. Encerre a sessao local e entre novamente.");`.

#### [CredenciaisProtegidas.Salvar](../../src/Finance.Android/Seguranca/CredenciaisProtegidas.cs#L20)

Persiste os dados sob responsabilidade deste componente; em RevisaoService também traduz conflitos de concorrência.

Assinatura: `public void Salvar(Tokens tokens)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Cofre.Cifrar`, `Encoding.UTF8.GetBytes`, `JsonSerializer.Serialize`, `File.WriteAllBytes`, `File.Move`.

#### [CredenciaisProtegidas.Limpar](../../src/Finance.Android/Seguranca/CredenciaisProtegidas.cs#L25)

Remove o estado armazenado sob responsabilidade deste componente, por exemplo tokens ou preferências da pessoa.

Assinatura: `public void Limpar()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `File.Exists`, `File.Delete`.

### `Cofre` — classe

**Estado interno / constantes:**

- `private static readonly object gate = new();`

#### [Cofre.Chave](../../src/Finance.Android/Seguranca/CredenciaisProtegidas.cs#L30)

Obtém/cria a chave de proteção no Android Keystore.

Assinatura: `private static IKey Chave(string alias, bool criar)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `KeyStore.GetInstance`, `store.Load`, `store.ContainsAlias`, `KeyGenerator.GetInstance`, `generator.Init`, `new KeyGenParameterSpec.Builder(alias, KeyStorePurpose.Encrypt \| KeyStorePurpose.Decrypt) .SetBlockModes(KeyProperties.BlockModeGcm).SetEncryptionPaddings(KeyProperties.EncryptionPaddingNone).Build`, `new KeyGenParameterSpec.Builder(alias, KeyStorePurpose.Encrypt \| KeyStorePurpose.Decrypt) .SetBlockModes(KeyProperties.BlockModeGcm).SetEncryptionPaddings`, `new KeyGenParameterSpec.Builder(alias, KeyStorePurpose.Encrypt \| KeyStorePurpose.Decrypt) .SetBlockModes`, `generator.GenerateKey`, `store.GetKey`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Chave local perdida. Nao e possivel abrir os dados.");`.

#### [Cofre.Cifrar](../../src/Finance.Android/Seguranca/CredenciaisProtegidas.cs#L43)

Criptografa o texto antes de armazená-lo no aparelho.

Assinatura: `public static byte[] Cifrar(byte[] texto, string alias)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Cipher.GetInstance`, `cipher.Init`, `Chave`, `cipher.GetIV()!.Concat(cipher.DoFinal(texto)!).ToArray`, `cipher.GetIV()!.Concat`, `cipher.GetIV`, `cipher.DoFinal`.

#### [Cofre.Abrir](../../src/Finance.Android/Seguranca/CredenciaisProtegidas.cs#L52)

Recupera o conteúdo protegido; em TelaBase é a navegação genérica para outra Activity.

Assinatura: `public static byte[] Abrir(byte[] dados, string alias)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Cipher.GetInstance`, `cipher.Init`, `Chave`, `cipher.DoFinal`.

Rejeições explícitas no corpo: `throw new ArgumentException("Conteudo cifrado invalido.");`.


<a id="arquivo-8"></a>
## EnvioJobService.cs

Arquivo: [src/Finance.Android/Sincronizacao/EnvioJobService.cs](../../src/Finance.Android/Sincronizacao/EnvioJobService.cs)

Trabalho Android que envia a fila de notificações, respeita sessão, retentativas e respostas HTTP.

### `EnvioJobService` — classe

Herda/implementa: `: JobService`.

**Estado interno / constantes:**

- `private static readonly SemaphoreSlim gate = new(1, 1);`

#### [EnvioJobService.Agendar](../../src/Finance.Android/Sincronizacao/EnvioJobService.cs#L10)

Solicita ao JobScheduler uma tentativa futura de envio com rede e atraso mínimo.

Assinatura: `public static void Agendar(long atraso = 30000)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Application.Context.GetSystemService`, `new JobInfo.Builder(6006, new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(EnvioJobService)))) .SetRequiredNetworkType(NetworkType.Any)!.SetMinimumLatency(atraso)!.SetPersisted(true)!.Build`, `new JobInfo.Builder(6006, new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(EnvioJobService)))) .SetRequiredNetworkType(NetworkType.Any)!.SetMinimumLatency(atraso)!.SetPersisted`, `new JobInfo.Builder(6006, new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(EnvioJobService)))) .SetRequiredNetworkType(NetworkType.Any)!.SetMinimumLatency`, `new JobInfo.Builder(6006, new ComponentName(Application.Context, Java.Lang.Class.FromType(typeof(EnvioJobService)))) .SetRequiredNetworkType`, `Java.Lang.Class.FromType`, `scheduler.Schedule`.

#### [EnvioJobService.OnStartJob](../../src/Finance.Android/Sincronizacao/EnvioJobService.cs#L17)

Inicia envio em segundo plano e informa ao Android a conclusão/reagendamento.

Assinatura: `public override bool OnStartJob(JobParameters? args)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Task.Run`, `Enviar`, `JobFinished`, `EstadoCaptura.PodeCapturar`, `Agendar`, `ProximoAtraso`.

#### [EnvioJobService.ProximoAtraso](../../src/Finance.Android/Sincronizacao/EnvioJobService.cs#L21)

Calcula espera crescente entre retentativas com limite máximo.

Assinatura: `private static long ProximoAtraso()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Application.Context.GetSharedPreferences`, `Math.Min`, `p.GetInt`, `p.Edit()!.PutInt("tentativa", attempt)!.Commit`, `p.Edit()!.PutInt`, `p.Edit`.

#### [EnvioJobService.OnStopJob](../../src/Finance.Android/Sincronizacao/EnvioJobService.cs#L28)

Informa ao Android como tratar a interrupção do trabalho.

Assinatura: `public override bool OnStopJob(JobParameters? args)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

#### [EnvioJobService.Enviar](../../src/Finance.Android/Sincronizacao/EnvioJobService.cs#L29)

Envia os dados pelo transporte deste componente: HTTP no cliente móvel, SMTP no EmailSender ou fila no JobService.

Assinatura: `public static async Task<bool> Enviar()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `gate.WaitAsync`, `EstadoCaptura.PodeCapturar`, `AppServices.Api.Enviar`, `perfil.Dados.GetProperty("id").GetString`, `perfil.Dados.GetProperty`, `EstadoCaptura.Pausar`, `fila.Proximo`, `Application.Context.GetSharedPreferences("envio", FileCreationMode.Private)!.Edit()!.PutInt("tentativa", 0)!.Commit`, `Application.Context.GetSharedPreferences("envio", FileCreationMode.Private)!.Edit()!.PutInt`, `Application.Context.GetSharedPreferences("envio", FileCreationMode.Private)!.Edit`, `Application.Context.GetSharedPreferences`, `fila.Reconhecer`, `Agendar`, `Math.Max` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-9"></a>
## AcessoActivity.cs

Arquivo: [src/Finance.Android/Telas/AcessoActivity.cs](../../src/Finance.Android/Telas/AcessoActivity.cs)

Tela de login, com navegação para cadastro e recuperação.

### `AcessoActivity` — classe

Herda/implementa: `: TelaBase`.

#### [AcessoActivity.OnCreate](../../src/Finance.Android/Telas/AcessoActivity.cs#L6)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Montar`, `CampoEmail`, `Campo`, `Botao`, `Obrigatorio`, `Captura.EstadoCaptura.Pausar`, `AppServices.Api.Entrar`, `email.Text!.Trim`, `Abrir<DashboardActivity>`, `Finish`, `Abrir<CadastroActivity>`, `Abrir<RecuperacaoActivity>`, `Texto`.


<a id="arquivo-10"></a>
## AnaliseCategoriasActivity.cs

Arquivo: [src/Finance.Android/Telas/AnaliseCategoriasActivity.cs](../../src/Finance.Android/Telas/AnaliseCategoriasActivity.cs)

Tela de análise de despesas por categoria: escolhe período, fonte (contas/cartões/conta específica) e moeda; consome /historico/resumo-categorias.

### `AnaliseCategoriasActivity` — classe

Herda/implementa: `: TelaBase`.

**Estado interno / constantes:**

- `private readonly List<(string Id, string Nome, string Tipo)> _todasAsContas = [];`
- `private string _fonte = "contas";`
- `private DateOnly? _dataInicial, _dataFinal;`
- `private Spinner? _conta;`
- `private TextView? _periodo;`
- `private int _inicioResultados;`

#### [AnaliseCategoriasActivity.OnCreate](../../src/Finance.Android/Telas/AnaliseCategoriasActivity.cs#L18)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Montar`, `Iniciar`.

#### [AnaliseCategoriasActivity.Iniciar](../../src/Finance.Android/Telas/AnaliseCategoriasActivity.cs#L25)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task Iniciar()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `_todasAsContas.Clear`, `dados.GetProperty("contas").EnumerateArray`, `dados.GetProperty`, `_todasAsContas.Add`, `item.GetProperty("id").GetString`, `item.GetProperty`, `item.GetProperty("nome").GetString`, `item.GetProperty("tipo").GetString`, `MontarTela`, `Recarregar`, `Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para`.

#### [AnaliseCategoriasActivity.MontarTela](../../src/Finance.Android/Telas/AnaliseCategoriasActivity.cs#L43)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void MontarTela()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Montar`, `Botao`, `MontarTela`, `Recarregar`, `Secao`, `DateOnly.FromDateTime`, `_dataFinal.Value.AddDays`, `AtualizarPeriodo`, `Texto`, `DescreverPeriodo`, `EscolherData`, `ContasDaFonte().ToArray`, `ContasDaFonte`, `Selecao` (lista parcial; o link mostra o corpo completo).

#### [AnaliseCategoriasActivity.ContasDaFonte](../../src/Finance.Android/Telas/AnaliseCategoriasActivity.cs#L76)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private IEnumerable<(string Id, string Nome, string Tipo)> ContasDaFonte()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `_todasAsContas.Where`, `string.Equals`.

#### [AnaliseCategoriasActivity.EscolherData](../../src/Finance.Android/Telas/AnaliseCategoriasActivity.cs#L80)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private Task EscolherData(bool inicial)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `DateOnly.FromDateTime`, `new DatePickerDialog(this, async (_, args) => { var escolhida = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth); if (inicial) _dataInicial = escolhida; else _dataFinal = escolhida; AtualizarPeriodo(); await Recarregar(); }, referencia.Year, referencia.Month - 1, referencia.Day).Show`, `AtualizarPeriodo`, `Recarregar`.

#### [AnaliseCategoriasActivity.AtualizarPeriodo](../../src/Finance.Android/Telas/AnaliseCategoriasActivity.cs#L94)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void AtualizarPeriodo()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `DescreverPeriodo`.

#### [AnaliseCategoriasActivity.DescreverPeriodo](../../src/Finance.Android/Telas/AnaliseCategoriasActivity.cs#L99)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private string DescreverPeriodo()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `.ToString`.

#### [AnaliseCategoriasActivity.Recarregar](../../src/Finance.Android/Telas/AnaliseCategoriasActivity.cs#L103)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task Recarregar()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Conteudo.RemoveViewAt`, `parametros.Add`, `_dataInicial.Value.ToString`, `_dataFinal.Value.ToString`, `ContasDaFonte().ToArray`, `ContasDaFonte`, `AppServices.Api.Enviar`, `string.Join`, `dados.GetProperty("moeda").GetString`, `dados.GetProperty`, `dados.GetProperty("categorias").EnumerateArray`, `categoria.GetProperty("categoria").GetString`, `categoria.GetProperty`, `categoria.GetProperty("valor").GetDecimal` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-11"></a>
## CadastroActivity.cs

Arquivo: [src/Finance.Android/Telas/CadastroActivity.cs](../../src/Finance.Android/Telas/CadastroActivity.cs)

Tela de criação do cadastro Winnie e reenvio de confirmação de email.

### `CadastroActivity` — classe

Herda/implementa: `: TelaBase`.

#### [CadastroActivity.OnCreate](../../src/Finance.Android/Telas/CadastroActivity.cs#L6)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Montar`, `CampoEmail`, `Texto`, `Campo`, `Botao`, `Obrigatorio`, `AppServices.Api.Enviar`, `email.Text!.Trim`, `Finish`.


<a id="arquivo-12"></a>
## ConectarOpenFinanceActivity.cs

Arquivo: [src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs)

Hospeda o widget Pluggy em WebView, recebe callbacks e envia o item conectado para validação na API.

### `ConectarOpenFinanceActivity` — classe

Herda/implementa: `: Activity`.

**Estado interno / constantes:**

- `private WebView? _webView;`
- `private string? _itemIdEmProcessamento;`

#### [ConectarOpenFinanceActivity.OnCreate](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L15)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override async void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `.SetFlags`, `SetContentView`, `Finance.Android.AppServices.Api.Enviar`, `response.Dados.GetProperty("accessToken").GetString`, `response.Dados.GetProperty`, `string.IsNullOrWhiteSpace`, `.SetAcceptCookie`, `.SetAcceptThirdPartyCookies`, `_webView.SetWebViewClient`, `_webView.SetWebChromeClient`, `_webView.AddJavascriptInterface`, `_webView.LoadDataWithBaseURL`, `CriarPagina`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("A API não devolveu um Connect Token.");`.

Estado atribuído diretamente: `Text`.

#### [ConectarOpenFinanceActivity.OnDestroy](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L65)

Libera recursos da tela/WebView ao ser destruída pelo Android.

Assinatura: `protected override void OnDestroy()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `.Destroy`, `base.OnDestroy`.

#### [ConectarOpenFinanceActivity.CriarPagina](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L72)

Monta o HTML/JavaScript que hospeda o widget Pluggy dentro da WebView.

Assinatura: `private string CriarPagina(string connectToken)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `JsonSerializer.Serialize`.

#### [ConectarOpenFinanceActivity.SalvarConexaoAsync](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L144)

Envia o item retornado pelo widget para o servidor verificar propriedade e registrar a conexão.

Assinatura: `private async Task SalvarConexaoAsync(string itemId)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Log.Error`, `Log.Debug`, `Finance.Android.AppServices.Api.Enviar`, `RunOnUiThread`, `Toast.MakeText`, `.Show`, `Finish`, `exception.GetType`.

#### [ConectarOpenFinanceActivity.InformarFalha](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L176)

Apresenta uma falha do fluxo de conexão ao usuário.

Assinatura: `private void InformarFalha(string mensagem)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Log.Error`, `RunOnUiThread`, `Toast.MakeText`, `.Show`.

#### [ConectarOpenFinanceActivity.TentarSalvarItem](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L182)

Tenta recuperar e encaminhar o identificador de item produzido pelo widget.

Assinatura: `private bool TentarSalvarItem(string itemId)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `SalvarConexaoAsync`.

#### [ConectarOpenFinanceActivity.LerParametro](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L191)

Extrai um parâmetro de callback/URL usado no fluxo da WebView.

Assinatura: `private static string? LerParametro(Uri uri, string nome)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `uri.Query.TrimStart('?').Split`, `uri.Query.TrimStart`, `trecho.Split`, `string.Equals`, `Uri.UnescapeDataString`, `partes[1].Replace`.

### `WidgetBridge` — classe

Herda/implementa: `: Java.Lang.Object`.

**Construtor primário / dados posicionais:** `WidgetBridge(ConectarOpenFinanceActivity activity)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [WidgetBridge.ConexaoCriada](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L129)

Callback JavaScript que informa o item conectado à Activity.

Assinatura: `public async void ConexaoCriada(string itemId)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `activity.SalvarConexaoAsync`.

#### [WidgetBridge.Fechado](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L134)

Callback de encerramento do widget.

Assinatura: `public void Fechado()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `activity.RunOnUiThread`.

#### [WidgetBridge.Falha](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L139)

Callback que comunica erro do widget à tela.

Assinatura: `public void Falha(string mensagem)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `activity.InformarFalha`.

### `WidgetWebViewClient` — classe

Herda/implementa: `: WebViewClient`.

**Construtor primário / dados posicionais:** `WidgetWebViewClient(ConectarOpenFinanceActivity activity)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

#### [WidgetWebViewClient.OnPageStarted](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L204)

Acompanha o início da navegação da WebView.

Assinatura: `public override void OnPageStarted(WebView? view, string? url, global::Android.Graphics.Bitmap? favicon)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnPageStarted`, `Uri.TryCreate`, `callbackUri.AbsolutePath.Equals`, `LerParametro`, `string.IsNullOrWhiteSpace`, `Log.Debug`, `activity.TentarSalvarItem`.

#### [WidgetWebViewClient.ShouldOverrideUrlLoading](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L219)

Decide como tratar uma URL solicitada pela WebView, incluindo callbacks do fluxo.

Assinatura: `public override bool ShouldOverrideUrlLoading(WebView? view, IWebResourceRequest? request)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `.ToString`, `DetectarCallback`, `base.ShouldOverrideUrlLoading`.

#### [WidgetWebViewClient.DetectarCallback](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L227)

Reconhece informações de retorno na URL da navegação.

Assinatura: `private void DetectarCallback(string url)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Uri.TryCreate`, `callbackUri.AbsolutePath.Equals`, `LerParametro`, `string.IsNullOrWhiteSpace`, `activity.TentarSalvarItem`.

#### [WidgetWebViewClient.OnReceivedError](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L237)

Apresenta falha de carregamento da WebView.

Assinatura: `public override void OnReceivedError( WebView? view, IWebResourceRequest? request, WebResourceError? error)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnReceivedError`, `Log.Error`, `activity.RunOnUiThread`, `Toast.MakeText`, `.Show`.

#### [WidgetWebViewClient.OnPageFinished](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L252)

Executa o acompanhamento necessário depois de carregar a página.

Assinatura: `public override void OnPageFinished(WebView? view, string? url)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnPageFinished`, `Log.Debug`, `.EvaluateJavascript`.

### `WidgetChromeClient` — classe

Herda/implementa: `: WebChromeClient`.

#### [WidgetChromeClient.OnConsoleMessage](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L264)

Trata mensagens de console do conteúdo web no componente Android.

Assinatura: `public override bool OnConsoleMessage(ConsoleMessage? consoleMessage)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Log.Error`, `consoleMessage.Message`, `consoleMessage.SourceId`, `consoleMessage.LineNumber`.

### `JavascriptValueCallback` — classe

Herda/implementa: `: Java.Lang.Object, IValueCallback`.

#### [JavascriptValueCallback.OnReceiveValue](../../src/Finance.Android/Telas/ConectarOpenFinanceActivity.cs#L275)

Recebe o resultado de execução JavaScript na WebView.

Assinatura: `public void OnReceiveValue(Java.Lang.Object? value)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Log.Debug`.


<a id="arquivo-13"></a>
## DashboardActivity.cs

Arquivo: [src/Finance.Android/Telas/DashboardActivity.cs](../../src/Finance.Android/Telas/DashboardActivity.cs)

Tela principal: carrega/sincroniza dados, monta um snapshot, desenha saldos/cartões e oferece navegação.

### `DashboardActivity` — classe

Herda/implementa: `: TelaBase`.

**Estado interno / constantes:**

- `private DashboardSnapshot? _snapshot;`
- `private DisplayPreferencesStore? _preferences;`
- `private readonly DashboardSyncService _syncService = new(AppServices.Api);`
- `private readonly List<FonteFluxo> _fontesFluxo = [];`
- `private Guid? _fonteFluxoSelecionada;`
- `private string _modoFluxo = "contas";`
- `private bool _sincronizando;`
- `private int _indiceDados;`
- `private bool _dashboardMontado;`

#### [DashboardActivity.OnCreate](../../src/Finance.Android/Telas/DashboardActivity.cs#L24)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Carregar`.

#### [DashboardActivity.OnResume](../../src/Finance.Android/Telas/DashboardActivity.cs#L31)

Atualiza o estado quando a tela volta ao primeiro plano; pode disparar uma nova carga.

Assinatura: `protected override void OnResume()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnResume`, `Carregar`.

#### [DashboardActivity.Carregar](../../src/Finance.Android/Telas/DashboardActivity.cs#L38)

Busca os dados usados pela tela e refaz sua apresentação; trata falhas conforme o corpo do método.

Assinatura: `private async Task Carregar(bool sincronizar = false)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `MontarDashboard`, `BotaoDashboard`, `Carregar`, `Abrir<ConectarOpenFinanceActivity>`, `Abrir<OpenFinanceActivity>`, `Abrir<RevisaoActivity>`, `Abrir<PerfilActivity>`, `acoesRapidas.AddView`, `Dp`, `Conteudo.AddView`, `acoes.AddView`, `_syncService.SynchronizeAsync`, `AppServices.Api.Enviar`, `_fontesFluxo.Clear` (lista parcial; o link mostra o corpo completo).

#### [DashboardActivity.Renderizar](../../src/Finance.Android/Telas/DashboardActivity.cs#L166)

Transforma o snapshot em controles e mensagens visíveis; não consulta diretamente o SQL Server.

Assinatura: `private void Renderizar(DashboardSnapshot snapshot, IReadOnlyList<FluxoMensal>? fluxoMensal = null)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Conteudo.RemoveViewAt`, `CartaoDashboard`, `Color.Rgb`, `resumo.SetPadding`, `Dp`, `ValorDashboard`, `FormatarValor`, `resumo.AddView`, `TextoDashboard`, `AdicionarIndicador`, `snapshot.Accounts.Count.ToString`, `snapshot.Cards.Count.ToString`, `snapshot.Pending.Total.ToString`, `resumoItens.AddView` (lista parcial; o link mostra o corpo completo).

#### [DashboardActivity.CarregarFluxoMensal](../../src/Finance.Android/Telas/DashboardActivity.cs#L208)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task<IReadOnlyList<FluxoMensal>> CarregarFluxoMensal(Guid? contaId, string modo)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `dados.GetProperty("moeda").GetString`, `dados.GetProperty`, `dados.GetProperty("resumo").EnumerateArray().Select(item => new FluxoMensal( item.GetProperty("mes").GetString() ?? "", item.GetProperty("entradas").GetDecimal(), item.GetProperty("saidas").GetDecimal(), moeda)).ToArray`, `dados.GetProperty("resumo").EnumerateArray().Select`, `dados.GetProperty("resumo").EnumerateArray`, `item.GetProperty("mes").GetString`, `item.GetProperty`, `item.GetProperty("entradas").GetDecimal`, `item.GetProperty("saidas").GetDecimal`.

#### [DashboardActivity.RenderizarFluxoMensal](../../src/Finance.Android/Telas/DashboardActivity.cs#L229)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void RenderizarFluxoMensal(IReadOnlyList<FluxoMensal> fluxo)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `_fontesFluxo.FirstOrDefault`, `CartaoDashboard`, `Color.Rgb`, `selecionarFonte.SetAllCaps`, `selecionarFonte.SetTextColor`, `Fundo`, `AbrirSeletorDeFonte`, `card.AddView`, `Dp`, `fluxo.Max`, `Math.Max`, `DateTime.ParseExact(item.Mes + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture) .ToString`, `DateTime.ParseExact`, `CultureInfo.GetCultureInfo` (lista parcial; o link mostra o corpo completo).

#### [DashboardActivity.AbrirSeletorDeFonte](../../src/Finance.Android/Telas/DashboardActivity.cs#L264)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void AbrirSeletorDeFonte()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `_fontesFluxo.OrderByDescending(x => x.EhContaBancaria).ThenBy(x => x.NomeExibicao).ToArray`, `_fontesFluxo.OrderByDescending(x => x.EhContaBancaria).ThenBy`, `_fontesFluxo.OrderByDescending`, `new[] { "Fluxo de caixa (todas as contas bancárias)", "Gastos no cartão (todos os cartões)" } .Concat(fontes.Select(x => x.NomeExibicao)).ToArray`, `new[] { "Fluxo de caixa (todas as contas bancárias)", "Gastos no cartão (todos os cartões)" } .Concat`, `fontes.Select`, `Array.FindIndex`, `builder.SetTitle("Fonte do fluxo mensal")! .SetSingleChoiceItems(opcoes, Math.Max(0, selecionado), (_, args) => { _fonteFluxoSelecionada = args.Which < 2 ? null : fontes[args.Which - 2].Id; _modoFluxo = args.Which == 1 ? "cartoes" : "contas"; dialog?.Dismiss(); _ = AtualizarFluxoMensal(); })! .SetNegativeButton`, `builder.SetTitle("Fonte do fluxo mensal")! .SetSingleChoiceItems`, `builder.SetTitle`, `Math.Max`, `.Dismiss`, `AtualizarFluxoMensal`, `builder.Create` (lista parcial; o link mostra o corpo completo).

#### [DashboardActivity.AtualizarFluxoMensal](../../src/Finance.Android/Telas/DashboardActivity.cs#L288)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task AtualizarFluxoMensal()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `CarregarFluxoMensal`, `Renderizar`.

#### [DashboardActivity.AdicionarFluxo](../../src/Finance.Android/Telas/DashboardActivity.cs#L296)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void AdicionarFluxo(LinearLayout card, string rotulo, decimal valor, decimal maiorValor, Color cor, string moeda)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `cabecalho.AddView`, `TextoDashboard`, `Color.Rgb`, `FormatarValor`, `card.AddView`, `linha.SetPadding`, `Dp`, `Math.Max`, `Fundo`, `linha.AddView`.

#### [DashboardActivity.AdicionarIndicador](../../src/Finance.Android/Telas/DashboardActivity.cs#L312)

Acrescenta um indicador visual de estado/quantidade ao dashboard.

Assinatura: `private void AdicionarIndicador(LinearLayout container, string rotulo, string valor, Color cor)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `bloco.SetPadding`, `Dp`, `bloco.AddView`, `TextoDashboard`, `Color.Rgb`, `ValorDashboard`, `container.AddView`.

#### [DashboardActivity.AdicionarLinha](../../src/Finance.Android/Telas/DashboardActivity.cs#L321)

Acrescenta uma linha de informação à apresentação.

Assinatura: `private void AdicionarLinha(LinearLayout card, string titulo, string valor, Color cor)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `linha.SetGravity`, `linha.SetPadding`, `Dp`, `linha.AddView`, `TextoDashboard`, `Color.Rgb`, `valorView.SetTypeface`, `card.AddView`.

#### [DashboardActivity.FormatarValor](../../src/Finance.Android/Telas/DashboardActivity.cs#L334)

Produz o texto monetário apresentado pela tela, considerando preferências locais.

Assinatura: `private string FormatarValor(decimal valor, string moeda)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `valor.ToString`, `CultureInfo.GetCultureInfo`.

#### [DashboardActivity.NomeInstituicao](../../src/Finance.Android/Telas/DashboardActivity.cs#L339)

Normaliza o nome para exibição e substitui rótulos ausentes/genéricos do provedor.

Assinatura: `private static string NomeInstituicao(string? nome)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nome.Contains`, `nome.Trim`.

#### [DashboardActivity.RenderizarValores](../../src/Finance.Android/Telas/DashboardActivity.cs#L344)

Mostra os valores agrupados usados pelo dashboard.

Assinatura: `private void RenderizarValores(string titulo, IReadOnlyList<AccountSummary> contas, Color cor)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `CartaoDashboard`, `contas.Take`, `DashboardAggregator.Mask`, `AdicionarLinha`, `FormatarValor`, `card.AddView`, `TextoDashboard`, `Color.Rgb`.

#### [DashboardActivity.BotaoDashboard](../../src/Finance.Android/Telas/DashboardActivity.cs#L357)

Cria um botão do dashboard e associa a ação assíncrona.

Assinatura: `private Button BotaoDashboard(string texto, Func<Task> acao)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `botao.SetAllCaps`, `botao.SetTextColor`, `Color.Rgb`, `botao.SetMinHeight`, `Dp`, `global::Android.Content.Res.ColorStateList.ValueOf`, `Color.Argb`, `Fundo`, `botao.PerformHapticFeedback`, `acao`.

#### [DashboardActivity.AbrirMenu](../../src/Finance.Android/Telas/DashboardActivity.cs#L370)

Abre as opções de navegação disponíveis no dashboard.

Assinatura: `private void AbrirMenu()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `builder.SetTitle`, `builder.SetItems`, `AbrirSubmenu`, `Abrir<ConectarOpenFinanceActivity>`, `Abrir<OpenFinanceActivity>`, `Abrir<HistoricoActivity>`, `Abrir<AnaliseCategoriasActivity>`, `Abrir<RevisaoActivity>`, `Abrir<RegrasCategoriaActivity>`, `Abrir<OrigensActivity>`, `Abrir<PerfilActivity>`, `Abrir<PreferenciasActivity>`, `Sair`, `builder.SetNegativeButton` (lista parcial; o link mostra o corpo completo).

#### [DashboardActivity.AbrirSubmenu](../../src/Finance.Android/Telas/DashboardActivity.cs#L393)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void AbrirSubmenu(string titulo, string[] opcoes, Action[] acoes)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `builder.SetTitle`, `builder.SetItems`, `acoes[indice]`, `builder.SetNegativeButton`, `AbrirMenu`, `builder.Show`.

#### [DashboardActivity.Sair](../../src/Finance.Android/Telas/DashboardActivity.cs#L407)

Encerra sessão ou coordena a saída da tela; veja chamadas para limpeza local e revogação.

Assinatura: `private void Sair()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Captura.EstadoCaptura.Pausar`, `.Limpar`, `AppServices.Api.Sair`, `Acesso`.

### `FluxoMensal` — record (contrato de dados)

**Construtor primário / dados posicionais:** `FluxoMensal(string Mes, decimal Entradas, decimal Saidas, string Moeda)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Resultado](../../src/Finance.Android/Telas/DashboardActivity.cs#L418) | `public decimal Resultado => Entradas - Saidas;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `FonteFluxo` — record (contrato de dados)

**Construtor primário / dados posicionais:** `FonteFluxo(Guid Id, string Instituicao, string Nome, string Tipo)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [EhContaBancaria](../../src/Finance.Android/Telas/DashboardActivity.cs#L423) | `public bool EhContaBancaria => string.Equals(Tipo, "BANK", StringComparison.OrdinalIgnoreCase);` |
| [EhCartao](../../src/Finance.Android/Telas/DashboardActivity.cs#L424) | `public bool EhCartao => string.Equals(Tipo, "CREDIT", StringComparison.OrdinalIgnoreCase);` |
| [NomeExibicao](../../src/Finance.Android/Telas/DashboardActivity.cs#L425) | `public string NomeExibicao => $"{Instituicao} · {Nome}";` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-14"></a>
## DetalheMovimentacaoActivity.cs

Arquivo: [src/Finance.Android/Telas/DetalheMovimentacaoActivity.cs](../../src/Finance.Android/Telas/DetalheMovimentacaoActivity.cs)

Detalhe de uma movimentação importada: permite escolher categoria, descrição pessoal e estado de revisão (PATCH /transacoes/{id}/revisao).

### `DetalheMovimentacaoActivity` — classe

Herda/implementa: `: TelaBase`.

**Estado interno / constantes:**

- `private static readonly string[] Categorias = ["Alimentação", "Moradia", "Transporte", "Saúde", "Educação", "Lazer", "Assinaturas", "Salário", "Transferência", "Investimentos", "Outros"];`
- `private string _id = "";`
- `private Spinner? _categoria;`
- `private EditText? _descricaoPessoal;`
- `private Spinner? _revisao, _conciliacao;`

#### [DetalheMovimentacaoActivity.OnCreate](../../src/Finance.Android/Telas/DetalheMovimentacaoActivity.cs#L16)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `.GetStringExtra`, `Montar`, `string.IsNullOrWhiteSpace`, `Texto`, `Array.FindIndex`, `string.Equals`, `Selecao`, `Campo`, `.GetBooleanExtra`, `Botao`.

#### [DetalheMovimentacaoActivity.Salvar](../../src/Finance.Android/Telas/DetalheMovimentacaoActivity.cs#L41)

Persiste os dados sob responsabilidade deste componente; em RevisaoService também traduz conflitos de concorrência.

Assinatura: `private async Task Salvar()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `_descricaoPessoal.Text.Trim`, `AppServices.Api.Enviar`.


<a id="arquivo-15"></a>
## HistoricoActivity.cs

Arquivo: [src/Finance.Android/Telas/HistoricoActivity.cs](../../src/Finance.Android/Telas/HistoricoActivity.cs)

Histórico paginado de movimentações Open Finance com filtros (data, instituição, conta, sentido, categoria, busca) e ações de sugerir categorias e enriquecer CNPJ.

### `HistoricoActivity` — classe

Herda/implementa: `: TelaBase`.

**Estado interno / constantes:**

- `private readonly List<(string Id, string Nome)> _instituicoes = [];`
- `private readonly List<(string Id, string Nome)> _contas = [];`
- `private readonly List<string> _categorias = [];`
- `private EditText? _busca;`
- `private DateOnly? _dataInicialSelecionada, _dataFinalSelecionada;`
- `private TextView? _dataInicialExibida, _dataFinalExibida;`
- `private Spinner? _instituicao, _conta, _sentido, _revisao, _categoria;`
- `private int _pagina = 1;`
- `private int _inicioResultados;`
- `private bool _atualizarAoRetornar;`

#### [HistoricoActivity.OnCreate](../../src/Finance.Android/Telas/HistoricoActivity.cs#L21)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Iniciar`.

#### [HistoricoActivity.OnResume](../../src/Finance.Android/Telas/HistoricoActivity.cs#L27)

Atualiza o estado quando a tela volta ao primeiro plano; pode disparar uma nova carga.

Assinatura: `protected override void OnResume()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnResume`, `Iniciar`.

#### [HistoricoActivity.Iniciar](../../src/Finance.Android/Telas/HistoricoActivity.cs#L37)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task Iniciar()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Montar`, `CarregarOpcoes`, `MontarFiltros`, `CarregarPagina`, `Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para`.

#### [HistoricoActivity.CarregarOpcoes](../../src/Finance.Android/Telas/HistoricoActivity.cs#L46)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task CarregarOpcoes()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `_instituicoes.Clear`, `_contas.Clear`, `_categorias.Clear`, `AppServices.Api.Enviar`, `dados.GetProperty("instituicoes").EnumerateArray`, `dados.GetProperty`, `_instituicoes.Add`, `item.GetProperty("id").GetString`, `item.GetProperty`, `item.GetProperty("nome").GetString`, `dados.GetProperty("contas").EnumerateArray`, `_contas.Add`, `dados.GetProperty("categorias").EnumerateArray`, `_categorias.Add` (lista parcial; o link mostra o corpo completo).

#### [HistoricoActivity.MontarFiltros](../../src/Finance.Android/Telas/HistoricoActivity.cs#L55)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void MontarFiltros()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Botao`, `Abrir<AnaliseCategoriasActivity>`, `Campo`, `Texto`, `EscolherData`, `Selecao`, `_instituicoes.Select`, `_contas.Select`, `CarregarPagina`, `LimparFiltros`.

#### [HistoricoActivity.LimparFiltros](../../src/Finance.Android/Telas/HistoricoActivity.cs#L78)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void LimparFiltros()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `_instituicao!.SetSelection`, `_conta!.SetSelection`, `_sentido!.SetSelection`, `_revisao!.SetSelection`, `.SetSelection`.

#### [HistoricoActivity.SugerirCategorias](../../src/Finance.Android/Telas/HistoricoActivity.cs#L86)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task SugerirCategorias()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `dados.GetProperty("classificadas").GetInt32`, `dados.GetProperty`, `Iniciar`, `Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para`.

#### [HistoricoActivity.EnriquecerEstabelecimentos](../../src/Finance.Android/Telas/HistoricoActivity.cs#L99)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task EnriquecerEstabelecimentos()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `dados.GetProperty("enriquecidos").GetInt32`, `dados.GetProperty`, `dados.GetProperty("analisados").GetInt32`, `Finance.Mobile.Core.Apresentacao.MensagemDeFalha.Para`.

#### [HistoricoActivity.CarregarPagina](../../src/Finance.Android/Telas/HistoricoActivity.cs#L111)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task CarregarPagina()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `RemoverResultados`, `AppServices.Api.Enviar`, `MontarUrl`, `dados.GetProperty`, `dados.GetProperty("total").GetInt32`, `dados.GetProperty("pagina").GetInt32`, `filtros.GetProperty("dataInicial").GetString`, `filtros.GetProperty`, `filtros.GetProperty("dataFinal").GetString`, `dados.GetProperty("transacoes").EnumerateArray().ToArray`, `dados.GetProperty("transacoes").EnumerateArray`, `Texto`, `t.GetProperty("data").GetDateTimeOffset().ToLocalTime`, `t.GetProperty("data").GetDateTimeOffset` (lista parcial; o link mostra o corpo completo).

#### [HistoricoActivity.RemoverResultados](../../src/Finance.Android/Telas/HistoricoActivity.cs#L142)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void RemoverResultados()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Conteudo.RemoveViewAt`.

#### [HistoricoActivity.AbrirDetalhe](../../src/Finance.Android/Telas/HistoricoActivity.cs#L144)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private void AbrirDetalhe(System.Text.Json.JsonElement transacao, DateTimeOffset data, string descricao, decimal valor, string moeda, string conta, string instituicao)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `new global::Android.Content.Intent().SetClassName`, `intent.PutExtra`, `transacao.GetProperty("id").GetString`, `transacao.GetProperty`, `data.ToString`, `transacao.GetProperty("descricao").GetString`, `transacao.GetProperty("descricaoPessoal").GetString`, `valor.ToString`, `CultureInfo.GetCultureInfo`, `transacao.GetProperty("categoria").GetString`, `transacao.GetProperty("revisao").GetString`, `transacao.GetProperty("requerConciliacao").GetBoolean`, `StartActivity`.

#### [HistoricoActivity.EscolherData](../../src/Finance.Android/Telas/HistoricoActivity.cs#L159)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private Task EscolherData(bool inicial)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `DateOnly.FromDateTime`, `new DatePickerDialog(this, (_, args) => { var escolhida = new DateOnly(args.Year, args.Month + 1, args.DayOfMonth); if (inicial) { _dataInicialSelecionada = escolhida; _dataInicialExibida!.Text = "Data inicial: " + escolhida.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture); } else { _dataFinalSelecionada = escolhida; _dataFinalExibida!.Text = "Data final: " + escolhida.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture); } }, referencia.Year, referencia.Month - 1, referencia.Day).Show`, `escolhida.ToString`.

#### [HistoricoActivity.MontarUrl](../../src/Finance.Android/Telas/HistoricoActivity.cs#L180)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private string MontarUrl()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Adicionar`, `_dataInicialSelecionada.Value.ToString`, `_dataFinalSelecionada.Value.ToString`, `string.Join`, `string.IsNullOrWhiteSpace`, `p.Add`, `Uri.EscapeDataString`, `valor.Trim`.

### Funções locais

São auxiliares declarados dentro de outro método/fluxo, não endpoints independentes.

- [Adicionar](../../src/Finance.Android/Telas/HistoricoActivity.cs#L191): `void Adicionar(string nome, string? valor)`. Auxilia o fluxo que a contém; consulte o corpo no link para a regra específica.

<a id="arquivo-16"></a>
## OpenFinanceActivity.cs

Arquivo: [src/Finance.Android/Telas/OpenFinanceActivity.cs](../../src/Finance.Android/Telas/OpenFinanceActivity.cs)

Navega por conexões, contas e transações. A listagem visual de transações é limitada às 100 mais recentes.

### `OpenFinanceActivity` — classe

Herda/implementa: `: TelaBase`.

#### [OpenFinanceActivity.OnCreate](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L9)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `CarregarConexoes`.

#### [OpenFinanceActivity.CarregarConexoes](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L15)

Coordena a carga e apresentação das conexões na tela Open Finance.

Assinatura: `private async Task CarregarConexoes()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Montar`, `Abrir<DashboardActivity>`, `Finish`, `Botao`, `CarregarConexoesDados`.

#### [OpenFinanceActivity.CarregarConexoesDados](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L24)

Busca os dados das conexões para construir a navegação por instituição.

Assinatura: `private async Task CarregarConexoesDados()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `resposta.Dados.EnumerateArray().ToArray`, `resposta.Dados.EnumerateArray`, `Texto`, `conexao.GetProperty("id").GetString`, `conexao.GetProperty`, `string.IsNullOrWhiteSpace`, `ObterNomeInstituicao`, `NomeInstituicao`, `conexao.GetProperty("instituicao").GetString`, `conexao.GetProperty("estado").GetString`, `Botao`, `EstadoLegivel`, `MostrarContas`.

#### [OpenFinanceActivity.MostrarContas](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L60)

Monta a apresentação das contas de uma conexão selecionada.

Assinatura: `private async Task MostrarContas(string conexaoId, string instituicao)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Montar`, `Botao`, `AppServices.Api.Enviar`, `MostrarContas`, `ConfirmarRemocao`, `resposta.Dados.GetProperty("contas").EnumerateArray().ToArray`, `resposta.Dados.GetProperty("contas").EnumerateArray`, `resposta.Dados.GetProperty`, `Texto`, `conta.GetProperty("id").GetString`, `conta.GetProperty`, `string.IsNullOrWhiteSpace`, `conta.GetProperty("nome").GetString`, `conta.GetProperty("saldo").GetDecimal` (lista parcial; o link mostra o corpo completo).

#### [OpenFinanceActivity.ConfirmarRemocao](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L96)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private Task ConfirmarRemocao(string conexaoId, string instituicao)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `builder.SetTitle("Remover conexão?")! .SetMessage($"A conexão com {instituicao}, suas contas e transações importadas serão removidas apenas do Winnie. A autorização no banco não será revogada automaticamente.")! .SetNegativeButton("Cancelar", (_, _) => { })! .SetPositiveButton`, `builder.SetTitle("Remover conexão?")! .SetMessage($"A conexão com {instituicao}, suas contas e transações importadas serão removidas apenas do Winnie. A autorização no banco não será revogada automaticamente.")! .SetNegativeButton`, `builder.SetTitle("Remover conexão?")! .SetMessage`, `builder.SetTitle`, `RemoverConexao`, `builder.Show`.

#### [OpenFinanceActivity.RemoverConexao](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L107)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task RemoverConexao(string conexaoId)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `CarregarConexoes`.

#### [OpenFinanceActivity.MostrarTransacoes](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L114)

Prepara a tela de transações de uma conta selecionada.

Assinatura: `private async Task MostrarTransacoes(string contaId, string nomeConta)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Montar`, `Botao`, `AppServices.Api.Enviar`, `resultado.Dados.GetProperty("importadas").GetInt32`, `resultado.Dados.GetProperty`, `CarregarTransacoes`.

#### [OpenFinanceActivity.CarregarTransacoes](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L129)

Consulta transações no backend e exibe até 100 registros na tela atual.

Assinatura: `private async Task CarregarTransacoes(string contaId)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `resposta.Dados.GetProperty("transacoes").EnumerateArray().ToArray`, `resposta.Dados.GetProperty("transacoes").EnumerateArray`, `resposta.Dados.GetProperty`, `Texto`, `transacoes.Take`, `transacao.GetProperty("data").GetDateTimeOffset().ToLocalTime`, `transacao.GetProperty("data").GetDateTimeOffset`, `transacao.GetProperty`, `transacao.GetProperty("descricao").GetString`, `transacao.GetProperty("valor").GetDecimal`, `transacao.GetProperty("moeda").GetString`, `transacao.GetProperty("revisao").GetString`, `valor.ToString` (lista parcial; o link mostra o corpo completo).

#### [OpenFinanceActivity.NomeInstituicao](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L154)

Normaliza o nome para exibição e substitui rótulos ausentes/genéricos do provedor.

Assinatura: `private static string NomeInstituicao(string? nome)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `nome.Contains`, `nome.Trim`.

#### [OpenFinanceActivity.EstadoLegivel](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L162)

Converte códigos externos conhecidos em rótulos compreensíveis.

Assinatura: `private static string EstadoLegivel(string estado)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `estado.Equals`.

#### [OpenFinanceActivity.ObterNomeInstituicao](../../src/Finance.Android/Telas/OpenFinanceActivity.cs#L168)

Tenta melhorar o nome da instituição usando os dados de suas contas.

Assinatura: `private async Task<string> ObterNomeInstituicao(string conexaoId, string fallback)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `resposta.Dados.GetProperty("contas").EnumerateArray().FirstOrDefault`, `resposta.Dados.GetProperty("contas").EnumerateArray`, `resposta.Dados.GetProperty`, `NomeInstituicao`, `conta.GetProperty("nomeComercial").GetString`, `conta.GetProperty`, `conta.GetProperty("nome").GetString`.


<a id="arquivo-17"></a>
## OrigensActivity.cs

Arquivo: [src/Finance.Android/Telas/OrigensActivity.cs](../../src/Finance.Android/Telas/OrigensActivity.cs)

Tela legada de autorização da captura, escolha de bancos, permissão do listener e estado da fila.

### `OrigensActivity` — classe

Herda/implementa: `: TelaBase`.

#### [OrigensActivity.OnCreate](../../src/Finance.Android/Telas/OrigensActivity.cs#L11)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Montar`, `Texto`, `Secao`, `PackageManager!.GetApplicationInfo`, `EstadoCaptura.Origens.Split(',').Contains`, `EstadoCaptura.Origens.Split`, `checks.Add`, `Conteudo.AddView`, `Botao`, `StartActivity`, `AppServices.Api.Enviar`, `EstadoCaptura.Identificar`, `perfil.Dados.GetProperty("id").GetString` (lista parcial; o link mostra o corpo completo).

#### [OrigensActivity.OnResume](../../src/Finance.Android/Telas/OrigensActivity.cs#L50)

Atualiza o estado quando a tela volta ao primeiro plano; pode disparar uma nova carga.

Assinatura: `protected override void OnResume()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnResume`, `EstadoCaptura.Pausar`.


<a id="arquivo-18"></a>
## PerfilActivity.cs

Arquivo: [src/Finance.Android/Telas/PerfilActivity.cs](../../src/Finance.Android/Telas/PerfilActivity.cs)

Tela que carrega/altera o nome do perfil e oferece navegação para outras áreas.

### `PerfilActivity` — classe

Herda/implementa: `: TelaBase`.

#### [PerfilActivity.OnCreate](../../src/Finance.Android/Telas/PerfilActivity.cs#L7)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Montar`, `Secao`, `Campo`, `CarregarPerfil`, `Botao`, `AppServices.Api.Enviar`, `r.Dados.GetProperty("nomeExibicao").GetString`, `r.Dados.GetProperty`, `Abrir<RevisaoActivity>`, `Abrir<RegrasCategoriaActivity>`, `Abrir<OrigensActivity>`, `Abrir<ConectarOpenFinanceActivity>`, `Abrir<OpenFinanceActivity>` (lista parcial; o link mostra o corpo completo).

#### [PerfilActivity.CarregarPerfil](../../src/Finance.Android/Telas/PerfilActivity.cs#L35)

Consulta o perfil autenticado para preencher o nome e identificar a pessoa nas preferências locais.

Assinatura: `private async Task CarregarPerfil(EditText nome)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `response.Dados.GetProperty("nomeExibicao").GetString`, `response.Dados.GetProperty`.


<a id="arquivo-19"></a>
## PreferenciasActivity.cs

Arquivo: [src/Finance.Android/Telas/PreferenciasActivity.cs](../../src/Finance.Android/Telas/PreferenciasActivity.cs)

Tela de preferências de privacidade/aparência armazenadas localmente.

### `PreferenciasActivity` — classe

Herda/implementa: `: TelaBase`.

#### [PreferenciasActivity.OnCreate](../../src/Finance.Android/Telas/PreferenciasActivity.cs#L8)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Montar`, `Secao`, `ocultar.SetMinHeight`, `Dp`, `Conteudo.AddView`, `store.SalvarOcultarValores`, `Texto("O tema escuro será aplicado às telas principais.").SetTextColor`, `Texto`, `global::Android.Graphics.Color.Rgb`, `Botao`, `store.SalvarTema`, `store.Limpar`, `Captura.EstadoCaptura.Pausar` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `Text`, `Checked`, `TextSize`.


<a id="arquivo-20"></a>
## RecuperacaoActivity.cs

Arquivo: [src/Finance.Android/Telas/RecuperacaoActivity.cs](../../src/Finance.Android/Telas/RecuperacaoActivity.cs)

Tela de recuperação do acesso e definição de nova senha.

### `RecuperacaoActivity` — classe

Herda/implementa: `: TelaBase`.

#### [RecuperacaoActivity.OnCreate](../../src/Finance.Android/Telas/RecuperacaoActivity.cs#L6)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Montar`, `CampoEmail`, `Botao`, `Obrigatorio`, `AppServices.Api.Enviar`, `email.Text!.Trim`, `Secao`, `Campo`, `Texto`, `codigo.Text!.Trim`, `Finish`, `new AlertDialog.Builder(this).SetTitle("Remover acesso local?")! .SetMessage("Isso não exclui seu cadastro nem revoga sessões no servidor.")! .SetNegativeButton("Cancelar", (_, _) => { })! .SetPositiveButton("Remover", (_, _) => { Captura.EstadoCaptura.Pausar(); new Seguranca.CredenciaisProtegidas(Application.Context).Limpar(); Status.Text = "Acesso local removido. Entre novamente."; })!.Show`, `new AlertDialog.Builder(this).SetTitle("Remover acesso local?")! .SetMessage("Isso não exclui seu cadastro nem revoga sessões no servidor.")! .SetNegativeButton("Cancelar", (_, _) => { })! .SetPositiveButton` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-21"></a>
## RegrasCategoriaActivity.cs

Arquivo: [src/Finance.Android/Telas/RegrasCategoriaActivity.cs](../../src/Finance.Android/Telas/RegrasCategoriaActivity.cs)

Lista as regras de categoria aprendidas por estabelecimento; permite remover uma regra ou reaplicá-las às movimentações sem categoria.

### `RegrasCategoriaActivity` — classe

Herda/implementa: `: TelaBase`.

#### [RegrasCategoriaActivity.OnCreate](../../src/Finance.Android/Telas/RegrasCategoriaActivity.cs#L8)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Carregar`.

#### [RegrasCategoriaActivity.Carregar](../../src/Finance.Android/Telas/RegrasCategoriaActivity.cs#L9)

Busca os dados usados pela tela e refaz sua apresentação; trata falhas conforme o corpo do método.

Assinatura: `private async Task Carregar()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `Montar`, `Botao`, `AppServices.Api.Enviar`, `dados.GetProperty("regras").EnumerateArray`, `dados.GetProperty`, `regra.GetProperty("id").GetString`, `regra.GetProperty`, `regra.GetProperty("estabelecimento").GetString`, `regra.GetProperty("categoria").GetString`, `Carregar`.

#### [RegrasCategoriaActivity.Reaplicar](../../src/Finance.Android/Telas/RegrasCategoriaActivity.cs#L20)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private async Task Reaplicar()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `r.GetProperty("aplicadas").GetInt32`, `r.GetProperty`.


<a id="arquivo-22"></a>
## RevisaoActivity.cs

Arquivo: [src/Finance.Android/Telas/RevisaoActivity.cs](../../src/Finance.Android/Telas/RevisaoActivity.cs)

Tela de pendências de notificações e formulário de confirmação/correção; não é uma revisão unificada de Open Finance.

### `RevisaoActivity` — classe

Herda/implementa: `: TelaBase`.

**Estado interno / constantes:**

- `private int pagina = 1;`

#### [RevisaoActivity.OnCreate](../../src/Finance.Android/Telas/RevisaoActivity.cs#L9)

Inicializa o componente. Em Activity monta os controles e liga eventos; em FilaSqlite cria a estrutura inicial do banco local. Não é chamado a cada clique.

Assinatura: `protected override void OnCreate(global::Android.OS.Bundle? state)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `base.OnCreate`, `Lista`.

#### [RevisaoActivity.Lista](../../src/Finance.Android/Telas/RevisaoActivity.cs#L10)

Prepara a tela/lista de pendências da captura.

Assinatura: `private void Lista()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Montar`, `Botao`, `Finish`.

#### [RevisaoActivity.Carregar](../../src/Finance.Android/Telas/RevisaoActivity.cs#L16)

Busca os dados usados pela tela e refaz sua apresentação; trata falhas conforme o corpo do método.

Assinatura: `private async Task Carregar()`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `r.Dados.GetProperty("itens").EnumerateArray().ToArray`, `r.Dados.GetProperty("itens").EnumerateArray`, `r.Dados.GetProperty`, `Lista`, `item.GetProperty("id").GetString`, `item.GetProperty`, `Botao`, `item.GetProperty("banco").GetString`, `item.GetProperty("dataLocalRecebimento").GetString`, `Detalhe`, `Carregar`.

#### [RevisaoActivity.Detalhe](../../src/Finance.Android/Telas/RevisaoActivity.cs#L30)

Carrega e monta o formulário de uma pendência para revisão.

Assinatura: `private async Task Detalhe(string id, bool confirmado)`.

Retorno: tarefa assíncrona; aguarde com await para observar conclusão e falhas.

Operações/dependências chamadas: `AppServices.Api.Enviar`, `Montar`, `Texto`, `d.GetProperty("texto").GetString`, `d.GetProperty`, `d.GetProperty("motivo").GetString`, `d.GetProperty("modoConfirmacao").GetString`, `d.GetProperty("procedenciaData").GetString`, `Secao`, `Campo`, `d.GetProperty("tipo").GetString`, `Selecao`, `Math.Max`, `Array.IndexOf` (lista parcial; o link mostra o corpo completo).


<a id="arquivo-23"></a>
## TelaBase.cs

Arquivo: [src/Finance.Android/Telas/TelaBase.cs](../../src/Finance.Android/Telas/TelaBase.cs)

Base visual das Activities: layouts, textos, campos, seleção, botões, erros e navegação. As telas são construídas em C#.

### `TelaBase` — classe

Herda/implementa: `: Activity`.

**Estado interno / constantes:**

- `protected LinearLayout Conteudo = null!;`
- `protected TextView Status = null!;`
- `protected bool Ocupado;`
- `private static readonly Color FundoPagina = Color.Rgb(11, 16, 32);`
- `private static readonly Color FundoCartao = Color.Rgb(22, 29, 48);`
- `private static readonly Color FundoElevado = Color.Rgb(31, 41, 67);`
- `private static readonly Color Borda = Color.Rgb(56, 69, 104);`
- `private static readonly Color Tinta = Color.Rgb(237, 240, 255);`
- `private static readonly Color TextoSecundario = Color.Rgb(174, 185, 214);`
- `private static readonly Color Destaque = Color.Rgb(124, 92, 255);`
- `private static readonly Color Verde = Color.Rgb(67, 213, 159);`

#### [TelaBase.Dp](../../src/Finance.Android/Telas/TelaBase.cs#L24)

Converte uma medida em dp para pixels de acordo com a densidade da tela.

Assinatura: `protected int Dp(int valor)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

#### [TelaBase.Fundo](../../src/Finance.Android/Telas/TelaBase.cs#L26)

Cria drawable com cor, borda e cantos usado nos controles.

Assinatura: `protected GradientDrawable Fundo(Color cor, Color borda)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `fundo.SetColor`, `fundo.SetCornerRadius`, `Dp`, `fundo.SetStroke`.

#### [TelaBase.Espaco](../../src/Finance.Android/Telas/TelaBase.cs#L35)

Cria parâmetros de layout com margens verticais.

Assinatura: `private LinearLayout.LayoutParams Espaco(int topo, int fundo)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Dp`.

#### [TelaBase.Montar](../../src/Finance.Android/Telas/TelaBase.cs#L39)

Cria a estrutura compartilhada da tela, título, descrição, rolagem e área de status.

Assinatura: `protected void Montar(string titulo, string descricao, Action? voltar = null)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `.SetFlags`, `Conteudo.SetPadding`, `Dp`, `Conteudo.SetBackgroundColor`, `scroll.AddView`, `SetContentView`, `header.SetGravity`, `header.AddView`, `Marca`, `heading.SetTypeface`, `heading.SetTextColor`, `voltarButton.SetAllCaps`, `voltarButton.SetTextColor`, `Fundo` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `Conteudo`, `Text`, `TextSize`, `ContentDescription`, `Status`.

#### [TelaBase.MontarDashboard](../../src/Finance.Android/Telas/TelaBase.cs#L80)

Cria a estrutura visual específica do dashboard e seu cabeçalho/menu.

Assinatura: `protected void MontarDashboard(string titulo, string descricao, Action? menu = null)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `.SetFlags`, `Conteudo.SetPadding`, `Dp`, `Conteudo.SetBackgroundColor`, `scroll.AddView`, `SetContentView`, `header.SetGravity`, `header.AddView`, `Marca`, `heading.SetTypeface`, `heading.SetTextColor`, `menuButton.SetAllCaps`, `menuButton.SetTextColor`, `Fundo` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `Conteudo`, `Status`.

#### [TelaBase.CartaoDashboard](../../src/Finance.Android/Telas/TelaBase.cs#L119)

Cria contêiner visual de um cartão do dashboard.

Assinatura: `protected LinearLayout CartaoDashboard(string titulo, string? detalhe = null, Color? destaque = null)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `card.SetPadding`, `Dp`, `Fundo`, `TextoDashboard`, `titulo.ToUpperInvariant`, `title.SetTypeface`, `card.AddView`, `string.IsNullOrWhiteSpace`, `Conteudo.AddView`, `Espaco`.

#### [TelaBase.TextoDashboard](../../src/Finance.Android/Telas/TelaBase.cs#L133)

Cria texto com estilo usado no dashboard.

Assinatura: `protected TextView TextoDashboard(string texto, float tamanho, Color cor)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `view.SetTextColor`, `view.SetPadding`, `Dp`.

#### [TelaBase.ValorDashboard](../../src/Finance.Android/Telas/TelaBase.cs#L141)

Cria controle para destaque de valor no dashboard.

Assinatura: `protected void ValorDashboard(LinearLayout card, string valor, Color cor = default)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `TextoDashboard`, `view.SetTypeface`, `card.AddView`.

#### [TelaBase.Texto](../../src/Finance.Android/Telas/TelaBase.cs#L150)

Acrescenta um rótulo de texto à tela.

Assinatura: `protected TextView Texto(string text)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `view.SetTextColor`, `view.SetPadding`, `Dp`, `Conteudo.AddView`, `Espaco`.

#### [TelaBase.Secao](../../src/Finance.Android/Telas/TelaBase.cs#L159)

Acrescenta título/separação visual de seção.

Assinatura: `protected void Secao(string titulo, string? descricao = null)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Texto`, `heading.SetTypeface`, `Espaco`, `Texto(descricao).SetTextColor`.

#### [TelaBase.Campo](../../src/Finance.Android/Telas/TelaBase.cs#L168)

Cria entrada de texto com rótulo e configuração de teclado.

Assinatura: `protected EditText Campo(string dica, bool senha = false)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Texto`, `label.SetTypeface`, `View.GenerateViewId`, `field.SetTextColor`, `field.SetHintTextColor`, `field.SetMinHeight`, `Dp`, `field.SetPadding`, `Fundo`, `Conteudo.AddView`, `Espaco`.

Estado atribuído diretamente: `Id`, `InputType`.

#### [TelaBase.CampoEmail](../../src/Finance.Android/Telas/TelaBase.cs#L189)

Cria campo configurado para email.

Assinatura: `protected EditText CampoEmail()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Campo`.

#### [TelaBase.Obrigatorio](../../src/Finance.Android/Telas/TelaBase.cs#L196)

Valida preenchimento antes de enviar a operação.

Assinatura: `protected bool Obrigatorio(EditText campo, string mensagem)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `campo.RequestFocus`.

#### [TelaBase.Selecao](../../src/Finance.Android/Telas/TelaBase.cs#L206)

Cria um seletor que associa opções visuais aos valores usados no contrato.

Assinatura: `protected Spinner Selecao(string titulo, string[] rotulos, int selecionado)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Texto`, `View.GenerateViewId`, `adapter.SetDropDownViewResource`, `spinner.SetMinimumHeight`, `Dp`, `Fundo`, `spinner.SetSelection`, `Conteudo.AddView`, `Espaco`.

#### [TelaBase.Botao](../../src/Finance.Android/Telas/TelaBase.cs#L221)

Cria botão com tratamento de clique assíncrono, estado e falhas.

Assinatura: `protected Button Botao(string text, Func<Task> action, EstiloBotao estilo = EstiloBotao.Secundario)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Color.Rgb`, `button.SetAllCaps`, `button.SetMinHeight`, `Dp`, `button.SetPadding`, `button.SetTextColor`, `estados.AddState`, `Fundo`, `Array.Empty<int>`, `global::Android.Content.Res.ColorStateList.ValueOf`, `Color.Argb`, `Conteudo.AddView`, `Espaco`, `button.PerformHapticFeedback` (lista parcial; o link mostra o corpo completo).

Estado atribuído diretamente: `Ocupado`.

#### [TelaBase.Abrir](../../src/Finance.Android/Telas/TelaBase.cs#L249)

Recupera o conteúdo protegido; em TelaBase é a navegação genérica para outra Activity.

Assinatura: `protected void Abrir<T>()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `StartActivity`, `new global::Android.Content.Intent().SetClassName`.

#### [TelaBase.Acesso](../../src/Finance.Android/Telas/TelaBase.cs#L250)

Redireciona para o fluxo de acesso/login.

Assinatura: `protected void Acesso()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `new global::Android.Content.Intent().SetClassName`, `intent.SetFlags`, `StartActivity`, `Finish`.

#### [TelaBase.Marca](../../src/Finance.Android/Telas/TelaBase.cs#L257)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private TextView Marca()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `marca.SetTypeface`, `marca.SetTextColor`, `Fundo`.

### `EstiloBotao` — enum (opções nomeadas)

Valores: `Secundario`, `Principal`, `Destrutivo`.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

