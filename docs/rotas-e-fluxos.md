# Rotas e fluxos do Winnie

Complemento do [guia explicado](entenda-o-winnie.md). Atualizado em 05/12/2026.

Uma rota é a combinação de método HTTP e caminho. `GET` lê; `POST` inicia/cria uma operação; `PUT` atualiza a representação prevista; `PATCH` altera parte dos dados; `DELETE` remove/descarta conforme o contrato.

Fora dos grupos abaixo existe GET `/health`, anônimo, que responde `{ "status": "ok" }` sem dados pessoais. Ele é usado para conferir se a API subiu (localmente e no container de publicação).

## Open Finance

Prefixo: `/api/assistant/open-finance`. Todas as rotas exigem login. O registro do grupo fica em [OpenFinanceEndpoints.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs), e cada assunto tem seu arquivo parcial. Cada rota aponta para um método com nome (por exemplo `RegisterConnectionAsync`), não para uma lambda anônima, então dá para colocar breakpoint direto no método.

### Conexões — [OpenFinanceEndpoints.Connections.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs)

| Método e sufixo | Entrada | Ação e resultado |
| --- | --- | --- |
| POST `/connect-token` | Pessoa autenticada | Solicita token temporário com `clientUserId` igual ao ID da pessoa; retorna `accessToken` para o widget |
| GET `/connections` | Pessoa autenticada | Consulta itens no provedor e retorna somente os da pessoa, com `total` filtrado |
| POST `/connections` | `itemId`, instituição/estado opcionais | Busca item no provedor, comprova dono, cria/atualiza conexão local; não confia nos campos opcionais para autorizar |
| GET `/saved-connections` | Pessoa autenticada | Revalida cada conexão salva no provedor, atualiza instituição/estado e retorna só as autorizadas |
| GET `/local-connections` | Pessoa autenticada | Lista conexões gravadas sem consultar o provedor (resposta rápida para o app) |
| DELETE `/connections/{connectionId}` | Guid local da conexão | Apaga conexão, contas e transações importadas numa única transação de banco |

### Contas, transações e revisão — [OpenFinanceEndpoints.Sync.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs)

| Método e sufixo | Entrada | Ação e resultado |
| --- | --- | --- |
| POST `/connections/{connectionId}/accounts/sync` | Guid local da conexão | Busca contas do item, atualiza/adiciona e salva; retorna a quantidade informada pelo provedor |
| GET `/connections/{connectionId}/accounts` | Guid local da conexão | Envelope `total`/`accounts`, com tipo, saldo opcional, moeda e data de atualização |
| POST `/accounts/{accountId}/transactions/sync` | Guid local da conta | Percorre todas as páginas, atualiza/adiciona transações e sugere categoria (regra aprendida da pessoa → classificador por palavra-chave); salva só após a leitura completa e, em seguida, roda a conciliação de movimentações internas. Retorna `imported`, `reconciled` (pares novos), `pairsUndone` (pares automáticos antigos que deixaram de valer), `nextPage: null`, `complete: true` |
| GET `/accounts/{accountId}/transactions` | Guid, `page` (padrão 1, até 10000), `status`/`review` opcionais | Página de 50 transações, da mais recente para a mais antiga (o Id desempata datas iguais). Retorna `total`, `page`, `pageSize`, `hasPreviousPage` e `hasNextPage`; página fora do intervalo responde 422 |
| PATCH `/transactions/{transactionId}/review` | `review`, categoria/descrição e conciliação opcionais | Atualiza campos pessoais da transação. Se vier categoria, grava/atualiza a regra do estabelecimento para as próximas importações. Não altera nada no banco externo |

### Histórico e resumos — [OpenFinanceEndpoints.History.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs)

| Método e sufixo | Entrada | Ação e resultado |
| --- | --- | --- |
| GET `/history/filter-options` | Pessoa autenticada | Instituições, contas e categorias que já têm movimentações (o filtro nunca leva a lista vazia por opção inexistente) |
| GET `/history/transactions` | `page`, `startDate`, `endDate`, `institutionId`, `accountId`, `direction` (`inflow`/`outflow`), `review`, `category`, `search` | Página de 25 itens, padrão últimos 30 dias, número da conta mascarado (`•••• 1234`) |
| GET `/history/category-summary` | `startDate`, `endDate`, `accountId` ou `source` (`accounts`/`cards`/`all`), `currency` | Soma das saídas por categoria com percentual; ignora descartadas e movimentações internas |
| GET `/history/monthly-summary` | `months` (1–24, padrão 6), `accountId` ou `source`, `currency` | Entradas, saídas e resultado por mês; meses sem dados aparecem zerados |

