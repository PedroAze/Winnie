# Especificação da Funcionalidade: Categorias e conciliação de movimentações

**Feature Branch**: `011-categorias-conciliacao`  
**Criada em**: 2026-10-16  
**Status**: Pronta para planejamento

## Origem

Os lançamentos importados já permitem acompanhar contas e cartões, mas ainda não têm significado pessoal suficiente para explicar os gastos. A pessoa precisa revisar um lançamento, classificá-lo e indicar quando uma movimentação exige conciliação, sem alterar o dado original recebido da instituição.

## Histórias de usuário e cenários de aceite

### US1 — Consultar e categorizar uma movimentação (P1)

Como pessoa autenticada, quero abrir uma movimentação e escolher sua categoria para entender onde meu dinheiro foi gasto ou recebido.

1. Dado um lançamento importado, quando a pessoa abre seus detalhes, então vê data, descrição recebida, valor, moeda, conta de origem, categoria e estado de revisão.
2. Dado um lançamento sem categoria pessoal, quando a pessoa escolhe uma categoria válida e confirma, então a categoria passa a aparecer no detalhe e nas consultas seguintes.
3. Dado uma tentativa de informar uma categoria vazia ou maior que o limite aceito, quando confirma, então recebe uma mensagem clara e o lançamento permanece inalterado.

### US2 — Personalizar a descrição (P2)

Como pessoa autenticada, quero adicionar uma descrição pessoal a um lançamento para reconhecer cobranças com nomes pouco claros.

1. Dado um lançamento importado, quando a pessoa preenche uma descrição pessoal válida, então ela é exibida junto da descrição original, sem apagar a informação importada.
2. Dado uma descrição pessoal em branco, quando confirma, então o campo é removido sem alterar valor, data, conta ou descrição importada.

### US3 — Sinalizar conciliação (P2)

Como pessoa autenticada, quero sinalizar movimentações que precisam de conciliação para revisar pagamentos de fatura, transferências e lançamentos pendentes.

1. Dado um lançamento marcado automaticamente como transferência ou pendente, quando a pessoa abre seus detalhes, então vê que ele requer conciliação.
2. Dado um lançamento, quando a pessoa altera a decisão de conciliação, então a decisão escolhida permanece após atualizar a tela.
3. Dado um lançamento descartado, quando a pessoa consulta resumos posteriores, então ele não é incluído nos totais.

## Casos-limite

- Registros de outra pessoa nunca podem ser visualizados ou alterados.
- O dado importado da instituição permanece preservado em toda revisão manual.
- Uma falha de validação ou concorrência não pode alterar parcialmente categoria, descrição ou conciliação.
- Transferência interna pode exigir revisão, mas não deve ser automaticamente tratada como gasto ou receita.

## Requisitos funcionais

- **RF-001**: A pessoa autenticada deve visualizar o detalhe de uma movimentação própria.
- **RF-002**: O sistema deve permitir escolher uma categoria de uma lista inicial limitada e clara.
- **RF-003**: O sistema deve permitir registrar ou limpar uma descrição pessoal sem substituir a descrição importada.
- **RF-004**: O sistema deve permitir marcar se a movimentação requer conciliação.
- **RF-005**: O sistema deve preservar valor, moeda, data, conta e descrição importada durante a revisão.
- **RF-006**: O sistema deve impedir alteração de movimentação de outra pessoa.
- **RF-007**: O sistema deve manter lançamentos descartados fora dos resumos financeiros.
- **RF-008**: A pessoa deve poder solicitar sugestões locais de categoria para lançamentos ainda sem categoria; a sugestão nunca pode substituir uma escolha manual existente.

## Critérios de sucesso

- **CS-001**: Uma pessoa consegue categorizar uma movimentação em até 30 segundos, sem alterar seus dados importados.
- **CS-002**: Em testes com duas pessoas, 100% das tentativas de consultar ou revisar lançamento alheio são rejeitadas.
- **CS-003**: Em testes de validação, 100% das falhas preservam o estado anterior do lançamento.
- **CS-004**: Uma alteração confirmada aparece ao reabrir o detalhe da movimentação.

## Premissas e limites

- As categorias iniciais são: Alimentação, Moradia, Transporte, Saúde, Educação, Lazer, Assinaturas, Salário, Transferência, Investimentos, Outros.
- Esta funcionalidade não executa movimentações bancárias, não altera dados no banco de origem e não cria orçamento mensal.
- A conciliação inicial é uma sinalização manual de revisão; a vinculação automática entre fatura e pagamento será uma funcionalidade futura.
