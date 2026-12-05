# Especificação da Funcionalidade: Histórico financeiro filtrável

**Feature Branch**: `009-historico-transacoes`

**Criada em**: 2026-10-14

**Status**: Rascunho

**Origem**: A pessoa conseguiu conectar instituições e importar transações, mas hoje precisa percorrer uma lista extensa para entender o histórico. Ela precisa consultar as movimentações de todas as contas e cartões conectados, localizar um lançamento e restringir a visualização sem confundir dados importados com saldo oficial ou iniciar uma nova sincronização.

## Cenários de usuário e testes *(obrigatório)*

### História de usuário 1 — Consultar o histórico consolidado (Prioridade: P1)

Como pessoa autenticada, quero abrir um histórico consolidado das movimentações importadas para entender, em ordem de data, o que entrou e saiu das minhas contas e cartões conectados.

**Por que esta prioridade**: É o caminho essencial para transformar as transações já importadas em informação consultável. Sem ele, a pessoa fica limitada a abrir cada produto individualmente e a uma lista incompleta.

**Teste independente**: Com transações importadas em pelo menos duas contas ou cartões, a pessoa abre o histórico e vê a primeira página ordenada da mais recente para a mais antiga, com data, descrição, valor, sinal de entrada ou saída, produto de origem e instituição quando disponíveis.

**Cenários de aceite**:

1. **Dado** que a pessoa possui movimentações importadas em mais de um produto conectado, **quando** abre o histórico, **então** vê uma visão única somente com suas próprias movimentações, ordenadas da mais recente para a mais antiga.
2. **Dado** que o histórico possui mais itens do que cabem na primeira página, **quando** a pessoa solicita a próxima página, **então** recebe os itens seguintes sem repetir nem omitir os já apresentados.
3. **Dado** que a pessoa não possui movimentações importadas no período consultado, **quando** abre o histórico, **então** recebe uma mensagem clara de lista vazia e uma forma de ajustar ou limpar os filtros.
4. **Dado** que uma movimentação não informa instituição, produto, categoria ou tipo, **quando** ela aparece no histórico, **então** os demais dados disponíveis continuam visíveis e a ausência é comunicada sem inventar informação.

---

### História de usuário 2 — Encontrar uma movimentação por busca e filtros (Prioridade: P2)

Como pessoa autenticada, quero limitar o histórico por período, instituição, produto, entrada ou saída, estado de revisão, categoria e texto da descrição para localizar uma movimentação com rapidez.

**Por que esta prioridade**: Depois que existem centenas de registros, a ordenação sozinha não permite responder perguntas práticas, como encontrar uma compra, listar despesas de uma conta ou revisar pendências.

**Teste independente**: Com registros variados, a pessoa combina um ou mais filtros e pesquisa uma palavra conhecida; o resultado contém apenas itens que satisfazem todos os critérios informados.

**Cenários de aceite**:

1. **Dado** que há lançamentos em datas diferentes, **quando** a pessoa informa uma data inicial e uma data final válidas, **então** vê somente lançamentos dentro desse intervalo, inclusive nas duas datas-limite.
2. **Dado** que há entradas e saídas, **quando** a pessoa escolhe somente entradas ou somente saídas, **então** não vê itens do sentido oposto.
3. **Dado** que há lançamentos de instituições, produtos, estados de revisão e categorias distintos, **quando** a pessoa seleciona qualquer combinação desses filtros, **então** vê somente os itens que atendem simultaneamente às seleções.
4. **Dado** que há uma descrição contendo o texto pesquisado, **quando** a pessoa pesquisa sem diferenciar maiúsculas de minúsculas, **então** a movimentação é encontrada; descrições que não contêm o texto não são exibidas.
5. **Dado** que filtros ou busca não retornam resultados, **quando** a consulta é concluída, **então** a pessoa vê uma lista vazia explicada, sem tratar a situação como falha.

---

### História de usuário 3 — Entender o recorte consultado (Prioridade: P3)

Como pessoa autenticada, quero saber quantas movimentações atendem à consulta e quais filtros estão ativos para não interpretar uma visão parcial como se fosse todo o meu histórico.

**Por que esta prioridade**: Transparência é necessária em um assistente financeiro, especialmente quando os dados importados podem estar incompletos ou desatualizados.

**Teste independente**: Com filtros ativos e resultados em mais de uma página, a pessoa identifica o total encontrado, a página atual e os filtros aplicados; ao limpar filtros, volta ao recorte padrão.

**Cenários de aceite**:

1. **Dado** que uma consulta retorna resultados, **quando** a pessoa visualiza a lista, **então** consegue identificar o total de resultados, a posição da página atual e se existem páginas anterior ou seguinte.
2. **Dado** que um ou mais filtros ou texto de busca estão ativos, **quando** a pessoa observa o histórico, **então** consegue identificá-los e removê-los em uma ação clara.
3. **Dado** que a pessoa consulta o histórico, **quando** conclui a consulta, **então** nenhuma conexão é criada, removida ou sincronizada e nenhum dado importado é alterado.

### Casos-limite

