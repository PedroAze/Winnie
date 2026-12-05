# Contrato de dados para o Dashboard

O dashboard reutiliza os endpoints autenticados existentes sob
`/api/assistente/open-finance`.

## Fontes

| Recurso | Método | Uso |
|---|---|---|
| `open-finance/conexoes-salvas` | GET | Instituição, estado e última atualização |
| `open-finance/conexoes/{conexaoId}/contas` | GET | Contas, cartões, saldo, moeda e atualização |
| `open-finance/contas/{contaId}/transacoes` | GET | Evolução, pendências e transações recentes |
| `pendencias?pagina={n}` | GET | Pendências de notificações existentes |
| `perfil` | GET | Nome e identificação da pessoa |

## Ações

| Ação | Método | Resultado esperado |
|---|---|---|
| Sincronizar contas | POST `open-finance/conexoes/{id}/contas/sincronizar` | Contagem importada; dados anteriores preservados |
| Sincronizar transações | POST `open-finance/contas/{id}/transacoes/sincronizar` | Contagem nova e cursor opcional |
| Conectar banco | POST `open-finance/connect-token` e fluxo existente | Connect Token temporário, nunca API Key |

## Regras de apresentação

- `saldo` e `valor` devem permanecer associados a `moeda`.
- Falha `503` deve virar estado compreensível, não saldo zero.
- `estado`, `revisao`, `atualizadaEm` e origem devem permanecer distinguíveis.
- Identificadores externos e números de conta devem ser mascarados.
- O dashboard não deve enviar operações financeiras de escrita ao provedor.

## Compatibilidade da sincronização — 10/10/2026

Sucesso completo de transações retorna `importadas`, `proximaPagina: null`, `completa: true`. Enquanto houver compatibilidade com backend anterior, `proximaPagina` não vazio indica resultado incompleto e deve ser contado como falha, mesmo com HTTP 200. Quantidade já importada de contas anteriores deve permanecer no resultado da fonte. Ver `Finance.Mobile.Core/Apresentacao/DashboardSyncService.cs`.
