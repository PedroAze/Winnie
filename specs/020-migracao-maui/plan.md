# Plano técnico: telas do Winnie em .NET MAUI

## Resumo

Um app MAUI Blazor Hybrid novo (`Finance.App`) passa a receber as telas, uma por vez, a partir de componentes Razor numa Razor Class Library (`Finance.App.Ui`). Antes de cada tela migrar, a lógica que estiver presa na Activity correspondente vai para o `Finance.Mobile.Core`, com testes, e a Activity antiga passa a usá-la. O app antigo convive instalado ao lado do novo até a última tela; então é removido. As decisões e alternativas estão em [research.md](research.md).

## Contexto técnico

- **Linguagem**: C# 12 no backend e no `Finance.Mobile.Core` (net8.0, sem mudança); C# 14 nos projetos novos (net10.0), coerente com o `Finance.Android` atual, que já usa net10.0-android.
- **SDK**: 10.0.401, fixado em `global.json` (sem mudança).
- **Frameworks de destino**: `Finance.App` em `net10.0-android` (API mínima 26, igual à do app atual); `Finance.App.Ui` e `tests/Finance.App.Ui.Tests` em `net10.0`.
- **Pré-requisitos**: workload `maui-android` para compilar o `Finance.App` (só ele); os demais projetos compilam e testam com o SDK comum. Para validar no celular: PostgreSQL local, API com `--launch-profile Assistente` e `adb reverse tcp:5081 tcp:5081`.
- **Pacotes**: `bunit` entra em `Directory.Packages.props` (gerenciamento central); os pacotes MAUI vêm do workload.
- **Aparelho de validação**: S24 Ultra (`RQCY706HBTT`).

## Estrutura

```text
src/
  Finance.Mobile.Core/        recebe a lógica tirada das Activities (FR-002)
  Finance.App.Ui/             novo: componentes, páginas, wwwroot/css/theme.css
  Finance.App/                novo: MauiProgram, SecureTokenStore, HttpClient, Platforms/Android
  Finance.Android/            atual: encolhe tela a tela; removido na US4
tests/
  Finance.Mobile.Core.Tests/  ganha os testes da lógica movida
  Finance.App.Ui.Tests/       novo: bUnit
  Finance.Android.Tests/      atual: removido na US4
```

## Etapas

1. **Fundação.** Workload, os três projetos novos, tema em CSS, componentes base (FR-004), `SecureTokenStore` (FR-006), `HttpClient` com o certificado local (FR-007), navegação, CI (D5).
2. **Login** (US1). Pré-requisito de qualquer tela autenticada. A `LoginActivity` tem 32 linhas e já usa `AssistantClient.SignIn`; serve para validar a fundação ponta a ponta com uma tela pequena.
3. **Dashboard** (US2):
   1. extrair do `DashboardActivity.Load` (cerca de 130 linhas) e do `LoadMonthlyFlow` a sincronização, a leitura do JSON e o fluxo mensal para o `Finance.Mobile.Core`, com testes;
   2. a Activity antiga passa a usar o código extraído e é validada no celular, provando que a extração não mudou nada;
   3. só então a página Blazor é escrita sobre a mesma lógica.
4. **Demais telas** (US3), na ordem de uso: Histórico e Detalhe da transação, Análise por categoria, Regras de categoria, Contas (`OpenFinanceActivity`), Conectar banco (página XAML, D4), Perfil, Preferências, Cadastro, Recuperação de senha. Cada uma segue o mesmo padrão: extrair, validar no antigo, migrar.
5. **Aposentadoria** (US4). Remover `Finance.Android` e `Finance.Android.Tests` da solução, desinstalar o app antigo do celular e atualizar a documentação e o catálogo.

`ReviewActivity` e `SourcesActivity` não migram (captura descontinuada). A limpeza da captura no backend fica para a spec 021.

## Impacto nos testes e no CI

| Conjunto | Hoje | Durante a migração | No fim |
| --- | --- | --- | --- |
| Domain (174), Api (390) | passam | intocados | intocados |
| Mobile.Core (65; 76 com o #22) | passam | só crescem (lógica extraída) | maior |
| App.Ui (bUnit) | não existe | cresce a cada tela | cobre todas as telas |
| Android.Tests (instrumentação) | rodam só no aparelho | continuam valendo para o app antigo | removidos com o app (FR-009) |

Nenhum teste existente é alterado para "caber" na migração; se um quebrar, é regressão. O CI ganha o passo do bUnit e, depois de medido, o job que compila o MAUI (D5).

## Riscos

- **Abertura mais lenta pela WebView.** Medido no SC-003 já na Dashboard; se passar do limite, avaliar AOT e pré-carregamento antes de seguir.
  *Medido em 13/12/2026 no S24 Ultra (T017), app fechado e aberto pelo `am start`, dados locais:*
  | | 1º quadro (`am start -W`) | Dados na tela |
  |---|---|---|
  | App antigo | 0,38–0,53 s | 0,9–1,1 s |
  | App novo (build Debug) | 0,64 s | 1,4–1,9 s |

  *"Dados na tela" = primeira captura de tela (`screencap` a cada ~0,2 s) igual à tela final.
  O `uiautomator` não serve para isso: a WebView monta a árvore de acessibilidade com atraso.
  Dentro do SC-003 (≤ 3 s) mesmo em Debug; medir de novo em Release antes da Fase 5.*
- **Pluggy Connect.** Coberto pelo D4 (página nativa); é a tela de maior risco e por isso não é a primeira.
- **Duas sessões da mesma pessoa.** Verificado em 13/12/2026: o logout troca o security stamp e encerra as sessões dos dois apps. Aceito durante a convivência (evitar "Sair" à toa); não muda o backend.
- **Escopo crescer.** Melhorias de comportamento vistas durante a migração viram anotação para outra spec, não entram na tela migrada.

## Verificação constitucional

- **I. Domínio independente.** `Finance.Domain` não é tocado; os projetos novos dependem do `Finance.Mobile.Core` e nunca o contrário. Revisão: conferir as referências dos `.csproj` novos.
- **II. Encapsulamento.** A lógica extraída para o `Finance.Mobile.Core` expõe métodos com intenção (ex.: sincronizar, calcular fluxo) e resultados imutáveis (`record`), não estado mutável para a tela mexer.
- **III. Invariantes.** Não há regra de negócio nova. As validações continuam na API; a tela só mostra o erro devolvido.
- **IV. Decimais.** Valores continuam `decimal` do JSON até a tela; a formatação monetária fica num único componente (FR-004), sem conversão para `double`.
- **V. Simplicidade.** Cada projeto novo tem necessidade registrada (D2); nenhuma biblioteca de componentes (D6); `bunit` é a única dependência nova.
- **VI. Testes por comportamento.** Toda lógica extraída ganha xUnit; cada componente, bUnit com o comportamento visível (mostra o valor, oculta quando pedido, chama o evento). Correções achadas no caminho seguem a regra de teste falhando antes.
- **Contexto da constituição.** O texto ainda descreve o produto por notificações. Esta spec não migra a captura, mas a emenda formal fica com a spec 021, que remove a captura de fato. Até lá, não há divergência de princípio, só de contexto.
