# Tarefas: telas do Winnie em .NET MAUI

Regra de cada tela (US3): **(a)** listar os comportamentos da Activity atual; **(b)** extrair para o `Finance.Mobile.Core` o que não é desenho, com testes; **(c)** a Activity antiga usa a extração e é validada no celular; **(d)** escrever a página Blazor e os testes bUnit; **(e)** validar no celular com os comportamentos da lista (a). Cada tela vai num PR próprio.

Decisões D1 (Blazor Hybrid), D3 (lado a lado) e D6 (CSS próprio) de [research.md](research.md) confirmadas pelo Pedro em 13/12/2026.

## Fase 1 — Fundação

- [X] T001 Instalar o workload `maui-android` e registrar o comando no `quickstart.md` desta spec.
- [X] T002 Criar `src/Finance.App.Ui` (`razorclasslib`, net10.0), `src/Finance.App` (`maui-blazor`, só Android, `ApplicationId` `br.com.finance.winnie`, nome "Winnie") e `tests/Finance.App.Ui.Tests` (xUnit + `bunit` via `Directory.Packages.props`); adicionar ao `Finance.sln`.
- [X] T003 CI: passo `dotnet test tests/Finance.App.Ui.Tests`; job de build do `Finance.App` com workload; medir o tempo do job e decidir se ele vira obrigatório (D5). *Medido no PR #24: `app-android` 4m28s–4m47s, `app-ui` cerca de 30 s, em paralelo com o backend (3m33s–5m02s). Como não aumenta o tempo total, roda em todo push, sem filtro por caminho.*
- [X] T004 Verificar o efeito de duas sessões: entrar em um app não afeta o outro; sair encerra os dois (`IdentityEndpoints`, `/logout` chama `UpdateSecurityStampAsync`). Registrado no `plan.md` e na US1; aceito pelo Pedro com a D3.
- [ ] T005 `SecureTokenStore : ITokenStore` em `src/Finance.App` com o armazenamento seguro do MAUI; teste no aparelho: entrar, fechar o app e reabrir ainda logado. *Implementado; o teste no aparelho depende do login e fica na T011.*
- [ ] T006 `HttpClient` do app novo apontando para `https://localhost:5081/api/assistant/`, com o certificado local e o `network_security_config` (os mesmos arquivos de `.local/` que o `Finance.Android.csproj` usa). *Implementado; a primeira chamada real à API acontece no login (T011).*
- [X] T007 Tema em `src/Finance.App.Ui/wwwroot/css/theme.css` com variáveis de cor, fonte e espaçamento (SC-004).
- [X] T008 Componentes base com testes bUnit: `Card`, `Money` (formata `decimal` e respeita ocultar valores), `PrimaryButton` (desabilita enquanto a ação roda), `StatusMessage` (usa `FailureMessage`), `AmountRow`. A formatação de valores foi para `Finance.Mobile.Core/Presentation/AmountText` (FR-002), com testes.

## Fase 2 — Login (US1)

- [ ] T009 Página de login sobre `AssistantClient.SignIn`, com estado de carregando e mensagem de falha; testes bUnit (sucesso, credencial errada, API fora).
- [ ] T010 Navegação: sem sessão abre o login; com sessão abre o painel; "Sair" volta ao login.
- [ ] T011 Validar no celular os 4 critérios da US1, com os dois apps instalados.

## Fase 3 — Dashboard (US2)

- [ ] T012 Listar os comportamentos da `DashboardActivity` (carregar, sincronizar, falha parcial por conta, dados desatualizados, fluxo mensal por fonte e modo, ocultar valores, menu).
- [ ] T013 Extrair de `DashboardActivity.Load` e `LoadMonthlyFlow` para o `Finance.Mobile.Core` a leitura de contas e conexões, a sincronização e o fluxo mensal (`MonthlyFlow` e `FlowSource` deixam de ser privados da tela); testes xUnit com respostas simuladas da API, incluindo falha parcial e API fora.
- [ ] T014 A `DashboardActivity` passa a usar a extração; validar no celular que nada mudou.
- [ ] T015 Página do painel em Blazor sobre a mesma lógica; testes bUnit dos estados (carregando, com dados, desatualizado, valores ocultos).
- [ ] T016 Menu do app novo mostra só telas migradas (US2 critério 5).
- [ ] T017 Medir a abertura do painel nos dois apps (SC-003) e registrar no `plan.md`.

## Fase 4 — Demais telas (US3), na ordem de uso

Cada item aplica a regra (a)–(e) do topo.

- [ ] T018 Histórico (`HistoryActivity`) e Detalhe da transação (`TransactionDetailActivity`).
- [ ] T019 Análise por categoria (`CategoryAnalysisActivity`).
- [ ] T020 Regras de categoria (`CategoryRulesActivity`).
- [ ] T021 Contas (`OpenFinanceActivity`).
- [ ] T022 Conectar banco (`ConnectOpenFinanceActivity`): página MAUI em XAML com `WebView` (D4); validar a conexão de um banco real de ponta a ponta.
- [ ] T023 Perfil (`ProfileActivity`) e Preferências (`PreferencesActivity`).
- [ ] T024 Cadastro (`SignUpActivity`) e Recuperação de senha (`PasswordRecoveryActivity`).

Não migram: `ReviewActivity` e `SourcesActivity` (captura descontinuada).

## Fase 5 — Aposentadoria (US4)

- [ ] T025 Conferir o SC-001: todas as telas da Fase 4 validadas no celular.
- [ ] T026 Remover `src/Finance.Android` e `tests/Finance.Android.Tests` da solução e do repositório; desinstalar `br.com.finance.assistente` do celular.
- [ ] T027 Atualizar `entenda-o-winnie.md`, `guia-do-codigo.md`, README (inglês e português), `proximos-passos.md` e regerar o catálogo.
- [ ] T028 Conferir o SC-002 (contagem de testes) e o SC-005 (busca por `HttpClient`, `JsonElement` e `GetProperty` em `src/Finance.App*`).
