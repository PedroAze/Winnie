# Contrato: histórico consolidado de transações

## Recurso

`GET /api/assistente/open-finance/historico/transacoes`

Requer sessão autenticada. É um recurso somente leitura e usa somente registros Open Finance previamente importados da pessoa autenticada.

## Opções de filtro

`GET /api/assistente/open-finance/historico/opcoes-filtro`

Requer sessão autenticada e é somente leitura. Retorna somente instituições, produtos e categorias pessoais que pertencem à pessoa autenticada e possuem movimentações importadas. A resposta tem as coleções `instituicoes`, `contas` e `categorias`; cada instituição e conta contém apenas identificador interno e nome de apresentação seguro.

## Parâmetros de consulta

| Nome | Obrigatório | Exemplo | Regra |
|---|---:|---|---|
| `pagina` | Não | `2` | Inteiro a partir de 1; padrão 1. |
| `dataInicial` | Não | `2026-09-14` | Data inicial inclusiva; padrão 30 dias antes da consulta. |
| `dataFinal` | Não | `2026-10-14` | Data final inclusiva; padrão data da consulta. |
| `instituicaoId` | Não | GUID | Deve identificar uma conexão da própria pessoa. |
| `contaId` | Não | GUID | Deve identificar uma conta/cartão da própria pessoa. |
| `sentido` | Não | `saida` | `entrada` ou `saida`; determinado pelo sinal do valor. |
| `revisao` | Não | `pendente` | `pendente`, `confirmada`, `descartada` ou `requer_conciliacao`. |
| `categoria` | Não | `alimentacao` | Categoria pessoal; comparação sem diferenciar maiúsculas. |
| `busca` | Não | `mercado` | Busca em descrição importada e pessoal; texto vazio é ignorado. |

## Resposta de sucesso

```json
{
  "total": 436,
  "pagina": 1,
  "itensPorPagina": 25,
  "temPaginaAnterior": false,
  "temProximaPagina": true,
  "filtrosAplicados": {
    "dataInicial": "2026-09-14",
    "dataFinal": "2026-10-14",
    "instituicaoId": null,
    "contaId": null,
    "sentido": null,
    "revisao": null,
    "categoria": null,
    "busca": null
  },
  "transacoes": [
    {
      "id": "GUID",
      "data": "2026-10-14T12:00:00+00:00",
      "descricao": "Descrição importada",
      "descricaoPessoal": null,
      "valor": -25.50,
      "moeda": "BRL",
      "sentido": "saida",
      "estado": "POSTED",
      "tipo": "DEBIT",
      "categoria": "alimentacao",
      "revisao": "pendente",
      "requerConciliacao": false,
      "conta": { "id": "GUID", "nome": "Produto de origem", "tipo": "BANK", "numeroMascarado": "•••• 1234" },
      "instituicao": { "id": "GUID", "nome": "Instituição conectada" }
    }
  ]
}
```

Não incluir número completo de conta, segredos do provedor, token, identificador externo da transação ou saldo como parte desse contrato.

## Erros

| Situação | Código | Corpo de problema |
|---|---:|---|
| Sem sessão válida | 401 | `nao_autenticado` |
| Filtro inválido, página inválida ou intervalo invertido | 422 | `dados_invalidos` |
| Instituição ou produto ausente ou fora da posse da pessoa | 404 | `nao_encontrado` |

Uma lista vazia é resposta de sucesso com `total: 0`, página 1 e coleção `transacoes` vazia. Ela não é erro.

## Compatibilidade

O endpoint antigo por conta, `GET open-finance/contas/{contaId}/transacoes`, permanece temporariamente para a navegação existente. A nova tela usa o contrato consolidado e paginado; nenhuma tela deve depender do antigo limite visual de 100 itens.
