# Modelo de dados: Histórico financeiro filtrável

## Entidades existentes reutilizadas

### Transação Open Finance

| Campo | Papel no histórico | Regra |
|---|---|---|
| `Id` | Desempate estável e identificação interna | Não é alterado pela consulta. |
| `PessoaId` | Isolamento da consulta | Deve ser igual à pessoa autenticada. |
| `ContaId` | Liga a movimentação ao produto de origem | Deve apontar para uma conta da mesma pessoa. |
| `Data` | Período e ordenação | Intervalo fechado; ordenação decrescente. |
| `Descricao` | Busca e exibição | Usada junto com a descrição pessoal quando houver. |
| `DescricaoPessoal` | Busca e exibição opcional | Nula não impede a exibição. |
| `Valor` | Exibição e filtro de sentido | `decimal`; positivo é entrada, negativo é saída; zero não entra em filtro de sentido. |
| `Moeda` | Contexto monetário | Sempre exibida com o valor. |
| `Revisao` | Filtro e contexto | Valores existentes: pendente, confirmada, descartada ou requer_conciliacao. |
| `CategoriaPessoal` | Filtro e contexto opcional | Nula representa “sem categoria”. |
| `Estado` e `Tipo` | Contexto do dado importado | Informativos; não determinam o sentido. |

### Conta e conexão Open Finance

| Entidade | Papel no histórico | Regra |
|---|---|---|
| `ContaOpenFinance` | Nome, tipo e máscara do produto de origem | Deve pertencer à mesma pessoa da transação. |
| `ConexaoOpenFinance` | Instituição conectada | Deve estar ligada à conta e à mesma pessoa. |

## Consulta de histórico

É uma representação de leitura; não será persistida.

| Campo | Regra de validação | Padrão |
|---|---|---|
| `pagina` | inteiro maior ou igual a 1 | 1 |
| `itensPorPagina` | fixo em 25 nesta versão | 25 |
| `dataInicial` | data válida e menor ou igual à data final | 30 dias antes da consulta |
| `dataFinal` | data válida e maior ou igual à data inicial | data da consulta |
| `instituicaoId` | deve pertencer à pessoa | sem filtro |
| `contaId` | deve pertencer à pessoa; se instituição existir, deve ser dela | sem filtro |
| `sentido` | `entrada` ou `saida` | sem filtro |
| `revisao` | um dos quatro valores conhecidos | sem filtro |
| `categoria` | texto existente da categoria pessoal; comparação sem diferenciar maiúsculas | sem filtro |
| `busca` | texto aparado; vazio equivale a sem filtro | sem filtro |

## Resultado paginado

| Campo | Significado |
|---|---|
| `total` | Quantidade de itens que satisfazem o recorte completo. |
| `pagina` | Página retornada. |
| `itensPorPagina` | Quantidade máxima de itens por página. |
| `temPaginaAnterior` / `temProximaPagina` | Navegação disponível para o mesmo recorte. |
| `filtrosAplicados` | Recorte efetivamente usado, incluindo o período padrão. |
| `transacoes` | Itens de leitura com dados da transação, produto e instituição. |

## Opções de filtro

É uma representação de leitura derivada das mesmas movimentações da pessoa. Ela contém somente instituições conectadas, contas/cartões e categorias pessoais que podem produzir resultados no histórico. Revisão e sentido usam conjuntos fixos definidos pelo contrato.

## Transições de estado

Esta funcionalidade não tem transições de estado. Todos os caminhos são de leitura; filtros, busca e mudança de página apenas produzem uma nova consulta.
