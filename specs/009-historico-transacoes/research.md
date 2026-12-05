# Pesquisa: Histórico financeiro filtrável

## Decisão: consulta consolidada sobre registros locais já importados

**Racional**: `TransacaoOpenFinance` já registra a pessoa e a conta de origem; `ContaOpenFinance` liga a conta à conexão e `ConexaoOpenFinance` identifica a instituição. A consulta pode consolidar esses vínculos sem consultar o provedor externo, preservando o caráter somente leitura e evitando sincronização inesperada.

**Alternativas consideradas**:

- Buscar cada conta e cada página no provedor externo: descartado porque altera a expectativa de leitura, depende do provedor e não inclui organização pessoal já salva.
- Reutilizar apenas o endpoint por conta: descartado porque obriga a pessoa a repetir filtros e páginas para cada produto, não entregando o histórico consolidado.

## Decisão: paginação numerada com 25 itens e ordenação estável

**Racional**: O histórico atual contém centenas de lançamentos. Páginas pequenas dão retorno previsível no celular e a ordenação por data mais identificador impede instabilidade quando várias movimentações compartilham a mesma data.

**Alternativas consideradas**:

- Retornar tudo e limitar visualmente: descartado porque transfere dados inúteis, mantém o limite atual de exibição e impede uma navegação completa.
- Cursor exposto para a interface: descartado nesta primeira versão porque a tela nativa usa navegação anterior/próxima e a página numerada é mais simples para aprender e testar.

## Decisão: filtros sobre dados pessoais existentes, sem edição

**Racional**: Categoria e revisão já pertencem à movimentação. Filtrá-las é útil e não altera o estado. Criar um fluxo de edição aumenta o escopo e deve ser planejado como funcionalidade própria.

**Alternativas consideradas**:

- Misturar edição e consulta: descartado porque uma falha de edição pode confundir o objetivo de leitura e exige regras adicionais de concorrência e auditoria.

## Decisão: entrada e saída pelo sinal do valor

**Racional**: O sinal decimal está presente nos registros e é consistente para o uso de filtro. O campo de tipo recebido do provedor pode variar entre instituições e permanece apenas informativo.

**Alternativas consideradas**:

- Basear o filtro no tipo externo: descartado por variação de catálogo entre provedores e instituições.

## Decisão: proteção de propriedade no banco e no filtro existente do grupo

**Racional**: A consulta sempre parte da pessoa da sessão e filtra `PessoaId`; o filtro já aplicado ao grupo Open Finance continua resolvendo identificadores diretos. Isso evita que um identificador manipulado revele filtros ou movimentações de outra pessoa.

**Alternativas consideradas**:

- Confiar apenas no identificador recebido pela tela: descartado porque não prova posse e viola o isolamento exigido pelo produto.
