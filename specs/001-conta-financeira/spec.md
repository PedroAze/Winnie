# Especificação da funcionalidade: Conta financeira

> **Contexto atualizado em03/10/2026:** esta etapa pertence ao laboratório de contas já implementado. A direção atual é o [assistente financeiro pessoal](../visao-produto.md), especificado na [funcionalidade006](../006-assistente-financeiro/spec.md). Os comportamentos abaixo registram o exercício histórico; não representam captura bancária, cadastro de pessoas ou IA já disponíveis.

**Branch da funcionalidade**: Não criada; diretório da funcionalidade independente da branch.
**Criada em**: 2026-09-30
**Status**: Esclarecimentos concluídos; pronta para planejamento técnico, com suposições residuais de escopo explicitadas.
**Entrada**: Primeira funcionalidade do Finance API: conta com titular obrigatório,
saldo inicial zero, depósitos positivos e saques positivos até o saldo disponível.
Rejeitar valores inválidos e saldo insuficiente sem alterar o estado. Escopo restrito
à conta, sem persistência, autenticação, transferências ou endpoints.

O objetivo é permitir que o titular acompanhe e movimente seus recursos sem produzir
saldo inconsistente. A funcionalidade constitui a primeira parte do projeto educacional
Finance API. Todos os valores e exemplos representam reais brasileiros (BRL), conforme decisão registrada em A-003.

## Clarifications

### Session 2026-09-30
- Q: A conta deve trabalhar com reais brasileiros (BRL) ou com uma unidade monetária abstrata para exercícios? → A: Todos os valores representam reais brasileiros (BRL), moeda única desta funcionalidade.
- Q: Como a conta deve tratar valores com frações de centavo, como R$ 10,005? → A: Rejeitar frações de centavo, sem arredondar; valores como R$ 10,000 são válidos por equivalerem exatamente a R$ 10,00.
- Q: Como o titular deve ser informado e validado nesta primeira versão? → A: Exigir somente nome não vazio; rejeitar nome ausente ou composto apenas por espaços, remover espaços nas extremidades e preservar o conteúdo interno.
- Q: A conta precisa receber um identificador único já nesta primeira versão? → A: Sem identificador nesta etapa; cada conta criada é independente, mesmo com o mesmo nome de titular.
- Q: Além do saldo disponível para saques, deseja estabelecer limites máximos de movimentação ou saldo? → A: Sem teto comercial; respeitar saldo disponível, centavos inteiros e capacidade numérica, rejeitando operações que excedam essa capacidade ou percam precisão.

## Cenários de usuário e validação

### US1 — Abrir uma conta válida (Prioridade: P1)

Como titular, quero abrir uma conta associada ao meu nome, com saldo zero,
para iniciar o controle dos meus recursos.

**Justificativa da prioridade**: Uma conta válida é necessária para qualquer movimentação.
**Validação independente**: Abrir contas com titulares válidos e inválidos e verificar
os resultados, sem realizar depósitos ou saques.

**Cenários de aceite**:
1. **US1-AC01**: Dado o titular "Ana Silva", quando a conta for aberta, então o titular
   será "Ana Silva" e o saldo será zero.
2. **US1-AC02**: Dado titular ausente, vazio ou formado apenas por espaços em branco,
   quando a abertura for solicitada, então será rejeitada por titular inválido e nenhuma
   conta utilizável será criada.
3. **US1-AC03**: Dado o nome "  Ana Silva  ", quando a conta for aberta, então o titular
   será "Ana Silva", preservando o espaço interno, conforme A-002.
4. **US1-AC04**: Dado somente o nome "  Ana  Cláudia  ", sem documento ou cadastro
   adicional, quando a conta for aberta, então o titular será "Ana  Cláudia", preservando
   os dois espaços internos, o acento e a capitalização, com saldo zero.
