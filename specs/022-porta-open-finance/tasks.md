# Tarefas: porta neutra para o provedor de Open Finance

Um PR. Cada tarefa termina com os testes passando.

- [ ] T001 Porta e tipos neutros em `Finance.Infrastructure/OpenFinance`: `IOpenFinanceProvider`, `ProviderConnection`, `ProviderAccount`, `ProviderTransaction`, `ProviderTransactionPage`, `OpenFinanceProviderException`.
- [ ] T002 Adaptador `PluggyProvider` (sobre `IPluggyClient`), com o dono resolvido nele (D2). Testes do adaptador (critério 3).
- [ ] T003 `ProviderTransactionReader` no lugar do `PluggyTransactionReader`, com os mesmos limites (cursor repetido, limite de páginas).
- [ ] T004 `OpenFinanceOwnership` e `OpenFinanceService` usam a porta.
- [ ] T005 Endpoints (`Connections`, `Sync`) e `OpenFinanceOwnershipFilter` usam a porta; `PluggyUnavailable` vira `ProviderUnavailable` (mesmas mensagens e status).
- [ ] T006 Testes da API: dublê da porta no lugar do `PluggyFake`.
- [ ] T007 Conferir o critério 2 por busca, atualizar o README (decisão de design) e o catálogo de decisões.
