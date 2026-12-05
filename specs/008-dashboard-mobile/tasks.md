---

description: "Task list for Dashboard Financeiro Mobile"
---

# Tasks: Dashboard Financeiro Mobile

**Input**: Design documents from `/specs/008-dashboard-mobile/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/

**Tests**: Incluídos para validar agregação, preferências, navegação e estados de sincronização.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Preparar os pontos de entrada e a estrutura de preferências sem adicionar dependências visuais externas.

- [X] T001 [P] Criar a pasta `src/Finance.Android/Preferencias/` e registrar o formato de armazenamento local de `ocultarValores`, `tema` e `ultimaSecao` em `src/Finance.Android/Preferencias/DisplayPreferencesStore.cs`.
- [X] T002 [P] Criar os contratos puros `DashboardSnapshot`, `AccountSummary`, `PendingSummary` e `SyncState` em `src/Finance.Mobile.Core/Apresentacao/DashboardModels.cs`, mantendo valores monetários como `decimal` e sempre associados à moeda.
- [X] T003 [P] Criar os testes dos modelos e regras de formatação em `tests/Finance.Mobile.Core.Tests/DashboardModelsTests.cs`, cobrindo moedas distintas, valores ocultos e estados vazio/indisponível.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Infraestrutura compartilhada que deve estar pronta antes das telas.

- [X] T004 Implementar o armazenamento de preferências protegido e sem credenciais em `src/Finance.Android/Preferencias/DisplayPreferencesStore.cs`, persistindo somente `ocultarValores`, `tema` e `ultimaSecao`.
- [ ] T005 [P] Criar `DashboardDataLoader` em `src/Finance.Android/Servicos/DashboardDataLoader.cs` para consultar `open-finance/conexoes-salvas`, contas, transações e `pendencias`, distinguindo `disponível`, `parcial`, `indisponível` e `vazio`.
- [ ] T006 [P] Criar testes do carregador com respostas disponíveis, vazias e falhas parciais em `tests/Finance.Android.Tests/Apresentacao/DashboardDataLoaderTests.cs`, preservando dados anteriores quando uma consulta falhar.
- [ ] T007 Ajustar `src/Finance.Android/Telas/TelaBase.cs` para oferecer cabeçalho reutilizável, ação de menu, cartões visuais, estados de carregamento e tamanho mínimo de toque sem remover o tratamento atual de erros.
- [X] T008 Ajustar `src/Finance.Android/MainActivity.cs` e `src/Finance.Android/Telas/AcessoActivity.cs` para abrir o dashboard após restauração ou login, mantendo a autenticação e a sessão atuais.

**Checkpoint**: Os modelos, preferências, carregamento e entrada do aplicativo estão prontos; as histórias podem ser implementadas.

---

## Phase 3: User Story 1 - Visão geral financeira (Priority: P1) 🎯 MVP

**Goal**: Apresentar uma visão geral clara de contas, cartões, pendências, atualização e origem dos dados.

**Independent Test**: Com conexões e contas sincronizadas, abrir o aplicativo mostra cartões separados por categoria, valores por moeda, última atualização e estados explícitos para dados vazios ou indisponíveis.

### Tests for User Story 1

- [ ] T009 [P] [US1] Criar teste de contrato de leitura do dashboard em `tests/Finance.Api.Tests/Assistente/DashboardLeituraTests.cs`, validando que os endpoints existentes retornam instituição, conta, moeda, saldo, estado e atualização sem dados sensíveis completos.
- [ ] T010 [P] [US1] Criar teste de agregação visual em `tests/Finance.Mobile.Core.Tests/Apresentacao/DashboardAggregationTests.cs`, garantindo que contas bancárias, cartões e moedas diferentes não sejam misturados.

### Implementation for User Story 1

- [X] T011 [P] [US1] Implementar agregação de `DashboardSnapshot` em `src/Finance.Mobile.Core/Apresentacao/DashboardAggregator.cs`, separando `BANK` e `CREDIT`, agrupando por instituição e mantendo cada `MoneySummary` por moeda.
- [X] T012 [US1] Criar `DashboardActivity` em `src/Finance.Android/Telas/DashboardActivity.cs` com cabeçalho, resumo de contas bancárias, cartões, pendências, evolução recente e indicação “dados importados; não são saldo oficial”.
- [ ] T013 [US1] Implementar cartões visuais reutilizáveis em `src/Finance.Android/Telas/Componentes/DashboardCards.cs`, com estado disponível, vazio, parcial, indisponível e desatualizado; nunca renderizar falha como `0`.
- [X] T014 [US1] Implementar carregamento inicial, atualização da tela e preservação do último snapshot em `src/Finance.Android/Telas/DashboardActivity.cs`, exibindo horário da última atualização e feedback de erro compreensível.
- [X] T015 [US1] Mascarar números de conta/cartão e limitar listas aos itens mais relevantes em `src/Finance.Mobile.Core/Apresentacao/DashboardAggregator.cs`, preservando moeda e identificação parcial.

**Checkpoint**: A pessoa autenticada consegue abrir o dashboard e entender seus principais dados sem navegar por várias telas.

---

## Phase 4: User Story 2 - Navegação simplificada (Priority: P1)

**Goal**: Disponibilizar menu de três riscos com destinos previsíveis para todas as áreas principais.

**Independent Test**: A partir do dashboard, abrir o menu, acessar cada destino e retornar ao overview sem perder a sessão.

### Tests for User Story 2

- [ ] T016 [P] [US2] Criar teste de estado do menu em `tests/Finance.Android.Tests/Navegacao/MenuPrincipalTests.cs`, cobrindo abertura, fechamento, item selecionado e indicação de pendências.

### Implementation for User Story 2

- [ ] T017 [US2] Implementar `MenuPrincipal` em `src/Finance.Android/Telas/MenuPrincipal.cs` com grupos Overview, Open Finance, Registros, Configurações e Sessão, incluindo “Sair”.
- [ ] T018 [US2] Integrar o menu de três riscos em `src/Finance.Android/Telas/TelaBase.cs` e `src/Finance.Android/Telas/DashboardActivity.cs`, com navegação para dashboard, `OpenFinanceActivity`, `RevisaoActivity`, `PerfilActivity` e preferências.
- [ ] T019 [US2] Adicionar indicador de pendências e retorno ao dashboard em `src/Finance.Android/Telas/MenuPrincipal.cs` e `src/Finance.Android/Telas/DashboardActivity.cs`, sem duplicar telas na pilha de navegação.
- [ ] T020 [US2] Reorganizar `src/Finance.Android/Telas/PerfilActivity.cs` para concentrar configurações e manter conexão bancária, captura, sessão e perfil acessíveis pelo menu.
- [X] T021 [US2] Criar a tela de configurações em `src/Finance.Android/Telas/PreferenciasActivity.cs`, com acesso às preferências visuais e ação de limpar/encerrar a sessão.

**Checkpoint**: O aplicativo pode ser explorado pelo menu sem depender da sequência antiga de botões do perfil.

---

## Phase 5: User Story 3 - Ações rápidas e atualização (Priority: P2)

**Goal**: Permitir conectar banco, atualizar dados e abrir pendências diretamente no dashboard.

**Independent Test**: Executar cada ação no dashboard e observar carregamento, sucesso, contagem importada ou erro preservando dados anteriores.

### Tests for User Story 3

- [ ] T022 [P] [US3] Criar testes de ações rápidas em `tests/Finance.Android.Tests/Apresentacao/DashboardActionsTests.cs`, cobrindo sucesso, ausência de conexões, falha `503` e prevenção de cliques duplicados.

### Implementation for User Story 3

- [X] T023 [US3] Adicionar cartões de ação rápida em `src/Finance.Android/Telas/DashboardActivity.cs` para “Conectar banco”, “Atualizar dados” e “Revisar pendências”.
- [X] T024 [US3] Implementar atualização coordenada de contas e transações em `src/Finance.Mobile.Core/Apresentacao/DashboardSyncService.cs`, usando os endpoints existentes e exibindo contagens. Extraído para núcleo portátil para testes; validado pelos cenários T035–T037, sem prometer atualização instantânea.
- [ ] T025 [US3] Exibir resultado por fonte e último sucesso em `src/Finance.Android/Telas/Componentes/SyncStatusCard.cs`, diferenciando concluído, parcial, indisponível e nunca sincronizado.
- [ ] T026 [US3] Integrar o fluxo existente de conexão Pluggy em `src/Finance.Android/Telas/DashboardActivity.cs`, sem expor API Key e sem alterar `ConectarOpenFinanceActivity.cs`.

**Checkpoint**: As operações mais comuns podem ser executadas em poucos toques e falhas não apagam o resumo anterior.

---

## Phase 6: User Story 4 - Preferências de visualização (Priority: P3)

**Goal**: Permitir ocultar valores, escolher tema e preservar preferências entre aberturas.

**Independent Test**: Alterar ocultação e tema, fechar/reabrir o aplicativo e confirmar aplicação consistente; sair e confirmar limpeza visual.

### Tests for User Story 4

- [ ] T027 [P] [US4] Criar testes de persistência de preferências em `tests/Finance.Android.Tests/Preferencias/DisplayPreferencesStoreTests.cs`, garantindo persistência, valores padrão e limpeza sem armazenar dados financeiros.

### Implementation for User Story 4

- [X] T028 [US4] Implementar controles de ocultação de valores e tema em `src/Finance.Android/Telas/PreferenciasActivity.cs`, persistindo as escolhas no `DisplayPreferencesStore`.
- [ ] T029 [US4] Aplicar `ocultarValores` e `tema` no dashboard, menu e cartões em `src/Finance.Android/Telas/DashboardActivity.cs`, `src/Finance.Android/Telas/MenuPrincipal.cs` e `src/Finance.Android/Telas/Componentes/DashboardCards.cs`.
- [X] T030 [US4] Limpar conteúdo financeiro e preferências de seção ao sair em `src/Finance.Android/Telas/PerfilActivity.cs`, `src/Finance.Android/MainActivity.cs` e `src/Finance.Android/Preferencias/DisplayPreferencesStore.cs`.

**Checkpoint**: Preferências de privacidade e aparência permanecem entre aberturas, mas nenhum valor fica visível após logout.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Validar a experiência completa, acessibilidade, desempenho e documentação.

- [ ] T031 [P] Atualizar `specs/008-dashboard-mobile/quickstart.md` com os nomes finais das telas, comandos de build e evidências de instalação no dispositivo.
- [ ] T032 [P] Atualizar `specs/008-dashboard-mobile/contracts/open-finance.md` com qualquer campo adicional realmente necessário; não adicionar endpoint sem requisito observável.
- [ ] T033 [P] Revisar textos, contraste, rótulos acessíveis, foco e áreas de toque em `src/Finance.Android/Telas/TelaBase.cs`, `DashboardActivity.cs`, `MenuPrincipal.cs` e `PreferenciasActivity.cs`.
- [ ] T034 Executar build Android, testes direcionados e validação manual descrita em `specs/008-dashboard-mobile/quickstart.md`; build e testes direcionados foram concluídos; validação visual final no aparelho ainda é necessária.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: Sem dependências; T001-T003 podem ser iniciadas em paralelo.
- **Foundational (Phase 2)**: Depende de Setup; T004-T007 podem ser paralelas após os modelos, e T008 depende de T007.
- **User Stories**: Dependem da Phase 2.
- **Polish**: Depende das histórias desejadas.

### User Story Dependencies

- **US1 (P1)**: Depende da Phase 2 e é o MVP; não depende de US2-US4.
- **US2 (P1)**: Depende de T008 e integra a entrada criada por US1.
- **US3 (P2)**: Depende de US1 e US2 para exibir ações no dashboard e navegar aos destinos.
- **US4 (P3)**: Depende de T001/T004 e integra todos os componentes visuais.

### Parallel Opportunities

- T001, T002 e T003 podem ser executadas em paralelo.
- T005 e T006 podem ser executadas em paralelo após T002.
- T009 e T010 podem ser executadas em paralelo.
- T016, T022 e T027 podem ser executadas em paralelo quando seus componentes existirem.
- T031-T033 podem ser executadas em paralelo após as histórias.

## Implementation Strategy

### MVP First

1. Completar Setup e Foundational.
2. Implementar US1: modelos, agregação, cartões e `DashboardActivity`.
3. Validar o dashboard no dispositivo Android com dados reais já sincronizados.
4. Parar para demonstração antes de avançar para o menu.

### Incremental Delivery

1. US1 entrega overview funcional.
2. US2 reorganiza a navegação sem remover capacidades existentes.
3. US3 adiciona ações rápidas e atualização coordenada.
4. US4 adiciona privacidade e aparência.
5. Phase 7 consolida acessibilidade, documentação e validação.

### Verification

- Cada tarefa concluída deve indicar a validação usada.
- O build alvo é `dotnet build .\src\Finance.Android\Finance.Android.csproj -c Debug -f net10.0-android /p:UseSharedCompilation=false`.
- Testes de backend não devem receber alterações de contrato sem necessidade comprovada.

## Correções da revisão de 10/10/2026

- [X] T035 Extrair `DashboardSyncService` para `Finance.Mobile.Core/Apresentacao`, mantendo integração da Activity e testando falha por conta/fonte sem interromper demais contas.
- [X] T036 Preservar quantidade importada antes de falha parcial, detectar cursor restante e corrigir soma duplicada da mensagem do dashboard.
- [X] T037 Validar 39 testes Mobile.Core e build Android sem avisos; documentar em `../007-open-finance-pluggy/validation.md`.
- [ ] T038 Validar visualmente atualização completa/parcial no aparelho após configurar os vínculos pessoais. Compilação não substitui esta validação.