5. **US1-AC05**: Dado o nome "Ana Silva", quando duas contas forem abertas com esse
   mesmo nome, então ambas serão aceitas, cada uma com saldo zero, sem exigir ou gerar
   um identificador de conta.

### US2 — Depositar recursos (Prioridade: P2)

Como titular, quero depositar valores positivos para aumentar meu saldo disponível.

**Justificativa da prioridade**: O depósito permite disponibilizar recursos na conta.
**Validação independente**: Abrir uma conta e executar depósitos sem depender de saques.

**Cenários de aceite**:
1. **US2-AC01**: Dada uma conta com saldo zero, quando forem depositados 100,00,
   então o saldo será 100,00 e o titular permanecerá inalterado.
2. **US2-AC02**: Dada uma conta com saldo 100,00, quando forem depositados 25,50,
   então o saldo será 125,50.
3. **US2-AC03**: Dada uma conta com saldo zero ou 100,00, quando for solicitado um
   depósito de zero ou -10,00, então será rejeitado por valor inválido e o saldo e o
   titular permanecerão inalterados. Validar cada combinação separadamente.
4. **US2-AC04**: Dada uma conta com saldo zero, quando forem depositados 0,10 e depois
   0,20, então o saldo será exatamente 0,30.
5. **US2-AC05**: Dada uma conta com saldo zero ou 100,00, quando for solicitado depósito
   de 0,001 ou 10,005, então será rejeitado por valor inválido (fração de centavo),
   sem arredondamento e preservando saldo e titular. Validar cada combinação separadamente.
6. **US2-AC06**: Dada uma conta no maior saldo suportado, quando um depósito positivo
   exceder esse limite, então será rejeitado por limite numérico e o estado será preservado.
7. **US2-AC07**: Dada uma conta com saldo zero, quando forem depositados 10,000,
   então o saldo será exatamente 10,00; zeros finais não constituem fração de centavo.
8. **US2-AC08**: Dadas duas contas com titular "Ana Silva" e saldo zero, quando forem
   depositados 50,00 somente na primeira, então seu saldo será 50,00 e o da segunda
   permanecerá zero. O nome compartilhado não une os saldos.
9. **US2-AC09**: Dada uma conta com saldo zero, quando forem depositados
   1.000.000.000,00, então o saldo será exatamente 1.000.000.000,00, sem rejeição
   por teto comercial de depósito ou saldo.

### US3 — Sacar recursos disponíveis (Prioridade: P3)

Como titular, quero sacar recursos dentro do meu saldo para utilizá-los sem deixar
minha conta negativa.

**Justificativa da prioridade**: Completa a movimentação e impede utilização de recursos
indisponíveis. P3 indica ordem de entrega; a proteção do saldo continua obrigatória.
**Validação independente**: Para cada cenário, abrir uma conta nova e preparar o saldo
por depósitos quando necessário. Os cenários não dependem da execução de outros testes.

**Cenários de aceite**:
1. **US3-AC01**: Dada uma conta com saldo 100,00, quando forem sacados 40,00,
   então o saldo será 60,00 e o titular permanecerá inalterado.
2. **US3-AC02**: Dada uma conta com saldo 100,00, quando forem sacados 100,00,
   então o saldo será zero.
3. **US3-AC03**: Dada uma conta com saldo 100,00, quando for solicitado saque de 100,01,
   então será rejeitado por saldo insuficiente e o estado será preservado.
4. **US3-AC04**: Dada uma conta com saldo zero, quando for solicitado saque de 0,01,
   então será rejeitado por saldo insuficiente e o estado será preservado.
5. **US3-AC05**: Dada uma conta com saldo zero ou 100,00, quando for solicitado saque
   de zero ou -10,00, então será rejeitado por valor inválido e o estado será preservado.
   Validar cada combinação separadamente; a rejeição não será por saldo insuficiente.
6. **US3-AC06**: Dada uma conta com saldo 25,50, quando forem sacados 0,01,
   então o saldo será exatamente 25,49.
