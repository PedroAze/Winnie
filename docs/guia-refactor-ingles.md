# Guia do refactor para inglês e Clean Code

Decidido em 12/12/2026: o código do Winnie passa para inglês e Clean Code antes de o projeto ficar completo, uma camada por PR. O piloto foi a conciliação no Domain (`InternalTransferMatcher`, `InvestmentDescription` e os métodos de conciliação da transação). Este guia vale para os próximos PRs.

## Regras

**Língua**
- Identificadores (classes, métodos, variáveis, rotas, JSON, tabelas e colunas) em inglês.
- Termos sem equivalente real ficam como são: `Pix`, `Cnpj`, `Ted`, `Boleto`. Termos que têm equivalente claro são traduzidos ("fatura" vira *card bill*).
- O texto que a pessoa lê no app e nas mensagens de erro da API continua em português, porque o app é brasileiro. Exceção de regra interna (`InvalidOperationException` de invariante) vai em inglês: quem a lê é o desenvolvedor.
- Specs, docs e mensagens de commit continuam em português. O README vai para inglês, com link para uma versão em português.

**Comentários** (Clean Code, cap. 4)
- Comentário que explica *o quê* o código faz sai, e o nome passa a dizer isso.
- Comentário que explica *por quê* fica, traduzido. Exemplos: uma decisão medida nos dados ("no cartão o Pluggy manda compra positiva"), um aviso de consequência ou a origem de uma regra (spec 019).
- `<summary>` só em tipo ou membro público cujo nome não basta. `<remarks>` guarda o porquê.

**Funções** (cap. 3)
- Cada função faz uma coisa. Se o corpo tem blocos separados por linha em branco com um comentário em cima, cada bloco provavelmente é uma função.
- Nada de argumento booleano que muda o comportamento (*flag argument*): vira dois métodos com nomes próprios. No piloto, `Romper(..., recusadoPelaPessoa)` virou `Unpair` e `RejectPair`.
- Separar comando de consulta: um método muda estado **ou** responde, não os dois. No piloto, `DefinirInvestimento` devolvia `bool` sem ninguém usar e virou `ApplyInvestmentRecognition` (`void`).

**Testes**
- O nome do teste é a regra em inglês: `TieInDateGapLeavesBothUnpaired`.
- Um teste verifica uma regra. No piloto, dois testes que verificavam duas coisas cada viraram quatro.
- Um PR de refactor não muda comportamento. Correção de bug achada no caminho vai em commit separado, com o teste falhando antes (no piloto: o rendimento marcado como investimento).

**Banco**
- Tabelas e colunas também são renomeadas. Antes da migration: backup com `pg_dump`. A migration é revisada linha a linha: tem que ser `RenameTable`/`RenameColumn`, nunca `DropColumn` + `AddColumn` (isso apaga os dados). Teste numa cópia do banco antes do banco real.

## Glossário

| Português | Inglês |
| --- | --- |
| transação | transaction |
| conta / conta bancária | account / bank account |
| cartão | card |
| fatura / pagamento da fatura | card bill / bill payment |
| conexão | connection |
| pessoa | person |
| movimentação interna | internal movement |
| conciliação | reconciliation |
| par / contrapartida | pair / counterpart |
| pareia / desfaz / separa | pair / reject pair / unpair |
| saída / entrada | outgoing / incoming |
| valor efetivo | signed amount |
| investimento (aplicação, resgate) | investment movement (deposit, redemption) |
| recusa | rejection |
| revisão (pendente, confirmada, descartada) | review (pending, confirmed, discarded) |
| categoria / regra de categoria | category / category rule |
| estabelecimento | merchant |
| sincronização | sync |
| histórico | history |
| resumo mensal | monthly summary |

## Ordem dos PRs

1. ~~Piloto: conciliação no Domain~~
2. ~~Domain inteiro, com a migration que renomeia tabelas e colunas~~
3. ~~Infrastructure do assistente: `ReconciliationService`, `ReviewService`, `AssistantDbContext`, Pluggy~~ (o laboratório em SQL Server fica num PR próprio)
4. Api e Android, dividido em três porque é o passo mais arriscado:
   - ~~4a. Código interno da Api em inglês, sem mudar o contrato. O teste `ApiContractTests` (antes `ContratoApiTests`) grava em `ApiContract.txt` os campos de todas as respostas, e esse arquivo não pode mudar.~~
   - ~~4b. O contrato de uma vez: rotas, JSON, parâmetros de query, valores gravados (com migration de dados), HMAC do envelope em forma canônica, cliente do Android e testes.~~
   - ~~4c. Nomes internos do Android e do Mobile.Core: tipos, pastas (`Telas` → `Screens`, `Captura` → `Capture`...), membros, variáveis e extras de `Intent`. Os nomes de métodos de teste ficam para o PR 5.~~
