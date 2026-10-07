# Data Model: Dashboard Financeiro Mobile

## DashboardSnapshot

Representa a leitura atual exibida na visão geral.

| Campo | Tipo | Regra |
|---|---|---|
| contas | coleção de AccountSummary | Separadas por instituição e moeda |
| cartoes | coleção de AccountSummary | Identificadores parciais |
| totalPorMoeda | coleção de MoneySummary | Nunca soma moedas diferentes |
| pendencias | PendingSummary | Conta e destino para revisão |
| estado | SyncState | carregando, disponível, parcial, indisponível ou vazio |
| atualizadoEm | data/hora opcional | Indica a origem temporal da leitura |

## AccountSummary

Resumo visual de uma conta sincronizada.

- `conexaoId`: identificador da conexão local.
- `contaId`: identificador local da conta.
- `instituicao`: nome exibível.
- `tipo`: conta bancária, cartão ou outro tipo suportado.
- `nome`: nome exibível.
- `numeroMascarado`: somente os últimos dígitos permitidos.
- `saldo`: valor decimal acompanhado de `moeda`.
- `atualizadaEm`: última atualização conhecida.

## PendingSummary

Indica itens que exigem atenção sem duplicar o conteúdo da revisão.

- `total`: quantidade de pendências.
- `rotulo`: texto acessível.
- `destino`: ação que abre a lista correspondente.

## DisplayPreferences

Preferências sem dados financeiros.

- `ocultarValores`: substitui valores por marcadores.
- `tema`: claro, escuro ou automático.
- `ultimaSecao`: destino de navegação opcional.

## SyncState

Estados visíveis para evitar interpretações erradas:

`carregando` -> `disponível`, `parcial`, `indisponível` ou `vazio`.

Uma falha de atualização não remove o último snapshot disponível; o cartão passa a indicar
que está desatualizado ou parcial.

## Relationships

- Uma pessoa possui várias conexões.
- Uma conexão possui várias contas.
- Uma conta possui várias transações.
- O dashboard compõe resumos dessas relações sem alterar as entidades persistidas.
