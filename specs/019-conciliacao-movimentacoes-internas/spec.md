# Especificação: conciliação de movimentações internas

**Funcionalidade**: 019-conciliacao-movimentacoes-internas
**Criada em**: 06/12/2026
**Status**: implementada (validação no celular pendente)

## Objetivo

Os resumos (mensal e por categoria) devem mostrar o que a pessoa ganhou e gastou de verdade. Dinheiro que só trocou de lugar entre contas dela não é receita nem despesa e não pode aparecer duas vezes. Isso vale para transferências entre contas próprias e para o pagamento da fatura do cartão.

## O que os dados reais mostraram (06/12/2026)

Contagens agregadas do banco local. Nenhuma descrição foi lida.

| Conta | Tipo da transação | Sinal do valor | Quantidade |
| --- | --- | --- | --- |
| BANK | CREDIT | + | 187 |
| BANK | DEBIT | − | 391 |
| CREDIT (cartão) | CREDIT | − | 40 |
| CREDIT (cartão) | DEBIT | + | 507 |

1. **Nenhuma transação tem tipo `TRANSFER`.** O Pluggy só entrega `DEBIT` ou `CREDIT`. O filtro que deveria excluir transferências dos totais nunca excluía nada.
2. **No cartão, o sinal é o contrário do banco.** Compra vem como `DEBIT` positivo, e pagamento ou estorno como `CREDIT` negativo. Como os resumos tratavam "valor < 0" como saída, a visão de cartões somava os pagamentos da fatura como gasto e ignorava as compras.
3. **O tipo é consistente nas duas contas.** `DEBIT` é sempre dinheiro saindo da pessoa e `CREDIT` é sempre dinheiro entrando.
4. Pares candidatos (mesmo valor, sentidos opostos, contas diferentes, até 3 dias de distância):
   - **banco → banco:** 30 pares, todos um para um, com média de 0,4 dia entre os lados;
   - **banco → cartão:** 25 pares (23 saídas para 21 entradas), todos citando "fatura" ou "pagamento". Algumas transações têm mais de um candidato;
   - **cartão → banco:** 1 par.

## Histórias de usuário

### US1 — Ver entrada e saída no sentido certo (P1)

1. Dado uma compra no cartão (`DEBIT` com valor positivo), quando a pessoa consulta os resumos, então ela conta como saída.
2. Dado o pagamento da fatura recebido no cartão (`CREDIT` negativo), quando a pessoa consulta os resumos, então ele não conta como gasto.
3. Dado uma transação sem tipo conhecido, então vale o sinal do valor, como antes.

### US2 — Não contar duas vezes o dinheiro que só mudou de conta (P1)

1. Dado uma transferência de R$ 500 da conta A para a conta B da mesma pessoa, quando ela consulta o resumo mensal, então nem a saída nem a entrada aparecem nos totais.
2. Dado o pagamento da fatura (saída no banco e entrada no cartão), quando ela consulta qualquer fonte, então o pagamento não aparece como despesa. As compras do cartão continuam aparecendo.
3. Dado dois lançamentos com o mesmo valor que não são movimentação interna e que tenham mais de um candidato possível, então nada é pareado.

### US3 — Corrigir um pareamento errado (P2)

1. Dado um par feito automaticamente que a pessoa sabe estar errado, quando ela desfaz, então os dois lançamentos voltam aos totais e **nunca mais** são pareados automaticamente.
2. Dado uma movimentação pareada, quando ela aparece no histórico, então o app mostra que é interna.

## Regras do pareamento automático

- Sentidos opostos pelo `ValorEfetivo` (negativo = saiu da pessoa), mesmo valor absoluto ao centavo, mesma moeda, contas diferentes da mesma pessoa.
- A diferença de data é de no máximo 3 dias, porque TED e compensação de fatura podem levar 1 ou 2 dias úteis.
- Combinações aceitas:
  - saída em conta (`BANK`) e entrada em outra conta (`BANK`): transferência;
  - saída em conta (`BANK`) e entrada em cartão (`CREDIT`): pagamento de fatura.

  Cartão → banco ficou de fora (1 caso nos dados, normalmente estorno).