7. **US3-AC07**: Dada uma conta recém-aberta, quando forem depositados 100,00 e 25,50,
   recusado um saque de 200,00 e realizado um saque de 40,00, então os saldos sucessivos
   serão 100,00, 125,50, 125,50 e 85,50, mantendo o titular original.
8. **US3-AC08**: Dada uma conta com saldo zero ou 100,00, quando for solicitado saque
   de 0,001 ou 10,005, então será rejeitado por valor inválido (fração de centavo),
   antes da verificação de saldo, sem arredondar ou alterar saldo e titular.
   Validar cada combinação separadamente.
9. **US3-AC09**: Dada uma conta com saldo 100,00, quando forem sacados 10,000,
   então o saldo será exatamente 90,00.
10. **US3-AC10**: Dada uma conta com saldo 1.000.000.000,00, quando for sacado
    todo esse valor, então o saldo será zero, sem rejeição por teto comercial de saque.

### Casos-limite

- Nome ausente, vazio ou composto por espaços em branco: US1-AC02.
- Contas com o mesmo titular são permitidas e mantêm estados independentes: US1-AC05 e US2-AC08.
- Espaços nas extremidades do nome: US1-AC03; preservar espaços internos, acentos e capitalização: US1-AC04.
- Valor zero ou negativo, inclusive em conta zerada: US2-AC03 e US3-AC05.
- Saque igual ao saldo e superior por 0,01: US3-AC02 e US3-AC03.
- Saque positivo em conta zerada: US3-AC04.
- Cálculos exatos em centavos: US2-AC04 e US3-AC06.
- Frações de centavo são rejeitadas antes de verificar saldo: US2-AC05 e US3-AC08.
- Zeros finais não alteram a validade do valor: US2-AC07 e US3-AC09.
- Não há teto comercial para movimentação ou saldo: US2-AC09 e US3-AC10.
- Capacidade numérica excedida: US2-AC06. O limite concreto será registrado no plano;
  trata-se da capacidade de representação, não de um teto comercial de depósitos.
- Resultado que só pudesse ser representado com arredondamento: rejeitar por limite
  de precisão, preservando o estado. Critério de aceite de FR-012.
- Rejeição entre operações válidas não altera as operações seguintes: US3-AC07.

## Requisitos

### Requisitos funcionais

A origem indica se a regra foi confirmada no pedido, decorre da constituição ou depende
explicitamente de uma suposição. Regras assumidas são o comportamento proposto para
este rascunho, e não decisões já confirmadas pelo usuário.

