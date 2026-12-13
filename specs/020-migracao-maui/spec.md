# Especificação: telas do Winnie em .NET MAUI

**Branch**: `020-migracao-maui` · **Criada em**: 13/12/2026 · **Status**: decisões D1, D3 e D6 confirmadas em 13/12/2026; pronta para a Fase 1

## Objetivo

Trocar a camada de telas do aplicativo (hoje Activities do .NET for Android montadas à mão por `ScreenBase`) por um aplicativo .NET MAUI, com tema, componentes reutilizáveis e layout declarativo. Domínio, infraestrutura, API e `Finance.Mobile.Core` continuam como estão; só a apresentação muda.

## Por quê

- **O app é feio e caro de mudar.** Cada tela monta `LinearLayout`, `TextView` e `Button` em código C#. Não há tema central, componente reutilizável nem layout declarativo; mudar uma cor ou um espaçamento significa editar várias Activities.
- **Carreira.** MAUI aparece nas vagas de C#/.NET que pedem mobile; Android isolado em C# quase não aparece. Blazor aparece ainda mais, porque também é web (ver [research.md](research.md), decisão D1).
- **As telas misturam responsabilidades.** A `DashboardActivity` tem 427 linhas e faz sincronização, leitura de JSON e cálculo do fluxo mensal junto com o desenho da tela. A migração é a oportunidade de tirar essa lógica da tela (Clean Code, responsabilidade única).

## Requisitos confirmados

- `Finance.Domain`, `Finance.Infrastructure` e `Finance.Api` não mudam por causa desta spec. O contrato HTTP continua o mesmo.
- `Finance.Mobile.Core` não perde nada; pode **ganhar** a lógica que hoje está presa nas Activities, sempre com testes.
- A migração é incremental, uma tela por vez, começando pela Dashboard (depois do login, que é pré-requisito para qualquer tela autenticada).
- Nenhum teste existente pode deixar de passar, e o total de testes não pode diminuir, exceto pela aposentadoria dos testes de instrumentação do app antigo no fim (FR-009).
- Textos que a pessoa lê continuam em português; código, nomes e comentários em inglês (guia do refactor).
- **A captura de notificações bancárias não é migrada.** Decisão do Pedro em 13/12/2026: ela vinha da ideia inicial, antes do Open Finance via Pluggy, que já cobre o caso. As telas `ReviewActivity` ("Pendências") e `SourcesActivity` ficam fora do app novo.

## Histórias e critérios de aceite

### US1 — Entrar no app novo (P1, pré-requisito)

Como pessoa cadastrada, quero entrar no app novo com meu email e senha, para usar as telas já migradas.

1. Dado o app novo instalado e a API local no ar, quando informo email e senha válidos, então vejo o painel.
2. Dado que fecho e reabro o app, então continuo logado até a sessão expirar, sem digitar a senha de novo.
3. Dado credenciais erradas ou API fora do ar, então vejo a mesma orientação que o app atual dá (`FailureMessage`), sem travar a tela.
4. Dado que saio do app novo, então a sessão do app antigo também é encerrada quando o token de acesso dele vencer, porque o logout da API vale para todos os aparelhos (comportamento atual, mantido).

### US2 — Ver o painel no app novo (P1)

Como pessoa autenticada, quero ver no app novo o mesmo painel que vejo hoje, com aparência melhor.

1. Dado que entro, então vejo os mesmos totais, contas, cartões e fluxo mensal que a `DashboardActivity` mostra para os mesmos dados.
2. Dado que toco em "Atualizar dados", então a sincronização acontece como hoje, com o mesmo aviso de falha parcial por conta.
3. Dado que a API cai durante a sincronização, então os dados anteriores continuam na tela com o aviso de dados desatualizados.
4. Dado a opção de ocultar valores ligada, então nenhum valor aparece.
5. Dado um item do menu cuja tela ainda não foi migrada, então ele não aparece no app novo (não leva a uma tela vazia).

### US3 — Migrar as demais telas, uma por vez (P2)

Como pessoa que usa o app todo dia, quero que cada tela migrada substitua a antiga sem perder função.

