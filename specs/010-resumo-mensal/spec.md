# Especificação da Funcionalidade: Resumo mensal de entradas e saídas

**Feature Branch**: `010-resumo-mensal`

**Criada em**: 2026-10-16

**Status**: Rascunho

**Origem**: A pessoa já consegue importar e consultar lançamentos, mas ainda não enxerga a evolução mensal de receitas e despesas. Ela precisa identificar rapidamente quanto entrou, quanto saiu e a diferença em cada mês sem confundir registros importados com saldo bancário oficial.

## Cenários de usuário e testes

### História de usuário 1 — Visualizar o resumo mensal (Prioridade: P1)

Como pessoa autenticada, quero ver um gráfico mensal de entradas e saídas para entender a evolução da minha movimentação financeira.

**Por que esta prioridade**: O gráfico transforma uma lista extensa de transações em uma visão que permite comparar meses.

**Teste independente**: Com movimentações distribuídas em vários meses, a pessoa abre o dashboard e identifica, para cada mês visível, o total de entradas, saídas e resultado líquido.

**Cenários de aceite**:

1. **Dado** que há lançamentos importados em pelo menos dois meses, **quando** a pessoa abre o resumo mensal, **então** vê entradas e saídas de cada mês em séries visualmente distintas.
2. **Dado** que um mês tem somente entradas ou somente saídas, **quando** ele é exibido, **então** o valor ausente é apresentado como zero, sem omitir o mês.
3. **Dado** que não há movimentações no período, **quando** a pessoa abre o resumo, **então** vê um estado vazio claro em vez de um gráfico enganoso.

---

### História de usuário 2 — Escolher o período e a moeda (Prioridade: P2)

Como pessoa autenticada, quero escolher o período do gráfico e a moeda analisada para interpretar valores comparáveis.

**Por que esta prioridade**: Um gráfico de muitos meses perde legibilidade, e misturar moedas leva a conclusões incorretas.

**Teste independente**: Com lançamentos de moedas ou períodos diferentes, a pessoa troca o período e a moeda e o gráfico mostra somente o recorte escolhido.

**Cenários de aceite**:

1. **Dado** que existem dados nos últimos seis meses, **quando** a pessoa abre o resumo, **então** vê os seis meses correntes, incluindo meses sem movimento.
2. **Dado** que há mais de uma moeda disponível, **quando** a pessoa escolhe uma moeda, **então** nenhum valor de outra moeda aparece no gráfico ou nos totais.
3. **Dado** que a pessoa altera o período, **quando** a nova consulta termina, **então** os totais e rótulos correspondem somente ao período selecionado.

---

### História de usuário 3 — Interpretar os dados com transparência (Prioridade: P3)

Como pessoa autenticada, quero ler os valores exatos e a atualização dos dados além do desenho do gráfico para não tomar o gráfico como saldo oficial.

**Por que esta prioridade**: A visualização é um resumo; ela deve continuar clara para pessoas com baixa visão, valores próximos ou dados incompletos.

**Teste independente**: Ao selecionar ou consultar um mês, a pessoa identifica os valores textuais de entrada, saída e resultado, além do aviso de que são registros importados.

**Cenários de aceite**:

1. **Dado** que o gráfico é mostrado, **quando** a pessoa observa qualquer mês, **então** consegue obter os valores exatos de entrada, saída e resultado em texto.
2. **Dado** que os dados importados estão indisponíveis, **quando** abre o resumo, **então** recebe uma mensagem de indisponibilidade sem mostrar valores como se fossem atuais.

### Casos-limite

- Valores iguais a zero não contam como entrada nem saída, mas o mês permanece no período.
- Um lançamento no primeiro ou último dia do período pertence ao mês correspondente.
- Lançamentos de pessoas diferentes, contas desconectadas ou moedas diferentes não aparecem no recorte.
- Um mês de saída maior que entrada mostra resultado negativo, sem alterar o valor original.
- A consulta do gráfico não cria conexão, sincroniza dados nem altera uma movimentação.

## Requisitos

### Requisitos funcionais

- **RF-001**: O sistema deve permitir à pessoa autenticada consultar totais mensais de entradas, saídas e resultado líquido apenas de suas próprias movimentações importadas.
- **RF-002**: O resumo inicial deve apresentar os últimos seis meses, incluindo meses sem movimentação.
- **RF-003**: O sistema deve permitir alterar o período consultado e manter o mês de início e fim claramente identificáveis.
- **RF-004**: O sistema deve permitir escolher uma moeda disponível e nunca somar ou comparar moedas diferentes no mesmo resultado.
- **RF-005**: Entradas devem ser calculadas pela soma de valores positivos; saídas pela magnitude da soma de valores negativos; resultado pela diferença entre ambos.
- **RF-006**: O gráfico deve distinguir visualmente entradas e saídas e expor valores textuais equivalentes para cada mês.
- **RF-007**: O resumo deve indicar estado vazio, indisponibilidade e recorte aplicado de forma distinta.
- **RF-008**: A consulta deve ser somente leitura e não pode importar, sincronizar, editar ou remover registros.
- **RF-009**: O resumo deve informar que representa dados importados e não saldo oficial, limite de crédito ou posição bancária atual.

### Entidades principais

- **Resumo mensal**: Totais de entradas, saídas e resultado em um mês e moeda para uma pessoa.
- **Recorte mensal**: Período e moeda escolhidos pela pessoa para formar o resumo.
- **Movimentação importada**: Registro existente usado apenas para agregação, sem mudança de estado.

## Critérios de sucesso

- **CS-001**: Com pelo menos seis meses e 436 movimentações importadas, a pessoa visualiza o resumo inicial em até 5 segundos em condições normais.
- **CS-002**: Em massa de teste com entradas e saídas conhecidas, 100% dos totais mensais exibidos correspondem à soma dos registros do período e moeda selecionados.
- **CS-003**: Em testes com duas pessoas e duas moedas, 100% das consultas exibem somente os dados da pessoa e da moeda escolhidas.
- **CS-004**: Para todo mês exibido, a pessoa consegue identificar valores exatos em texto sem depender somente da cor ou da altura das barras.

## Premissas e limites

- O gráfico usa apenas movimentações Open Finance já importadas; sincronização e categorização não fazem parte desta funcionalidade.
- O primeiro período possui seis meses correntes; períodos adicionais serão escolhidos por uma seleção simples de intervalo.
- Se BRL estiver disponível, ela será a moeda inicialmente selecionada; caso contrário, será usada a primeira moeda disponível em ordem alfabética.
- A visualização será nativa e simples, sem biblioteca externa de gráficos.
