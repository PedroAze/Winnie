# Tarefas: Categorias e conciliação de movimentações

## Ordem e dependências

US1 é a base. US2 e US3 dependem do detalhe criado em US1.

### Fase 1 — Fundação

- [x] T001 Registrar contrato de revisão e categorias iniciais em `specs/011-categorias-conciliacao/plan.md`
- [ ] T002 Criar testes xUnit para leitura e revisão isolada em `tests/Finance.Api.Tests/Assistente`

### Fase 2 — US1: detalhe e categoria

- [x] T003 [US1] Validar categorias iniciais no endpoint em `src/Finance.Api/Assistente/PluggyEndpoints.cs`
- [ ] T004 [US1] Expor detalhe de movimentação própria em `src/Finance.Api/Assistente/PluggyEndpoints.cs`
- [x] T005 [US1] Criar tela de detalhe e seleção de categoria em `src/Finance.Android/Telas`
- [x] T006 [US1] Abrir o detalhe a partir do histórico em `src/Finance.Android/Telas/HistoricoActivity.cs`

### Fase 3 — US2 e US3: revisão pessoal e conciliação

- [x] T007 [US2] Permitir editar e limpar descrição pessoal em `src/Finance.Android/Telas`
- [x] T008 [US3] Permitir alterar decisão de conciliação em `src/Finance.Android/Telas`
- [x] T009 [US2] [US3] Atualizar o registro preservando dados importados em `src/Finance.Api/Assistente/PluggyEndpoints.cs`

### Fase 4 — Validação

- [ ] T010 Executar testes da funcionalidade e compilação da API em `tests/Finance.Api.Tests`
- [x] T011 Compilar e validar o fluxo Android em `src/Finance.Android`