- Uma data inicial posterior à data final deve ser rejeitada com uma explicação clara, sem exibir resultado enganoso.
- Datas inválidas, estados de revisão desconhecidos, identificadores de instituição/produto não pertencentes à pessoa e valores de página inválidos devem ser rejeitados sem revelar dados de outra pessoa.
- Uma movimentação exatamente à meia-noite nas datas-limite pertence ao intervalo informado.
- Se novos dados forem importados entre a visualização de duas páginas, a pessoa pode atualizar a consulta; cada página deve informar o recorte que representa e não pode duplicar itens dentro da mesma navegação.
- Textos vazios ou compostos apenas por espaços não restringem o resultado.
- A consulta deve lidar com descrições acentuadas e com valores monetários positivos, negativos ou zero sem alterar o registro original.

## Requisitos *(obrigatório)*

### Requisitos funcionais

- **RF-001**: O sistema deve permitir que uma pessoa autenticada consulte, em uma única lista, somente as movimentações importadas que lhe pertencem.
- **RF-002**: Cada item listado deve apresentar os dados disponíveis de data, descrição, valor monetário, moeda, sentido de entrada ou saída, produto de origem, instituição de origem, categoria pessoal e estado de revisão, sem fabricar dados ausentes.
- **RF-003**: A lista deve ser ordenada da movimentação mais recente para a mais antiga; itens com a mesma data devem manter uma ordem estável durante a navegação paginada.
- **RF-004**: A consulta deve dividir o resultado em páginas de 25 itens e informar o total encontrado, a página atual e a existência de páginas anterior e seguinte.
- **RF-005**: A pessoa deve poder filtrar a consulta por período fechado, instituição conectada, produto conectado, sentido (entrada ou saída), estado de revisão e categoria pessoal.
- **RF-006**: A pessoa deve poder buscar uma palavra ou trecho em descrições importadas e em descrições pessoais existentes, sem diferenciar letras maiúsculas de minúsculas.
- **RF-007**: Quando mais de um filtro e/ou busca forem informados, a lista deve conter somente movimentações que atendam a todos os critérios ativos.
- **RF-008**: A consulta inicial deve considerar os últimos 30 dias, permitir a troca para outro intervalo e permitir limpar todos os filtros para consultar todo o histórico disponível.
- **RF-009**: A consulta e a paginação devem ser somente de leitura: não podem sincronizar conexões, importar movimentações, editar categorias, editar revisões nem mudar qualquer dado existente.
- **RF-010**: O sistema deve indicar claramente lista vazia, filtros inválidos e indisponibilidade temporária dos dados, distinguindo essas situações entre si.
- **RF-011**: Instituições, produtos e movimentações de outras pessoas não devem aparecer como opção de filtro nem como resultado, mesmo que seus identificadores sejam informados diretamente.
- **RF-012**: Esta funcionalidade deve tratar os valores como registros importados e não como confirmação de saldo oficial, limite de crédito ou posição bancária atual.
- **RF-013**: O sistema deve fornecer, somente para a pessoa autenticada, as instituições, produtos e categorias pessoais disponíveis para orientar os filtros, sem expor dados de terceiros.

### Entidades principais

- **Consulta de histórico**: Recorte solicitado pela pessoa, composto por período, texto pesquisado, filtros selecionados, página e total de resultados.
- **Movimentação importada**: Registro observado em uma conta ou cartão conectado, com seus dados originais, dados pessoais opcionais de organização e seu vínculo com uma pessoa.
- **Instituição e produto conectados**: Origem identificável da movimentação, usada para informar contexto e limitar os resultados à pessoa proprietária.

## Critérios de sucesso *(obrigatório)*

### Resultados mensuráveis

- **CS-001**: Uma pessoa com 436 movimentações importadas consegue abrir a primeira página do histórico e identificar o total de resultados em até 5 segundos em condições normais de uso.
- **CS-002**: Em uma massa de teste com pelo menos 100 movimentações distribuídas entre instituições, produtos, datas, entradas e saídas, 100% dos itens exibidos atendem simultaneamente aos filtros ativos.
- **CS-003**: Em uma navegação sequencial por todas as páginas de uma consulta estável, cada movimentação correspondente aparece exatamente uma vez e nenhuma movimentação fora do resultado aparece.
- **CS-004**: Em testes de isolamento com duas pessoas, 100% das consultas e opções de filtro de uma pessoa permanecem restritas aos seus próprios dados.
- **CS-005**: A pessoa consegue sair de uma lista sem resultado identificando se precisa ajustar filtros, aguardar a disponibilidade dos dados ou importar novas movimentações, sem interpretação ambígua.

## Premissas e limites

- O histórico usará somente movimentações que já foram importadas de conexões autorizadas; criar conexões, importar dados e corrigir/conciliar registros pertencem a funcionalidades separadas.
- O recorte inicial de 30 dias é uma escolha de usabilidade para evitar uma lista excessiva. A pessoa poderá removê-lo ou alterá-lo.
- Entrada e saída serão determinadas pelo sinal do valor importado: positivo representa entrada e negativo representa saída. Valores iguais a zero permanecem visíveis apenas quando não houver filtro de sentido.
- Categoria pessoal e estado de revisão são filtros de dados já existentes; criar, sugerir ou alterar categorias e revisões não faz parte desta funcionalidade.
- O histórico consolida contas e cartões conectados, mas não calcula patrimônio, saldo oficial, fatura nem recomendação financeira.
- A funcionalidade depende de sessão autenticada e de dados previamente importados para a própria pessoa.