Nos resumos, sem `moeda` a API escolhe BRL (ou a primeira disponível); uma moeda pedida que não aparece nas movimentações retorna `404`.

**Sentido e valor (spec 019).** Entrada e saída vêm do `ValorEfetivo`, não do sinal do valor: o Pluggy manda `DEBIT` para dinheiro saindo e `CREDIT` para entrando, mas no cartão o sinal é invertido (compra positiva). O histórico devolve os dois: `valor` (como o banco enviou) e `valorEfetivo` (negativo = saiu da pessoa), além de `movimentacaoInterna`.

### Conciliação — [OpenFinanceEndpoints.Reconciliation.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.Reconciliation.cs)

| Método e sufixo | Entrada | Ação e resultado |
| --- | --- | --- |
| POST `/history/reconciliation` | Pessoa autenticada | Refaz a conciliação sobre todas as transações, inclusive as já pareadas (também roda após cada sincronização); retorna `pairs` (novos) e `undone` |
| DELETE `/transactions/{transactionId}/internal-movement` | Guid da transação | Desfaz de vez: o par (as duas pontas) ou a marcação de investimento volta aos totais e não é refeita. `204`, ou `404` se não for movimentação interna |

Uma movimentação interna é dinheiro que saiu de uma conta da pessoa e entrou em outra dela: transferência entre contas (`BANK` → `BANK`) ou pagamento de fatura (`BANK` → `CREDIT`). O par exige mesmo valor, mesma moeda, sentidos opostos e até 3 dias de diferença; empate entre candidatos deixa sem par. Aplicação e resgate de investimento (caixinha, RDB, CDB, poupança...) numa conta bancária também são movimentação interna, reconhecidas pela descrição, sem par. O histórico informa `internalMovementType`: `between_accounts`, `investment` ou `null`. Regras, evidência dos dados e limitações em [specs/019](../specs/019-conciliacao-movimentacoes-internas/spec.md).

### Categorias e regras — [OpenFinanceEndpoints.Categories.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.Categories.cs)

| Método e sufixo | Entrada | Ação e resultado |
| --- | --- | --- |
| POST `/history/categories/suggest` | Pessoa autenticada | Aplica o [classificador](../src/Finance.Api/Assistant/CategoryClassifier.cs) às transações sem categoria; retorna `classified` e `withoutSuggestion` |
| POST `/history/merchants/enrich` | Pessoa autenticada | Procura CNPJ válido nas descrições e consulta a BrasilAPI (com cache em `CnpjCompanies`); retorna `enriched` e `analyzed` |
| GET `/history/category-rules` | Pessoa autenticada | Lista as regras aprendidas (`merchant` → `category`) |
| POST `/history/category-rules/reapply` | Pessoa autenticada | Aplica as regras às transações ainda sem categoria; retorna `applied` |
| DELETE `/history/category-rules/{id}` | Guid da regra | Remove uma regra da própria pessoa; regra inexistente (ou de outra pessoa) responde 404 `not_found` no formato padrão de problema |

Uma categoria escolhida pela pessoa nunca é sobrescrita por sugestão automática: `TransacaoOpenFinance.SugerirCategoria` só preenche quando o campo está vazio. A "chave do estabelecimento" é só a parte em letras da descrição, em maiúsculas — `LOJA DO ZE 0001` e `Loja do Ze 0002` caem na mesma regra. Chaves com menos de 3 letras não viram regra.

### Isolamento entre pessoas

O isolamento tem duas camadas. Primeiro, o [AssistantDbContext](../src/Finance.Infrastructure/Assistant/AssistantDbContext.cs) tem filtro global (`HasQueryFilter`) por pessoa em todas as entidades pessoais: mesmo uma consulta sem `PessoaId` no `Where` só enxerga dados de quem está logado.

Segundo, o filtro [OpenFinanceOwnershipFilter](../src/Finance.Api/Assistant/OpenFinanceOwnershipFilter.cs) verifica as rotas com IDs. Ele encontra a conexão pela cadeia de relacionamentos locais, busca o item externo e aplica [OpenFinanceOwnership](../src/Finance.Infrastructure/Assistant/OpenFinanceOwnership.cs). Um ID alheio não é suficiente para ler seus dados.

Vínculo não comprovado resulta em `403`; recurso fora do escopo local resulta em `404`; indisponibilidade na verificação resulta em `503`. Nenhum desses casos deve cadastrar a conexão nem gravar parte da importação de transações daquela conta.

### Sequência de uma atualização

