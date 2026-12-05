---

description: "Task list for Open Finance Pluggy integration"
---

# Tasks: Conexão Open Finance pelo Meu Pluggy

**Input**: Design documents from `specs/007-open-finance-pluggy/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/http.md`,
`quickstart.md`

**Organization**: Tasks are grouped by user story so each story can be implemented and tested
as an independent increment.

## Phase 1: Setup

**Purpose**: preparar a estrutura da funcionalidade sem adicionar credenciais ou dados reais.

- [X] T001 [P] Registrar a configuração local `Pluggy:ClientId`, `Pluggy:ClientSecret` e URL base somente em User Secrets e atualizar `src/Finance.Api/Program.cs` sem inserir valores sensíveis
- [ ] T002 [P] Criar fixtures JSON fictícios de autenticação, conexões, contas e transações em `tests/Finance.Api.Tests/Fixtures/Pluggy`
- [ ] T003 [P] Documentar pré-requisitos e limites pessoais da integração em `docs/guia-de-uso.md` e `docs/guia-do-codigo.md`

---

## Phase 2: Foundational

**Purpose**: infraestrutura compartilhada que bloqueia as histórias.

- [X] T004 Criar o contrato de cliente Pluggy para autenticação, itens, contas e transações paginadas em `src/Finance.Infrastructure/Pluggy/IPluggyClient.cs`
- [X] T005 Implementar autenticação server-side via `POST /auth`, cache temporário em memória, invalidação em 401 e mensagens sem segredos em `src/Finance.Infrastructure/Pluggy/PluggyClient.cs`
- [ ] T006 [P] Criar conversores que validem identificadores, estados, BRL, `decimal` com no máximo duas casas e datas externas em `src/Finance.Infrastructure/Pluggy/PluggyMappers.cs`
- [X] T007 [P] Criar testes unitários do cliente Pluggy para autenticação, cache e renovação após 401 em `tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs`
- [ ] T008 Criar entidades de persistência para conexão, conta externa, transação externa e sincronização em `src/Finance.Infrastructure/Assistente/Persistence`
- [X] T009 Configurar chaves, índices compostos por pessoa/conexão/conta/transação, estados e relações isoladas em `src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs`
- [X] T010 Criar migração do banco pessoal sem alterar migrações do laboratório em `src/Finance.Infrastructure/Assistente/Migrations`
- [ ] T011 [P] Criar testes de isolamento e constraints das entidades externas em `tests/Finance.Api.Tests/Assistente/OpenFinancePersistenciaTests.cs`

**Checkpoint**: autenticação, tradução, persistência e isolamento estão prontos; histórias
podem ser implementadas em sequência ou em paralelo conforme as dependências indicadas.

---

## Phase 3: User Story 1 — Consultar minhas conexões autorizadas (P1) 🎯 MVP

**Goal**: pessoa autenticada consulta somente seus Items Meu Pluggy com instituição, estado e atualização.

**Independent Test**: usando fixtures de três instituições, uma pessoa recebe apenas suas
conexões; pessoa sem conexões recebe lista vazia; erro do provedor retorna mensagem segura.

### Tests

- [ ] T012 [P] [US1] Criar teste de contrato para `GET /api/assistente/open-finance/conexoes` com três conexões fictícias em `tests/Finance.Api.Tests/Assistente/OpenFinanceConexoesTests.cs`
- [ ] T013 [P] [US1] Testar lista vazia, indisponibilidade, autorização expirada e ausência de segredos em `tests/Finance.Api.Tests/Assistente/OpenFinanceConexoesTests.cs`
- [ ] T014 [P] [US1] Testar que duas pessoas não conseguem consultar a conexão da outra em `tests/Finance.Api.Tests/Assistente/OpenFinanceIsolamentoTests.cs`

### Implementation

- [X] T015 [US1] Modelar `PluggyItem` e converter instituição, estado e última atualização sem expor payload bruto em `src/Finance.Infrastructure/Pluggy/PluggyContracts.cs`
- [X] T016 [US1] Implementar consulta de Items e tradução para conexões pertencentes à pessoa em `src/Finance.Infrastructure/Assistente/OpenFinanceService.cs`
- [X] T017 [US1] Implementar `GET /api/assistente/open-finance/conexoes` com os códigos 200/503 do contrato em `src/Finance.Api/Assistente/PluggyEndpoints.cs`
- [X] T018 [US1] Registrar serviço, cliente HTTP e opções Pluggy somente no modo Assistente em `src/Finance.Api/Program.cs`
- [X] T019 [US1] Atualizar contrato e instruções de validação da consulta em `specs/007-open-finance-pluggy/contracts/http.md` e `specs/007-open-finance-pluggy/quickstart.md`