| ID | Regra verificável | Origem | Critério de aceite |
| --- | --- | --- | --- |
| FR-001 | A abertura DEVE exigir somente o nome do titular, sem documento obrigatório; nome ausente, vazio ou apenas espaços DEVE ser rejeitado. | Confirmado; esclarecimento A-001 | US1-AC01 e US1-AC02 |
| FR-002 | Toda conta DEVE começar com saldo zero. | Confirmado | US1-AC01 |
| FR-003 | Depósito positivo em centavos inteiros, com resultado exatamente representável, DEVE acrescentar seu valor ao saldo. | Confirmado | US2-AC01 e US2-AC02 |
| FR-004 | Depósito zero ou negativo DEVE ser rejeitado por valor inválido. | Confirmado | US2-AC03 |
| FR-005 | Saque positivo em centavos inteiros até o saldo disponível, com resultado exatamente representável, DEVE descontar seu valor. | Confirmado | US3-AC01, US3-AC02 e US3-AC06 |
| FR-006 | Saque zero ou negativo DEVE ser rejeitado por valor inválido. | Confirmado | US3-AC05 |
| FR-007 | Saque de valor válido superior ao saldo DEVE ser rejeitado por saldo insuficiente. | Confirmado | US3-AC03 e US3-AC04 |
| FR-008 | Toda movimentação rejeitada DEVE preservar saldo e titular e informar seu motivo. | Confirmado; constituição III | US2-AC03, US2-AC06 e US3-AC03 a US3-AC05 |
| FR-009 | O saldo DEVE permanecer não negativo e refletir cada movimentação aceita na ordem em que ocorrer. | Confirmado; A-005 | US3-AC02 e US3-AC07 |
| FR-010 | A abertura DEVE remover espaços nas extremidades do nome, preservando seu conteúdo interno. | Esclarecimento confirmado; A-002 | US1-AC03 e US1-AC04 |
| FR-011 | Movimentações DEVEM preservar o titular definido na abertura. | Suposição A-006 | US2-AC01, rejeições e US3-AC07 |
| FR-012 | Movimentações DEVEM preservar o valor exato, sem arredondamento silencioso; resultado além da capacidade ou precisão suportada DEVE ser rejeitado sem alteração de estado. | Constituição IV; A-004 | US2-AC04 a US2-AC06; caso-limite de precisão |
| FR-013 | Todos os saldos, depósitos e saques DEVEM representar reais brasileiros (BRL), sem escolha ou conversão de moeda. | Esclarecimento confirmado; A-003 | Todos os valores dos cenários US1, US2 e US3 são expressos em BRL. |
| FR-014 | Depósitos e saques DEVEM aceitar apenas valores positivos equivalentes a centavos inteiros; frações de centavo DEVEM ser rejeitadas por valor inválido antes de verificar saldo, sem arredondamento e sem alterar o estado. Zeros decimais finais não invalidam o valor. | Esclarecimento confirmado; A-004 | US2-AC05, US2-AC07, US3-AC08 e US3-AC09 |
| FR-015 | A abertura NÃO DEVE exigir ou gerar identificador de conta nesta etapa. Contas distintas com o mesmo nome de titular DEVEM ser permitidas e manter saldos independentes. | Esclarecimento confirmado; A-007 | US1-AC05 e US2-AC08 |
| FR-016 | A conta NÃO DEVE impor teto comercial de saldo, depósito ou saque. Valores positivos em centavos inteiros DEVEM ser aceitos quando a operação produzir resultado exato dentro da capacidade numérica e, no saque, houver saldo suficiente. | Esclarecimento confirmado; A-008 | US2-AC09, US3-AC10, US2-AC06 e caso-limite de precisão |

### Entidades principais

- **Conta**: Recursos financeiros associados a um titular, com saldo disponível
  e regras de abertura, depósito e saque. O estado observável nesta funcionalidade
  consiste no titular e no saldo, sempre expresso em reais brasileiros (BRL). Não há
  identificador de conta nesta etapa; o nome do titular não determina a identidade
  nem compartilha o estado entre contas distintas.
- **Titular**: Pessoa associada à conta, representada por seu nome nesta etapa,
  conforme A-001. Não implica cadastro independente de pessoas.

### Limites de escopo

Inclui abertura válida, consulta do titular e saldo resultantes, depósitos, saques
e rejeição de operações inválidas.

Exclusões confirmadas: persistência, autenticação, transferências, endpoints, múltiplas moedas, conversão cambial, identificadores de conta e tetos comerciais de saldo ou movimentação.
Exclusões assumidas para manter a primeira entrega pequena: alteração de titular,
encerramento, cadastro de pessoas, extratos, tarifas, juros e operações simultâneas.

## Critérios de sucesso

### Resultados mensuráveis

- **SC-001**: 100% dos cenários de abertura válida produzem saldo zero e titular
  esperado; 100% dos casos de titular inválido são rejeitados.
- **SC-002**: 100% das movimentações aceitas nos cenários produzem o saldo exato
  esperado, inclusive os valores fracionários.
- **SC-003**: 100% das movimentações rejeitadas preservam saldo e titular,
  com motivo distinguível entre valor inválido, saldo insuficiente e limite numérico
  ou de precisão.