```mermaid
sequenceDiagram
    participant Tela as DashboardActivity
    participant Sync as DashboardSyncService
    participant API as OpenFinanceEndpoints
    participant Regra as OpenFinanceOwnership
    participant Pluggy as PluggyClient
    participant SQL as AssistantDbContext (PostgreSQL)
    Tela->>Sync: SynchronizeAsync()
    Sync->>API: GET saved-connections
    API->>SQL: Consultar conexões da pessoa
    API->>Pluggy: GetItemAsync(itemId)
    API->>Regra: PertenceAPessoa(item)
    API-->>Sync: Conexões autorizadas
    loop Cada conexão
        Sync->>API: POST accounts/sync
        API->>Pluggy: ListAccountsAsync(itemId)
        API->>SQL: Salvar contas válidas
        Sync->>API: GET contas
        loop Cada conta
            Sync->>API: POST transactions/sync
            loop Enquanto houver cursor
                API->>Pluggy: ListTransactionsAsync(accountId, cursor)
            end
            API->>SQL: SaveChangesAsync após leitura completa
            API-->>Sync: Importadas ou erro
        end
    end
    Sync-->>Tela: Resultado por fonte
    Tela->>API: Consultar dados para apresentar
```

O diagrama resume o fluxo: verificações de propriedade também ocorrem nas rotas de conta/transação, embora não estejam repetidas em todas as setas. Em uma falha, a tela deve distinguir atualização parcial de concluída.

## Perfil, identidade e captura

Prefixo geral `/api/assistant`.

| Rota | Arquivo e responsabilidade |
| --- | --- |
| GET/PUT `/profile` | [ProfileEndpoints](../src/Finance.Api/Assistant/ProfileEndpoints.cs): ler/criar/alterar nome do próprio perfil |
| `/auth/...` | [IdentityEndpoints](../src/Finance.Api/Assistant/IdentityEndpoints.cs): usa `MapIdentityApi`, do ASP.NET Core, para cadastro, login, refresh, confirmação e recuperação; os handlers do framework não ficam neste repositório |
| POST `/auth/logout` | Handler próprio que altera o security stamp para invalidar sessões |
| GET `/sources` | [SourceEndpoints](../src/Finance.Api/Assistant/SourceEndpoints.cs): catálogo de origens de captura |
| PUT `/installations/{id}` | Configura autorização daquela instalação da pessoa |
| POST `/notifications` | [NotificationEndpoints](../src/Finance.Api/Assistant/NotificationEndpoints.cs): importa envelope capturado |
| GET `/pending-reviews` | [ReviewEndpoints](../src/Finance.Api/Assistant/ReviewEndpoints.cs): lista observações que aguardam revisão |
| GET `/pending-reviews/{id}` | Detalhe e versão da observação |
| POST `/pending-reviews/{id}/confirmation` | Confirma dados e cria movimentação pessoal, com controle de versão |
| DELETE `/pending-reviews/{id}` | Descarta a pendência com controle de versão |
| GET `/transactions/{id}` | Consulta movimentação confirmada |
| PUT `/transactions/{id}` | Corrige movimentação confirmada, exigindo versão |
| DELETE `/transactions/{id}` | Exclui movimentação e ajusta a observação, exigindo versão |

Chamadas usadas pelas telas de acesso incluem POST `/auth/register`, `/auth/login?useCookies=false`, `/auth/refresh`, `/auth/resendConfirmationEmail`, `/auth/forgotPassword` e `/auth/resetPassword`. GET `/auth/confirmEmail` é acessado pelo link recebido no email. A API usa tokens bearer; o filtro de login rejeita a opção de autenticação por cookies.

## Laboratório histórico

Disponível somente com `ModoAplicacao=Laboratorio`.

| Rota | Comportamento |
| --- | --- |
| GET `/` | Página HTML de estudo em `wwwroot` |
| POST `/api/accounts` | Cria conta fictícia com saldo inicial zero (corpo `{ "holder": "..." }`) |
| GET `/api/accounts?search=&page=&verifyId=` | Lista/busca contas fictícias |
| GET `/api/accounts/{id}` | Consulta uma conta |
| POST `/api/accounts/{id}/deposits` | Aumenta saldo fictício após validar (corpo `{ "amount": "100.00" }`) |
| POST `/api/accounts/{id}/withdrawals` | Reduz saldo fictício após validar saldo disponível |
| GET `/api/accounts/{id}/statement?position=&before=` | Consulta movimentos confirmados do exercício |

Erros seguem o mesmo padrão do assistente: código em inglês na extensão `code` (`insufficient_balance`, `invalid_amount`, `account_not_found`...) e `title`/`detail` em português.

Essas rotas não são a interface para importar extratos bancários reais. O banco pessoal e o banco do laboratório são separados.
