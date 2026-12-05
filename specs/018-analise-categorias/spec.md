# Especificação: análise de despesas por categoria

**Funcionalidade**: 018-analise-categorias  
**Criada em**: 24/10/2026  
**Status**: pronta para planejamento

## Objetivo

Permitir que a pessoa identifique para onde seu dinheiro está indo por categoria em um período escolhido, usando somente transações importadas que ela pode revisar e sem apresentar a análise como saldo bancário.

## Histórias de usuário

### US1 — Ver as categorias que mais representam despesas (P1)

Como pessoa autenticada, quero visualizar minhas despesas agrupadas por categoria para identificar rapidamente os principais destinos do dinheiro no período.

**Cenários de aceite**:

1. Dado que há despesas categorizadas no período, quando a pessoa abre a análise, então vê cada categoria, seu valor e sua participação nas despesas consideradas.
2. Dado que uma despesa ainda não tem categoria, quando a análise é exibida, então ela aparece em “Sem categoria” e não desaparece do total.
3. Dado que não há despesas no período, quando a pessoa consulta a análise, então vê um estado vazio claro, sem gráfico ou conclusão enganosa.

### US2 — Escolher o recorte correto (P1)

Como pessoa que possui contas e cartões, quero escolher o período e a fonte da análise para não interpretar gastos de cartão como fluxo de caixa da conta.

**Cenários de aceite**:

1. Dado que a pessoa escolhe somente contas, quando consulta a análise, então não vê transações de cartões.
2. Dado que a pessoa escolhe cartões, quando consulta a análise, então vê somente despesas dos cartões.
3. Dado que a pessoa escolhe uma conta ou cartão específico, quando consulta a análise, então nenhum lançamento de outra fonte aparece.

### US3 — Entender os limites da análise (P2)

Como pessoa que usa dados importados, quero receber explicação sobre o recorte e transferências internas para não tomar os totais como saldo oficial ou gasto definitivo.

**Cenários de aceite**:

1. Dado que a análise contém dados, quando a pessoa a observa, então vê que são transações importadas e que não representam saldo oficial.
2. Dado que um lançamento é marcado como transferência interna ou excluído da análise financeira, quando a análise é consultada, então ele não altera o total de despesas por categoria.

## Casos-limite

- Há despesas sem categoria, de valor zero ou sem moeda compatível.
- A pessoa altera uma categoria enquanto uma análise anterior está na tela.
- O período não contém dados.
- Dados de outra pessoa nunca aparecem no recorte.

## Requisitos funcionais

- **FR-001**: O sistema deve agrupar despesas pessoais por categoria e apresentar valor e participação no total do recorte.
- **FR-002**: O recorte deve permitir período, contas, cartões ou fonte específica, sem misturar fontes não escolhidas.
- **FR-003**: Despesas sem categoria devem ser contadas em uma categoria explícita.
- **FR-004**: Transferências internas e lançamentos excluídos do fluxo não devem entrar no total analisado.
- **FR-005**: A análise deve ser somente leitura e respeitar o isolamento entre pessoas.
- **FR-006**: A interface deve explicar que os dados são importados e não correspondem a saldo oficial.

## Resultados mensuráveis

- **SC-001**: Com dados categorizados, a pessoa identifica as três maiores categorias em até 15 segundos.
- **SC-002**: Em massa de teste conhecida, 100% dos valores e percentuais correspondem às despesas incluídas no recorte.
- **SC-003**: Em testes com duas pessoas e fontes diferentes, 100% das consultas exibem somente os dados do recorte autenticado.

## Premissas

- Categorias já existentes serão reaproveitadas; a funcionalidade não cria orçamento nem movimenta dinheiro.
- A moeda do recorte será apresentada separadamente quando necessário, sem somar moedas distintas.
- Esta análise precede recomendações por IA.
