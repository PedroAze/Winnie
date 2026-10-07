# Feature Specification: Dashboard Financeiro Mobile

**Feature Branch**: `008-dashboard-mobile`

**Created**: 2026-10-06

**Status**: Draft

**Input**: User description: "Melhorar o designer do app para ficar mais simples de usar, com uma tela de overview inspirada na tela de exemplo, um menu de três riscos com opções e outras configurações úteis."

## User Scenarios & Testing

### User Story 1 - Visão geral financeira (Priority: P1)

Como pessoa usuária, quero abrir o aplicativo e ver um resumo claro das minhas contas, cartões e evolução financeira, para entender minha situação sem navegar por várias telas.

**Why this priority**: A visão geral é o ponto de entrada que reduz a complexidade percebida e entrega valor imediatamente.

**Independent Test**: Com conexões e transações já sincronizadas, abrir o aplicativo deve mostrar os principais saldos, quantidade de contas, cartões e um resumo temporal em uma única tela.

**Acceptance Scenarios**:

1. **Given** existem contas bancárias sincronizadas, **When** a pessoa abre a visão geral, **Then** ela vê o total das contas bancárias e um resumo por instituição.
2. **Given** existem cartões sincronizados, **When** a pessoa abre a visão geral, **Then** ela vê os cartões, seus valores e identificadores parciais sem expor dados sensíveis.
3. **Given** existem transações importadas, **When** a pessoa abre a visão geral, **Then** ela vê um resumo de evolução financeira com período e data da última atualização.
4. **Given** uma fonte não foi sincronizada ou está indisponível, **When** a pessoa abre a visão geral, **Then** o aplicativo identifica o dado como indisponível ou desatualizado e não apresenta ausência de dados como saldo zero.

### User Story 2 - Navegação simplificada (Priority: P1)

Como pessoa usuária, quero acessar as áreas do aplicativo por um menu único e previsível, para encontrar conexões, transações, notificações, perfil e configurações sem depender de muitos botões na tela.

**Why this priority**: A navegação atual exige conhecer a ordem das telas; um menu consistente torna as funções descobríveis.

**Independent Test**: Abrir o menu em qualquer tela principal e acessar cada opção disponível, retornando à visão geral sem perder o contexto.

**Acceptance Scenarios**:

1. **Given** a pessoa está em uma tela principal, **When** toca no botão de menu, **Then** um painel apresenta opções nomeadas e agrupadas por finalidade.
2. **Given** o menu está aberto, **When** a pessoa escolhe conexões e contas, **Then** acessa o fluxo de Open Finance existente.
3. **Given** o menu está aberto, **When** a pessoa escolhe transações ou pendências, **Then** acessa os registros correspondentes com indicação de itens que precisam de revisão.
4. **Given** a pessoa está em uma área secundária, **When** escolhe visão geral, **Then** retorna ao dashboard sem criar uma nova sessão ou perder dados carregados.

### User Story 3 - Ações rápidas e atualização (Priority: P2)

Como pessoa usuária, quero executar as ações mais comuns diretamente da visão geral, para atualizar dados ou revisar pendências com menos passos.

**Why this priority**: Ações rápidas diminuem o esforço operacional depois que a navegação principal foi simplificada.

**Independent Test**: A partir do dashboard, executar atualizar dados, conectar banco e revisar pendências, observando feedback de progresso, sucesso ou falha.

**Acceptance Scenarios**:

1. **Given** há conexões salvas, **When** a pessoa escolhe atualizar dados, **Then** o aplicativo informa o progresso e apresenta o horário do último resultado.
2. **Given** não há conexões salvas, **When** a pessoa escolhe conectar banco, **Then** o aplicativo inicia o fluxo seguro de conexão já existente.
3. **Given** existem transações pendentes de revisão, **When** a pessoa toca no resumo de pendências, **Then** acessa diretamente a lista filtrada.
4. **Given** uma atualização falha, **When** a operação termina, **Then** o aplicativo informa o problema de forma compreensível e mantém os dados anteriores visíveis.

### User Story 4 - Preferências de visualização (Priority: P3)

Como pessoa usuária, quero ajustar preferências básicas de visualização e privacidade, para usar o dashboard com conforto e evitar exposição acidental de valores.

**Why this priority**: Preferências melhoram a experiência, mas não devem bloquear o resumo principal.

**Independent Test**: Alterar a ocultação de valores e a preferência de aparência, fechar e reabrir o aplicativo, e confirmar que a escolha permanece.

**Acceptance Scenarios**:

1. **Given** a pessoa está no dashboard, **When** ativa ocultar valores, **Then** saldos e valores monetários são substituídos por marcadores sem alterar os dados.
2. **Given** a pessoa altera uma preferência visual, **When** retorna ao dashboard, **Then** a preferência é aplicada de forma consistente às telas principais.
3. **Given** a pessoa sai da sessão, **When** outra pessoa usa o dispositivo, **Then** os dados financeiros não ficam visíveis na tela anterior.