**Checkpoint**: US1 é o MVP; a conexão real pode ser validada antes de importar transações.

---

## Phase 4: User Story 2 — Sincronizar contas e transações em modo somente leitura (P1)

**Goal**: importar contas e transações paginadas, registrando tentativa, estado, período e último sucesso.

**Independent Test**: uma sincronização com fixtures de contas/transações retorna 202, grava
resultado e mantém dados anteriores quando uma página falha.

### Tests

- [ ] T020 [P] [US2] Testar `POST /api/assistente/open-finance/sincronizacoes` e estado posterior em `tests/Finance.Api.Tests/Assistente/OpenFinanceSincronizacaoTests.cs`
- [ ] T021 [P] [US2] Testar paginação por cursor, período máximo de 365 dias, transação pendente e falha parcial em `tests/Finance.Api.Tests/Assistente/OpenFinanceSincronizacaoTests.cs`
- [ ] T022 [P] [US2] Testar que nenhuma chamada de escrita financeira é enviada ao cliente Pluggy em `tests/Finance.Api.Tests/Pluggy/PluggyReadOnlyContractTests.cs`

### Implementation

- [X] T023 [US2] Implementar contratos de contas e transações v2 com paginação por cursor em `src/Finance.Infrastructure/Pluggy/PluggyContracts.cs`
- [ ] T024 [US2] Implementar sincronização com registro de início/fim, contagens, resultado e erro seguro em `src/Finance.Infrastructure/Assistente/OpenFinanceSyncService.cs`
- [X] T025 [US2] Persistir contas e transações com `TransactionId` obrigatório no contexto da conexão e valor `decimal` validado em `src/Finance.Infrastructure/Assistente/Persistence`
- [ ] T026 [US2] Implementar `POST /api/assistente/open-finance/sincronizacoes` retornando 202 e `GET /api/assistente/open-finance/sincronizacoes/{id}` em `src/Finance.Api/Assistente/PluggyEndpoints.cs`
- [ ] T027 [US2] Preservar último sucesso e dados anteriores quando o resultado for parcial, falha ou autorização expirada em `src/Finance.Infrastructure/Assistente/OpenFinanceSyncService.cs`

---

## Phase 5: User Story 3 — Evitar duplicidade e preservar a origem (P1)

**Goal**: sincronizações repetidas são idempotentes e não sobrescrevem campos pessoais.

**Independent Test**: repetir o mesmo fixture mantém uma transação; uma nova transação entra
uma vez; categoria/descrição editadas permanecem após atualização externa.

### Tests

- [ ] T028 [P] [US3] Testar idempotência por conexão, conta e `TransactionId` em `tests/Finance.Api.Tests/Assistente/OpenFinanceDeduplicacaoTests.cs`
- [ ] T029 [P] [US3] Testar duas transações iguais em valor/data/descrição com identificadores diferentes em `tests/Finance.Api.Tests/Assistente/OpenFinanceDeduplicacaoTests.cs`
- [ ] T030 [P] [US3] Testar preservação de categoria e descrição pessoais após nova sincronização em `tests/Finance.Api.Tests/Assistente/OpenFinanceDeduplicacaoTests.cs`

### Implementation

- [ ] T031 [US3] Criar índice único e atualização de campos de origem sem sobrescrever campos pessoais em `src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs`
- [ ] T032 [US3] Implementar upsert idempotente com tratamento de concorrência e reentrega em `src/Finance.Infrastructure/Assistente/OpenFinanceSyncService.cs`
- [ ] T033 [US3] Criar contrato de listagem de transações candidatas com origem, estado e revisão em `src/Finance.Api/Assistente/PluggyEndpoints.cs`
- [ ] T034 [US3] Implementar `GET /api/assistente/open-finance/transacoes` com filtros de conexão, conta, período, estado e revisão em `src/Finance.Api/Assistente/PluggyEndpoints.cs`

---

## Phase 6: User Story 4 — Revisar o que foi importado antes de usar nos resumos (P2)

**Goal**: pessoa distingue dados Open Finance, notificações e casos que exigem conciliação.

**Independent Test**: fixtures de transferência, estorno, pendência e compra/pagamento de
fatura mostram estado explícito e não entram em totais confirmados sem revisão.

### Tests

