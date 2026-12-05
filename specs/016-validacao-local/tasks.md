# Tarefas: validação local e documentação atualizada

**Entrada**: artefatos em `specs/016-validacao-local/`  
**Pré-requisitos**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/`

## Fase 1 — Fundação compartilhada

- [x] T001 Registrar os perfis `assistente-local` e `laboratorio-sqlserver` em `specs/016-validacao-local/contracts/perfis-validacao.md` e no quickstart.
- [x] T002 Atualizar `tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs` para criar/remover somente bases PostgreSQL descartáveis `finance_tests_<guid>` usando `FINANCE_TEST_POSTGRES`.
- [x] T003 Atualizar `tests/Finance.Api.Tests/Assistente/PostgreSqlAssistenteFixture.cs` para reutilizar a fixture principal e evitar duas implementações de ciclo de vida.
- [x] T004 Atualizar factories e testes dependentes em `tests/Finance.Api.Tests/Assistente/` para informarem `PostgreSql` e não consultarem tabelas do SQL Server.

**Marco**: testes do assistente podem rodar sem `FINANCE_TEST_SQLSERVER`.

---

## Fase 2 — US1: executar a validação principal localmente (P1)

**Objetivo**: um comando verifica pré-requisitos, usa PostgreSQL isolado e entrega um resultado compreensível.

**Teste independente**: com Docker e PostgreSQL local ativos, executar `tools/Testar-AssistenteLocal.ps1` e obter êxito sem usar a base pessoal.

- [x] T005 [US1] Criar testes/ajustes xUnit que comprovem a fixture PostgreSQL e cenários HTTP existentes em `tests/Finance.Api.Tests/Assistente/`.
- [x] T006 [US1] Criar `tools/Testar-AssistenteLocal.ps1` com validação de Docker, arquivo local, serviço PostgreSQL, variável temporária e artefatos em `.local/assistente-validation`.
- [x] T007 [US1] Fazer o script executar domínio, núcleo móvel e namespace do assistente, propagando falhas sem imprimir segredos.
- [x] T008 [US1] Executar o roteiro principal contra o PostgreSQL local e registrar resultado em `specs/016-validacao-local/validation.md`.

---

## Fase 3 — US2: distinguir o laboratório histórico (P2)

**Objetivo**: manter a validação SQL Server disponível, mas fora da trilha do assistente.

**Teste independente**: executar o roteiro do assistente sem variável SQL Server; invocar o roteiro do laboratório sem variável e receber orientação única.

- [x] T009 [US2] Criar `tools/Testar-LaboratorioSqlServer.ps1` que exige `FINANCE_TEST_SQLSERVER` administrativo e executa apenas os testes do laboratório.
- [x] T010 [US2] Verificar que o roteiro principal não consulta `FINANCE_TEST_SQLSERVER` e que o roteiro opcional falha de forma orientativa quando a configuração falta.

---

## Fase 4 — US3: documentação fiel ao produto (P3)

**Objetivo**: transformar a documentação de entrada em uma descrição correta do Winnie atual e de seus limites.

**Teste independente**: um leitor encontra as capacidades atuais e os comandos locais sem percorrer as specs históricas.

- [x] T011 [P] [US3] Atualizar `README.md` com o estado atual, PostgreSQL local e links para a validação 016.
- [x] T012 [P] [US3] Reescrever `docs/proximos-passos.md` separando entregue, validação pendente e próximos incrementos úteis.
- [x] T013 [US3] Conferir `specs/016-validacao-local/quickstart.md` contra os scripts finais e não incluir segredos.

---

## Fase 5 — Verificação final

- [x] T014 Executar `dotnet build Finance.Backend.slnf` com artefatos isolados e os dois perfis de validação aplicáveis.
- [x] T015 Atualizar `specs/016-validacao-local/tasks.md` e `validation.md` com evidências, itens concluídos e limitações reais.

## Dependências

`T001–T004` → `T005–T008` → `T009–T010`; a documentação `T011–T013` pode começar após T001, e a validação final depende de todas as tarefas anteriores.

