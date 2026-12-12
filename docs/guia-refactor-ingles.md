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
   - ~~4a. Código interno da Api em inglês, sem mudar o contrato. O teste `ContratoApiTests` grava em `ContratoApi.txt` os campos de todas as respostas, e esse arquivo não pode mudar.~~
   - **4b. O contrato de uma vez**: rotas, JSON, parâmetros de query, valores gravados (com migration de dados), HMAC do envelope em forma canônica, cliente do Android e testes. `ContratoApi.txt` é regravado de propósito, e o diff dele é a revisão do contrato novo.
   - **4c. Nomes internos do Android** (telas, captura, fila).
5. **Testes de API** e README em inglês

Nenhuma feature nova até o fim. Cada PR passa no CI e é revisado antes do próximo.

## Estado durante a transição

Depois do PR 3, o Domain, o banco e a Infrastructure do assistente estão em inglês (tabelas `OpenFinanceTransactions`, `People`, `CapturedNotifications` etc., migration `TraduzirEsquemaParaIngles`). O que continua em português até o PR 4:

- **Valores gravados** (`pendente`, `confirmada`, `requer_conciliacao`, `saida`, as categorias...). Eles aparecem no JSON e no Android, então mudam junto com o contrato. No Domain eles já têm nome em inglês (`ReviewStates.Pending`, `CapturedNotification.States.Confirmed`).
- **Nomes do JSON e das rotas**. Renomear uma propriedade C# mudava o JSON sem ninguém perceber quando ela era usada num objeto anônimo (`new { perfil.DisplayName }` virava `displayName`). Nesses casos o nome do JSON ficou explícito (`nomeExibicao = perfil.DisplayName`).
- **Tipos que são contrato com o app**: `EnvelopeObservacao` (corpo da importação), `MovimentoDto` e `PendenciaDto` (respostas da revisão) ficaram com as propriedades em português. Atenção no PR 4: o HMAC da importação é calculado sobre o `EnvelopeObservacao` serializado com os nomes C#, então renomear as propriedades muda o HMAC de envelopes já gravados (uma reentrega antiga passaria a dar 409). O PR 4 precisa trocar isso por uma forma canônica explícita.
- **Chaves de configuração** (`Assistente:*`, `Pluggy:ProprietariosLegados`): continuam como estão para não quebrar os segredos já configurados. `PluggyOptions.LegacyItemOwners` lê a chave antiga com `[ConfigurationKeyName]`.
- **Propósito do DataProtection** (`"Finance.Observacao.v1"`): nunca muda, porque faz parte da derivação da chave. Trocar deixaria ilegíveis os textos já protegidos.
- **Nomes que ligam a URL ao código**: no minimal API, o nome do parâmetro do handler é a chave da rota ou da query (`Guid transacaoId` lê `{transacaoId}`; `int? pagina` lê `?pagina=`), e as propriedades de `HistoricoTransacoesQuery` são as chaves da query. Por isso esses nomes continuam em português até o 4b.
- **Identidade do DataProtection na Api**: `SetApplicationName("Finance.Assistente")` e a pasta padrão `FinanceAssistente` do keyring nunca mudam, pelo mesmo motivo do propósito `Finance.Observacao.v1`.

O teste `EsquemaMigradoTests` compara um banco migrado com um criado direto do modelo (colunas, restrições e índices), para provar que as migrations escritas à mão chegam no mesmo esquema.
