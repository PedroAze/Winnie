# Contrato HTTP: Open Finance pelo Meu Pluggy

Todas as rotas exigem autenticação do Assistente e isolamento pela pessoa atual. Nenhuma
rota retorna `client_secret`, API Key, payload bruto ou credenciais bancárias.

## GET `/api/assistente/open-finance/conexoes`

Retorna conexões autorizadas da pessoa.

Resposta `200`:

```json
{
  "total": 3,
  "conexoes": [
    {
      "id": "local-id",
      "instituicao": "Nubank",
      "estado": "UPDATED",
      "ultimaAtualizacao": "2026-10-06T12:00:00Z",
      "origem": "MeuPluggy"
    }
  ]
}
```

Sem conexões: `200` com `total: 0`. Falha do provedor: `503` com `pluggy_indisponivel`.

## POST `/api/assistente/open-finance/conexoes`

Registra o Item retornado pelo Pluggy depois da autorização no widget.

```json
{
  "itemId": "item-id-retornado-pela-pluggy"
}
```

O `itemId` é associado à pessoa autenticada e a repetição da mesma requisição é
idempotente. A API não aceita o `itemId` de outra pessoa como vínculo.

## GET `/api/assistente/open-finance/conexoes-salvas`

Lista os Items que já foram registrados pela pessoa autenticada no banco do Winnie.

## POST `/api/assistente/open-finance/contas/{contaId}/transacoes/sincronizar`

Consulta as transações da conta na Pluggy usando paginação por cursor e salva os
registros somente para leitura. A operação é idempotente por `TransactionId` dentro
da conta e limita a uma quantidade segura de páginas por requisição.

## GET `/api/assistente/open-finance/contas/{contaId}/transacoes`

Lista as transações Open Finance já persistidas para a conta da pessoa autenticada,
incluindo identificador externo, data, valor, moeda, estado e tipo.

Aceita os filtros opcionais `estado` e `revisao`.

## PATCH `/api/assistente/open-finance/transacoes/{transacaoId}/revisao`

Atualiza somente os campos pessoais de revisão, sem alterar os dados recebidos da
Pluggy:

```json
{
  "revisao": "confirmada",
  "categoria": "alimentacao",
  "descricaoPessoal": "Almoço",
  "requerConciliacao": false
}
```

Os estados de revisão aceitos são `pendente`, `confirmada`, `descartada` e
`requer_conciliacao`. Quando `requerConciliacao` for informado, a decisão da pessoa
será preservada nas sincronizações seguintes.

## POST `/api/assistente/open-finance/sincronizacoes`

Solicita sincronização somente de leitura:

```json
{
  "conexaoId": "local-id",
  "desde": "2026-01-01",
  "ate": "2026-10-06"
}
```

Resposta `202` contém `sincronizacaoId` e estado `iniciada`. O resultado final informa
`sucesso`, `parcial`, `falha` ou `autorizacao_expirada`, sem apagar o último sucesso.

## GET `/api/assistente/open-finance/sincronizacoes/{id}`

Consulta estado e contadores de uma sincronização da pessoa atual.

## GET `/api/assistente/open-finance/transacoes`

Lista candidatos importados com filtros de conexão, conta, período, estado e revisão.
Cada item identifica a origem Open Finance e não é automaticamente um total confirmado.

## Erros

| Status | Código | Uso |
|---|---|---|
| 401 | não_autenticado | Sessão inválida |
| 404 | não_encontrado | Recurso de outra pessoa ou inexistente |
| 409 | estado_desatualizado | Conflito de sincronização |
| 422 | dados_invalidos | Período ou valor externo inválido |
| 503 | pluggy_indisponivel | Provedor indisponível ou autorização expirada |

## Ajuste de propriedade e sincronização — 10/10/2026

Todos os endpoints Open Finance exigem pessoa autenticada. `GET /conexoes` retorna total apenas dos itens autorizados. `POST /conexoes` devolve 403 (`conexao_nao_autorizada`) para propriedade não comprovada e 503 (`pluggy_indisponivel`) quando a consulta externa falha; não cadastra por fallback de instituição/estado informados pelo cliente.

Rotas com `conexaoId`, `contaId` ou `transacaoId` revalidam o vínculo externo; 404 para recurso fora do escopo local, 403 para vínculo externo incompatível, 503 para indisponibilidade. Conexões salvas sem autorização não aparecem na lista.

Sucesso de `POST /contas/{contaId}/transacoes/sincronizar` agora retorna `{ "importadas": 25, "proximaPagina": null, "completa": true }` (quantidade ilustrativa). Nunca retorna sucesso devido apenas ao corte de páginas. Não há parâmetro para continuar um sucesso truncado: falha na leitura impede a gravação daquela tentativa. O cliente deve tratar cursor não vazio de uma versão anterior como incompletude.
