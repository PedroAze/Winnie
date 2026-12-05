---

description: "Tarefas para o histórico financeiro filtrável"
---

# Tarefas: Histórico financeiro filtrável

**Entrada**: Artefatos em `specs/009-historico-transacoes/`

**Pré-requisitos**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/historico-transacoes.md` e `quickstart.md`.

**Testes**: Obrigatórios. A constituição exige xUnit por comportamento e o contrato trata isolamento de dados pessoais.

**Organização**: As tarefas estão agrupadas por história para permitir validar valor de forma incremental.

## Fase 1: Preparação

**Objetivo**: Confirmar o contrato e a posição dos pontos de extensão existentes antes da mudança.

- [ ] T001 Revisar e manter alinhados `specs/009-historico-transacoes/contracts/historico-transacoes.md` e `specs/009-historico-transacoes/data-model.md` com os nomes finais do contrato antes de alterar código.
- [ ] T002 [P] Criar massa de testes com duas pessoas, conexões, contas e movimentações com datas, sinais, descrições, revisões e categorias variadas em `tests/Finance.Api.Tests/HistoricoTransacoesTests.cs`.

---

## Fase 2: Fundação

**Objetivo**: Criar a consulta paginada, validada e isolada que todas as histórias consomem.

- [ ] T003 Criar tipos internos de parâmetros e resposta para a consulta de histórico em `src/Finance.Api/Assistente/PluggyEndpoints.cs`, com `pagina` maior ou igual a 1 e `itensPorPagina` fixo em 25.
- [ ] T004 Criar a validação de período em `src/Finance.Api/Assistente/PluggyEndpoints.cs`, exigindo data inicial menor ou igual à data final e aplicando o padrão de 30 dias quando nenhuma data for informada.
- [ ] T005 Criar a projeção comum de movimentação, conta e conexão em `src/Finance.Api/Assistente/PluggyEndpoints.cs`, mantendo `Valor` como `decimal`, moeda, dados de origem mascarados e sem expor identificadores externos, tokens, números completos ou saldo.
- [ ] T005a Criar `GET /api/assistente/open-finance/historico/opcoes-filtro` em `src/Finance.Api/Assistente/PluggyEndpoints.cs`, retornando somente opções de instituição, produto e categoria que pertençam à pessoa autenticada.

**Marco**: A base permite adicionar o endpoint sem alterar o domínio nem escrever na base.

---

## Fase 3: História de usuário 1 — Consultar o histórico consolidado (Prioridade: P1) 🎯 MVP

**Objetivo**: A pessoa vê suas próprias movimentações consolidadas em páginas de 25 itens, ordenadas e com o produto e a instituição de origem.

**Teste independente**: Com duas contas ou cartões da mesma pessoa e mais de 25 movimentações, a primeira e a segunda página retornam somente dados dela, sem itens repetidos, em ordem de data decrescente e identificador estável.

### Testes da história 1

- [ ] T006 [P] [US1] Escrever testes xUnit para primeira página, metadados, total, ordem estável e página seguinte sem repetição em `tests/Finance.Api.Tests/HistoricoTransacoesTests.cs`.
- [ ] T007 [P] [US1] Escrever testes xUnit para lista vazia, ausência de campos opcionais de origem e garantia de que a consulta não grava nem sincroniza dados em `tests/Finance.Api.Tests/HistoricoTransacoesTests.cs`.
- [ ] T008 [P] [US1] Escrever testes xUnit para isolamento entre duas pessoas, inclusive identificadores diretos de conta e conexão em `tests/Finance.Api.Tests/HistoricoTransacoesTests.cs`.

### Implementação da história 1

- [ ] T009 [US1] Implementar `GET /api/assistente/open-finance/historico/transacoes` em `src/Finance.Api/Assistente/PluggyEndpoints.cs`, iniciando por `PessoaId` da sessão e juntando transação, conta e conexão locais.
- [ ] T010 [US1] Aplicar ordenação por `Data` decrescente e `Id` como desempate, contagem do resultado e paginação de 25 itens no endpoint em `src/Finance.Api/Assistente/PluggyEndpoints.cs`.
- [ ] T011 [US1] Retornar os campos e metadados definidos em `specs/009-historico-transacoes/contracts/historico-transacoes.md` a partir de `src/Finance.Api/Assistente/PluggyEndpoints.cs`.
- [ ] T012 [US1] Criar `HistoricoActivity` em `src/Finance.Android/Telas/HistoricoActivity.cs` para solicitar a primeira página, mostrar carregamento, lista, origem, moeda, entrada/saída, vazio e indisponibilidade.
- [ ] T013 [US1] Adicionar a navegação **Movimentações** do dashboard para `HistoricoActivity` em `src/Finance.Android/Telas/DashboardActivity.cs`.
- [ ] T014 [US1] Adicionar os controles de página anterior e próxima, usando os metadados retornados e preservando o recorte atual, em `src/Finance.Android/Telas/HistoricoActivity.cs`.

**Marco**: O histórico consolidado paginado funciona no Android e pode ser demonstrado sem filtros adicionais.

---

## Fase 4: História de usuário 2 — Encontrar uma movimentação por busca e filtros (Prioridade: P2)

**Objetivo**: A pessoa restringe o histórico por período, origem, sentido, revisão, categoria e texto.

**Teste independente**: Uma massa variada retorna somente itens que atendem simultaneamente aos filtros fornecidos, enquanto filtros inválidos retornam um problema claro e nunca dados de terceiros.

### Testes da história 2

- [ ] T015 [P] [US2] Escrever testes xUnit para período inclusivo, intervalo invertido, `sentido` entrada/saída pelo sinal decimal e exclusão de valor zero quando há filtro de sentido em `tests/Finance.Api.Tests/HistoricoTransacoesTests.cs`.
- [ ] T016 [P] [US2] Escrever testes xUnit para instituição, conta, revisão, categoria e busca sem diferenciar maiúsculas/minúsculas nas descrições importada e pessoal em `tests/Finance.Api.Tests/HistoricoTransacoesTests.cs`.
- [ ] T017 [P] [US2] Escrever testes xUnit para página inválida, revisão/sentido desconhecidos e identificador de filtro não pertencente à pessoa em `tests/Finance.Api.Tests/HistoricoTransacoesTests.cs`.

### Implementação da história 2

- [ ] T018 [US2] Implementar validação e aplicação dos filtros de período, instituição, conta, sentido, revisão, categoria e busca no endpoint em `src/Finance.Api/Assistente/PluggyEndpoints.cs`.
- [ ] T019 [US2] Fazer o endpoint devolver `dados_invalidos` para valores inválidos e `nao_encontrado` para instituição/conta que não pertençam à pessoa em `src/Finance.Api/Assistente/PluggyEndpoints.cs`.
- [ ] T020 [US2] Incluir os filtros efetivamente aplicados na resposta do endpoint em `src/Finance.Api/Assistente/PluggyEndpoints.cs`.
- [ ] T021 [US2] Adicionar busca por texto, período e seletor de entrada/saída na tela em `src/Finance.Android/Telas/HistoricoActivity.cs`, reiniciando a navegação na página 1 a cada alteração.
- [ ] T022 [US2] Consumir as opções de filtro e adicionar filtros de instituição, produto, revisão e categoria disponíveis para a própria pessoa em `src/Finance.Android/Telas/HistoricoActivity.cs`, sem criar ou editar categorias/revisões.

**Marco**: A pessoa encontra uma movimentação por critérios combinados e entende qualquer erro de filtro.

---

## Fase 5: História de usuário 3 — Entender o recorte consultado (Prioridade: P3)

**Objetivo**: A pessoa sabe o total, página, período e filtros ativos, e pode limpar o recorte sem criar confusão sobre sincronização.

**Teste independente**: Com filtros ativos, a tela mostra recorte e total; ao limpar, retorna à primeira página com o período padrão, sem chamadas de escrita.

### Testes da história 3

- [ ] T023 [P] [US3] Escrever testes xUnit para resposta de filtros efetivos, total, páginas anterior/próxima e consulta somente leitura em `tests/Finance.Api.Tests/HistoricoTransacoesTests.cs`.

### Implementação da história 3

- [ ] T024 [US3] Exibir total, página, período padrão/selecionado e resumo de filtros ativos em `src/Finance.Android/Telas/HistoricoActivity.cs`.
- [ ] T025 [US3] Adicionar ação clara para limpar todos os filtros e voltar à página 1 em `src/Finance.Android/Telas/HistoricoActivity.cs`.
- [ ] T026 [US3] Distinguir mensagens de lista vazia, filtro inválido e indisponibilidade da API em `src/Finance.Android/Telas/HistoricoActivity.cs`.

**Marco**: A pessoa consegue interpretar corretamente uma visão parcial do histórico.

---

## Fase 6: Polimento e validação

- [ ] T027 [P] Atualizar o mapa de rotas e fluxos em `docs/rotas-e-fluxos.md` com o histórico consolidado, seus filtros e o aviso de dados importados.
- [ ] T028 [P] Atualizar o guia de uso em `docs/guia-de-uso.md` explicando a tela **Movimentações**, paginação e como limpar filtros.
- [ ] T029 Executar `dotnet test tests/Finance.Api.Tests/Finance.Api.Tests.csproj` e registrar resultado em `specs/009-historico-transacoes/quickstart.md` ou em uma evidência de validação da funcionalidade.
- [ ] T030 Executar `dotnet build src/Finance.Api/Finance.Api.csproj` e `dotnet build src/Finance.Android/Finance.Android.csproj`, corrigindo erros ou avisos novos nos arquivos envolvidos.
- [ ] T031 Validar manualmente no Android com mais de 25 movimentações em `specs/009-historico-transacoes/quickstart.md`: primeira página, próxima, busca, filtro de saída, lista vazia, limpar filtros e confirmação de que consultar não sincroniza nada.

## Dependências e ordem de execução

- A Fase 1 precede a Fase 2.
- A Fase 2 bloqueia a implementação das histórias.
- A US1 é o MVP e deve ser concluída antes da interface de filtros da US2.
- A US2 depende do endpoint consolidado da US1, mas seus testes podem ser escritos em paralelo com a implementação visual da US1.
- A US3 depende da resposta com metadados da US1 e do estado de filtros da US2.
- A Fase 6 depende das histórias desejadas concluídas.

## Oportunidades de execução paralela

- T002 pode ocorrer em paralelo com a leitura de contrato da T001.
- T006, T007 e T008 podem ser preparados em paralelo porque cobrem comportamentos diferentes no mesmo arquivo; ao aplicar as alterações, devem ser consolidados em uma única edição.
- T015, T016 e T017 seguem a mesma regra para os testes de filtro.
- T012 e T013 podem ser implementados em paralelo somente se a navegação final for integrada depois.
- T027 e T028 podem ser feitos em paralelo após a conclusão da interface.

## Estratégia de entrega

1. Entregar a US1: página inicial e navegação de páginas com dados consolidados.
2. Validar testes e Android com o volume real já importado.
3. Acrescentar a US2: filtros e busca.
4. Acrescentar a US3: transparência do recorte e limpeza.
5. Executar compilação, testes e roteiro completo de validação antes de considerar a funcionalidade concluída.
