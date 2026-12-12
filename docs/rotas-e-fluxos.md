# Rotas e fluxos do Winnie

Complemento do [guia explicado](entenda-o-winnie.md). Atualizado em 05/12/2026.

Uma rota é a combinação de método HTTP e caminho. `GET` lê; `POST` inicia/cria uma operação; `PUT` atualiza a representação prevista; `PATCH` altera parte dos dados; `DELETE` remove/descarta conforme o contrato.

Fora dos grupos abaixo existe GET `/health`, anônimo, que responde `{ "status": "ok" }` sem dados pessoais. Ele é usado para conferir se a API subiu (localmente e no container de publicação).

## Open Finance

Prefixo: `/api/assistente/open-finance`. Todas as rotas exigem login. O registro do grupo fica em [OpenFinanceEndpoints.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.cs), e cada assunto tem seu arquivo parcial. Cada rota aponta para um método com nome (por exemplo `RegistrarConexaoAsync`), não para uma lambda anônima, então dá para colocar breakpoint direto no método.

### Conexões — [OpenFinanceEndpoints.Connections.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.Connections.cs)

| Método e sufixo | Entrada | Ação e resultado |
| --- | --- | --- |
| POST `/connect-token` | Pessoa autenticada | Solicita token temporário com `clientUserId` igual ao ID da pessoa; retorna `accessToken` para o widget |
| GET `/conexoes` | Pessoa autenticada | Consulta itens no provedor e retorna somente os da pessoa, com `total` filtrado |
| POST `/conexoes` | `itemId`, instituição/estado opcionais | Busca item no provedor, comprova dono, cria/atualiza conexão local; não confia nos campos opcionais para autorizar |
| GET `/conexoes-salvas` | Pessoa autenticada | Revalida cada conexão salva no provedor, atualiza instituição/estado e retorna só as autorizadas |
| GET `/conexoes-locais` | Pessoa autenticada | Lista conexões gravadas sem consultar o provedor (resposta rápida para o app) |
| DELETE `/conexoes/{conexaoId}` | Guid local da conexão | Apaga conexão, contas e transações importadas numa única transação de banco |

### Contas, transações e revisão — [OpenFinanceEndpoints.Sync.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.Sync.cs)

| Método e sufixo | Entrada | Ação e resultado |
| --- | --- | --- |
| POST `/conexoes/{conexaoId}/contas/sincronizar` | Guid local da conexão | Busca contas do item, atualiza/adiciona e salva; retorna a quantidade informada pelo provedor |
| GET `/conexoes/{conexaoId}/contas` | Guid local da conexão | Envelope `total`/`contas`, com tipo, saldo opcional, moeda e data de atualização |
| POST `/contas/{contaId}/transacoes/sincronizar` | Guid local da conta | Percorre todas as páginas, atualiza/adiciona transações e sugere categoria (regra aprendida da pessoa → classificador por palavra-chave); salva só após a leitura completa e, em seguida, roda a conciliação de movimentações internas. Retorna `importadas`, `conciliadas` (pares novos), `paresDesfeitos` (pares automáticos antigos que deixaram de valer), `proximaPagina: null`, `completa: true` |
| GET `/contas/{contaId}/transacoes` | Guid, `pagina` (padrão 1, até 10000), `estado`/`revisao` opcionais | Página de 50 transações, da mais recente para a mais antiga (o Id desempata datas iguais). Retorna `total`, `pagina`, `itensPorPagina`, `temPaginaAnterior` e `temProximaPagina`; página fora do intervalo responde 422 |
| PATCH `/transacoes/{transacaoId}/revisao` | `revisao`, categoria/descrição e conciliação opcionais | Atualiza campos pessoais da transação. Se vier categoria, grava/atualiza a regra do estabelecimento para as próximas importações. Não altera nada no banco externo |

### Histórico e resumos — [OpenFinanceEndpoints.History.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.History.cs)

