# Especificação da funcionalidade: Contas pela API

> **Contexto atualizado em03/10/2026:** esta etapa pertence ao laboratório de contas já implementado. A direção atual é o [assistente financeiro pessoal](../visao-produto.md), especificado na [funcionalidade006](../006-assistente-financeiro/spec.md). Os comportamentos abaixo registram o exercício histórico; não representam captura bancária, cadastro de pessoas ou IA já disponíveis.

**Branch da funcionalidade**: Não criada; diretório independente da branch.
**Criada em**: 2026-09-30
**Status**: Implementada e validada em 2026-10-01; resultados e limites de validação em quickstart.md.
**Entrada**: Disponibilizar as operações da Conta por HTTP e permitir experimentá-las
visualmente; seguir o Spec-Kit, preparando a evolução posterior para banco de dados
e aplicativo Android.

Esta entrega permite ao estudante criar uma conta e observar seu saldo em solicitações
sucessivas, sem escrever código para cada experimento. Reutiliza os comportamentos
de [Conta financeira](../001-conta-financeira/spec.md), já implementados.
Banco de dados e aplicativo Android são próximos incrementos, não entregas desta fase.

## Cenários de usuário e validação

### US1 — Criar e consultar contas (Prioridade: P1)

Como estudante, quero criar uma conta e consultá-la por uma referência própria,
para observar seu estado em solicitações diferentes.

**Justificativa**: Identificação e consulta tornam o domínio acessível a clientes externos.
**Validação independente**: Criar e consultar contas sem realizar movimentações.

**Cenários de aceite**:

1. **US1-AC01**: Dado o nome "  Ana  Cláudia  ", quando criar a conta, então receberá
   confirmação, identificador não vazio, titular "Ana  Cláudia", moeda BRL e saldo zero.
2. **US1-AC02**: Dado titular ausente, nulo, vazio ou somente espaços em branco,
   quando criar a conta, então receberá erro de titular inválido e nenhuma conta será criada.
3. **US1-AC03**: Dado um identificador retornado na criação, quando consultar a conta
   em outra solicitação na mesma execução do serviço, então receberá o mesmo identificador,
   titular e saldo atual.
4. **US1-AC04**: Dadas duas criações com o mesmo titular, então os identificadores serão
   distintos e cada conta terá saldo próprio, inicialmente zero.
5. **US1-AC05**: Dado um identificador bem formado que não existe, quando consultar,
   então receberá erro de conta não encontrada, sem criação implícita.
6. **US1-AC06**: Dado um identificador em formato inválido, quando consultar,
   então receberá erro de identificador inválido, distinto de conta não encontrada.
7. **US1-AC07**: Dada uma conta criada, quando reiniciar o serviço e consultar seu
   identificador anterior, então receberá conta não encontrada.

### US2 — Depositar e consultar o novo saldo (Prioridade: P2)

Como estudante, quero depositar em uma conta identificada para verificar a mudança
de saldo e a independência entre contas.

**Justificativa**: Disponibiliza recursos e demonstra a integração com as regras existentes.
**Validação independente**: Criar duas contas novas; depositar e consultar sem saques.

**Cenários de aceite**:

1. **US2-AC01**: Dada conta zerada, quando depositar 100,00 e depois 25,50, então cada
   resposta informará respectivamente saldo 100,00 e 125,50; uma consulta confirmará 125,50.
2. **US2-AC02**: Dados saldos zero e 100,00, quando depositar zero, -10,00, 0,001 ou
   10,005, então receberá erro de valor inválido e o estado consultado será preservado.
   Verificar cada combinação.
3. **US2-AC03**: Dada conta zerada, quando depositar 0,10 e 0,20, então o saldo será
   exatamente 0,30. Em outra conta, depositar 10,000 resultará exatamente em 10,00.
4. **US2-AC04**: Dadas duas contas homônimas, quando depositar 50,00 na primeira,
   então a segunda continuará com saldo zero.
5. **US2-AC05**: Dado depósito cujo resultado excede a capacidade numérica ou exige
   perda de precisão, então receberá o motivo específico e uma consulta confirmará
   saldo e titular anteriores. Exercitar os casos N05, N06 e N10 do contrato anterior.
