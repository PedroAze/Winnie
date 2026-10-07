# Modelo de dados: Open Finance pelo Meu Pluggy

## Conexão Open Finance

Representa um Item/ autorização do Meu Pluggy vinculado a uma pessoa.

| Campo | Regra |
|---|---|
| Id | Identificador local não vazio |
| PessoaId | Obrigatório; isolamento por pessoa |
| Provedor | `pluggy` |
| ItemId | Obrigatório; único por pessoa |
| Instituição | Nome/código do fornecedor |
| Estado | Estado externo preservado |
| Última atualização externa | Opcional |
| Última sincronização | Horários e último resultado |

## Conta externa

Conta corrente, poupança ou cartão retornado para uma conexão.

| Campo | Regra |
|---|---|
| ConexãoId/PessoaId | Obrigatórios e pertencentes à mesma pessoa |
| AccountId | Obrigatório; único no contexto da conexão |
| Tipo/nome mascarado | Preservar fornecedor sem segredo desnecessário |
| Moeda/saldo | Validar; ausência de saldo não significa zero |
| AtualizadoEm | Origem preservada |

## Transação externa

Movimentação de consulta fornecida por uma conta.

| Campo | Regra |
|---|---|
| ConexãoId/ContaId/PessoaId | Relações obrigatórias e isoladas |
| TransactionId | Obrigatório; único no contexto da conexão |
| Valor/moeda | `decimal`, precisão validada |
| Data/descrição original | Preservadas separadamente |
| Estado | pendente, efetivada, estornada, removida ou desconhecida |
| Tipo | compra, transferência, pagamento ou desconhecido |
| Campos pessoais | Categoria, descrição e revisão não são sobrescritas |

## Sincronização

Registra cada tentativa de consulta.

| Campo | Regra |
|---|---|
| ConexãoId/PessoaId | Obrigatórios |
| Início/fim/período/cursor | Preservar parâmetros |
| Resultado | sucesso, parcial, falha ou autorização_expirada |
| Erro seguro | Sem segredo ou payload bancário bruto |
| Contagens | Importadas, atualizadas e rejeitadas |

## Transições

- Conexão: `disponível -> sincronizando -> atualizada`.
- Conexão: `disponível -> autorização_expirada`; dados anteriores permanecem.
- Sincronização: `iniciada -> sucesso`, `parcial` ou `falha`.
- Transação: `candidato -> confirmado`, `descartado` ou `requer_conciliacao`.