| Método e sufixo | Entrada | Ação e resultado |
| --- | --- | --- |
| GET `/historico/opcoes-filtro` | Pessoa autenticada | Instituições, contas e categorias que já têm movimentações (o filtro nunca leva a lista vazia por opção inexistente) |
| GET `/historico/transacoes` | `pagina`, `dataInicial`, `dataFinal`, `instituicaoId`, `contaId`, `sentido`, `revisao`, `categoria`, `busca` | Página de 25 itens, padrão últimos 30 dias, número da conta mascarado (`•••• 1234`) |
| GET `/historico/resumo-categorias` | `dataInicial`, `dataFinal`, `contaId` ou `fonte` (`contas`/`cartoes`/`todas`), `moeda` | Soma das saídas por categoria com percentual; ignora descartadas e movimentações internas |
| GET `/historico/resumo-mensal` | `meses` (1–24, padrão 6), `contaId` ou `fonte`, `moeda` | Entradas, saídas e resultado por mês; meses sem dados aparecem zerados |

Nos resumos, sem `moeda` a API escolhe BRL (ou a primeira disponível); uma moeda pedida que não aparece nas movimentações retorna `404`.

**Sentido e valor (spec 019).** Entrada e saída vêm do `ValorEfetivo`, não do sinal do valor: o Pluggy manda `DEBIT` para dinheiro saindo e `CREDIT` para entrando, mas no cartão o sinal é invertido (compra positiva). O histórico devolve os dois: `valor` (como o banco enviou) e `valorEfetivo` (negativo = saiu da pessoa), além de `movimentacaoInterna`.

### Conciliação — [OpenFinanceEndpoints.Reconciliation.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.Reconciliation.cs)

| Método e sufixo | Entrada | Ação e resultado |
| --- | --- | --- |
| POST `/historico/conciliacao` | Pessoa autenticada | Refaz a conciliação sobre todas as transações, inclusive as já pareadas (também roda após cada sincronização); retorna `pares` (novos) e `desfeitos` |
| DELETE `/transacoes/{transacaoId}/movimentacao-interna` | Guid da transação | Desfaz de vez: o par (as duas pontas) ou a marcação de investimento volta aos totais e não é refeita. `204`, ou `404` se não for movimentação interna |

Uma movimentação interna é dinheiro que saiu de uma conta da pessoa e entrou em outra dela: transferência entre contas (`BANK` → `BANK`) ou pagamento de fatura (`BANK` → `CREDIT`). O par exige mesmo valor, mesma moeda, sentidos opostos e até 3 dias de diferença; empate entre candidatos deixa sem par. Aplicação e resgate de investimento (caixinha, RDB, CDB, poupança...) numa conta bancária também são movimentação interna, reconhecidas pela descrição, sem par. O histórico informa `tipoMovimentacaoInterna`: `entre_contas`, `investimento` ou `null`. Regras, evidência dos dados e limitações em [specs/019](../specs/019-conciliacao-movimentacoes-internas/spec.md).

### Categorias e regras — [OpenFinanceEndpoints.Categories.cs](../src/Finance.Api/Assistant/OpenFinanceEndpoints.Categories.cs)