6. **US2-AC06**: Dado identificador válido inexistente e valor válido, quando depositar,
   então receberá conta não encontrada, sem criar conta ou afetar outras contas.

### US3 — Sacar e verificar rejeições (Prioridade: P3)

Como estudante, quero sacar valores disponíveis e compreender as rejeições,
para verificar que a conta não fica negativa.

**Justificativa**: Completa o uso das operações de negócio pela API.
**Validação independente**: Criar uma conta e preparar seu saldo por depósitos em cada cenário.

**Cenários de aceite**:

1. **US3-AC01**: Dado saldo 100,00, quando sacar 40,00 e depois 60,00, então as
   respostas e consultas seguintes indicarão respectivamente 60,00 e zero.
2. **US3-AC02**: Dados saldo 100,00 com saque 100,01 e saldo zero com saque 0,01,
   então receberá saldo insuficiente; saldo e titular continuarão iguais.
3. **US3-AC03**: Dados saldos zero e 100,00, quando sacar zero, -10,00, 0,001 ou
   10,005, então receberá valor inválido, antes de qualquer rejeição por saldo insuficiente.
   Verificar cada combinação e confirmar estado preservado.
4. **US3-AC04**: Dados depósitos 100,00 e 25,50, quando rejeitar saque 200,00 e aceitar
   saque 40,00, então a consulta final mostrará 85,50 e o titular original.
5. **US3-AC05**: Dado saldo 100,00, quando sacar 10,000, então terá 90,00.
   Dado saldo 25,50, sacar 0,01 resultará exatamente em 25,49.
6. **US3-AC06**: Dado saque com resultado não representável exatamente, então receberá
   erro de precisão e manterá o estado consultável, incluindo N07 do contrato anterior.
7. **US3-AC07**: Dado identificador válido inexistente e valor válido, quando sacar,
   então receberá conta não encontrada sem afetar outras contas.

### US4 — Experimentar visualmente (Prioridade: P1)

Como estudante vindo do Delphi, quero uma página de experimentação no navegador,
para preencher dados, enviar operações e ler respostas sem digitar comandos HTTP.

**Justificativa**: É a forma solicitada de aprender e demonstrar esta entrega.
**Validação independente**: Com o serviço iniciado e uma conta nova, executar a jornada
pela página; não depender de aplicativo Android ou ferramenta externa de requisições.

**Cenários de aceite**:

1. **US4-AC01**: Dado o serviço local iniciado, quando abrir o endereço documentado,
   então verá as quatro operações: criar, consultar, depositar e sacar, com campos
   e exemplos de preenchimento.
2. **US4-AC02**: Pela página, criar conta, copiar seu identificador, depositar 100,00,
   sacar 40,00 e consultar; então visualizar saldo final 60,00 e respostas de cada etapa.
3. **US4-AC03**: Pela página, tentar sacar mais que o saldo; então visualizar rejeição
   e motivo compreensível em português; uma consulta confirmará o saldo preservado.
4. **US4-AC04**: A página deve informar que os dados são temporários e perdidos ao
   reiniciar, explicar como preencher valores monetários e não exigir código ou terminal
   para enviar as operações após o serviço estar iniciado.

### Casos-limite

- **EC-01 — Entrada incompleta**: Rejeitar corpo ausente, conteúdo malformado,
  titular de tipo incompatível e valor ausente, nulo ou de tipo incompatível.
  Não interpretar valor ausente como zero nem criar ou movimentar parcialmente uma conta.
- **EC-02 — Precisão de entrada e saída**: Rejeitar valores fora da capacidade ou
  que exijam arredondamento na leitura; não arredondar antes das regras de negócio.
  Consultar e exibir valores grandes sem perda silenciosa, inclusive os aceitos em N04 e N11.
- **EC-03 — Campos protegidos**: Tentativas de definir identificador ou saldo na criação,
  ou trocar titular/saldo diretamente numa movimentação, devem ser rejeitadas como
  entrada inválida; não alterar a conta por campos fora da operação.
