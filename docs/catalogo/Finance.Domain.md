# Catálogo: Finance.Domain

Revisão do código: 05/12/2026. [Índice](README.md) · [Guia explicado](../entenda-o-winnie.md).

Cada entrada aponta ao arquivo original. Assinaturas, membros e chamadas foram extraídos da sintaxe C# (Roslyn); as explicações descrevem o papel dos componentes. Chamadas listadas não representam necessariamente ordem de execução: podem estar em ramos, lambdas ou condições. `public` é acesso externo; `private` restringe ao tipo; `protected` permite classes derivadas.

- [Assistente/Cnpj.cs](#arquivo-1)
- [Assistente/ConexaoOpenFinance.cs](#arquivo-2)
- [Assistente/ContaOpenFinance.cs](#arquivo-3)
- [Assistente/EstabelecimentoCnpj.cs](#arquivo-4)
- [Assistente/Instalacao.cs](#arquivo-5)
- [Assistente/MovimentacaoPessoal.cs](#arquivo-6)
- [Assistente/Observacao.cs](#arquivo-7)
- [Assistente/Pessoa.cs](#arquivo-8)
- [Assistente/RegraCategoriaEstabelecimento.cs](#arquivo-9)
- [Assistente/TransacaoOpenFinance.cs](#arquivo-10)
- [Entities/Conta.cs](#arquivo-11)
- [Entities/Movimentacao.cs](#arquivo-12)
- [Entities/TipoMovimentacao.cs](#arquivo-13)
- [Exceptions/PrecisaoMonetariaException.cs](#arquivo-14)
- [Exceptions/SaldoInsuficienteException.cs](#arquivo-15)

<a id="arquivo-1"></a>
## Cnpj.cs

Arquivo: [src/Finance.Domain/Assistente/Cnpj.cs](../../src/Finance.Domain/Assistente/Cnpj.cs)

Extrai de um texto os 14 dígitos de um CNPJ e valida os dígitos verificadores; devolve null se não houver CNPJ válido.

### `Cnpj` — classe

#### [Cnpj.ExtrairValido](../../src/Finance.Domain/Assistente/Cnpj.cs#L5)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `public static string? ExtrairValido(string? texto)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `texto.Where(char.IsDigit).ToArray`, `texto.Where`, `Digito`.

#### [Cnpj.Digito](../../src/Finance.Domain/Assistente/Cnpj.cs#L14)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `private static char Digito(string baseCnpj, int[] pesos)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `baseCnpj.Select((c, i) => (c - '0') * pesos[i]).Sum`, `baseCnpj.Select`.


<a id="arquivo-2"></a>
## ConexaoOpenFinance.cs

Arquivo: [src/Finance.Domain/Assistente/ConexaoOpenFinance.cs](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs)

Entidade da conexão autorizada: dono local, ID externo do item, instituição, estado e datas.

### `ConexaoOpenFinance` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L5) | `public Guid Id { get; private set; }` |
| [PessoaId](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L6) | `public Guid PessoaId { get; private set; }` |
| [Provedor](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L7) | `public string Provedor { get; private set; } = "pluggy";` |
| [ItemId](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L8) | `public string ItemId { get; private set; } = "";` |
| [Instituicao](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L9) | `public string? Instituicao { get; private set; }` |
| [Estado](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L10) | `public string Estado { get; private set; } = "";` |
| [UltimaAtualizacaoExterna](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L11) | `public DateTimeOffset? UltimaAtualizacaoExterna { get; private set; }` |
| [CriadaEm](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L12) | `public DateTimeOffset CriadaEm { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [ConexaoOpenFinance.ConexaoOpenFinance](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L14)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private ConexaoOpenFinance()`.

#### [ConexaoOpenFinance.ConexaoOpenFinance](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L16)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public ConexaoOpenFinance( Guid id, Guid pessoaId, string itemId, string? instituicao, string estado, DateTimeOffset agora)`.

Operações/dependências chamadas: `ValidarItemId`, `itemId.Trim`, `Normalizar`.

Rejeições explícitas no corpo: `throw new ArgumentException("Identidades obrigatorias.");`.

Estado atribuído diretamente: `Id`, `PessoaId`, `ItemId`, `Instituicao`, `Estado`, `CriadaEm`.

#### [ConexaoOpenFinance.Atualizar](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L36)

Atualiza os campos externos/armazenados da entidade. Confira o código para quais campos pessoais permanecem intactos.

Assinatura: `public void Atualizar( string? instituicao, string estado, DateTimeOffset? ultimaAtualizacaoExterna)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Normalizar`.

Estado atribuído diretamente: `Instituicao`, `Estado`, `UltimaAtualizacaoExterna`.

#### [ConexaoOpenFinance.ValidarItemId](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L46)

Valida presença e tamanho do identificador externo de conexão.

Assinatura: `private static void ValidarItemId(string itemId)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `itemId.Trim`, `nameof`.

Rejeições explícitas no corpo: `throw new ArgumentException("ItemId invalido.", nameof(itemId));`.

#### [ConexaoOpenFinance.Normalizar](../../src/Finance.Domain/Assistente/ConexaoOpenFinance.cs#L52)

Remove espaços/normaliza representação e aplica os limites definidos no componente.

Assinatura: `private static string? Normalizar(string? valor, int tamanho)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `valor.Trim`.

Rejeições explícitas no corpo: `throw new ArgumentException($"Valor deve ter no maximo {tamanho} caracteres.");`.


<a id="arquivo-3"></a>
## ContaOpenFinance.cs

Arquivo: [src/Finance.Domain/Assistente/ContaOpenFinance.cs](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs)

Entidade importada de conta/cartão: vínculo à conexão, ID externo, saldo opcional, moeda e dados descritivos.

### `ContaOpenFinance` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L5) | `public Guid Id { get; private set; }` |
| [PessoaId](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L6) | `public Guid PessoaId { get; private set; }` |
| [ConexaoId](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L7) | `public Guid ConexaoId { get; private set; }` |
| [AccountId](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L8) | `public string AccountId { get; private set; } = "";` |
| [Tipo](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L9) | `public string Tipo { get; private set; } = "";` |
| [Subtipo](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L10) | `public string? Subtipo { get; private set; }` |
| [Numero](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L11) | `public string? Numero { get; private set; }` |
| [Nome](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L12) | `public string? Nome { get; private set; }` |
| [NomeComercial](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L13) | `public string? NomeComercial { get; private set; }` |
| [Saldo](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L14) | `public decimal? Saldo { get; private set; }` |
| [Moeda](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L15) | `public string? Moeda { get; private set; }` |
| [AtualizadaEm](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L16) | `public DateTimeOffset AtualizadaEm { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [ContaOpenFinance.ContaOpenFinance](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L18)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private ContaOpenFinance()`.

#### [ContaOpenFinance.ContaOpenFinance](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L20)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public ContaOpenFinance( Guid id, Guid pessoaId, Guid conexaoId, string accountId, string tipo, string? subtipo, string? numero, string? nome, string? nomeComercial, decimal? saldo, string? moeda, DateTimeOffset atualizadaEm)`.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `accountId.Trim`, `nameof`, `NormalizarObrigatorio`, `Normalizar`.

Rejeições explícitas no corpo: `throw new ArgumentException("Identidades obrigatorias.");`; `throw new ArgumentException("AccountId invalido.", nameof(accountId));`.

Estado atribuído diretamente: `Id`, `PessoaId`, `ConexaoId`, `AccountId`, `Tipo`, `Subtipo`, `Numero`, `Nome`, `NomeComercial`, `Saldo`, `Moeda`, `AtualizadaEm`.

#### [ContaOpenFinance.Atualizar](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L53)

Atualiza os campos externos/armazenados da entidade. Confira o código para quais campos pessoais permanecem intactos.

Assinatura: `public void Atualizar( string tipo, string? subtipo, string? numero, string? nome, string? nomeComercial, decimal? saldo, string? moeda, DateTimeOffset atualizadaEm)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `NormalizarObrigatorio`, `nameof`, `Normalizar`.

Estado atribuído diretamente: `Tipo`, `Subtipo`, `Numero`, `Nome`, `NomeComercial`, `Saldo`, `Moeda`, `AtualizadaEm`.

#### [ContaOpenFinance.NormalizarObrigatorio](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L73)

Normaliza texto e rejeita resultado ausente.

Assinatura: `private static string NormalizarObrigatorio(string valor, int tamanho, string nome)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Normalizar`.

#### [ContaOpenFinance.Normalizar](../../src/Finance.Domain/Assistente/ContaOpenFinance.cs#L76)

Remove espaços/normaliza representação e aplica os limites definidos no componente.

Assinatura: `private static string? Normalizar(string? valor, int tamanho)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `valor.Trim`.

Rejeições explícitas no corpo: `throw new ArgumentException($"Valor deve ter no maximo {tamanho} caracteres.");`.


<a id="arquivo-4"></a>
## EstabelecimentoCnpj.cs

Arquivo: [src/Finance.Domain/Assistente/EstabelecimentoCnpj.cs](../../src/Finance.Domain/Assistente/EstabelecimentoCnpj.cs)

Entidade de cache dos dados públicos de um CNPJ (nome fantasia, razão social, CNAE), compartilhada entre pessoas.

### `EstabelecimentoCnpj` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Cnpj](../../src/Finance.Domain/Assistente/EstabelecimentoCnpj.cs#L5) | `public string Cnpj { get; private set; } = "";` |
| [NomeFantasia](../../src/Finance.Domain/Assistente/EstabelecimentoCnpj.cs#L6) | `public string? NomeFantasia { get; private set; }` |
| [RazaoSocial](../../src/Finance.Domain/Assistente/EstabelecimentoCnpj.cs#L7) | `public string? RazaoSocial { get; private set; }` |
| [Cnae](../../src/Finance.Domain/Assistente/EstabelecimentoCnpj.cs#L8) | `public int? Cnae { get; private set; }` |
| [Atividade](../../src/Finance.Domain/Assistente/EstabelecimentoCnpj.cs#L9) | `public string? Atividade { get; private set; }` |
| [ConsultadoEm](../../src/Finance.Domain/Assistente/EstabelecimentoCnpj.cs#L10) | `public DateTimeOffset ConsultadoEm { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [EstabelecimentoCnpj.EstabelecimentoCnpj](../../src/Finance.Domain/Assistente/EstabelecimentoCnpj.cs#L11)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private EstabelecimentoCnpj()`.

#### [EstabelecimentoCnpj.EstabelecimentoCnpj](../../src/Finance.Domain/Assistente/EstabelecimentoCnpj.cs#L12)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public EstabelecimentoCnpj(string cnpj, string? nomeFantasia, string? razaoSocial, int? cnae, string? atividade, DateTimeOffset consultadoEm)`.

Operações/dependências chamadas: `Finance.Domain.Assistente.Cnpj.ExtrairValido`, `nameof`.


<a id="arquivo-5"></a>
## Instalacao.cs

Arquivo: [src/Finance.Domain/Assistente/Instalacao.cs](../../src/Finance.Domain/Assistente/Instalacao.cs)

Entidade que controla quais origens uma instalação pode capturar, se está ativa e se a permissão existe.

### `Instalacao` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistente/Instalacao.cs#L5) | `public Guid Id { get; private set; }` |
| [PessoaId](../../src/Finance.Domain/Assistente/Instalacao.cs#L6) | `public Guid PessoaId { get; private set; }` |
| [Ativa](../../src/Finance.Domain/Assistente/Instalacao.cs#L7) | `public bool Ativa { get; private set; }` |
| [Origens](../../src/Finance.Domain/Assistente/Instalacao.cs#L8) | `public string Origens { get; private set; } = "";` |
| [ConsentimentoEm](../../src/Finance.Domain/Assistente/Instalacao.cs#L9) | `public DateTimeOffset? ConsentimentoEm { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Instalacao.Configurar](../../src/Finance.Domain/Assistente/Instalacao.cs#L10)

Define estado de autorização, origens e permissão da instalação.

Assinatura: `public void Configurar(string[] origens, bool ativa, DateTimeOffset agora)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `origens.Any`, `origens.Distinct().Count`, `origens.Distinct`, `nameof`, `string.Join`, `origens.OrderBy`.

Rejeições explícitas no corpo: `throw new ArgumentException("Origens invalidas.", nameof(origens));`; `throw new ArgumentException("Selecione ao menos uma origem.", nameof(origens));`.

Estado atribuído diretamente: `Origens`, `Ativa`.

#### [Instalacao.Autoriza](../../src/Finance.Domain/Assistente/Instalacao.cs#L18)

Informa se a instalação permite capturar determinada origem/pacote.

Assinatura: `public bool Autoriza(string banco)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Origens.Split(',').Contains`, `Origens.Split`.

#### [Instalacao.Instalacao](../../src/Finance.Domain/Assistente/Instalacao.cs#L19)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private Instalacao()`.

#### [Instalacao.Instalacao](../../src/Finance.Domain/Assistente/Instalacao.cs#L20)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public Instalacao(Guid id, Guid pessoaId)`.

Rejeições explícitas no corpo: `throw new ArgumentException("Identidades obrigatorias.");`.

Estado atribuído diretamente: `Id`.


<a id="arquivo-6"></a>
## MovimentacaoPessoal.cs

Arquivo: [src/Finance.Domain/Assistente/MovimentacaoPessoal.cs](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs)

Representa uma movimentação confirmada a partir de observação, com validação antes de aplicar os dados.

### `DadosMovimentacao` — record (contrato de dados)

**Construtor primário / dados posicionais:** `DadosMovimentacao(decimal Valor, string Moeda, string Tipo, DateOnly Data, string Categoria = "nao_identificada", string? Fonte = null, string? Descricao = null)`. Nos records, parâmetros posicionais também definem propriedades. Nas classes de serviço, costumam ser dependências recebidas por injeção.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.

### `MovimentacaoPessoal` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L8) | `public Guid Id { get; private set; }` |
| [PessoaId](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L9) | `public Guid PessoaId { get; private set; }` |
| [ObservacaoId](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L10) | `public Guid ObservacaoId { get; private set; }` |
| [Banco](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L11) | `public string Banco { get; private set; } = "";` |
| [Valor](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L12) | `public decimal Valor { get; private set; }` |
| [Moeda](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L13) | `public string Moeda { get; private set; } = "";` |
| [Tipo](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L14) | `public string Tipo { get; private set; } = "";` |
| [Data](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L15) | `public DateOnly Data { get; private set; }` |
| [Categoria](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L16) | `public string Categoria { get; private set; } = "";` |
| [Fonte](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L17) | `public string? Fonte { get; private set; }` |
| [Descricao](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L18) | `public string? Descricao { get; private set; }` |
| [Confirmacao](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L19) | `public string Confirmacao { get; private set; } = "";` |
| [ProcedenciaData](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L20) | `public string ProcedenciaData { get; private set; } = "";` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

**Estado interno / constantes:**

- `private static readonly HashSet<string> Categorias = new(StringComparer.Ordinal) { "alimentacao", "moradia", "transporte", "saude", "lazer", "educacao", "compras", "servicos", "remuneracao", "out…`

#### [MovimentacaoPessoal.MovimentacaoPessoal](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L21)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public MovimentacaoPessoal(Guid id, Guid pessoaId, Guid observacaoId, string banco, DadosMovimentacao dados, string confirmacao = "pessoa", string procedenciaData = "pessoa")`.

Operações/dependências chamadas: `Validar`, `Aplicar`.

Rejeições explícitas no corpo: `throw new ArgumentException("Identidade obrigatoria.");`; `throw new ArgumentException("Banco invalido.");`; `throw new ArgumentException("Confirmacao invalida.");`; `throw new ArgumentException("Procedencia invalida.");`.

Estado atribuído diretamente: `Id`.

#### [MovimentacaoPessoal.Corrigir](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L32)

Aplica correção validada; no serviço de revisão também exige versão e persiste a mudança.

Assinatura: `public void Corrigir(DadosMovimentacao dados)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `Validar`, `Aplicar`.

Estado atribuído diretamente: `ProcedenciaData`.

#### [MovimentacaoPessoal.Validar](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L42)

Confere regras dos dados antes de criar/corrigir a movimentação pessoal.

Assinatura: `private static void Validar(DadosMovimentacao dados)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ArgumentNullException.ThrowIfNull`, `nameof`, `decimal.Round`, `Categorias.Contains`, `dados.Fonte.Trim`.

Rejeições explícitas no corpo: `throw new ArgumentOutOfRangeException(nameof(dados.Valor), "Valor deve ser positivo.");`; `throw new ArgumentException("Precisao monetaria invalida.", nameof(dados.Valor));`; `throw new ArgumentException("Moeda deve ser BRL.", nameof(dados.Moeda));`; `throw new ArgumentException("Tipo invalido.", nameof(dados.Tipo));`; `throw new ArgumentException("Categoria invalida.", nameof(dados.Categoria));`.

#### [MovimentacaoPessoal.Aplicar](../../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs#L54)

Copia os dados validados/de domínio para o estado deste objeto/registro.

Assinatura: `private void Aplicar(DadosMovimentacao dados)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `.Trim`.

Estado atribuído diretamente: `Valor`, `Categoria`.


<a id="arquivo-7"></a>
## Observacao.cs

Arquivo: [src/Finance.Domain/Assistente/Observacao.cs](../../src/Finance.Domain/Assistente/Observacao.cs)

Máquina de estados de uma observação capturada: aguardar revisão, confirmar, ignorar, descartar ou expirar.

### `Observacao` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistente/Observacao.cs#L5) | `public Guid Id { get; private set; }` |
| [PessoaId](../../src/Finance.Domain/Assistente/Observacao.cs#L6) | `public Guid PessoaId { get; private set; }` |
| [InstalacaoId](../../src/Finance.Domain/Assistente/Observacao.cs#L7) | `public Guid InstalacaoId { get; private set; }` |
| [EventoId](../../src/Finance.Domain/Assistente/Observacao.cs#L8) | `public Guid EventoId { get; private set; }` |
| [Banco](../../src/Finance.Domain/Assistente/Observacao.cs#L9) | `public string Banco { get; private set; } = "";` |
| [Pacote](../../src/Finance.Domain/Assistente/Observacao.cs#L10) | `public string Pacote { get; private set; } = "";` |
| [PrimeiroRecebimento](../../src/Finance.Domain/Assistente/Observacao.cs#L11) | `public DateTimeOffset PrimeiroRecebimento { get; private set; }` |
| [DataLocalRecebimento](../../src/Finance.Domain/Assistente/Observacao.cs#L12) | `public DateOnly DataLocalRecebimento { get; private set; }` |
| [CriadaEm](../../src/Finance.Domain/Assistente/Observacao.cs#L13) | `public DateTimeOffset CriadaEm { get; private set; }` |
| [Hmac](../../src/Finance.Domain/Assistente/Observacao.cs#L14) | `public string Hmac { get; private set; } = "";` |
| [Parser](../../src/Finance.Domain/Assistente/Observacao.cs#L15) | `public string? Parser { get; private set; }` |
| [VersaoParser](../../src/Finance.Domain/Assistente/Observacao.cs#L16) | `public string? VersaoParser { get; private set; }` |
| [Estado](../../src/Finance.Domain/Assistente/Observacao.cs#L17) | `public string Estado { get; private set; } = "recebida";` |
| [Motivo](../../src/Finance.Domain/Assistente/Observacao.cs#L18) | `public string? Motivo { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Observacao.Observacao](../../src/Finance.Domain/Assistente/Observacao.cs#L19)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private Observacao()`.

#### [Observacao.Observacao](../../src/Finance.Domain/Assistente/Observacao.cs#L20)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public Observacao(Guid id, Guid pessoaId, Guid instalacaoId, Guid eventoId, string banco, string pacote, DateTimeOffset primeiroRecebimento, DateTimeOffset criadaEm, string hmac)`.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `DateOnly.FromDateTime`.

Rejeições explícitas no corpo: `throw new ArgumentException("Identidades obrigatorias.");`; `throw new ArgumentException("Banco invalido.");`; `throw new ArgumentException("Pacote invalido.");`; `throw new ArgumentException("HMAC invalido.");`.

Estado atribuído diretamente: `Id`, `Banco`, `DataLocalRecebimento`, `CriadaEm`.

#### [Observacao.Ignorar](../../src/Finance.Domain/Assistente/Observacao.cs#L33)

Marca a observação como ignorada conforme seu estado atual.

Assinatura: `public void Ignorar()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Observacao ja processada.");`.

Estado atribuído diretamente: `Estado`.

#### [Observacao.AguardarRevisao](../../src/Finance.Domain/Assistente/Observacao.cs#L38)

Coloca a observação na fila de revisão com o motivo.

Assinatura: `public void AguardarRevisao(string motivo)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Observacao ja processada.");`; `throw new ArgumentException("Motivo invalido.");`.

Estado atribuído diretamente: `Estado`.

#### [Observacao.Confirmar](../../src/Finance.Domain/Assistente/Observacao.cs#L44)

Confirma a observação; no serviço cria a movimentação e salva a transição com verificação de versão.

Assinatura: `public MovimentacaoPessoal Confirmar(DadosMovimentacao dados, DateTimeOffset agora)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `CriadaEm.AddDays`, `Guid.NewGuid`.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Pendencia indisponivel.");`.

Estado atribuído diretamente: `Estado`.

#### [Observacao.Descartar](../../src/Finance.Domain/Assistente/Observacao.cs#L51)

Descarta o item/observação solicitado segundo o escopo e validações do componente.

Assinatura: `public void Descartar()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Pendencia indisponivel.");`.

Estado atribuído diretamente: `Estado`.

#### [Observacao.Expirar](../../src/Finance.Domain/Assistente/Observacao.cs#L56)

Marca a observação como expirada segundo as regras de estado.

Assinatura: `public bool Expirar(DateTimeOffset agora)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `CriadaEm.AddDays`.

Estado atribuído diretamente: `Estado`.

#### [Observacao.ExcluirMovimentacao](../../src/Finance.Domain/Assistente/Observacao.cs#L61)

Atualiza o estado da observação quando a movimentação associada é excluída.

Assinatura: `public void ExcluirMovimentacao()`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Rejeições explícitas no corpo: `throw new InvalidOperationException("Observacao sem registro confirmado.");`.

Estado atribuído diretamente: `Estado`.


<a id="arquivo-8"></a>
## Pessoa.cs

Arquivo: [src/Finance.Domain/Assistente/Pessoa.cs](../../src/Finance.Domain/Assistente/Pessoa.cs)

Perfil pessoal com identidade e nome de exibição obrigatório.

### `Pessoa` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistente/Pessoa.cs#L5) | `public Guid Id { get; private set; }` |
| [NomeExibicao](../../src/Finance.Domain/Assistente/Pessoa.cs#L6) | `public string NomeExibicao { get; private set; } = "";` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Pessoa.Pessoa](../../src/Finance.Domain/Assistente/Pessoa.cs#L7)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private Pessoa()`.

#### [Pessoa.Pessoa](../../src/Finance.Domain/Assistente/Pessoa.cs#L8)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public Pessoa(Guid id, string nomeExibicao)`.

Operações/dependências chamadas: `nameof`, `AlterarNome`.

Rejeições explícitas no corpo: `throw new ArgumentException("Identidade obrigatoria.", nameof(id));`.

Estado atribuído diretamente: `Id`.

#### [Pessoa.AlterarNome](../../src/Finance.Domain/Assistente/Pessoa.cs#L14)

Valida e altera o nome de exibição da pessoa.

Assinatura: `public void AlterarNome(string nome)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ArgumentNullException.ThrowIfNull`, `nome.Trim`, `nameof`.

Rejeições explícitas no corpo: `throw new ArgumentException("Nome deve ter entre1 e100 caracteres.", nameof(nome));`.

Estado atribuído diretamente: `NomeExibicao`.


<a id="arquivo-9"></a>
## RegraCategoriaEstabelecimento.cs

Arquivo: [src/Finance.Domain/Assistente/RegraCategoriaEstabelecimento.cs](../../src/Finance.Domain/Assistente/RegraCategoriaEstabelecimento.cs)

Regra aprendida por pessoa: "transações deste estabelecimento vão para esta categoria". Única por (pessoa, chave).

### `RegraCategoriaEstabelecimento` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistente/RegraCategoriaEstabelecimento.cs#L5) | `public Guid Id { get; private set; }` |
| [PessoaId](../../src/Finance.Domain/Assistente/RegraCategoriaEstabelecimento.cs#L6) | `public Guid PessoaId { get; private set; }` |
| [ChaveEstabelecimento](../../src/Finance.Domain/Assistente/RegraCategoriaEstabelecimento.cs#L7) | `public string ChaveEstabelecimento { get; private set; } = "";` |
| [Categoria](../../src/Finance.Domain/Assistente/RegraCategoriaEstabelecimento.cs#L8) | `public string Categoria { get; private set; } = "";` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [RegraCategoriaEstabelecimento.RegraCategoriaEstabelecimento](../../src/Finance.Domain/Assistente/RegraCategoriaEstabelecimento.cs#L9)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private RegraCategoriaEstabelecimento()`.

#### [RegraCategoriaEstabelecimento.RegraCategoriaEstabelecimento](../../src/Finance.Domain/Assistente/RegraCategoriaEstabelecimento.cs#L10)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public RegraCategoriaEstabelecimento(Guid id, Guid pessoaId, string chave, string categoria)`.

Operações/dependências chamadas: `chave.Trim`, `categoria.Trim`.

#### [RegraCategoriaEstabelecimento.AtualizarCategoria](../../src/Finance.Domain/Assistente/RegraCategoriaEstabelecimento.cs#L12)

Função auxiliar deste componente; veja parâmetros, retorno e operações chamadas abaixo, e o corpo no link.

Assinatura: `public void AtualizarCategoria(string categoria)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `categoria.Trim`.


<a id="arquivo-10"></a>
## TransacaoOpenFinance.cs

Arquivo: [src/Finance.Domain/Assistente/TransacaoOpenFinance.cs](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs)

Entidade de transação importada. Separa campos externos de categoria/descrição/revisão pessoais e decisão de conciliação.

### `TransacaoOpenFinance` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Id](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L5) | `public Guid Id { get; private set; }` |
| [PessoaId](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L6) | `public Guid PessoaId { get; private set; }` |
| [ContaId](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L7) | `public Guid ContaId { get; private set; }` |
| [TransactionId](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L8) | `public string TransactionId { get; private set; } = "";` |
| [Data](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L9) | `public DateTimeOffset Data { get; private set; }` |
| [Descricao](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L10) | `public string Descricao { get; private set; } = "";` |
| [Valor](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L11) | `public decimal Valor { get; private set; }` |
| [Moeda](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L12) | `public string Moeda { get; private set; } = "";` |
| [Estado](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L13) | `public string? Estado { get; private set; }` |
| [Tipo](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L14) | `public string? Tipo { get; private set; }` |
| [CategoriaPessoal](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L15) | `public string? CategoriaPessoal { get; private set; }` |
| [DescricaoPessoal](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L16) | `public string? DescricaoPessoal { get; private set; }` |
| [Revisao](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L17) | `public string Revisao { get; private set; } = "pendente";` |
| [RequerConciliacao](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L18) | `public bool RequerConciliacao { get; private set; }` |
| [ConciliacaoDefinidaPelaPessoa](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L19) | `public bool ConciliacaoDefinidaPelaPessoa { get; private set; }` |
| [AtualizadaEm](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L20) | `public DateTimeOffset AtualizadaEm { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [TransacaoOpenFinance.TransacaoOpenFinance](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L22)

Construtor privado utilizado para materialização da entidade pelo EF; não é uma operação pública de criação.

Assinatura: `private TransacaoOpenFinance()`.

#### [TransacaoOpenFinance.TransacaoOpenFinance](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L24)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public TransacaoOpenFinance( Guid id, Guid pessoaId, Guid contaId, string transactionId, DateTimeOffset data, string descricao, decimal valor, string moeda, string? estado, string? tipo, DateTimeOffset atualizadaEm)`.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `transactionId.Trim`, `nameof`, `NormalizarObrigatorio`, `Normalizar`, `ClassificarConciliacao`.

Rejeições explícitas no corpo: `throw new ArgumentException("Identidades obrigatorias.");`; `throw new ArgumentException("TransactionId invalido.", nameof(transactionId));`.

Estado atribuído diretamente: `Id`, `PessoaId`, `ContaId`, `TransactionId`, `Data`, `Descricao`, `Valor`, `Moeda`, `Estado`, `Tipo`, `Revisao`, `RequerConciliacao`, `AtualizadaEm`.

#### [TransacaoOpenFinance.Atualizar](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L48)

Atualiza os campos externos/armazenados da entidade. Confira o código para quais campos pessoais permanecem intactos.

Assinatura: `public void Atualizar( DateTimeOffset data, string descricao, decimal valor, string moeda, string? estado, string? tipo, DateTimeOffset atualizadaEm)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `NormalizarObrigatorio`, `nameof`, `Normalizar`, `ClassificarConciliacao`.

Estado atribuído diretamente: `Data`, `Descricao`, `Valor`, `Moeda`, `Estado`, `Tipo`, `RequerConciliacao`, `AtualizadaEm`.

#### [TransacaoOpenFinance.Revisar](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L63)

Registra estado de revisão, categoria/descrição pessoais e decisão explícita de conciliação.

Assinatura: `public void Revisar(string revisao, string? categoriaPessoal, string? descricaoPessoal, bool? requerConciliacao)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `nameof`, `Normalizar`.

Rejeições explícitas no corpo: `throw new ArgumentException("Estado de revisão inválido.", nameof(revisao));`.

Estado atribuído diretamente: `Revisao`, `CategoriaPessoal`, `DescricaoPessoal`, `RequerConciliacao`, `ConciliacaoDefinidaPelaPessoa`.

#### [TransacaoOpenFinance.SugerirCategoria](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L77)

Categoria sugerida para a transação externa: primeiro a regra da pessoa para o estabelecimento, depois o classificador.

Assinatura: `public bool SugerirCategoria(string? categoria)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.IsNullOrWhiteSpace`, `Normalizar`.

Estado atribuído diretamente: `CategoriaPessoal`.

#### [TransacaoOpenFinance.ClassificarConciliacao](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L86)

Sinaliza transferência ou estado pendente como candidato a conciliação.

Assinatura: `private static bool ClassificarConciliacao(string? estado, string? tipo)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `string.Equals`.

#### [TransacaoOpenFinance.NormalizarObrigatorio](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L90)

Normaliza texto e rejeita resultado ausente.

Assinatura: `private static string NormalizarObrigatorio(string valor, int tamanho, string nome)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `Normalizar`.

#### [TransacaoOpenFinance.Normalizar](../../src/Finance.Domain/Assistente/TransacaoOpenFinance.cs#L93)

Remove espaços/normaliza representação e aplica os limites definidos no componente.

Assinatura: `private static string? Normalizar(string? valor, int tamanho)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `valor.Trim`.

Rejeições explícitas no corpo: `throw new ArgumentException($"Valor deve ter no maximo {tamanho} caracteres.");`.


<a id="arquivo-11"></a>
## Conta.cs

Arquivo: [src/Finance.Domain/Entities/Conta.cs](../../src/Finance.Domain/Entities/Conta.cs)

Exercício original de encapsulamento: titular, saldo, depósito, saque e precisão exata.

### `Conta` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Titular](../../src/Finance.Domain/Entities/Conta.cs#L7) | `public string Titular { get; private set; }` |
| [Saldo](../../src/Finance.Domain/Entities/Conta.cs#L8) | `public decimal Saldo { get; private set; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Conta.Conta](../../src/Finance.Domain/Entities/Conta.cs#L10)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public Conta(string titular)`.

Operações/dependências chamadas: `ArgumentNullException.ThrowIfNull`, `string.IsNullOrWhiteSpace`, `nameof`, `titular.Trim`.

Rejeições explícitas no corpo: `throw new ArgumentException("O titular deve possuir um nome.", nameof(titular));`.

Estado atribuído diretamente: `Titular`, `Saldo`.

#### [Conta.Restaurar](../../src/Finance.Domain/Entities/Conta.cs#L21)

Reconstrói o objeto/valor a partir de dados persistidos, verificando validade/exatidão.

Assinatura: `public static Conta Restaurar(string titular, decimal saldo)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `ArgumentNullException.ThrowIfNull`, `string.IsNullOrWhiteSpace`, `titular.Trim`, `nameof`, `decimal.Truncate`.

Rejeições explícitas no corpo: `throw new ArgumentException("O titular armazenado deve estar normalizado.", nameof(titular));`; `throw new ArgumentOutOfRangeException(nameof(saldo), "O saldo armazenado é inválido.");`.

#### [Conta.Depositar](../../src/Finance.Domain/Entities/Conta.cs#L32)

Valida valor positivo e precisão, calcula novo saldo fictício e só então altera o estado.

Assinatura: `public void Depositar(decimal valor)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ValidarValor`, `decimal.Truncate`, `RecomporExatamente`.

Estado atribuído diretamente: `Saldo`.

#### [Conta.Sacar](../../src/Finance.Domain/Entities/Conta.cs#L46)

Valida valor, saldo disponível e exatidão antes de reduzir o saldo fictício.

Assinatura: `public void Sacar(decimal valor)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `ValidarValor`, `decimal.Truncate`, `RecomporExatamente`.

Rejeições explícitas no corpo: `throw new SaldoInsuficienteException();`.

Estado atribuído diretamente: `Saldo`.

#### [Conta.ValidarValor](../../src/Finance.Domain/Entities/Conta.cs#L65)

Valida positividade/precisão da quantia do exercício Conta.

Assinatura: `private static void ValidarValor(decimal valor)`.

Retorno: não devolve valor; o efeito está na alteração de estado/operação executada.

Operações/dependências chamadas: `nameof`, `decimal.Truncate`.

Rejeições explícitas no corpo: `throw new ArgumentOutOfRangeException(nameof(valor), valor, "O valor deve ser positivo.");`; `throw new ArgumentOutOfRangeException(nameof(valor), valor, "O valor não pode conter fração de centavo.");`.

#### [Conta.RecomporExatamente](../../src/Finance.Domain/Entities/Conta.cs#L76)

Reconstrói o decimal sem perda silenciosa depois do cálculo em componentes inteiros.

Assinatura: `private static decimal RecomporExatamente(decimal inteiro, decimal fracao)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `decimal.Truncate`.

Rejeições explícitas no corpo: `throw new OverflowException("O saldo excederia a capacidade numérica.");`; `throw new PrecisaoMonetariaException();`.


<a id="arquivo-12"></a>
## Movimentacao.cs

Arquivo: [src/Finance.Domain/Entities/Movimentacao.cs](../../src/Finance.Domain/Entities/Movimentacao.cs)

Registro imutável de movimento do laboratório com validações de valores e saldos.

### `Movimentacao` — classe

**Propriedades:**

| Membro | Declaração / comportamento visível |
| --- | --- |
| [Tipo](../../src/Finance.Domain/Entities/Movimentacao.cs#L4) | `public TipoMovimentacao Tipo { get; }` |
| [Valor](../../src/Finance.Domain/Entities/Movimentacao.cs#L5) | `public decimal Valor { get; }` |
| [SaldoResultante](../../src/Finance.Domain/Entities/Movimentacao.cs#L6) | `public decimal SaldoResultante { get; }` |
| [OcorridaEm](../../src/Finance.Domain/Entities/Movimentacao.cs#L7) | `public DateTimeOffset OcorridaEm { get; }` |

`get; private set;` protege a atribuição externa; `=>` calcula o resultado ao consultar. `?` permite ausência. A propriedade não implica, por si só, uma coluna SQL: o mapeamento fica no DbContext.

#### [Movimentacao.Movimentacao](../../src/Finance.Domain/Entities/Movimentacao.cs#L8)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public Movimentacao(TipoMovimentacao tipo, decimal valor, decimal saldoResultante, DateTimeOffset ocorridaEm)`.

Operações/dependências chamadas: `nameof`, `Centavos`, `ocorridaEm.ToUniversalTime`.

Rejeições explícitas no corpo: `throw new ArgumentOutOfRangeException(nameof(tipo));`; `throw new ArgumentOutOfRangeException(nameof(valor));`; `throw new ArgumentOutOfRangeException(nameof(saldoResultante));`; `throw new ArgumentOutOfRangeException(nameof(ocorridaEm));`.

Estado atribuído diretamente: `Tipo`, `OcorridaEm`.

#### [Movimentacao.Centavos](../../src/Finance.Domain/Entities/Movimentacao.cs#L18)

Converte para representação de centavos usada na validação do movimento fictício.

Assinatura: `private static bool Centavos(decimal valor)`.

Retorno: resultado tipado da operação; veja o tipo declarado e os records deste catálogo.

Operações/dependências chamadas: `decimal.Truncate`.


<a id="arquivo-13"></a>
## TipoMovimentacao.cs

Arquivo: [src/Finance.Domain/Entities/TipoMovimentacao.cs](../../src/Finance.Domain/Entities/TipoMovimentacao.cs)

Enumeração das operações do laboratório.

### `TipoMovimentacao` — enum (opções nomeadas)

Valores: `Deposito`, `Saque`.

Não declara métodos próprios neste arquivo. Seu papel está nos dados, membros herdados e/ou contrato acima.


<a id="arquivo-14"></a>
## PrecisaoMonetariaException.cs

Arquivo: [src/Finance.Domain/Exceptions/PrecisaoMonetariaException.cs](../../src/Finance.Domain/Exceptions/PrecisaoMonetariaException.cs)

Exceção do domínio para operação que exigiria perda de precisão monetária.

### `PrecisaoMonetariaException` — classe

Herda/implementa: `: ArithmeticException`.

#### [PrecisaoMonetariaException.PrecisaoMonetariaException](../../src/Finance.Domain/Exceptions/PrecisaoMonetariaException.cs#L5)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public PrecisaoMonetariaException()`.


<a id="arquivo-15"></a>
## SaldoInsuficienteException.cs

Arquivo: [src/Finance.Domain/Exceptions/SaldoInsuficienteException.cs](../../src/Finance.Domain/Exceptions/SaldoInsuficienteException.cs)

Exceção do domínio para tentativa de saque acima do saldo disponível.

### `SaldoInsuficienteException` — classe

Herda/implementa: `: Exception`.

#### [SaldoInsuficienteException.SaldoInsuficienteException](../../src/Finance.Domain/Exceptions/SaldoInsuficienteException.cs#L5)

Constrói o objeto e estabelece seu estado inicial. Verifique validações e dependências abaixo; construtor não retorna um valor separado do objeto criado.

Assinatura: `public SaldoInsuficienteException()`.