### Edge Cases

- O dashboard deve continuar utilizável quando uma ou mais instituições estiverem indisponíveis.
- Uma conta sem transações deve aparecer com estado explicativo, não como erro nem como ausência silenciosa.
- Valores em moedas diferentes devem manter suas moedas visíveis e não ser somados como se fossem BRL.
- Listas longas devem mostrar primeiro os itens mais relevantes ou recentes e oferecer acesso ao restante.
- A primeira abertura sem dados deve apresentar um caminho claro para conectar uma instituição ou configurar o perfil.
- O menu não deve esconder ações críticas de segurança, como sair da sessão.

## Requirements

### Functional Requirements

- **FR-001**: O aplicativo MUST apresentar uma visão geral como tela principal após a autenticação.
- **FR-002**: A visão geral MUST separar visualmente contas bancárias, cartões e demais categorias de ativos suportadas.
- **FR-003**: O aplicativo MUST exibir a origem, o horário da última atualização e o estado de disponibilidade dos dados agregados.
- **FR-004**: O aplicativo MUST evitar apresentar dados indisponíveis como zero ou como informação atualizada.
- **FR-005**: O aplicativo MUST disponibilizar um menu de três riscos nas telas principais.
- **FR-006**: O menu MUST oferecer acesso à visão geral, conexões Open Finance, contas, transações, pendências, perfil, configurações e saída.
- **FR-007**: O aplicativo MUST indicar no menu ou nos destinos quando existem pendências de revisão.
- **FR-008**: O dashboard MUST oferecer ações rápidas para conectar instituição, atualizar dados e revisar pendências.
- **FR-009**: Cada ação de atualização MUST apresentar estado de carregamento e resultado compreensível.
- **FR-010**: Falhas parciais MUST preservar e continuar exibindo os dados anteriormente disponíveis.
- **FR-011**: O aplicativo MUST permitir ocultar ou revelar valores monetários sem alterar os dados armazenados.
- **FR-012**: Preferências de visualização MUST persistir entre aberturas da aplicação para a mesma pessoa.
- **FR-013**: O aplicativo MUST mascarar identificadores sensíveis de contas e cartões.
- **FR-014**: O dashboard MUST distinguir valores pessoais importados de dados oficiais do banco.
- **FR-015**: A saída da sessão MUST remover ou ocultar imediatamente o conteúdo financeiro exibido.
- **FR-016**: A experiência MUST permanecer acessível por texto, contraste, tamanho de toque e feedback de estado.

### Key Entities

- **Visão geral financeira**: Resumo dos dados disponíveis, organizado por categoria, origem, período e atualização.
- **Cartão de resumo**: Bloco visual que apresenta uma métrica ou agrupamento, como contas bancárias, cartões ou pendências.
- **Menu principal**: Conjunto persistente de destinos e ações da aplicação.
- **Preferência de visualização**: Escolha pessoal de aparência, ocultação de valores e comportamento do resumo.
- **Estado de sincronização**: Informação sobre atualização em andamento, concluída, parcial, indisponível ou nunca executada.

## Success Criteria

### Measurable Outcomes

- **SC-001**: Uma pessoa autenticada consegue identificar seus principais totais e a data da última atualização em até 10 segundos após abrir o aplicativo.
- **SC-002**: Uma pessoa consegue chegar a conexões, transações, pendências e perfil em no máximo dois toques a partir de qualquer tela principal.
- **SC-003**: Pelo menos 90% dos usuários de teste conseguem executar conectar banco, atualizar dados e abrir pendências sem instrução externa.
- **SC-004**: O dashboard apresenta feedback visível para 100% das ações de atualização, incluindo sucesso, falha ou indisponibilidade.
- **SC-005**: Ativar ou desativar a ocultação de valores altera a visibilidade em até 1 segundo e não altera nenhum valor persistido.
- **SC-006**: Nenhuma informação financeira fica visível após a saída da sessão ou ao retornar à tela de autenticação.
- **SC-007**: Em testes com uma fonte indisponível, os dados das demais fontes continuam visíveis e a pessoa consegue identificar qual fonte precisa de atenção.

## Assumptions

- A autenticação, o perfil e os endpoints atuais de Open Finance serão reutilizados.
- A primeira versão será direcionada ao aplicativo Android já existente e não exigirá uma nova operação bancária.
- O estilo visual de referência será um dashboard escuro, com cartões, hierarquia tipográfica clara e destaque para estados positivos, alertas e pendências.
- O menu usará três riscos e poderá ser aberto a partir das telas principais, mantendo uma ação clara de retorno.
- Valores agregados serão apresentados como visão pessoal baseada nos dados importados, nunca como saldo oficial garantido pela instituição.
- A primeira versão poderá limitar gráficos a resumos simples, desde que o período e a origem sejam explícitos.