- **EC-04 — Solicitações sobrepostas**: Duas solicitações válidas de saque de 80,00
  sobre saldo 100,00 devem produzir um sucesso e uma rejeição por saldo insuficiente,
  com saldo final 20,00. Dois depósitos de 10,00 sobre saldo zero devem terminar em 20,00.
- **EC-05 — Repetição intencional**: Repetir um depósito válido de 10,00 duas vezes
  produz dois depósitos e saldo 20,00. Não há deduplicação de solicitações nesta etapa.
- **EC-06 — Falhas inesperadas**: Comunicar falha interna sem expor rastreamento de
  execução, caminhos de arquivos ou detalhes de infraestrutura ao cliente.

## Requisitos

### Requisitos funcionais

| ID | Regra verificável | Origem | Aceite |
| --- | --- | --- | --- |
| FR-001 | Permitir criação e consulta de contas por HTTP. | Confirmado pelo pedido e contexto | US1-AC01–03 |
| FR-002 | Gerar identificador distinto por criação bem-sucedida, estável durante a vida da conta, independente do titular e não escolhido pelo cliente. | Premissa A-002 | US1-AC01,04; EC-03 |
| FR-003 | Consultas e movimentações devem identificar a conta sem depender de uma sessão da página de testes. | Derivado do acesso por API | US1-AC03; US4-AC02 |
| FR-004 | Criação deve preservar titular obrigatório, normalização e saldo inicial zero da funcionalidade anterior. | Requisito herdado | US1-AC01,02 |
| FR-005 | Permitir depósitos e saques, preservando integralmente as regras existentes de positividade, centavos, saldo, capacidade e precisão em BRL. | Confirmado; requisito herdado | US2-AC01–05; US3-AC01–06; EC-02 |
| FR-006 | Retornar identificador, titular, saldo e moeda na criação, consulta e movimentação aceita. | Premissa A-003 | US1-AC01,03; US2-AC01; US3-AC01 |
| FR-007 | Distinguir entrada inválida, conta não encontrada, saldo insuficiente, capacidade excedida e perda de precisão, com código estável de motivo e descrição em português. | Derivado das rejeições existentes | US1-AC02,05,06; US2-AC02,05,06; US3-AC02,03,06,07 |
| FR-008 | Rejeições de entrada ou negócio devem preservar titular, saldo e demais contas; não criar conta implicitamente. | Requisito herdado | US2-AC02,04–06; US3-AC02–04,06,07; EC-01,03 |
| FR-009 | Reutilizar as contas em solicitações sucessivas enquanto o serviço estiver ativo; reiniciar remove os dados desta etapa. | Premissa A-001 | US1-AC03,07 |
| FR-010 | Fornecer página acessível no navegador com campos, exemplos, envio de solicitações e exibição das respostas das quatro operações. | Confirmado pelo contexto | US4-AC01–04 |
| FR-011 | A página deve chamar as mesmas operações públicas usadas por outros clientes, sem manter um saldo paralelo ou executar regras de negócio próprias. | Derivado da demonstração da API | US4-AC02,03; consulta independente US1-AC03 |
| FR-012 | Manter os valores exatos desde a entrada até a resposta e sua visualização, sem conversões que alterem dinheiro. | Constituição IV | US2-AC03,05; US3-AC05,06; EC-02 |
| FR-013 | Proteger o estado diante de solicitações sobrepostas sobre a mesma conta, evitando saldo negativo ou atualização perdida. | Premissa A-004 | EC-04 |
| FR-014 | Informar explicitamente o caráter temporário dos dados e fornecer instruções em português para iniciar o serviço pela IDE e abrir a página de experimentação. | Derivado do aprendizado e uso visual solicitados | US4-AC01,04 |
| FR-015 | Rejeitar entradas incompletas, incompatíveis e tentativas de atribuir estado protegido; informar falhas inesperadas sem detalhes internos. | Premissa A-005 | EC-01,03,06 |
| FR-016 | Cada solicitação válida repetida representa uma nova operação; não prometer execução única em repetições. | Premissa A-006 | EC-05 |

Para erros combinados, verificar primeiro a estrutura dos dados e o formato do identificador;
depois localizar a conta; para conta existente, verificar as regras do valor antes do saldo.
A representação externa dos valores, formato do identificador, endereços das operações
e respostas HTTP serão fixados no contrato do plano técnico.