5. ~~Testes do assistente (Api, Domain, Mobile.Core) e README em inglês, com `README.pt-BR.md`~~. Os testes do laboratório SQL Server ficam para o PR do laboratório.
6. ~~Laboratório SQL Server inteiro: nomes internos, tabelas (`Contas`/`Movimentacoes` → `Accounts`/`Movements`), contrato HTTP (`/api/contas` → `/api/accounts`, `codigo` → `code`), página `wwwroot` e testes (pasta `tests/Finance.Api.Tests/Lab`).~~

Nenhuma feature nova até o fim. Cada PR passa no CI e é revisado antes do próximo.

## Contrato depois do 4b

Rotas em `/api/assistant/...`, campos JSON e query string em camelCase inglês, códigos de erro em inglês na extensão `code` (`not_found`, `stale_version`...). O `title`/`detail` dos erros continua em português porque é mostrado à pessoa. O retrato `tests/Finance.Api.Tests/Assistant/ApiContract.txt` (regravado com `UPDATE_API_CONTRACT=1`) lista todos os campos; a partir daqui ele volta a ser uma trava (não pode mudar sem querer).

**Valores gravados viraram códigos em inglês** e o app mostra rótulos em português (`AssistantLabels`, em Mobile.Core). Por que códigos e não os rótulos que já existiam: as categorias do Open Finance eram gravadas como texto de tela ("Saúde"), então mudar a grafia na tela era mudar dado. Com código, a tela pode mudar à vontade.

| O quê | Antes | Depois |
|---|---|---|
| Revisão (Open Finance) | `pendente`, `confirmada`, `descartada`, `requer_conciliacao` | `pending`, `confirmed`, `discarded`, `needs_reconciliation` |
| Estado da notificação | `recebida`, `ignorada`, `pendente`, `confirmada`, `descartada`, `expirada`, `excluida` | `received`, `ignored`, `pending`, `confirmed`, `discarded`, `expired`, `deleted` |
| Motivo | `formato_nao_homologado`, `atualizacao_possivelmente_relacionada`, `prazo_expirado` | `unsupported_format`, `possibly_related_update`, `review_window_expired` |
| Tipo / sentido | `entrada`, `saida`, `neutro` | `inflow`, `outflow`, `neutral` |
| Confirmação / procedência da data | `automatica`, `pessoa`, `notificacao`, `estimada_recebimento` | `automatic`, `person`, `notification`, `estimated_from_receipt` |
| Categorias Open Finance | `Alimentação`, `Saúde`, `Salário`... (rótulo) | `food`, `health`, `salary`... |
| Categorias pessoais | `alimentacao`, `remuneracao`, `nao_identificada`... | `food`, `income`, `unidentified`... |
| Fonte dos resumos | `contas`, `cartoes`, `todas` | `accounts`, `cards`, `all` |
| Movimentação interna | `entre_contas`, `investimento` | `between_accounts`, `investment` |
| Estado padrão da conexão / tipo de conta | `autorizada`, `desconhecido` | `authorized`, `unknown` |

A migration `TraduzirValoresGravadosParaIngles` é escrita à mão (o EF só enxerga a check constraint de `Type`). Categoria do Open Finance gravada sem acento ou em maiúsculas também vira código; categoria fora da lista fica como está. O `Down` volta ao rótulo com acento. Teste: `ValoresGravadosMigracaoTests`.

**HMAC do envelope**: agora é calculado sobre os valores em ordem fixa, sem nomes de propriedade (`NotificationEnvelope.CanonicalForm`). Renomear uma propriedade não muda mais o HMAC. A troca mudou o HMAC uma vez, sem efeito: não havia notificações gravadas.

**Fila do celular**: envelopes gravados antes do 4b têm os campos em português. A API os recusa (400), e no app um 4xx pausa a captura, então a fila renomeia os campos ao ler (`NotificationEnvelope.WithCurrentNames`), sem mexer nos valores.

**Specs antigas** (`specs/003` a `specs/019`) continuam com as rotas em português: são o registro do que foi decidido na época. O catálogo em `docs/catalogo` foi regerado em 12/12/2026 com os nomes novos; migrations antigas continuam com o nome em português porque o nome delas fica gravado em `__EFMigrationsHistory`.

## O que continua em português de propósito

