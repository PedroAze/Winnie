# Especificação da funcionalidade: Movimentações e extrato

> **Contexto atualizado em03/10/2026:** esta etapa pertence ao laboratório de contas já implementado. A direção atual é o [assistente financeiro pessoal](../visao-produto.md), especificado na [funcionalidade006](../006-assistente-financeiro/spec.md). Os comportamentos abaixo registram o exercício histórico; não representam captura bancária, cadastro de pessoas ou IA já disponíveis.

**Branch da funcionalidade**: não criada; permanece a branch existente.
**Criada em**: 2026-10-02
**Status**: implementada e validada; evidências em validation.md.
**Entrada**: próxima etapa aceita pelo usuário: registrar depósitos e saques e consultar extrato, após melhorar a exibição de saldo em operações rejeitadas.

## Cenários de usuário e validação

### US1 — Registrar movimentações confirmadas (Prioridade: P1)

Como estudante, quero que cada depósito e saque concluído deixe um registro, para compreender como o saldo da conta mudou.

**Justificativa**: um extrato só é útil se representar fielmente as alterações confirmadas.
**Validação independente**: movimentar uma conta e consultar seus registros, inclusive após reiniciar.

**Cenários de aceite**:

1. **US1-AC01**: Dada conta nova com saldo zero, ao depositar100 e sacar40, serão registrados dois movimentos distintos, com tipos depósito/saque, valores positivos100/40, data e hora com fuso explícito e saldos resultantes100/60. O saldo atual será60.
2. **US1-AC02**: Dado saldo60, saque100 e depósitos/saques inválidos serão rejeitados, sem mudar o saldo nem acrescentar movimentações.
3. **US1-AC03**: Dada falha comprovada antes da conclusão durável, nem a mudança de saldo nem o registro de movimento serão mantidos. Não pode existir saldo alterado sem movimento ou movimento confirmado sem a alteração correspondente.
4. **US1-AC04**: Dadas duas execuções sobre a mesma conta, dois depósitos simultâneos10 sobre zero resultarão em dois registros, saldos resultantes10 e20 e saldo atual20. Dois saques80 sobre100 resultarão em apenas um registro de saque, saldo20 e uma rejeição.
5. **US1-AC05**: Após reiniciar o serviço, os registros confirmados conservarão identificação, ordem, valores e datas; duas solicitações intencionais iguais continuarão sendo dois movimentos distintos.

### US2 — Consultar um extrato consistente (Prioridade: P1)

Como titular de uma conta de estudo, quero consultar as movimentações dessa conta em ordem, para acompanhar entradas e saídas sem confundir contas homônimas.

**Justificativa**: disponibiliza o histórico registrado de maneira verificável.
**Validação independente**: consultar conta vazia, conta movimentada e contas homônimas, percorrendo mais de uma página de registros.

**Cenários de aceite**:

1. **US2-AC01**: Dada conta nova sem movimentos, a consulta informa lista vazia, saldo de referência zero e saldo atual zero; conta inexistente informa que não foi encontrada.
2. **US2-AC02**: Dadas duas contas com o mesmo titular, consultar uma lista somente seus registros. Mais recentes aparecem primeiro, com ordem determinística inclusive quando as datas são iguais.
3. **US2-AC03**: Dados25 movimentos concluídos, a primeira página apresenta20 e a seguinte5, sem omissões ou duplicações. Movimento novo confirmado durante essa navegação aparece ao atualizar o extrato; não desloca os registros da consulta já iniciada.
4. **US2-AC04**: Dado extrato iniciado com saldo60, nova movimentação durante a leitura não muda retroativamente o saldo da posição consultada. Ao atualizar, saldo e movimentos passam a refletir juntos uma nova posição confirmada. Valores monetários, inclusive os limites existentes, permanecem exatos.

### US3 — Preservar contas existentes e experimentar pela página (Prioridade: P2)

Como estudante que já tem contas, quero continuar usando meus dados e visualizar o extrato pela página, sem perder o saldo nem receber um histórico fictício.