### Entidades principais

- **Conta acessível pelo serviço**: Referência pública a uma conta, com identificador,
  titular, saldo e moeda BRL. A inclusão dessa referência na integração não exige
  modificar a classe de domínio; essa decisão cabe ao plano.
- **Solicitação de movimentação**: Conta de destino, tipo de operação e valor informado.
  Não constitui extrato ou registro persistente nesta entrega.
- **Resultado de operação**: Confirmação com estado resultante ou rejeição com motivo
  identificável por programas e legível para o estudante.

### Limites de escopo

Inclui quatro operações, página interativa de experimentação, dados temporários,
contrato externo documentado e validação das regras na integração.

Não inclui banco de dados, aplicativo Android, frontend bancário completo, listagem
de contas, exclusão, alteração de titular, extrato, transferências, juros, tarifas,
autenticação, múltiplos usuários, publicação na internet ou execução distribuída.
A ausência de autenticação é uma premissa para estudo local, não uma decisão para o
futuro aplicativo. Persistência, acesso por dispositivos e autenticação terão especificações
próprias. Preparar essa evolução significa documentar o contrato e preservar o domínio,
sem antecipar camadas ou funcionalidades sem necessidade atual.

## Critérios de sucesso

### Resultados mensuráveis

- **SC-001**: Os 24 cenários de aceite e os seis casos-limite desta especificação
  devem produzir os resultados definidos, incluindo todas as combinações indicadas.
- **SC-002**: O estudante consegue completar pela página a jornada criar → depositar
  100,00 → sacar 40,00 → consultar 60,00 sem escrever código ou comandos de requisição.
- **SC-003**: Todas as rejeições previstas apresentam motivo distinguível e preservam
  o estado, confirmado por uma consulta posterior quando a conta existir.
- **SC-004**: Os 24 cenários da Conta original e suas 13 fronteiras numéricas continuam
  válidos; os valores aceitos permanecem exatos ao atravessar a integração.
- **SC-005**: As duas situações de solicitações sobrepostas de EC-04 resultam nos saldos
  previstos, sem saldo negativo e sem perda de atualização.
- **SC-006**: Após reiniciar, nenhuma conta da execução anterior é consultável, e o aviso
  sobre essa limitação está disponível antes da primeira criação na página.

Estes critérios orientaram a validação concluída; resultados e evidências constam em quickstart.md.

## Suposições e dependências

- **Confirmado**: API como próxima etapa, aproveitamento das regras já construídas,
  experimentação visual e sequência futura banco de dados → aplicativo Android.
- **A-001 — Dados temporários**: Nesta entrega, as contas existem somente durante a
  execução local do serviço. Banco de dados fica para a próxima funcionalidade.
- **A-002 — Identidade externa**: O serviço gera referências próprias; nomes repetidos
  permanecem válidos. A proibição de ID na primeira especificação delimitava a classe
  daquela entrega, não impede identificar recursos na nova integração.
- **A-003 — Retorno de estado**: Operações bem-sucedidas retornam o estado atual para
  facilitar o aprendizado e uso por futuros clientes, sem prometer persistência.
- **A-004 — Sobreposição local**: A API protege operações simultâneas numa única
  execução. Isso amplia a garantia da integração sem exigir que a classe Conta
  isoladamente passe a oferecer segurança para concorrência.
- **A-005 — Uso local e entrada estrita**: Sem autenticação neste incremento; uso na
  máquina de desenvolvimento. A página é uma ferramenta de teste, não o aplicativo final.
  Campos fora dos dados definidos para cada operação são rejeitados.
- **A-006 — Repetições**: Sem mecanismo de idempotência ou retentativa automática
  de movimentações na página. Uma repetição enviada pelo usuário é nova operação.
- **Dependências**: Constituição v1.0.0, biblioteca Finance.Domain, especificação e
  [contrato anteriores](../001-conta-financeira/contracts/conta.md).
- **Planejamento posterior**: Respeitar SDK e framework existentes, solução única,
  gerenciamento central de pacotes e domínio independente da integração.