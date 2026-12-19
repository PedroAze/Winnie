# Tarefas: porta neutra para o provedor de Open Finance

Um PR. Cada tarefa termina com os testes passando.

- [X] T001 Porta e tipos neutros em `Finance.Infrastructure/OpenFinance`: `IOpenFinanceProvider`, `ProviderConnection`, `ProviderAccount`, `ProviderTransaction`, `ProviderTransactionPage`, `OpenFinanceProviderException`.
- [X] T002 Adaptador `PluggyProvider` (sobre `IPluggyClient`), com o dono resolvido nele (D2). Testes do adaptador (critério 3).
- [X] T003 `ProviderTransactionReader` no lugar do `PluggyTransactionReader`, com os mesmos limites (cursor repetido, limite de páginas).
- [X] T004 `OpenFinanceOwnership` e `OpenFinanceService` usam a porta.
- [X] T005 Endpoints (`Connections`, `Sync`) e `OpenFinanceOwnershipFilter` usam a porta; `PluggyUnavailable` vira `ProviderUnavailable` (mesmas mensagens e status).
- [X] T006 Testes da API: continuam com o `PluggyFake` por baixo do adaptador real (D4); reescritos só os da regra de dono e do leitor. 9 testes novos do adaptador.
- [X] T007 Conferir o critério 2 por busca e registrar a decisão de design no README.