**Justificativa**: a entrega atual já possui contas persistidas e uma interface de experimentação.
**Validação independente**: atualizar ambiente com conta antiga de saldo60 e executar consulta e novos movimentos pela página.

**Cenários de aceite**:

1. **US3-AC01**: Dada conta existente com saldo60 ao habilitar o histórico, manter ID/titular/saldo, registrar60 como saldo de referência do início do acompanhamento e mostrar extrato inicialmente vazio com aviso de histórico iniciado nesta etapa. Não criar depósito fictício de60. Novo depósito10 gera um único movimento e saldo70.
2. **US3-AC02**: Ao reaplicar a preparação do ambiente, saldo de referência, data de início e movimentos já registrados permanecem iguais, sem duplicar ou apagar dados.
3. **US3-AC03**: Pela página, criar conta, depositar100, sacar40 e consultar extrato permite ver os dois movimentos e saldo60. Saque recusado mantém a mensagem de erro e recupera o saldo sem repetir o movimento. Falha de consulta informa indisponibilidade sem apresentar histórico antigo como atualizado; mudar de conta limpa o extrato anterior.

### Casos-limite

- **EC-01 — Capacidade monetária**: herdar todas as regras de centavos e capacidade das etapas001–003, incluindo N01–N13. O histórico não pode introduzir arredondamento nem teto menor.
- **EC-02 — Confirmação incerta**: resposta perdida após confirmação pode significar movimento já registrado. Não reenviar automaticamente depósito/saque nem prometer ausência de gravação. Consultar saldo/extrato para verificar; não oferecer garantia de deduplicação de pedidos distintos.
- **EC-03 — Concorrência e datas**: a ordem da conta reflete a sequência de alterações confirmadas. Datas iguais ou relógio ajustado não podem inverter a sequência de saldos.
- **EC-04 — Transição de contas antigas**: estabelecer o saldo de referência antes de aceitar movimentos sob o novo acompanhamento. Não permitir operações por uma versão antiga sem histórico durante a transição; organizar esse preparo no plano.
- **EC-05 — Valores e tipos**: valor da movimentação é positivo; o tipo indica entrada ou saída. Zero, negativos, fração de centavo e resultados não representáveis preservam saldo e quantidade de registros.
- **EC-06 — Navegação**: referência de continuação inválida ou pertencente a outra conta deve ser rejeitada sem revelar seus registros. Não há garantia de acesso ou autenticação implícita por conhecer um identificador.
- **EC-07 — Consistência**: para uma posição consultada, saldo de referência mais depósitos menos saques até essa posição deve explicar seu saldo. Resultados parciais de páginas não devem ser apresentados como histórico completo.
- **EC-08 — Retenção e leitura**: consultas não alteram registros; registros confirmados não são editados, apagados ou expirados pelo produto nesta etapa. Essa regra não representa garantia contra alterações externas feitas por administrador.

## Requisitos

### Requisitos funcionais

| ID | Regra verificável | Aceite |
| --- | --- | --- |
| FR-001 | Registrar cada depósito e saque confirmado com identificador próprio, conta, tipo, valor, data/hora e saldo resultante. | US1-AC01/05 |
| FR-002 | Concluir alteração de saldo e registro de movimentação como uma única operação durável. | US1-AC03 |
| FR-003 | Não registrar movimentos de tentativas rejeitadas nem modificar seu saldo. | US1-AC02; EC-05 |
| FR-004 | Preservar precisão, moeda BRL e limites monetários atuais em saldo e histórico. | US2-AC04; EC-01 |
| FR-005 | Preservar consistência entre execuções concorrentes, sem registros duplicados por resolução interna de disputa. | US1-AC04 |
| FR-006 | Consultar movimentos por conta, distinguir conta vazia de inexistente e isolar homônimos. | US2-AC01/02 |
| FR-007 | Apresentar registros mais recentes primeiro, em sequência estável por conta independente de empate de data. | US2-AC02; EC-03 |
| FR-008 | Permitir navegação de20 registros por página sobre uma posição estável, sem omitir ou duplicar registros. | US2-AC03; EC-06 |
| FR-009 | Informar início do acompanhamento, saldo de referência e saldo da posição consultada, coerentes com seus movimentos. | US2-AC01/04; EC-07 |
| FR-010 | Preservar dados existentes e iniciar seu acompanhamento sem reconstruir ou inventar movimentos anteriores. | US3-AC01; EC-04 |
| FR-011 | Manter a preparação reaplicável sem duplicar ou apagar registros e referências. | US3-AC02 |
| FR-012 | Disponibilizar consulta e navegação do extrato na página com erro claro e isolamento visual entre contas. | US3-AC03 |
| FR-013 | Preservar registros após reinício e impedir sua edição/exclusão pelas operações do produto. | US1-AC05; EC-08 |
| FR-014 | Não repetir automaticamente movimentações de resultado incerto; manter repetições intencionais como novas operações. | US1-AC05; EC-02 |

