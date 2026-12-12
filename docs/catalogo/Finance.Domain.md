# Catálogo: Finance.Domain

Revisão do código: 12/12/2026. [Índice](README.md) · [Guia explicado](../entenda-o-winnie.md).

Cada entrada aponta ao arquivo original. Assinaturas, membros e chamadas foram extraídos da sintaxe C# (Roslyn); as explicações descrevem o papel dos componentes. Chamadas listadas não representam necessariamente ordem de execução: podem estar em ramos, lambdas ou condições. `public` é acesso externo; `private` restringe ao tipo; `protected` permite classes derivadas.

- [Assistant/CapturedNotification.cs](#arquivo-1)
- [Assistant/Cnpj.cs](#arquivo-2)
- [Assistant/CnpjCompany.cs](#arquivo-3)
- [Assistant/DomainText.cs](#arquivo-4)
- [Assistant/Installation.cs](#arquivo-5)
- [Assistant/InternalTransferMatcher.cs](#arquivo-6)
- [Assistant/InvestmentDescription.cs](#arquivo-7)
- [Assistant/MerchantCategoryRule.cs](#arquivo-8)
- [Assistant/OpenFinanceAccount.cs](#arquivo-9)
- [Assistant/OpenFinanceConnection.cs](#arquivo-10)
- [Assistant/OpenFinanceTransaction.cs](#arquivo-11)
- [Assistant/Person.cs](#arquivo-12)
- [Assistant/PersonalTransaction.cs](#arquivo-13)
- [Entities/Account.cs](#arquivo-14)
- [Entities/Movement.cs](#arquivo-15)
- [Entities/MovementType.cs](#arquivo-16)
- [Exceptions/InsufficientBalanceException.cs](#arquivo-17)
- [Exceptions/MonetaryPrecisionException.cs](#arquivo-18)

<a id="arquivo-1"></a>
## CapturedNotification.cs

Arquivo: [src/Finance.Domain/Assistant/CapturedNotification.cs](../../src/Finance.Domain/Assistant/CapturedNotification.cs)

Máquina de estados de uma notificação capturada: aguardar revisão, confirmar, ignorar, descartar ou expirar.

### `CapturedNotification` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L24) | `public Guid Id { get; private set; }` |
| [PersonId](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L25) | `public Guid PersonId { get; private set; }` |
| [InstallationId](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L26) | `public Guid InstallationId { get; private set; }` |
| [EventId](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L27) | `public Guid EventId { get; private set; }` |
| [Bank](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L28) | `public string Bank { get; private set; } = "";` |
| [PackageName](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L29) | `public string PackageName { get; private set; } = "";` |
| [FirstReceivedAt](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L30) | `public DateTimeOffset FirstReceivedAt { get; private set; }` |
| [LocalReceivedDate](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L31) | `public DateOnly LocalReceivedDate { get; private set; }` |
| [CreatedAt](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L32) | `public DateTimeOffset CreatedAt { get; private set; }` |
| [Hmac](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L33) | `public string Hmac { get; private set; } = "";` |
| [Parser](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L34) | `public string? Parser { get; private set; }` |
| [ParserVersion](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L35) | `public string? ParserVersion { get; private set; }` |
| [Status](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L36) | `public string Status { get; private set; } = States.Received;` |
| [Reason](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L37) | `public string? Reason { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `public static readonly TimeSpan ReviewWindow = TimeSpan.FromDays(30);`
- `private const string ExpiredReason = "review_window_expired";`
- `internal static readonly HashSet<string> SupportedBanks = new(StringComparer.Ordinal) { "nubank", "itau", "bradesco" };`

#### [CapturedNotification.CapturedNotification](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L39)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private CapturedNotification()`.

#### [CapturedNotification.CapturedNotification](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L41)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public CapturedNotification(Guid id, Guid personId, Guid installationId, Guid eventId, string bank, string packageName, DateTimeOffset firstReceivedAt, DateTimeOffset createdAt, string hmac)`.

Operações/dependências chamadas: `SupportedBanks.Contains`, `nameof`, `string.IsNullOrWhiteSpace`, `DateOnly.FromDateTime`.

Rejeições explícitas no corpo: `throw new ArgumentException("Ids are required.");`; `throw new ArgumentException("Unsupported bank.", nameof(bank));`; `throw new ArgumentException("Invalid package name.", nameof(packageName));`; `throw new ArgumentException("Invalid HMAC.", nameof(hmac));`.

Estado atribuído diretamente: `Id`, `PersonId`, `InstallationId`, `EventId`, `Bank`, `PackageName`, `FirstReceivedAt`, `LocalReceivedDate`, `CreatedAt`, `Hmac`.

#### [CapturedNotification.Ignore](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L62)

Marca a observação como ignorada conforme seu estado atual.

Assinatura: `public void Ignore()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `EnsureStatus`, `MoveTo`.

#### [CapturedNotification.AwaitReview](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L68)

Coloca a observação na fila de revisão com o motivo.

Assinatura: `public void AwaitReview(string reason)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `EnsureStatus`, `string.IsNullOrWhiteSpace`, `nameof`, `MoveTo`.

Rejeições explícitas no corpo: `throw new ArgumentException("Invalid reason.", nameof(reason));`.

#### [CapturedNotification.Confirm](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L75)

Confirma a observação; no serviço cria a movimentação e salva a transição com verificação de versão.

Assinatura: `public PersonalTransaction Confirm(PersonalTransactionData data, DateTimeOffset now)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `IsAwaitingReview`, `Guid.NewGuid`, `MoveTo`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("The notification is no longer awaiting review.");`.

#### [CapturedNotification.Discard](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L83)

Descarta o item/observação solicitado segundo o escopo e validações do componente.

Assinatura: `public void Discard()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `EnsureStatus`, `MoveTo`.

#### [CapturedNotification.Expire](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L90)

Marca a observação como expirada segundo as regras de estado.

Assinatura: `public bool Expire(DateTimeOffset now)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `MoveTo`.

#### [CapturedNotification.DeleteTransaction](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L97)

Atualiza o estado da observação quando a movimentação associada é excluída.

Assinatura: `public void DeleteTransaction()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `EnsureStatus`, `MoveTo`.

#### [CapturedNotification.IsAwaitingReview](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L103)

Informa se a notificação está esperando revisão.

Assinatura: `private bool IsAwaitingReview(DateTimeOffset now)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

#### [CapturedNotification.EnsureStatus](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L105)

Falha se a notificação não estiver no estado esperado pela transição.

Assinatura: `private void EnsureStatus(string expected)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Rejeições explícitas no corpo: `throw new InvalidOperationException($"The notification is '{Status}', expected '{expected}'.");`.

#### [CapturedNotification.MoveTo](../../src/Finance.Domain/Assistant/CapturedNotification.cs#L111)

Muda o estado e o motivo; só é chamado depois das validações da transição.

Assinatura: `private void MoveTo(string status, string? reason = null)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Estado atribuído diretamente: `Status`, `Reason`.

### `States` — classe

**Estado interno / constantes:**

- `public const string Received = "received";`
- `public const string Ignored = "ignored";`
- `public const string Pending = "pending";`
- `public const string Confirmed = "confirmed";`
- `public const string Discarded = "discarded";`
- `public const string Expired = "expired";`
- `public const string Deleted = "deleted";`

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-2"></a>
## Cnpj.cs

Arquivo: [src/Finance.Domain/Assistant/Cnpj.cs](../../src/Finance.Domain/Assistant/Cnpj.cs)

Extrai de um texto os 14 dígitos de um CNPJ e valida os dígitos verificadores; devolve null se não houver CNPJ válido.

### `Cnpj` — classe

**Estado interno / constantes:**

- `private static readonly int[] FirstCheckDigitWeights = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];`
- `private static readonly int[] SecondCheckDigitWeights = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];`

#### [Cnpj.ExtractValid](../../src/Finance.Domain/Assistant/Cnpj.cs#L10)

Procura no texto uma sequência de 14 dígitos que seja CNPJ válido.

Assinatura: `public static string? ExtractValid(string? text)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `text.Where(char.IsDigit).ToArray`, `text.Where`, `AllDigitsEqual`, `CheckDigit`.

#### [Cnpj.AllDigitsEqual](../../src/Finance.Domain/Assistant/Cnpj.cs#L21)

Recusa CNPJs com todos os dígitos iguais, que passam no cálculo mas não existem.

Assinatura: `private static bool AllDigitsEqual(string digits)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `digits.All`.

#### [Cnpj.CheckDigit](../../src/Finance.Domain/Assistant/Cnpj.cs#L23)

Calcula um dígito verificador do CNPJ.

Assinatura: `private static char CheckDigit(string digits, int[] weights)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `digits.Select((digit, i) => (digit - '0') * weights[i]).Sum`, `digits.Select`.


<a id="arquivo-3"></a>
## CnpjCompany.cs

Arquivo: [src/Finance.Domain/Assistant/CnpjCompany.cs](../../src/Finance.Domain/Assistant/CnpjCompany.cs)

Entidade de cache dos dados públicos de um CNPJ (nome fantasia, razão social, CNAE), compartilhada entre pessoas.

### `CnpjCompany` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Cnpj](../../src/Finance.Domain/Assistant/CnpjCompany.cs#L6) | `public string Cnpj { get; private set; } = "";` |
| [TradeName](../../src/Finance.Domain/Assistant/CnpjCompany.cs#L7) | `public string? TradeName { get; private set; }` |
| [LegalName](../../src/Finance.Domain/Assistant/CnpjCompany.cs#L8) | `public string? LegalName { get; private set; }` |
| [Cnae](../../src/Finance.Domain/Assistant/CnpjCompany.cs#L10) | `public int? Cnae { get; private set; }` |
| [Activity](../../src/Finance.Domain/Assistant/CnpjCompany.cs#L11) | `public string? Activity { get; private set; }` |
| [QueriedAt](../../src/Finance.Domain/Assistant/CnpjCompany.cs#L12) | `public DateTimeOffset QueriedAt { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [CnpjCompany.CnpjCompany](../../src/Finance.Domain/Assistant/CnpjCompany.cs#L14)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private CnpjCompany()`.

#### [CnpjCompany.CnpjCompany](../../src/Finance.Domain/Assistant/CnpjCompany.cs#L16)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public CnpjCompany(string cnpj, string? tradeName, string? legalName, int? cnae, string? activity, DateTimeOffset queriedAt)`.

Operações/dependências chamadas: `Assistant.Cnpj.ExtractValid`, `nameof`.

Estado atribuído diretamente: `Cnpj`, `TradeName`, `LegalName`, `Cnae`, `Activity`, `QueriedAt`.


<a id="arquivo-4"></a>
## DomainText.cs

Arquivo: [src/Finance.Domain/Assistant/DomainText.cs](../../src/Finance.Domain/Assistant/DomainText.cs)

Normaliza texto livre vindo de fora (trim, vazio vira null) e aplica o tamanho máximo da coluna.

### `DomainText` — classe

#### [DomainText.Optional](../../src/Finance.Domain/Assistant/DomainText.cs#L7)

Texto aparado, ou null quando vazio; falha se passar do tamanho máximo.

Assinatura: `public static string? Optional(string? text, int maxLength)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `.Trim`, `string.IsNullOrEmpty`.

Rejeições explícitas no corpo: `throw new ArgumentException($"The value must have at most {maxLength} characters.");`.

#### [DomainText.Required](../../src/Finance.Domain/Assistant/DomainText.cs#L16)

Valida preenchimento antes de enviar a operação.

Assinatura: `public static string Required(string? text, int maxLength, string parameterName)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Optional`.


<a id="arquivo-5"></a>
## Installation.cs

Arquivo: [src/Finance.Domain/Assistant/Installation.cs](../../src/Finance.Domain/Assistant/Installation.cs)

Entidade que controla quais origens uma instalação pode capturar, se está ativa e se a permissão existe.

### `Installation` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistant/Installation.cs#L6) | `public Guid Id { get; private set; }` |
| [PersonId](../../src/Finance.Domain/Assistant/Installation.cs#L7) | `public Guid PersonId { get; private set; }` |
| [IsActive](../../src/Finance.Domain/Assistant/Installation.cs#L8) | `public bool IsActive { get; private set; }` |
| [Sources](../../src/Finance.Domain/Assistant/Installation.cs#L10) | `public string Sources { get; private set; } = "";` |
| [ConsentedAt](../../src/Finance.Domain/Assistant/Installation.cs#L11) | `public DateTimeOffset? ConsentedAt { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Installation.Installation](../../src/Finance.Domain/Assistant/Installation.cs#L13)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private Installation()`.

#### [Installation.Installation](../../src/Finance.Domain/Assistant/Installation.cs#L15)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public Installation(Guid id, Guid personId)`.

Rejeições explícitas no corpo: `throw new ArgumentException("Ids are required.");`.

Estado atribuído diretamente: `Id`, `PersonId`, `IsActive`.

#### [Installation.Configure](../../src/Finance.Domain/Assistant/Installation.cs#L23)

Define estado de autorização, origens e permissão da instalação.

Assinatura: `public void Configure(string[] sources, bool isActive, DateTimeOffset now)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `sources.Any`, `CapturedNotification.SupportedBanks.Contains`, `sources.Distinct().Count`, `sources.Distinct`, `nameof`, `string.Join`, `sources.OrderBy`.

Rejeições explícitas no corpo: `throw new ArgumentException("Invalid sources.", nameof(sources));`; `throw new ArgumentException("Choose at least one source.", nameof(sources));`.

Estado atribuído diretamente: `Sources`, `IsActive`, `ConsentedAt`.

#### [Installation.Authorizes](../../src/Finance.Domain/Assistant/Installation.cs#L33)

Informa se a instalação permite capturar determinada origem/pacote.

Assinatura: `public bool Authorizes(string bank)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Sources.Split(',').Contains`, `Sources.Split`.


<a id="arquivo-6"></a>
## InternalTransferMatcher.cs

Arquivo: [src/Finance.Domain/Assistant/InternalTransferMatcher.cs](../../src/Finance.Domain/Assistant/InternalTransferMatcher.cs)

Regra de domínio das movimentações internas: forma pares saída/entrada entre contas da mesma pessoa (transferência ou pagamento de fatura); empate fica sem par. Regras em spec 019.

### `TransferCandidate` — record (contrato de dados)

**Construtor primário / dados posicionais:** `TransferCandidate( Guid Id, Guid AccountId, string? AccountType, DateTimeOffset Date, decimal SignedAmount, string Currency)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `TransferPair` — record (contrato de dados)

**Construtor primário / dados posicionais:** `TransferPair(Guid OutgoingId, Guid IncomingId)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `InternalTransferMatcher` — classe

**Estado interno / constantes:**

- `public static readonly TimeSpan MaxDateGap = TimeSpan.FromDays(3);`

#### [InternalTransferMatcher.FindPairs](../../src/Finance.Domain/Assistant/InternalTransferMatcher.cs#L21)

Forma os pares de movimentação interna: liga saída e entrada de mesmo valor e moeda entre contas diferentes, do par mais próximo no tempo ao mais distante, até 3 dias; empate fica sem par.

Assinatura: `public static IReadOnlyList<TransferPair> FindPairs(IReadOnlyCollection<TransferCandidate> candidates)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `PossibleLinksClosestFirst`, `IsSettled`, `IsTied`, `pairs.Add`, `settled.Add`.

#### [InternalTransferMatcher.PossibleLinksClosestFirst](../../src/Finance.Domain/Assistant/InternalTransferMatcher.cs#L41)

Todas as ligações possíveis (saída × entrada de mesmo valor), ordenadas pela diferença de tempo.

Assinatura: `private static List<Link> PossibleLinksClosestFirst(IReadOnlyCollection<TransferCandidate> candidates)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `candidates .Where(x => x.SignedAmount > 0m) .ToLookup`, `candidates .Where`, `candidates .Where(x => x.SignedAmount < 0m) .SelectMany(outgoing => incomingByAmount[(outgoing.Currency, -outgoing.SignedAmount)] .Select(incoming => new Link(outgoing, incoming, (incoming.Date - outgoing.Date).Duration()))) .Where(x => x.Gap <= MaxDateGap && IsTransferOrBillPayment(x)) .OrderBy(x => x.Gap).ThenBy(x => x.Outgoing.Id).ThenBy(x => x.Incoming.Id) .ToList`, `candidates .Where(x => x.SignedAmount < 0m) .SelectMany(outgoing => incomingByAmount[(outgoing.Currency, -outgoing.SignedAmount)] .Select(incoming => new Link(outgoing, incoming, (incoming.Date - outgoing.Date).Duration()))) .Where(x => x.Gap <= MaxDateGap && IsTransferOrBillPayment(x)) .OrderBy(x => x.Gap).ThenBy(x => x.Outgoing.Id).ThenBy`, `candidates .Where(x => x.SignedAmount < 0m) .SelectMany(outgoing => incomingByAmount[(outgoing.Currency, -outgoing.SignedAmount)] .Select(incoming => new Link(outgoing, incoming, (incoming.Date - outgoing.Date).Duration()))) .Where(x => x.Gap <= MaxDateGap && IsTransferOrBillPayment(x)) .OrderBy(x => x.Gap).ThenBy`, `candidates .Where(x => x.SignedAmount < 0m) .SelectMany(outgoing => incomingByAmount[(outgoing.Currency, -outgoing.SignedAmount)] .Select(incoming => new Link(outgoing, incoming, (incoming.Date - outgoing.Date).Duration()))) .Where(x => x.Gap <= MaxDateGap && IsTransferOrBillPayment(x)) .OrderBy`, `candidates .Where(x => x.SignedAmount < 0m) .SelectMany(outgoing => incomingByAmount[(outgoing.Currency, -outgoing.SignedAmount)] .Select(incoming => new Link(outgoing, incoming, (incoming.Date - outgoing.Date).Duration()))) .Where`, `candidates .Where(x => x.SignedAmount < 0m) .SelectMany`, `incomingByAmount[(outgoing.Currency, -outgoing.SignedAmount)] .Select`, `(incoming.Date - outgoing.Date).Duration`, `IsTransferOrBillPayment`.

#### [InternalTransferMatcher.IsSettled](../../src/Finance.Domain/Assistant/InternalTransferMatcher.cs#L56)

Informa se uma das pontas da ligação já foi usada num par.

Assinatura: `private static bool IsSettled(Link link, HashSet<Guid> settled)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `settled.Contains`.

#### [InternalTransferMatcher.IsTied](../../src/Finance.Domain/Assistant/InternalTransferMatcher.cs#L59)

Informa se outra ligação disponível tem a mesma diferença de tempo e divide uma ponta (empate não é resolvido no chute).

Assinatura: `private static bool IsTied(Link link, List<Link> links, HashSet<Guid> settled)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `links.Any`, `IsSettled`.

#### [InternalTransferMatcher.IsTransferOrBillPayment](../../src/Finance.Domain/Assistant/InternalTransferMatcher.cs#L66)

Aceita BANK → BANK (transferência) e BANK → CREDIT (pagamento de fatura).

Assinatura: `private static bool IsTransferOrBillPayment(Link link)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

### `Link` — record (contrato de dados)

**Construtor primário / dados posicionais:** `Link(TransferCandidate Outgoing, TransferCandidate Incoming, TimeSpan Gap)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-7"></a>
## InvestmentDescription.cs

Arquivo: [src/Finance.Domain/Assistant/InvestmentDescription.cs](../../src/Finance.Domain/Assistant/InvestmentDescription.cs)

Reconhece pela descrição aplicação/resgate em investimento (caixinha, RDB, CDB...) por palavra inteira; rendimento continua sendo receita.

### `InvestmentDescription` — classe

**Estado interno / constantes:**

- `private static readonly HashSet<string> InvestmentWords = [ "APLIC", "APLICACAO", "APLICACOES", "RESGATE", "RESGATES", "RDB", "CDB", "LCI", "LCA", "POUPANCA", "CAIXINHA", "CAIXINHAS", "COFRINHO",…`
- `private static readonly HashSet<string> IncomeWords = ["RENDIMENTO", "RENDIMENTOS"];`

#### [InvestmentDescription.DescribesInvestmentMovement](../../src/Finance.Domain/Assistant/InvestmentDescription.cs#L27)

Informa se a descrição é aplicação/resgate em investimento; rendimento não conta.

Assinatura: `public static bool DescribesInvestmentMovement(string? description)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `WordsOf(description).ToList`, `WordsOf`, `words.Any`.

#### [InvestmentDescription.WordsOf](../../src/Finance.Domain/Assistant/InvestmentDescription.cs#L34)

Separa a descrição em palavras sem acento e em maiúsculas.

Assinatura: `private static IEnumerable<string> WordsOf(string description)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `WordPattern() .Matches(WithoutAccents(description).ToUpperInvariant()) .Select`, `WordPattern() .Matches`, `WordPattern`, `WithoutAccents(description).ToUpperInvariant`, `WithoutAccents`.

#### [InvestmentDescription.WithoutAccents](../../src/Finance.Domain/Assistant/InvestmentDescription.cs#L39)

Remove acentos para comparar palavras.

Assinatura: `private static string WithoutAccents(string text)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `text.Normalize`, `CharUnicodeInfo.GetUnicodeCategory`, `result.Append`, `result.ToString`.

#### [InvestmentDescription.WordPattern](../../src/Finance.Domain/Assistant/InvestmentDescription.cs#L49)

Regex gerada em tempo de compilação para separar palavras.

Assinatura: `private static partial Regex WordPattern()`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Sem corpo de implementação neste arquivo: a interface declara o contrato que outro tipo deverá implementar.


<a id="arquivo-8"></a>
## MerchantCategoryRule.cs

Arquivo: [src/Finance.Domain/Assistant/MerchantCategoryRule.cs](../../src/Finance.Domain/Assistant/MerchantCategoryRule.cs)

Regra aprendida por pessoa: "transações deste estabelecimento vão para esta categoria". Única por (pessoa, chave).

### `MerchantCategoryRule` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistant/MerchantCategoryRule.cs#L6) | `public Guid Id { get; private set; }` |
| [PersonId](../../src/Finance.Domain/Assistant/MerchantCategoryRule.cs#L7) | `public Guid PersonId { get; private set; }` |
| [MerchantKey](../../src/Finance.Domain/Assistant/MerchantCategoryRule.cs#L8) | `public string MerchantKey { get; private set; } = "";` |
| [Category](../../src/Finance.Domain/Assistant/MerchantCategoryRule.cs#L9) | `public string Category { get; private set; } = "";` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [MerchantCategoryRule.MerchantCategoryRule](../../src/Finance.Domain/Assistant/MerchantCategoryRule.cs#L11)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private MerchantCategoryRule()`.

#### [MerchantCategoryRule.MerchantCategoryRule](../../src/Finance.Domain/Assistant/MerchantCategoryRule.cs#L13)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public MerchantCategoryRule(Guid id, Guid personId, string merchantKey, string category)`.

Operações/dependências chamadas: `merchantKey.Trim`, `category.Trim`.

Estado atribuído diretamente: `Id`, `PersonId`, `MerchantKey`, `Category`.

#### [MerchantCategoryRule.ChangeCategory](../../src/Finance.Domain/Assistant/MerchantCategoryRule.cs#L21)

Troca a categoria da regra aprendida.

Assinatura: `public void ChangeCategory(string category)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `category.Trim`.


<a id="arquivo-9"></a>
## OpenFinanceAccount.cs

Arquivo: [src/Finance.Domain/Assistant/OpenFinanceAccount.cs](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs)

Entidade importada de conta/cartão: vínculo à conexão, ID externo, saldo opcional, moeda e dados descritivos.

### `OpenFinanceAccount` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L5) | `public Guid Id { get; private set; }` |
| [PersonId](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L6) | `public Guid PersonId { get; private set; }` |
| [ConnectionId](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L7) | `public Guid ConnectionId { get; private set; }` |
| [ProviderAccountId](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L8) | `public string ProviderAccountId { get; private set; } = "";` |
| [Type](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L9) | `public string Type { get; private set; } = "";` |
| [Subtype](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L10) | `public string? Subtype { get; private set; }` |
| [Number](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L11) | `public string? Number { get; private set; }` |
| [Name](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L12) | `public string? Name { get; private set; }` |
| [MarketingName](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L13) | `public string? MarketingName { get; private set; }` |
| [Balance](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L14) | `public decimal? Balance { get; private set; }` |
| [Currency](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L15) | `public string? Currency { get; private set; }` |
| [UpdatedAt](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L16) | `public DateTimeOffset UpdatedAt { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [OpenFinanceAccount.OpenFinanceAccount](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L18)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private OpenFinanceAccount()`.

#### [OpenFinanceAccount.OpenFinanceAccount](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L20)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public OpenFinanceAccount( Guid id, Guid personId, Guid connectionId, string providerAccountId, string type, string? subtype, string? number, string? name, string? marketingName, decimal? balance, string? currency, DateTimeOffset updatedAt)`.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `providerAccountId.Trim`, `nameof`, `Update`.

Rejeições explícitas no corpo: `throw new ArgumentException("Ids are required.");`; `throw new ArgumentException("Invalid provider account id.", nameof(providerAccountId));`.

Estado atribuído diretamente: `Id`, `PersonId`, `ConnectionId`, `ProviderAccountId`.

#### [OpenFinanceAccount.Update](../../src/Finance.Domain/Assistant/OpenFinanceAccount.cs#L46)

Atualiza os campos externos/armazenados da entidade. Confira o código para quais campos pessoais permanecem intactos.

Assinatura: `public void Update( string type, string? subtype, string? number, string? name, string? marketingName, decimal? balance, string? currency, DateTimeOffset updatedAt)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `DomainText.Required`, `nameof`, `DomainText.Optional`.

Estado atribuído diretamente: `Type`, `Subtype`, `Number`, `Name`, `MarketingName`, `Balance`, `Currency`, `UpdatedAt`.


<a id="arquivo-10"></a>
## OpenFinanceConnection.cs

Arquivo: [src/Finance.Domain/Assistant/OpenFinanceConnection.cs](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs)

Entidade da conexão autorizada: dono local, ID externo do item, instituição, estado e datas.

### `OpenFinanceConnection` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L5) | `public Guid Id { get; private set; }` |
| [PersonId](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L6) | `public Guid PersonId { get; private set; }` |
| [Provider](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L10) | `public string Provider { get; private set; } = "pluggy";` |
| [ProviderItemId](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L11) | `public string ProviderItemId { get; private set; } = "";` |
| [Institution](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L12) | `public string? Institution { get; private set; }` |
| [Status](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L13) | `public string Status { get; private set; } = "";` |
| [ProviderUpdatedAt](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L14) | `public DateTimeOffset? ProviderUpdatedAt { get; private set; }` |
| [CreatedAt](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L15) | `public DateTimeOffset CreatedAt { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `private const string UnknownStatus = "unknown";`

#### [OpenFinanceConnection.OpenFinanceConnection](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L17)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private OpenFinanceConnection()`.

#### [OpenFinanceConnection.OpenFinanceConnection](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L19)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public OpenFinanceConnection( Guid id, Guid personId, string providerItemId, string? institution, string status, DateTimeOffset createdAt)`.

Operações/dependências chamadas: `ValidateProviderItemId`, `providerItemId.Trim`, `DomainText.Optional`.

Rejeições explícitas no corpo: `throw new ArgumentException("Ids are required.");`.

Estado atribuído diretamente: `Id`, `PersonId`, `ProviderItemId`, `Institution`, `Status`, `CreatedAt`.

#### [OpenFinanceConnection.Update](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L39)

Atualiza os campos externos/armazenados da entidade. Confira o código para quais campos pessoais permanecem intactos.

Assinatura: `public void Update( string? institution, string status, DateTimeOffset? providerUpdatedAt)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `DomainText.Optional`.

Estado atribuído diretamente: `Institution`, `Status`, `ProviderUpdatedAt`.

#### [OpenFinanceConnection.ValidateProviderItemId](../../src/Finance.Domain/Assistant/OpenFinanceConnection.cs#L49)

Valida presença e tamanho do identificador externo de conexão.

Assinatura: `private static void ValidateProviderItemId(string providerItemId)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `providerItemId.Trim`, `nameof`.

Rejeições explícitas no corpo: `throw new ArgumentException("Invalid provider item id.", nameof(providerItemId));`.


<a id="arquivo-11"></a>
## OpenFinanceTransaction.cs

Arquivo: [src/Finance.Domain/Assistant/OpenFinanceTransaction.cs](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs)

Entidade de transação importada. Separa campos externos de categoria/descrição/revisão pessoais e decisão de conciliação.

### `ReviewStates` — classe

**Estado interno / constantes:**

- `public const string Pending = "pending";`
- `public const string Confirmed = "confirmed";`
- `public const string Discarded = "discarded";`
- `public const string NeedsReconciliation = "needs_reconciliation";`

#### [ReviewStates.IsValid](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L11)

Informa se o estado de revisão é um dos conhecidos.

Assinatura: `public static bool IsValid(string review)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

### `OpenFinanceTransaction` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L16) | `public Guid Id { get; private set; }` |
| [PersonId](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L17) | `public Guid PersonId { get; private set; }` |
| [AccountId](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L18) | `public Guid AccountId { get; private set; }` |
| [ProviderTransactionId](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L19) | `public string ProviderTransactionId { get; private set; } = "";` |
| [Date](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L20) | `public DateTimeOffset Date { get; private set; }` |
| [Description](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L21) | `public string Description { get; private set; } = "";` |
| [Amount](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L23) | `public decimal Amount { get; private set; }` |
| [SignedAmount](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L28) | `public decimal SignedAmount { get; private set; }` |
| [Currency](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L29) | `public string Currency { get; private set; } = "";` |
| [Status](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L30) | `public string? Status { get; private set; }` |
| [Type](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L31) | `public string? Type { get; private set; }` |
| [PersonalCategory](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L32) | `public string? PersonalCategory { get; private set; }` |
| [PersonalDescription](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L33) | `public string? PersonalDescription { get; private set; }` |
| [Review](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L34) | `public string Review { get; private set; } = ReviewStates.Pending;` |
| [NeedsReconciliation](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L35) | `public bool NeedsReconciliation { get; private set; }` |
| [ReconciliationSetByPerson](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L36) | `public bool ReconciliationSetByPerson { get; private set; }` |
| [CounterpartId](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L38) | `public Guid? CounterpartId { get; private set; }` |
| [CounterpartRejected](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L39) | `public bool CounterpartRejected { get; private set; }` |
| [IsInvestment](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L41) | `public bool IsInvestment { get; private set; }` |
| [InvestmentRejected](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L42) | `public bool InvestmentRejected { get; private set; }` |
| [UpdatedAt](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L43) | `public DateTimeOffset UpdatedAt { get; private set; }` |
| [IsInternalMovement](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L46) | `public bool IsInternalMovement => CounterpartId is not null \|\| IsInvestment;` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [OpenFinanceTransaction.OpenFinanceTransaction](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L48)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private OpenFinanceTransaction()`.

#### [OpenFinanceTransaction.OpenFinanceTransaction](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L50)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public OpenFinanceTransaction( Guid id, Guid personId, Guid accountId, string providerTransactionId, DateTimeOffset date, string description, decimal amount, string currency, string? status, string? type, DateTimeOffset updatedAt)`.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `providerTransactionId.Trim`, `nameof`, `Update`.

Rejeições explícitas no corpo: `throw new ArgumentException("Ids are required.");`; `throw new ArgumentException("Invalid provider transaction id.", nameof(providerTransactionId));`.

Estado atribuído diretamente: `Id`, `PersonId`, `AccountId`, `ProviderTransactionId`, `Review`.

#### [OpenFinanceTransaction.Update](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L67)

Atualiza os campos externos/armazenados da entidade. Confira o código para quais campos pessoais permanecem intactos.

Assinatura: `public void Update( DateTimeOffset date, string description, decimal amount, string currency, string? status, string? type, DateTimeOffset updatedAt)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `DomainText.Required`, `nameof`, `DomainText.Optional`, `ToSignedAmount`, `RequiresReconciliation`.

Estado atribuído diretamente: `Date`, `Description`, `Amount`, `Currency`, `Status`, `Type`, `SignedAmount`, `NeedsReconciliation`, `UpdatedAt`.

#### [OpenFinanceTransaction.ApplyReview](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L83)

Registra estado de revisão, categoria/descrição pessoais e decisão explícita de conciliação.

Assinatura: `public void ApplyReview(string review, string? personalCategory, string? personalDescription, bool? needsReconciliation)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ReviewStates.IsValid`, `nameof`, `DomainText.Optional`.

Rejeições explícitas no corpo: `throw new ArgumentException("Invalid review state.", nameof(review));`.

Estado atribuído diretamente: `Review`, `PersonalCategory`, `PersonalDescription`, `NeedsReconciliation`, `ReconciliationSetByPerson`.

#### [OpenFinanceTransaction.SuggestCategory](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L98)

Categoria sugerida para a transação externa: primeiro a regra da pessoa para o estabelecimento, depois o classificador.

Assinatura: `public bool SuggestCategory(string? category)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `DomainText.Optional`.

Estado atribuído diretamente: `PersonalCategory`.

#### [OpenFinanceTransaction.Pair](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L108)

Marca a transação como uma ponta de movimentação interna, ligada à outra ponta.

Assinatura: `public static void Pair(OpenFinanceTransaction outgoing, OpenFinanceTransaction incoming)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Only two different transactions of the same person can be paired.");`; `throw new InvalidOperationException("The transaction is already paired.");`; `throw new InvalidOperationException("The person already rejected a pair for this transaction.");`.

#### [OpenFinanceTransaction.Unpair](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L124)

Desfaz o par sem marcar recusa (usado quando o recálculo muda o resultado).

Assinatura: `public static void Unpair(OpenFinanceTransaction one, OpenFinanceTransaction other)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Rejeições explícitas no corpo: `throw new InvalidOperationException("The transactions are not paired with each other.");`.

#### [OpenFinanceTransaction.RejectPair](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L133)

A pessoa recusou o par: desfaz e impede que seja marcado de novo.

Assinatura: `public static void RejectPair(OpenFinanceTransaction one, OpenFinanceTransaction other)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Unpair`.

#### [OpenFinanceTransaction.ApplyInvestmentRecognition](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L141)

Marca ou desmarca como investimento, respeitando uma recusa anterior da pessoa.

Assinatura: `public void ApplyInvestmentRecognition(bool recognized)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

#### [OpenFinanceTransaction.RejectInvestment](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L145)

A pessoa disse que não é investimento: desmarca e impede nova marcação.

Assinatura: `public void RejectInvestment()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Rejeições explícitas no corpo: `throw new InvalidOperationException("The transaction is not marked as an investment.");`.

Estado atribuído diretamente: `IsInvestment`, `InvestmentRejected`.

#### [OpenFinanceTransaction.ToSignedAmount](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L154)

Valor com sinal: DEBIT negativo, CREDIT positivo.

Assinatura: `private static decimal ToSignedAmount(decimal amount, string? type)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `.ToUpperInvariant`, `Math.Abs`.

#### [OpenFinanceTransaction.RequiresReconciliation](../../src/Finance.Domain/Assistant/OpenFinanceTransaction.cs#L161)

Transferências e transações pendentes do provedor precisam de conciliação antes de contar.

Assinatura: `private static bool RequiresReconciliation(string? status, string? type)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.Equals`.


<a id="arquivo-12"></a>
## Person.cs

Arquivo: [src/Finance.Domain/Assistant/Person.cs](../../src/Finance.Domain/Assistant/Person.cs)

Perfil pessoal com identidade e nome de exibição obrigatório.

### `Person` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistant/Person.cs#L5) | `public Guid Id { get; private set; }` |
| [DisplayName](../../src/Finance.Domain/Assistant/Person.cs#L6) | `public string DisplayName { get; private set; } = "";` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Person.Person](../../src/Finance.Domain/Assistant/Person.cs#L8)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private Person()`.

#### [Person.Person](../../src/Finance.Domain/Assistant/Person.cs#L10)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public Person(Guid id, string displayName)`.

Operações/dependências chamadas: `nameof`, `Rename`.

Rejeições explícitas no corpo: `throw new ArgumentException("The id is required.", nameof(id));`.

Estado atribuído diretamente: `Id`.

#### [Person.Rename](../../src/Finance.Domain/Assistant/Person.cs#L17)

Valida e altera o nome de exibição da pessoa.

Assinatura: `public void Rename(string displayName)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ArgumentNullException.ThrowIfNull`, `displayName.Trim`, `nameof`.

Rejeições explícitas no corpo: `throw new ArgumentException("The name must have between 1 and 100 characters.", nameof(displayName));`.

Estado atribuído diretamente: `DisplayName`.


<a id="arquivo-13"></a>
## PersonalTransaction.cs

Arquivo: [src/Finance.Domain/Assistant/PersonalTransaction.cs](../../src/Finance.Domain/Assistant/PersonalTransaction.cs)

Representa uma movimentação confirmada a partir de uma notificação, com validação antes de aplicar os dados.

### `PersonalTransactionData` — record (contrato de dados)

**Construtor primário / dados posicionais:** `PersonalTransactionData(decimal Amount, string Currency, string Type, DateOnly Date, string Category = PersonalTransaction.UnidentifiedCategory, string? Source = null, string? Description = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `PersonalTransaction` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L22) | `public Guid Id { get; private set; }` |
| [PersonId](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L23) | `public Guid PersonId { get; private set; }` |
| [NotificationId](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L24) | `public Guid NotificationId { get; private set; }` |
| [Bank](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L25) | `public string Bank { get; private set; } = "";` |
| [Amount](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L26) | `public decimal Amount { get; private set; }` |
| [Currency](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L27) | `public string Currency { get; private set; } = "";` |
| [Type](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L28) | `public string Type { get; private set; } = "";` |
| [Date](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L29) | `public DateOnly Date { get; private set; }` |
| [Category](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L30) | `public string Category { get; private set; } = "";` |
| [Source](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L31) | `public string? Source { get; private set; }` |
| [Description](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L32) | `public string? Description { get; private set; }` |
| [Confirmation](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L33) | `public string Confirmation { get; private set; } = "";` |
| [DateSource](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L34) | `public string DateSource { get; private set; } = "";` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `public const string UnidentifiedCategory = "unidentified";`
- `public const string ConfirmedByPerson = "person";`
- `private static readonly HashSet<string> Confirmations = new(StringComparer.Ordinal) { "automatic", ConfirmedByPerson };`
- `private static readonly HashSet<string> DateSources = new(StringComparer.Ordinal) { "notification", "estimated_from_receipt", ConfirmedByPerson };`
- `private static readonly HashSet<string> Types = new(StringComparer.Ordinal) { "inflow", "outflow" };`
- `private static readonly HashSet<string> Categories = new(StringComparer.Ordinal) { "food", "housing", "transport", "health", "leisure", "education", "shopping", "services", "income", "other", Uni…`

#### [PersonalTransaction.PersonalTransaction](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L36)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public PersonalTransaction(Guid id, Guid personId, Guid notificationId, string bank, PersonalTransactionData data, string confirmation = ConfirmedByPerson, string dateSource = ConfirmedByPerson)`.

Operações/dependências chamadas: `CapturedNotification.SupportedBanks.Contains`, `nameof`, `Confirmations.Contains`, `DateSources.Contains`, `Validate`, `Apply`.

Rejeições explícitas no corpo: `throw new ArgumentException("Ids are required.");`; `throw new ArgumentException("Unsupported bank.", nameof(bank));`; `throw new ArgumentException("Invalid confirmation.", nameof(confirmation));`; `throw new ArgumentException("Invalid date source.", nameof(dateSource));`.

Estado atribuído diretamente: `Id`, `PersonId`, `NotificationId`, `Bank`, `Confirmation`, `DateSource`.

#### [PersonalTransaction.Correct](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L54)

Aplica correção validada; no serviço de revisão também exige versão e persiste a mudança.

Assinatura: `public void Correct(PersonalTransactionData data)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Validate`, `Apply`.

Estado atribuído diretamente: `DateSource`.

#### [PersonalTransaction.Validate](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L62)

Confere regras dos dados antes de criar/corrigir a movimentação pessoal.

Assinatura: `private static void Validate(PersonalTransactionData data)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ArgumentNullException.ThrowIfNull`, `nameof`, `decimal.Round`, `Types.Contains`, `Categories.Contains`, `data.Source.Trim`.

Rejeições explícitas no corpo: `throw new ArgumentOutOfRangeException(nameof(data.Amount), "The amount must be positive.");`; `throw new ArgumentException("At most two decimal places.", nameof(data.Amount));`; `throw new ArgumentException("Only BRL is supported.", nameof(data.Currency));`; `throw new ArgumentException("Invalid type.", nameof(data.Type));`; `throw new ArgumentException("Invalid category.", nameof(data.Category));`.

#### [PersonalTransaction.Apply](../../src/Finance.Domain/Assistant/PersonalTransaction.cs#L74)

Copia os dados validados/de domínio para o estado deste objeto/registro.

Assinatura: `private void Apply(PersonalTransactionData data)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `.Trim`.

Estado atribuído diretamente: `Amount`, `Currency`, `Type`, `Date`, `Category`, `Source`, `Description`.


<a id="arquivo-14"></a>
## Account.cs

Arquivo: [src/Finance.Domain/Entities/Account.cs](../../src/Finance.Domain/Entities/Account.cs)

Exercício original de encapsulamento: titular, saldo, depósito, saque e precisão exata.

### `Account` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Holder](../../src/Finance.Domain/Entities/Account.cs#L7) | `public string Holder { get; private set; }` |
| [Balance](../../src/Finance.Domain/Entities/Account.cs#L8) | `public decimal Balance { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Account.Account](../../src/Finance.Domain/Entities/Account.cs#L10)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public Account(string holder)`.

Operações/dependências chamadas: `ArgumentNullException.ThrowIfNull`, `string.IsNullOrWhiteSpace`, `nameof`, `holder.Trim`.

Rejeições explícitas no corpo: `throw new ArgumentException("The holder must have a name.", nameof(holder));`.

Estado atribuído diretamente: `Holder`, `Balance`.

#### [Account.Restore](../../src/Finance.Domain/Entities/Account.cs#L21)

Reconstrói o objeto/valor a partir de dados persistidos, verificando validade/exatidão.

Assinatura: `public static Account Restore(string holder, decimal balance)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ArgumentNullException.ThrowIfNull`, `string.IsNullOrWhiteSpace`, `holder.Trim`, `nameof`, `decimal.Truncate`.

Rejeições explícitas no corpo: `throw new ArgumentException("The stored holder must be trimmed.", nameof(holder));`; `throw new ArgumentOutOfRangeException(nameof(balance), "O saldo armazenado é inválido.");`.

#### [Account.Deposit](../../src/Finance.Domain/Entities/Account.cs#L32)

Valida valor positivo e precisão, calcula novo saldo fictício e só então altera o estado.

Assinatura: `public void Deposit(decimal amount)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ValidateAmount`, `decimal.Truncate`, `RecomposeExactly`.

Estado atribuído diretamente: `Balance`.

#### [Account.Withdraw](../../src/Finance.Domain/Entities/Account.cs#L46)

Valida valor, saldo disponível e exatidão antes de reduzir o saldo fictício.

Assinatura: `public void Withdraw(decimal amount)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ValidateAmount`, `decimal.Truncate`, `RecomposeExactly`.

Rejeições explícitas no corpo: `throw new InsufficientBalanceException();`.

Estado atribuído diretamente: `Balance`.

#### [Account.ValidateAmount](../../src/Finance.Domain/Entities/Account.cs#L65)

Valida positividade/precisão da quantia do exercício Account.

Assinatura: `private static void ValidateAmount(decimal amount)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `nameof`, `decimal.Truncate`.

Rejeições explícitas no corpo: `throw new ArgumentOutOfRangeException(nameof(amount), amount, "O valor deve ser positivo.");`; `throw new ArgumentOutOfRangeException(nameof(amount), amount, "O valor não pode conter fração de centavo.");`.

#### [Account.RecomposeExactly](../../src/Finance.Domain/Entities/Account.cs#L76)

Reconstrói o decimal sem perda silenciosa depois do cálculo em componentes inteiros.

Assinatura: `private static decimal RecomposeExactly(decimal whole, decimal fraction)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `decimal.Truncate`.

Rejeições explícitas no corpo: `throw new OverflowException("The balance would exceed the numeric capacity.");`; `throw new MonetaryPrecisionException();`.


<a id="arquivo-15"></a>
## Movement.cs

Arquivo: [src/Finance.Domain/Entities/Movement.cs](../../src/Finance.Domain/Entities/Movement.cs)

Registro imutável de movimento do laboratório com validações de valores e saldos.

### `Movement` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Type](../../src/Finance.Domain/Entities/Movement.cs#L4) | `public MovementType Type { get; }` |
| [Amount](../../src/Finance.Domain/Entities/Movement.cs#L5) | `public decimal Amount { get; }` |
| [ResultingBalance](../../src/Finance.Domain/Entities/Movement.cs#L6) | `public decimal ResultingBalance { get; }` |
| [OccurredAt](../../src/Finance.Domain/Entities/Movement.cs#L7) | `public DateTimeOffset OccurredAt { get; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Movement.Movement](../../src/Finance.Domain/Entities/Movement.cs#L8)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public Movement(MovementType type, decimal amount, decimal resultingBalance, DateTimeOffset occurredAt)`.

Operações/dependências chamadas: `nameof`, `HasWholeCents`, `occurredAt.ToUniversalTime`.

Rejeições explícitas no corpo: `throw new ArgumentOutOfRangeException(nameof(type));`; `throw new ArgumentOutOfRangeException(nameof(amount));`; `throw new ArgumentOutOfRangeException(nameof(resultingBalance));`; `throw new ArgumentOutOfRangeException(nameof(occurredAt));`.

Estado atribuído diretamente: `Type`, `OccurredAt`.

#### [Movement.HasWholeCents](../../src/Finance.Domain/Entities/Movement.cs#L18)

Informa se o valor tem no máximo duas casas decimais.

Assinatura: `private static bool HasWholeCents(decimal amount)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `decimal.Truncate`.


<a id="arquivo-16"></a>
## MovementType.cs

Arquivo: [src/Finance.Domain/Entities/MovementType.cs](../../src/Finance.Domain/Entities/MovementType.cs)

Enumeração das operações do laboratório.

### `MovementType` — enum (opções nomeadas)

Valores: `Deposit`, `Withdrawal`.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-17"></a>
## InsufficientBalanceException.cs

Arquivo: [src/Finance.Domain/Exceptions/InsufficientBalanceException.cs](../../src/Finance.Domain/Exceptions/InsufficientBalanceException.cs)

Exceção do domínio para tentativa de saque acima do saldo disponível.

### `InsufficientBalanceException` — classe

Herda/implementa: `: Exception`.

#### [InsufficientBalanceException.InsufficientBalanceException](../../src/Finance.Domain/Exceptions/InsufficientBalanceException.cs#L5)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public InsufficientBalanceException()`.


<a id="arquivo-18"></a>
## MonetaryPrecisionException.cs

Arquivo: [src/Finance.Domain/Exceptions/MonetaryPrecisionException.cs](../../src/Finance.Domain/Exceptions/MonetaryPrecisionException.cs)

Exceção do domínio para operação que exigiria perda de precisão monetária.

### `MonetaryPrecisionException` — classe

Herda/implementa: `: ArithmeticException`.

#### [MonetaryPrecisionException.MonetaryPrecisionException](../../src/Finance.Domain/Exceptions/MonetaryPrecisionException.cs#L5)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public MonetaryPrecisionException()`.

