# Tarefas: telas do Winnie em .NET MAUI

Regra de cada tela (US3): **(a)** listar os comportamentos da Activity atual; **(b)** extrair para o `Finance.Mobile.Core` o que não é desenho, com testes; **(c)** a Activity antiga usa a extração e é validada no celular; **(d)** escrever a página Blazor e os testes bUnit; **(e)** validar no celular com os comportamentos da lista (a). Cada tela vai num PR próprio.

Decisões D1 (Blazor Hybrid), D3 (lado a lado) e D6 (CSS próprio) de [research.md](research.md) confirmadas pelo Pedro em 13/12/2026.

## Fase 1 — Fundação

- [X] T001 Instalar o workload `maui-android` e registrar o comando no `quickstart.md` desta spec.
- [X] T002 Criar `src/Finance.App.Ui` (`razorclasslib`, net10.0), `src/Finance.App` (`maui-blazor`, só Android, `ApplicationId` `br.com.finance.winnie`, nome "Winnie") e `tests/Finance.App.Ui.Tests` (xUnit + `bunit` via `Directory.Packages.props`); adicionar ao `Finance.sln`.
- [X] T003 CI: passo `dotnet test tests/Finance.App.Ui.Tests`; job de build do `Finance.App` com workload; medir o tempo do job e decidir se ele vira obrigatório (D5). *Medido no PR #24: `app-android` 4m28s–4m47s, `app-ui` cerca de 30 s, em paralelo com o backend (3m33s–5m02s). Como não aumenta o tempo total, roda em todo push, sem filtro por caminho.*
- [X] T004 Verificar o efeito de duas sessões: entrar em um app não afeta o outro; sair encerra os dois (`IdentityEndpoints`, `/logout` chama `UpdateSecurityStampAsync`). Registrado no `plan.md` e na US1; aceito pelo Pedro com a D3.
- [X] T005 `SecureTokenStore : ITokenStore` em `src/Finance.App` com o armazenamento seguro do MAUI; teste no aparelho: entrar, fechar o app e reabrir ainda logado. *Validado no S24 Ultra em 13/12/2026: o Pedro entrou, fechou e reabriu o app, que continuou logado.*
- [X] T006 `HttpClient` do app novo apontando para `https://localhost:5081/api/assistant/`, com o certificado local e o `network_security_config` (os mesmos arquivos de `.local/` que o `Finance.Android.csproj` usa). *Validado no mesmo teste: o login real passou pela API local com o certificado de `.local/`.*
- [X] T007 Tema em `src/Finance.App.Ui/wwwroot/css/theme.css` com variáveis de cor, fonte e espaçamento (SC-004).
- [X] T008 Componentes base com testes bUnit: `Card`, `Money` (formata `decimal` e respeita ocultar valores), `PrimaryButton` (desabilita enquanto a ação roda), `StatusMessage` (usa `FailureMessage`), `AmountRow`. A formatação de valores foi para `Finance.Mobile.Core/Presentation/AmountText` (FR-002), com testes.

## Fase 2 — Login (US1)

- [X] T009 Página de login sobre `AssistantClient.SignIn`, com estado de carregando e mensagem de falha; testes bUnit (sucesso, credencial errada, API fora). *Login usa o `SignInService` do Mobile.Core, o mesmo da `LoginActivity` (FR-002); de quebra corrigiu a mensagem de senha errada, que dizia "sessão expirou".*
- [X] T010 Navegação: sem sessão abre o login; com sessão abre o painel; "Sair" volta ao login. *`RequireSession` protege as telas; `Routes.Home`/`Routes.Login` em constantes.*
- [X] T011 Validar no celular os 4 critérios da US1, com os dois apps instalados. *No aparelho: critérios 1 e 2 (entrar e continuar logado). Critério 3 coberto por bUnit (senha errada, API fora) e pelo teste do `SignInService`; critério 4 pela leitura do código (T004). "Sair" não foi tocado no aparelho para não derrubar a sessão do app antigo.*

## Fase 3 — Dashboard (US2)

- [X] T012 Listar os comportamentos da `DashboardActivity` (carregar, sincronizar, falha parcial por conta, dados desatualizados, fluxo mensal por fonte e modo, ocultar valores, menu). *Lista em [dashboard.md](dashboard.md), com o destino de cada item no app novo.*
- [X] T013 Extrair de `DashboardActivity.Load` e `LoadMonthlyFlow` para o `Finance.Mobile.Core` a leitura de contas e conexões, a sincronização e o fluxo mensal (`MonthlyFlow` e `FlowSource` deixam de ser privados da tela); testes xUnit com respostas simuladas da API, incluindo falha parcial e API fora. *`DashboardLoader` e `MonthlyFlowService`, 23 testes novos.*
- [X] T014 A `DashboardActivity` passa a usar a extração; validar no celular que nada mudou. *Textos da tela capturados por `uiautomator` antes e depois: idênticos byte a byte. 427 → 298 linhas.*
- [X] T015 Página do painel em Blazor sobre a mesma lógica; testes bUnit dos estados (carregando, com dados, desatualizado, valores ocultos). *`DashboardPanel`, `AccountList`, `MonthlyFlowCard`; 8 testes bUnit. Validado no S24 com dados reais.*
- [X] T016 Menu do app novo mostra só telas migradas (US2 critério 5). *Só "Sair"; "Pendências" saiu (sempre 0, resto da captura).*
- [X] T017 Medir a abertura do painel nos dois apps (SC-003) e registrar no `plan.md`.