### Entidades principais

- **Conta**: titular, identificação e saldo atual existentes.
- **Movimentação**: alteração financeira confirmada pertencente a uma conta, com identificação, tipo, valor positivo, data/hora, posição na sequência e saldo resultante.
- **Início do acompanhamento**: momento e saldo de referência a partir dos quais há histórico disponível; não constitui depósito nem saque.
- **Extrato**: visão de uma posição confirmada da conta com seus registros e continuação de navegação. O saldo dessa posição pode diferir do saldo atual caso ocorram novos movimentos.

## Critérios de sucesso

### Resultados mensuráveis

- **SC-001**: Os12 cenários de aceite produzem os resultados descritos, incluindo persistência após reinício.
- **SC-002**: Em todos os casos de rejeição ou falha anterior à confirmação testados, saldo e quantidade de movimentos permanecem inalterados.
- **SC-003**: Os dois cenários concorrentes produzem saldo20 com, respectivamente, dois depósitos ou um saque registrado.
- **SC-004**: Consultar25 movimentos em duas páginas devolve25 identificadores distintos e completos, mesmo com uma nova movimentação durante a navegação.
- **SC-005**: Conta antiga de saldo60 preserva seus dados, começa sem movimentos fictícios e, após depósito10, apresenta exatamente um registro com saldo70.
- **SC-006**: Pela página, a jornada depósito100/saque40 apresenta dois registros e saldo60 sem precisar consultar o armazenamento diretamente.
- **SC-007**: Todos os casos N01–N13 mantêm resultados exatos; cada operação aceita corresponde a um registro e cada rejeição a nenhum.

Estes são resultados a validar na implementação, não testes já executados do extrato.

## Suposições, dependências e limites

**Confirmado pelo usuário**: seguir com registro de movimentações e extrato após o ajuste visual; manter dados atuais. Campos tipo, valor, data e saldo resultante e gravação conjunta fazem parte da proposta aceita.

**Suposições para o escopo inicial**:
- A-001: registros mais recentes primeiro e páginas de20, sem filtros por período/tipo, busca ou exportação nesta primeira versão.
- A-002: data/hora fornecida pelo sistema, com fuso explícito; a página apresenta o fuso utilizado. Datas não são fornecidas pelo usuário nem usadas sozinhas para ordenar.
- A-003: contas novas começam com referência zero; contas preexistentes usam o saldo encontrado no início do acompanhamento, identificadas claramente como histórico parcial.
- A-004: consultar páginas mantém uma posição estável; atualizar inicia uma nova consulta. O mecanismo de navegação pertence ao plano.
- A-005: sem edição, exclusão ou expiração automática de histórico.
- A-006: a atualização do ambiente é controlada para impedir que execuções antigas gravem sem histórico.

**Dependências**: constituição e funcionalidades001–003. O domínio permanece independente de infraestrutura; arquitetura, estrutura de armazenamento, contratos de comunicação e testes serão definidos no planejamento.

**Fora de escopo**: autenticação, transferências, estornos, juros, tarifas, múltiplas moedas, históricos anteriores reconstruídos, auditoria de tentativas rejeitadas, Android e hospedagem.

**Ajuste visual anterior**: a correção de recuperação do saldo após rejeição foi entregue na funcionalidade003; é comportamento a preservar, não implementação antecipada do extrato.