- **Chaves de configuração** (`Assistente:*`, `Pluggy:ProprietariosLegados`): continuam como estão para não quebrar os segredos já configurados. `PluggyOptions.LegacyItemOwners` lê a chave antiga com `[ConfigurationKeyName]`.
- **Propósito do DataProtection** (`"Finance.Observacao.v1"`): nunca muda, porque faz parte da derivação da chave. Trocar deixaria ilegíveis os textos já protegidos.
- **Identidade do DataProtection na Api**: `SetApplicationName("Finance.Assistente")` e a pasta padrão `FinanceAssistente` do keyring nunca mudam, pelo mesmo motivo do propósito `Finance.Observacao.v1`.
- **Pacote do app Android** (`br.com.finance.assistente`): trocar faria o Android tratar como outro app, perdendo a fila e a sessão.
- **Nome Java de dois serviços**: `FinanceNotificationListener` (a permissão de ler notificações que a pessoa concedeu fica presa a esse nome) e `br.com.finance.assistente.EnvioJobService`, que é a classe `UploadJobService`. O job de envio é persistido pelo JobScheduler com o nome do componente; renomear deixaria o job de antes da atualização apontando para um serviço inexistente, e a fila só voltaria a sair na próxima notificação. As Activities não são exportadas, então o nome Java delas mudou junto com a classe.
- **O que o celular já gravou**: chaves de `SharedPreferences` (`pessoa`, `origens_*`, `ativa`, `envio`, `tentativa`...), tabela e colunas do SQLite da fila (`fila`, `evento`, `status` com `pendente`/`reconhecida`/`descartada`), propósitos do `Vault` (`finance.fila.*`, `finance.tokens`) e o arquivo `sessao.cifrada`. Mudar qualquer um faria o app "esquecer" a sessão ou a fila depois de atualizar, sem migração.

## Armadilhas encontradas

- **Objeto anônimo**: renomear uma propriedade C# muda o JSON sem ninguém perceber quando ela é usada num objeto anônimo (`new { perfil.DisplayName }`). Os nomes do contrato ficam sempre explícitos (`displayName = perfil.DisplayName`).
- **Nomes que ligam a URL ao código**: no minimal API, o nome do parâmetro do handler é a chave da rota ou da query (`Guid transactionId` lê `{transactionId}`; `int? page` lê `?page=`), e as propriedades dos records `[AsParameters]` são as chaves da query. O `OpenFinanceOwnershipFilter` lê as mesmas chaves de rota por nome.
- **Nome do campo no erro de validação**: o domínio lança a exceção com o nome da propriedade; como `TransactionInput` usa os mesmos nomes do domínio, a resposta converte para camelCase e aponta o campo que o app enviou.

- **Renomear por texto pega strings**: no 4c o renome foi feito por token do Roslyn (só identificadores, nunca strings e comentários), e as strings que precisavam mudar (nomes Java das Activities, extras de `Intent`, eventos da ponte JS do widget) foram trocadas à parte, uma lista conferida contra as strings gravadas acima.
- **Dois nomes antigos, um nome novo**: `fontes` e `origens` viraram `sources`; um local novo com o nome de um membro esconde o membro sem erro de compilação. Cada alvo repetido e cada nome novo que já existia no arquivo foi conferido; o único conflito real (`title` em `ScreenBase.DashboardCard`) o compilador acusou.

- **Renomear por token pega segmento de namespace**: no laboratório, o mapa `Data` → ... renomeou também `Microsoft.Data.SqlClient` e `System.Data`. Mapear nomes curtos e comuns só com o arquivo conferido depois.
- **`nameof` muda texto observável**: `nameof(titular)` virou `nameof(holder)`, e o `ParamName` da exceção é comparado pelo endpoint e pelos testes. Procurar `ParamName` e `nameof` depois de renomear parâmetros.
- **EF gera DropTable + CreateTable para rename**: com a configuração mudando nome de tabela e de todas as colunas ao mesmo tempo, o EF não reconhece o rename e apagaria os dados. A migration `TraduzirEsquemaLaboratorioParaIngles` é escrita à mão (`RenameTable`, `RenameColumn`, `sp_rename` das PKs, constraints recriadas); `SchemaRenameMigrationTests` faz a ida e volta com dados.
- **Teste que prova ausência fica vazio**: os testes que provam que o modo assistente não expõe o laboratório esperam 404 em `/api/contas`. Depois da troca de rota eles continuariam verdes sem provar nada; foram apontados para `/api/accounts`.

O teste `EsquemaMigradoTests` compara um banco migrado com um criado direto do modelo (colunas, restrições e índices), para provar que as migrations escritas à mão chegam no mesmo esquema.