## Fase 4 — Demais telas (US3), na ordem de uso

> **Pausada de 13 a 19/12/2026** (trial do Pluggy expirado; acesso de volta pelo Pluggy Demo App). Retomada: a T022 ainda espera uma conexão real (issue #31); a T024 foi concluída em 20/12/2026.

Cada item aplica a regra (a)–(e) do topo.

- [X] T018 Histórico (`HistoryActivity`) e Detalhe da transação (`TransactionDetailActivity`). *`HistoryService`/`TransactionReviewService` no Mobile.Core (16 testes); telas antigas validadas byte a byte no S24; páginas Blazor com 15 testes bUnit, validadas no S24 (abrir, filtrar, detalhe, voltar). O filtro sobrevive à ida ao detalhe; "Voltar" usa o histórico da WebView, igual à tecla do Android. Revisão não foi salva no aparelho para não mexer em dado real.*
- [X] T019 Análise por categoria (`CategoryAnalysisActivity`). *`CategoryAnalysisService` (12 testes); tela antiga idêntica byte a byte no S24; tela nova com 9 testes bUnit, porcentagens e valores iguais aos do app antigo no S24. Achou e corrigiu a queda de conexão com o app aberto (`NetworkFailureHandler`, vale para os dois apps).*
- [X] T020 Regras de categoria (`CategoryRulesActivity`). *`CategoryRulesService` (4 testes); tela antiga idêntica byte a byte no S24; tela nova com 8 testes bUnit, mesmas regras do app antigo no S24. Remover agora pede confirmação.*
- [X] T021 Contas (`OpenFinanceActivity`). *`ConnectionsService` (11 testes); tela antiga idêntica byte a byte no S24 (conexões, contas e transações); três páginas Blazor com 16 testes bUnit, resumos iguais aos do app antigo no S24 e Voltar físico percorrendo os três níveis. Remover pede confirmação inline e volta para a lista; remoção e sincronização não foram executadas no aparelho (só confirmar → cancelar).*
- [ ] T022 Conectar banco (`ConnectOpenFinanceActivity`): página MAUI em XAML com `WebView` (D4); validar a conexão de um banco real de ponta a ponta. *Feito: `PluggyConnectPage`/`BankConnectionService` no Mobile.Core (15 testes); tela antiga idêntica antes/depois no S24 (widget carrega, Back volta); página XAML no app novo, aberta pelo dashboard (3 testes bUnit), widget carrega no S24. **Pendente: conexão de um banco real** — o trial do Pluggy expirou em 13/12/2026 (issue #31). Fica aberta até essa validação, antes da Fase 5.*
- [X] T023 Perfil (`ProfileActivity`) e Preferências (`PreferencesActivity`). *`ProfileService` (8 testes); telas antigas idênticas byte a byte no S24; uma página Blazor "Perfil e preferências" com 9 testes bUnit, mesmo nome do app antigo no S24 e "Ocultar valores" valendo no dashboard (ajuste restaurado depois). O nome é conferido antes de salvar; "Usar tema escuro" não migrou (nada lia a escolha). Salvar não foi exercitado no aparelho para não gravar dado real.*
- [X] T024 Cadastro (`SignUpActivity`) e Recuperação de senha (`PasswordRecoveryActivity`). *`AccountAccessService` (23 testes, incluindo que nenhuma chamada leva token); telas antigas usam o serviço e foram conferidas pelo código, não no S24: o login antigo só aparece depois de "Sair"/"Encerrar sessão", que revogam a sessão na API, então os 41 textos das telas do master foram comparados com o código novo (todos iguais) e a ordem das validações ficou a mesma. Páginas Blazor `/cadastro` e `/recuperar-senha`, abertas pelo login, com 15 testes bUnit; validadas no S24 com o app novo deslogado (dados locais limpos com consentimento): telas, validações sem chamar a API e Voltar. A regra da senha é conferida antes de enviar; "Limpar acesso deste aparelho" não migrou (o `SecureTokenStore` já descarta sessão ilegível e a página só abre deslogado). Cadastro e troca de senha reais não foram exercitados (API desligada durante a validação).*

Não migram: `ReviewActivity` e `SourcesActivity` (captura descontinuada).

## Fase 5 — Aposentadoria (US4)

- [ ] T025 Conferir o SC-001: todas as telas da Fase 4 validadas no celular.
- [ ] T026 Remover `src/Finance.Android` e `tests/Finance.Android.Tests` da solução e do repositório; desinstalar `br.com.finance.assistente` do celular.
- [ ] T027 Atualizar `entenda-o-winnie.md`, `guia-do-codigo.md`, README (inglês e português), `proximos-passos.md` e regerar o catálogo.
- [ ] T028 Conferir o SC-002 (contagem de testes) e o SC-005 (busca por `HttpClient`, `JsonElement` e `GetProperty` em `src/Finance.App*`).