- **Investimento também é movimentação interna, sem par.** Aplicação e resgate numa conta bancária (`BANK`) saem dos totais. A caixinha/RDB não aparece como conta no Pluggy, então o reconhecimento é pela descrição, só por palavras inteiras: APLIC, APLICACAO(ES), RESGATE(S), RDB, CDB, LCI, LCA, POUPANCA, CAIXINHA(S), COFRINHO(S). Transação marcada como investimento não disputa pares. A pessoa pode recusar ("Não é investimento"), e a marcação não volta.
- **Ambiguidade não é resolvida no chute.** Um lançamento é pareado com o candidato mais próximo na data. Se houver empate nessa distância, ele fica sem par.
- Lançamento descartado na revisão, ou cujo par a pessoa desfez, não entra no pareamento. Se ele já tinha par automático, perde o par na rodada seguinte.
- O pareamento roda depois de cada sincronização de transações e sob demanda (`POST /historico/conciliacao`).
- **Cada rodada recalcula tudo, inclusive os pares já formados.** O resultado depende só do conjunto de transações, e não da ordem em que as contas sincronizam. Um par automático antigo que passa a empatar com uma transação recém-importada é separado (sem virar recusa), e uma transação pode trocar de par se chegar um candidato mais próximo.

## Decisões

- **Sentido pelo tipo, não pelo sinal.** O sinal depende da convenção de cada tipo de conta; o tipo não. O valor original do banco continua guardado em `Valor`, e o efetivo fica em `ValorEfetivo`, calculado pelo domínio a cada importação.
- **Par automático com desfazer, em vez de sugestão para confirmar.** Com 55 pares nos dados reais, pedir confirmação de cada um seria trabalho manual demais. A regra é conservadora (ambiguidade fica sem par) e o desfazer é permanente, então um erro custa um toque.
- **Recalcular em vez de só parear o que está livre.** A primeira versão olhava só transações sem par, então um par formado numa sincronização anterior nunca era reavaliado: se a conta corrente sincronizasse antes do cartão, um empate que surgisse depois não era detectado. A falha apareceu ao revisar a validação de 12/12/2026. Lá, uma análise por dia (sem a hora) sugeriu dois casos assim, mas pela hora os dois pares estavam certos: a saída do banco tinha o mesmo instante de um pagamento de cartão, e o outro pagamento de mesmo valor estava horas depois. A correção ficou porque a falha na lógica é real e está coberta por testes. Recalcular custa uma consulta a mais por sincronização e torna o resultado previsível.
- **O pagamento da fatura sai dos totais também na visão "contas".** Ele é dinheiro indo da conta para o cartão. A despesa real são as compras, que aparecem na visão de cartões. Assim a mesma regra vale para todas as fontes.

- **Investimento pela descrição, com lista medida.** Em 12/12/2026, de julho a dezembro, aplicações e resgates somavam ~35 mil de movimento nas contas, uns 5 a 6 mil por mês inflando entradas e saídas. A lista saiu dos tokens reais (contagens, sem ler descrições): "APLIC" e "RDB" dominam. Ficaram de fora "RENDIMENTO" (juros são renda) e "INVESTIMENTO" (9 saídas pequenas, 6 junto com PIX, sem resgate: pode ser pagamento a empresa). No cartão as mesmas palavras não contam ("RESGATE DE PONTOS" é compra).

## Limitações conhecidas

- Transferências para contas próprias que não estão conectadas ao Winnie não têm o outro lado e continuam contando como saída.
- Duas transações sem relação, com o mesmo valor e sem outro candidato no período, podem ser pareadas por engano. Por exemplo, mandar R$ 50 a uma pessoa e receber R$ 50 de outra em contas diferentes no dia seguinte. É para esses casos que existe o desfazer.
- Fatura paga em partes (valores diferentes do lançamento no cartão) não é pareada.
- Investimento com descrição fora da lista continua contando como entrada/saída, e uma descrição de outra coisa com uma das palavras sai dos totais por engano (para isso existe "Não é investimento").