- [ ] T035 [P] [US4] Testar estados pendente, estornado, removido e transferência sem confirmação automática em `tests/Finance.Api.Tests/Assistente/OpenFinanceRevisaoTests.cs`
- [ ] T036 [P] [US4] Testar sinalização de possível duplicidade entre Open Finance e notificação em `tests/Finance.Api.Tests/Assistente/OpenFinanceRevisaoTests.cs`
- [ ] T037 [P] [US4] Testar que totais continuam descritos como registros disponíveis, nunca como saldo oficial, em `tests/Finance.Api.Tests/Assistente/OpenFinanceRevisaoTests.cs`

### Implementation

- [X] T038 [US4] Implementar classificação de estado, tipo e necessidade de conciliação sem inventar dados ausentes em `src/Finance.Infrastructure/Assistente/OpenFinanceReviewService.cs`
- [ ] T039 [US4] Integrar candidatos Open Finance sem reutilizar `ObservacaoId` obrigatório de notificações em `src/Finance.Infrastructure/Assistente/Persistence`
- [ ] T040 [US4] Expor ação de revisão e resposta com origem, período, estado e aviso de cobertura em `src/Finance.Api/Assistente/PluggyEndpoints.cs`
- [ ] T041 [US4] Atualizar documentação de revisão, duplicidades e diferença entre total observado e saldo bancário em `docs/guia-de-uso.md`

---

## Phase 7: Polish & Cross-Cutting Concerns

- [ ] T042 [P] Atualizar `specs/007-open-finance-pluggy/data-model.md`, `contracts/http.md` e `quickstart.md` para refletir decisões finais
- [ ] T043 [P] Revisar logs para garantir que tokens, segredos e payloads bancários nunca sejam registrados em `src/Finance.Infrastructure/Pluggy` e `src/Finance.Api/Assistente`
- [ ] T044 Executar build e testes direcionados conforme `specs/007-open-finance-pluggy/quickstart.md`
- [ ] T045 Executar análise de problemas e revisar isolamento, precisão decimal e chamadas somente leitura em todos os arquivos alterados

---

## Dependencies & Execution Order

### Phase Dependencies

- Setup não depende de outra fase.
- Foundational depende de Setup e bloqueia todas as histórias.
- US1 depende de Foundational e é o MVP.
- US2 depende de US1 para usar conexões persistidas.
- US3 depende de US2 para tornar a sincronização idempotente.
- US4 depende de US2 e US3 para revisar transações importadas e duplicidades.
- Polish depende das histórias desejadas.

### Parallel Opportunities

- T001–T003 podem executar em paralelo.
- T006–T007 e T011 podem executar em paralelo após os contratos-base.
- T012–T014 são testes independentes da US1.
- T020–T022 são testes independentes da US2.
- T028–T030 e T035–T037 são conjuntos de testes paralelizáveis.
- T042–T043 podem executar em paralelo.

### Suggested MVP

Entregar primeiro a US1: consultar e validar as conexões reais do Meu Pluggy sem importar
transações. Depois avançar para US2, US3 e US4 em incrementos validados.

## Implementation Strategy

1. Preparar fixtures e contratos sem dados reais.
2. Completar fundação de autenticação, persistência e isolamento.
3. Entregar US1 e validar Nubank, Itaú e Bradesco.
4. Implementar sincronização somente leitura.
5. Garantir idempotência e preservação de campos pessoais.
6. Só depois habilitar revisão/conciliação e qualquer uso em resumos.

## Correções da revisão de 10/10/2026

- [X] T046 Validar dono externo e fallback administrativo por item em `PropriedadeOpenFinance`, cadastro, listagem e filtro de acesso; testar duas pessoas e vínculos antigos inválidos.
- [X] T047 Substituir corte de 20 páginas por leitura completa, detectar ciclos e testar rollback/reimportação em `LeitorTransacoesPluggy` e endpoints.
- [X] T048 Remover corpo de erro externo de logs/exceções e descartar respostas HTTP no `PluggyClient`.
- [X] T049 Corrigir execução das migrations em banco novo e seleção explícita de modo nas fixtures; executar suíte API completa. Evidência em `validation.md`.
- [X] T050 Documentar arquitetura, catálogo de arquivos/métodos, contratos e limites em `docs/entenda-o-winnie.md`, `docs/catalogo/` e `docs/rotas-e-fluxos.md`.
- [ ] T051 Validar manualmente no Android com a API reiniciada; não marcar por compilação. Em 12/10/2026 a API respondeu e o APK estava pronto, mas o aparelho estava desconectado.
- [X] T052 Confirmar perfil de teste, configurar quatro vínculos legados nos User Secrets e validar metadados de propriedade no provedor. Concluído em 12/10/2026; sem modificar dados bancários.