1. Dado uma tela migrada, então ela faz tudo o que a Activity correspondente fazia, conferido pela lista de comportamentos daquela tela no `tasks.md`.
2. Dado que a tela ainda não foi migrada, então continuo usando o app antigo para ela.

### US4 — Aposentar o app antigo (P3)

Como mantenedor, quero remover o app antigo quando todas as telas estiverem no novo, para não manter duas apresentações.

1. Dado que todas as telas da lista estão migradas e validadas no celular, quando o app antigo é removido do repositório e do aparelho, então o app novo cobre todo o uso diário.
2. Dado a remoção, então a documentação (`entenda-o-winnie.md`, `guia-do-codigo.md`, catálogo, README) descreve só o app novo.

## Requisitos funcionais

- **FR-001** O app novo consome a API somente por `Finance.Mobile.Core` (`AssistantClient`, `Session`, `FailureMessage`, `AssistantLabels`, `DashboardSyncService`...). Nenhuma chamada HTTP ou leitura de JSON é escrita de novo na camada de tela.
- **FR-002** Lógica que hoje está dentro de uma Activity e não é desenho de tela (ler JSON, agregar, decidir estado) vai para `Finance.Mobile.Core` com testes xUnit **antes** de a tela ser migrada, e a Activity antiga passa a usá-la. Assim a lógica é validada no app que já funciona.
- **FR-003** Tema único (cores, tipografia, espaçamentos) definido em um só lugar e usado por todas as telas.
- **FR-004** Componentes reutilizáveis para os elementos que hoje se repetem entre telas: cartão, valor monetário (respeitando ocultar valores), botão principal, mensagem de status/erro, item de lista com valor.
- **FR-005** O app novo é instalado **lado a lado** com o atual (pacote diferente) até a US4.
- **FR-006** A sessão do app novo é guardada de forma cifrada pelo armazenamento seguro da plataforma, implementando o `ITokenStore` que o `Finance.Mobile.Core` já define.
- **FR-007** O app novo alcança a API local do mesmo jeito que o atual (`https://localhost:5081` pela ponte `adb reverse`, com o certificado local confiável).
- **FR-008** O CI passa a compilar e testar o que for possível sem aparelho: componentes de tela com testes de renderização e a lógica movida para o `Finance.Mobile.Core`.
- **FR-009** Os testes de instrumentação do app antigo (`tests/Finance.Android.Tests`) só são removidos na US4, junto com o app.

## Fora do escopo

- **Remover a captura de notificações do backend** (endpoints, `NotificationImportService`, `ReviewService` de notificações, tabelas e dados já capturados) e emendar o contexto da constituição, que ainda descreve o produto por notificações. Isso merece uma spec própria (sugestão: 021), porque apaga dados e muda o backend, o que esta spec promete não fazer.
- iOS, Windows e macOS. O projeto MAUI mira só Android; outras plataformas podem vir depois sem mudar esta spec.
- Novas funções. Uma tela migrada faz o que a antiga fazia; melhoria de comportamento vira outra spec.
- Publicação na loja e na Oracle (Fase 4 do `proximos-passos.md`).

## Premissas

- O Pedro aceita entrar uma vez no app novo (a sessão do app antigo não é transferida).
- A API aceita duas sessões da mesma pessoa ao mesmo tempo (uma por app), mas o logout de qualquer uma encerra as duas (`UpdateSecurityStampAsync`), verificado em 13/12/2026. Durante a convivência, sair de um app derruba o outro em até cerca de 1 h; aceito.
- O S24 Ultra (`RQCY706HBTT`) é o aparelho de validação.

## Critérios de sucesso

- **SC-001** Todas as telas da lista do `tasks.md` migradas e validadas no celular, e o app antigo removido.
- **SC-002** Contagem de testes nunca menor que a do início (629 em 13/12/2026, 640 com o PR #22), exceto os testes de instrumentação retirados na US4.
- **SC-003** O painel abre em até 3 s no S24 Ultra, com a API local, do toque no ícone até os totais aparecerem (o app atual serve de referência; medir os dois).
- **SC-004** Mudar a cor principal do tema exige editar um único arquivo.
- **SC-005** Nenhuma tela do app novo faz chamada HTTP ou lê JSON diretamente (conferido por busca no código, FR-001).