- **SC-004**: Nenhum cenário de aceite permite saldo negativo ou troca de titular
  por uma movimentação.
- **SC-005**: A jornada US3-AC07 permite concluir dois depósitos e um saque,
  apesar de uma tentativa rejeitada, terminando com saldo 85,50.
- **SC-006**: Cada rejeição permite ao solicitante identificar a causa correspondente
  sem precisar inspecionar detalhes internos da conta; verificar em todos os cenários
  de falha. Não há exigência de texto literal para as mensagens.

Os critérios medem resultados esperados; não representam validação de uma implementação
já existente. Não são definidos objetivos de tempo ou concorrência para este escopo.

## Suposições

Estas escolhas aproveitam o rascunho da conversa. As decisões de nome em A-001 e A-002, moeda em A-003 e precisão em A-004 foram confirmadas pelo usuário. A ausência de identificador e a independência entre contas com o mesmo titular em A-007 também foram confirmadas. A ausência de tetos comerciais em A-008 foi confirmada. Permanecem como suposições de escopo o sequenciamento, a ausência de troca de titular e a ausência de restrições adicionais ao nome.
As cinco decisões que alteram o comportamento foram esclarecidas nesta sessão. Mudanças posteriores DEVEM atualizar os requisitos e cenários correspondentes.

- **A-001 — Identificação do titular (confirmada quanto aos dados obrigatórios)**: Exigir somente nome; não há
  documento obrigatório, cadastro separado ou validação de identidade. Nomes não precisam ser únicos, conforme decisão de identidade em A-007.
- **A-002 — Normalização do nome (confirmada)**: Remover espaços em branco nas extremidades;
  preservar acentos, capitalização e espaços internos. Como suposição de escopo, não impor limite de tamanho
  ou formato adicional sem novo requisito.
- **A-003 — Unidade monetária (confirmada)**: Todos os valores representam reais brasileiros
  (BRL). A moeda é única e não é escolhida na abertura. Não há conversão cambial.
  A política de casas decimais e arredondamento está definida em A-004.
- **A-004 — Precisão (confirmada)**: Aceitar somente valores equivalentes a centavos
  inteiros, sem arredondar. Rejeitar frações de centavo como valor inválido, antes da
  verificação de saldo. Zeros finais são irrelevantes: 10,000 equivale a 10,00 e é válido.
  Saldo e titular permanecem inalterados em qualquer rejeição. Rejeitar também cálculos
  que excedam a capacidade numérica ou exijam perda de precisão. O plano DEVE explicitar
  a capacidade concreta e os exemplos de fronteira correspondentes.
- **A-005 — Sequenciamento**: As operações de uma conta ocorrem uma de cada vez;
  cada operação usa o saldo resultante da anterior. Concorrência fica fora do escopo.
- **A-006 — Estabilidade do titular**: O titular permanece o mesmo após a abertura;
  troca de titular não faz parte desta funcionalidade.
- **A-007 — Identidade e independência (confirmadas)**: Nenhum identificador de conta
  será exigido ou gerado nesta etapa. Cada conta é independente, mesmo quando o nome
  do titular é igual ao de outra conta. O nome não é uma chave de unicidade.
  Como delimitação já estabelecida, não são necessários cadastros, integrações ou
  serviços externos para demonstrar os comportamentos.

- **A-008 — Limites de valores (confirmada)**: Não há teto comercial de saldo ou valor
  por depósito ou saque. O menor valor positivo permitido é R$ 0,01. Saques dependem
  do saldo disponível. Toda operação deve respeitar a capacidade numérica e preservar
  o resultado exato; exceder essa capacidade ou exigir perda de precisão causa rejeição
  sem alteração de estado. Os limites concretos de representação e os exemplos de
  fronteira serão definidos no plano técnico, sem criar um teto comercial adicional.

**Dependência de governança**: Constituição do Finance API, versão 1.0.0,
registrada em `.specify/memory/constitution.md`.
