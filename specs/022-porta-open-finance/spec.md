# Especificação: porta neutra para o provedor de Open Finance

**Funcionalidade**: 022-porta-open-finance
**Criada em**: 19/12/2026
**Status**: em andamento

## Objetivo

Deixar o Pluggy como **uma implementação** de um provedor de Open Finance, e não como algo que a API conhece por nome. Hoje o Domain já é neutro (`OpenFinanceConnection.Provider`, `ProviderItemId`, `ProviderAccountId`), mas o `IPluggyClient` e os tipos `PluggyItem`, `PluggyAccount` e `PluggyTransaction` são usados direto pelos endpoints, pelo filtro de dono e pelo `OpenFinanceService`. Trocar de agregador hoje significaria mexer nesses arquivos todos.

**Motivo agora:** o trial do Pluggy expirou em 13/12/2026 (issue #31) e o projeto pode precisar de outro agregador. A porta vale nos dois casos: se o Pluggy voltar, nada muda para a pessoa; se não voltar, metade da troca já está feita.

## O que muda e o que não muda

É um refactor: **nenhum comportamento muda**. Os mesmos endpoints, o mesmo JSON, as mesmas mensagens, o mesmo banco (sem migration).

| Hoje | Depois |
| --- | --- |
| Endpoints recebem `IPluggyClient` | Recebem `IOpenFinanceProvider` |
| `PluggyItem`, `PluggyAccount`, `PluggyTransaction` fora da pasta `Pluggy` | Tipos do Winnie: `ProviderConnection`, `ProviderAccount`, `ProviderTransaction` |
| `PluggyDependencyException` capturada na Api | `OpenFinanceProviderException` |
| `PluggyTransactionReader` (paginação por cursor) | `ProviderTransactionReader`, sobre a porta |
| `OpenFinanceOwnership` lê `clientUserId` e o mapa `ProprietariosLegados` do Pluggy | O adaptador do Pluggy entrega o dono pronto (`OwnerId`); a regra de dono fica neutra |

## Decisões

**D1 — A porta fala a língua do Winnie, não a do Pluggy.** A alternativa óbvia seria renomear `IPluggyClient` para `IOpenFinanceProvider` e manter os tipos. Não resolve: os tipos continuariam sendo a resposta JSON do Pluggy (`results`, `nextCursor`, `connector.name`), e o próximo provedor teria de imitar esse formato. A porta usa só o que o Winnie consome: conexão (id, instituição, status, atualização, dono), conta e transação.

**D2 — O dono da conexão é resolvido no adaptador.** Hoje `OpenFinanceOwnership` sabe que o Pluggy guarda a pessoa em `clientUserId` e que itens antigos, criados fora do Winnie, têm o dono em `Pluggy:ProprietariosLegados`. Os dois detalhes são do Pluggy. O adaptador passa a preencher `ProviderConnection.OwnerId` (o `clientUserId`, ou o dono legado quando ele falta), e a regra que sobra é neutra: "o dono é um GUID igual ao da pessoa logada". A garantia atual se mantém: um vínculo explícito no provedor nunca é substituído pelo mapa legado, nem quando é inválido.

**D3 — O cliente HTTP do Pluggy continua como está.** `PluggyClient`, `IPluggyClient`, os contratos JSON e os testes deles não mudam; o adaptador `PluggyProvider` fica por cima. Assim o refactor não toca na autenticação nem no tratamento de erros HTTP, que já têm testes.

**D4 — Fora do escopo.**
- Escolher ou integrar outro agregador (a pesquisa de alternativas é separada).
- O widget de conexão nos apps (`PluggyConnectPage`, `ConnectBankPage`). Cada provedor tem o próprio fluxo de consentimento; quando houver um segundo, a API pode devolver o nome do provedor junto com o token para o app escolher a página.
- A regra de sinal das transações (`DEBIT`/`CREDIT`, spec 019) foi medida em dados do Pluggy. Um provedor novo exige medir de novo antes de confiar nos resumos.

## Critérios de aceite

1. Todos os testes atuais passam. Nos testes, muda só o dublê: `PluggyFake` dá lugar a um dublê da porta.
2. Fora de `Finance.Infrastructure/Pluggy`, o único lugar da API que cita o Pluggy é o registro de serviços (`AssistantSetup`). Verificável com busca no código.
3. O adaptador tem testes próprios: mapeamento dos campos, dono pelo `clientUserId`, dono legado, vínculo explícito inválido que não cai no legado, e erro do cliente virando `OpenFinanceProviderException`.
4. O JSON dos endpoints de Open Finance não muda (os testes de contrato da API cobrem).
