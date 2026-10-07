# Contrato público da biblioteca Finance.Domain

**Escopo**: API de objetos em memória; não define endpoints HTTP.
**Requisitos**: FR-001 a FR-016 de [spec.md](../spec.md).

## Superfície pública

| Membro | Contrato |
| --- | --- |
| Finance.Domain.Entities.Conta | Classe pública selada |
| Conta(string titular) | Nome obrigatório; normalizado nas extremidades; saldo zero |
| Titular | string; get público; set privado |
| Saldo | decimal em BRL; get público; set privado |
| Depositar(decimal valor) | void; acrescentar exatamente o valor válido |
| Sacar(decimal valor) | void; descontar exatamente o valor válido até o saldo |

Não oferecer membros públicos adicionais de identidade, moeda, alteração de titular
ou atribuição de saldo. O parâmetro titular é anotado como não nulo; a guarda de runtime
continua obrigatória para consumidores que desrespeitem a anotação.

## Erros e ordem de validação

| Ordem | Condição | Tipo exato esperado | Dados contratuais |
| --- | --- | --- | --- |
| Construção 1 | Titular nulo | ArgumentNullException | ParamName = titular |
| Construção 2 | Nome vazio ou somente espaços | ArgumentException | ParamName = titular |
| Movimento 1 | Valor menor ou igual a zero | ArgumentOutOfRangeException | ParamName = valor |
| Movimento 2 | Valor positivo com fração de centavo | ArgumentOutOfRangeException | ParamName = valor; motivo de fração de centavo |
| Saque 3 | Valor válido superior ao saldo | SaldoInsuficienteException | Mensagem identifica saldo insuficiente |
| Cálculo 4 | Resultado matemático acima de decimal.MaxValue | OverflowException | Excesso de capacidade numérica |
| Cálculo 5 | Resultado no intervalo, mas não representável exatamente | PrecisaoMonetariaException | Perda de precisão |

As exceções próprias ficam em Finance.Domain.Exceptions:

- SaldoInsuficienteException deriva de Exception; construtor público sem parâmetros,
  com mensagem padrão em português sobre saldo insuficiente.
- PrecisaoMonetariaException deriva de ArithmeticException; construtor público sem
  parâmetros, com mensagem padrão em português sobre resultado não representável
  exatamente. Não reutilizar esse tipo para uma entrada com fração de centavo.

OverflowException pode ser originada pela operação inteira ou lançada explicitamente
para um resultado que excede o máximo, mas que a operação nativa arredondaria.
Não depender do texto localizado de exceções padrão nos testes. Verificar tipo exato,
ParamName nos erros de argumento e o estado. Não traduzir os erros para HTTP nesta fase.

## Garantias de estado

Qualquer movimentação rejeitada preserva Titular e Saldo. Operações posteriores usam
o estado anterior à rejeição. A conta não captura erros para retornar sucesso.
Abertura inválida não produz instância utilizável. Contas homônimas não compartilham saldo.

## Exemplos numéricos obrigatórios de fronteira

Todos os números abaixo são valores decimal exatos de entrada, não cálculos usados
para produzir um valor esperado potencialmente arredondado. M representa
79228162514264337593543950335, isto é, decimal.MaxValue.

| Caso | Preparação e operação | Resultado esperado |
| --- | --- | --- |
| N01 | Saldo 0; depositar 0,01 | Saldo 0,01 |
| N02 | Saldo 0,99; depositar 0,01 | Saldo 1,00; transporte de fração |
| N03 | Saldo 10,00; sacar 0,01 | Saldo 9,99; empréstimo da parte inteira |
| N04 | Saldo 0; depositar M | Saldo M; não há teto artificial |
| N05 | Saldo M; depositar 1 | OverflowException; saldo M |
| N06 | Saldo M; depositar 0,01 | OverflowException; saldo M, mesmo que Decimal.Add não lance |
| N07 | Saldo M; sacar 0,01 | PrecisaoMonetariaException; saldo M |
| N08 | Saldo M; sacar 1 | Saldo 79228162514264337593543950334 |
| N09 | Saldo M; sacar M | Saldo zero |
| N10 | Saldo 792281625142643375935439503,35; depositar 0,01 | PrecisaoMonetariaException; estado preservado |
| N11 | Mesmo saldo inicial de N10; depositar 0,05 | Saldo 792281625142643375935439503,40; representável exatamente |
| N12 | Saldo 0 ou 100; depositar/sacar 10,005 | ArgumentOutOfRangeException; estado preservado |
| N13 | Saldo 100; sacar 10,000 | Saldo 90,00; zeros finais aceitos |

N10 e N11 demonstram por que não se deve fixar o máximo como M/100. Cada linha usa
uma conta nova, preparada com depósitos públicos. Asserções esperadas não devem usar
o mesmo algoritmo privado da implementação.

## Rastreabilidade

Os 24 cenários da spec continuam obrigatórios. N01 a N13 detalham FR-012, FR-014 e
FR-016 e complementam os cenários de negócio; não substituem os demais casos de
criação, validação de titular, independência entre contas e sequência de movimentações.
O plano distribui os cenários entre os quatro arquivos de teste.