| Método e sufixo | Entrada | Ação e resultado |
| --- | --- | --- |
| POST `/historico/categorias/sugerir` | Pessoa autenticada | Aplica o [classificador](../src/Finance.Api/Assistant/CategoryClassifier.cs) às transações sem categoria; retorna `classificadas` e `semSugestao` |
| POST `/historico/estabelecimentos/enriquecer` | Pessoa autenticada | Procura CNPJ válido nas descrições e consulta a BrasilAPI (com cache em `CnpjCompanies`); retorna `enriquecidos` e `analisados` |
| GET `/historico/regras-categoria` | Pessoa autenticada | Lista as regras aprendidas (`estabelecimento` → `categoria`) |
| POST `/historico/regras-categoria/reaplicar` | Pessoa autenticada | Aplica as regras às transações ainda sem categoria; retorna `aplicadas` |
| DELETE `/historico/regras-categoria/{id}` | Guid da regra | Remove uma regra da própria pessoa; regra inexistente (ou de outra pessoa) responde 404 `nao_encontrado` no formato padrão de problema |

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
    Sync->>API: GET conexoes-salvas
    API->>SQL: Consultar conexões da pessoa
    API->>Pluggy: GetItemAsync(itemId)
    API->>Regra: PertenceAPessoa(item)
    API-->>Sync: Conexões autorizadas
    loop Cada conexão
        Sync->>API: POST contas/sincronizar
        API->>Pluggy: ListAccountsAsync(itemId)
        API->>SQL: Salvar contas válidas
        Sync->>API: GET contas
        loop Cada conta
            Sync->>API: POST transacoes/sincronizar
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

Prefixo geral `/api/assistente`.

| Rota | Arquivo e responsabilidade |
| --- | --- |
| GET/PUT `/perfil` | [ProfileEndpoints](../src/Finance.Api/Assistant/ProfileEndpoints.cs): ler/criar/alterar nome do próprio perfil |
| `/auth/...` | [IdentityEndpoints](../src/Finance.Api/Assistant/IdentityEndpoints.cs): usa `MapIdentityApi`, do ASP.NET Core, para cadastro, login, refresh, confirmação e recuperação; os handlers do framework não ficam neste repositório |
| POST `/auth/logout` | Handler próprio que altera o security stamp para invalidar sessões |
| GET `/origens` | [SourceEndpoints](../src/Finance.Api/Assistant/SourceEndpoints.cs): catálogo de origens de captura |
| PUT `/instalacoes/{id}` | Configura autorização daquela instalação da pessoa |
| POST `/observacoes` | [NotificationEndpoints](../src/Finance.Api/Assistant/NotificationEndpoints.cs): importa envelope capturado |
| GET `/pendencias` | [ReviewEndpoints](../src/Finance.Api/Assistant/ReviewEndpoints.cs): lista observações que aguardam revisão |
| GET `/pendencias/{id}` | Detalhe e versão da observação |
| POST `/pendencias/{id}/confirmacao` | Confirma dados e cria movimentação pessoal, com controle de versão |
| DELETE `/pendencias/{id}` | Descarta a pendência com controle de versão |
| GET `/movimentacoes/{id}` | Consulta movimentação confirmada |
| PUT `/movimentacoes/{id}` | Corrige movimentação confirmada, exigindo versão |
| DELETE `/movimentacoes/{id}` | Exclui movimentação e ajusta a observação, exigindo versão |

Chamadas usadas pelas telas de acesso incluem POST `/auth/register`, `/auth/login?useCookies=false`, `/auth/refresh`, `/auth/resendConfirmationEmail`, `/auth/forgotPassword` e `/auth/resetPassword`. GET `/auth/confirmEmail` é acessado pelo link recebido no email. A API usa tokens bearer; o filtro de login rejeita a opção de autenticação por cookies.

## Laboratório histórico

Disponível somente com `ModoAplicacao=Laboratorio`.

| Rota | Comportamento |
| --- | --- |
| GET `/` | Página HTML de estudo em `wwwroot` |
| POST `/api/contas` | Cria conta fictícia com saldo inicial zero |
| GET `/api/contas` | Lista/busca contas fictícias |
| GET `/api/contas/{id}` | Consulta uma conta |
| POST `/api/contas/{id}/depositos` | Aumenta saldo fictício após validar |
| POST `/api/contas/{id}/saques` | Reduz saldo fictício após validar saldo disponível |
| GET `/api/contas/{id}/extrato` | Consulta movimentos confirmados do exercício |

Essas rotas não são a interface para importar extratos bancários reais. O banco pessoal e o banco do laboratório são separados.
