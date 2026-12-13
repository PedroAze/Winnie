# Pesquisa e decisões: telas do Winnie em .NET MAUI

Cada decisão traz a alternativa óbvia e por que ela não foi escolhida. D1, D3 e D6 foram confirmadas pelo Pedro em 13/12/2026; D2, D4 e D5 decorrem delas.

## D1 — MAUI com XAML ou MAUI Blazor Hybrid?

**Decidido (Pedro, 13/12/2026): Blazor Hybrid**, com uma página MAUI nativa só onde a plataforma exigir (D4). Motivo decisivo para o Pedro: há mais vagas pedindo Blazor.

| Critério | MAUI com XAML | MAUI Blazor Hybrid |
| --- | --- | --- |
| O que você aprende | XAML, data binding, MVVM (`CommunityToolkit.Mvvm`), controles nativos | Componentes Razor, parâmetros, `EventCallback`, CSS, injeção de dependência em componentes |
| Onde isso vale no mercado | Vagas de mobile/desktop .NET (MAUI, WPF, WinUI) | Vagas de Blazor web **e** de MAUI; Blazor é bem mais pedido que MAUI |
| Reaproveitar na web | Não: XAML só roda no app | Sim: os mesmos componentes podem virar um site Blazor servido pela API, útil para a Fase 4 (publicação) |
| Deixar bonito | Possível, mas estilizar XAML é trabalhoso | HTML e CSS: o jeito mais documentado de fazer interface bonita |
| Testar no CI sem aparelho | ViewModels com xUnit; o XAML em si não | Componentes com **bUnit** (renderiza e clica no Linux do CI); lógica com xUnit |
| Desempenho | Controles nativos, abre mais rápido | Uma WebView a mais; custo na abertura (medido pelo SC-003) |
| Aparência | Nativa de cada plataforma | A mesma em todas; não parece "app de sistema" |
| Ponte com o Delphi | XAML lembra o DFM; binding lembra LiveBindings | Componente lembra um `TFrame`: visual e código juntos, parâmetros como propriedades `published`, `EventCallback` como evento `OnClick` |

**Por que Blazor Hybrid no seu caso:** você quer praticar Blazor; os componentes são reaproveitáveis numa versão web; bUnit permite testar a tela no CI, que hoje não compila nem testa nada do Android (foi isso que deixou o bug do #20 passar); e a meta principal (o app ficar bonito) é mais barata em CSS.

**O que se perde, honestamente:** vagas que pedem "MAUI" costumam pressupor XAML e MVVM. Duas mitigações: a página nativa do D4 é em XAML, e a separação entre componente e lógica (FR-002) é o mesmo raciocínio do MVVM. Se a vaga-alvo for de mobile nativo, XAML pesa mais e vale inverter a recomendação.

## D2 — Como o projeto novo usa o `Finance.Mobile.Core` sem duplicar lógica

Três projetos novos:

```text
src/Finance.App.Ui/          Razor Class Library (net10.0): componentes, páginas, tema (CSS)
src/Finance.App/             Projeto MAUI Blazor Hybrid (net10.0-android): só o "hospedeiro"
tests/Finance.App.Ui.Tests/  xUnit + bUnit (net10.0): testes de componentes
```

- `Finance.App.Ui` referencia `Finance.Mobile.Core` (net8.0, compatível) e recebe os serviços por injeção de dependência (`AssistantClient`, `Session`...).
- `Finance.App` contém só o que depende da plataforma: `MauiProgram` (registro de serviços), armazenamento seguro da sessão (implementa `ITokenStore`), `HttpClient` com o certificado local e recursos do Android.
- **Por que uma Razor Class Library separada, e não os componentes dentro do projeto MAUI:** o projeto MAUI só compila com o workload `maui-android`. Separados, os componentes compilam e são testados no CI com o SDK comum. É a necessidade concreta que o princípio V da constituição exige para uma camada nova.
- **Alternativa descartada:** pôr a lógica de tela nos componentes (`@code`). Ela voltaria a ficar presa na apresentação, como hoje nas Activities. A regra é a do FR-002: componente desenha e reage; decidir e calcular fica no `Finance.Mobile.Core`.

## D3 — Conviver com o `Finance.Android` ou substituir de uma vez

**Decidido (Pedro, 13/12/2026): lado a lado, com pacote novo (`br.com.finance.winnie`), até a última tela.**

- Substituir de uma vez (mesmo pacote `br.com.finance.assistente`) obrigaria a migrar todas as telas antes da primeira instalação: é o oposto do incremental que você pediu.
- O que prendia o app ao pacote antigo era a permissão de ler notificações, ligada ao pacote e ao nome Java `FinanceNotificationListener`. Com a captura descontinuada, isso deixa de importar.
- Com dois apps instalados, nenhum deles captura notificações (o novo não tem captura), então não há registro em dobro.
- Custo: entrar uma vez no app novo; a sessão cifrada do antigo (`sessao.cifrada`, chave do AndroidKeyStore do pacote antigo) não é legível por outro pacote, por desenho do Android.
- No fim (US4), o pacote novo fica sendo o definitivo e o antigo é desinstalado.
- Dados locais não são compartilhados entre os pacotes: a preferência de ocultar valores é ligada de novo no app novo. Os dados da API são os mesmos nos dois.
- **Sessões:** o logout da API chama `UpdateSecurityStampAsync`, que invalida todas as sessões da pessoa. Sair num app derruba o outro quando o token de acesso dele vencer (até cerca de 1 h). É o comportamento seguro ("sair de todos os aparelhos") e fica como está; mudar exigiria tocar o backend, fora do escopo.

## D4 — Conexão bancária (widget do Pluggy)

A `ConnectOpenFinanceActivity` abre o Pluggy Connect numa `WebView` com ponte JavaScript (278 linhas). Dentro da `BlazorWebView`, o widget teria de rodar num iframe ou por interop JS, com redirecionamentos para o app do banco, e esse caminho não foi testado.

**Decisão: essa tela é uma página MAUI nativa em XAML com o controle `WebView`**, portando a lógica atual. É também a sua dose de XAML (D1). A decisão é revista quando a tela for migrada, com o widget aberto no aparelho.

**Revisão (13/12/2026, T022): mantida.** A página XAML abriu o widget no S24 sem ajustes. A ponte `window.Winnie` e a detecção do retorno OAuth foram portadas estendendo `MauiWebViewClient`/`MauiWebChromeClient` (não substituindo), e a página do widget é a mesma do app antigo, vinda do Mobile.Core.

## D5 — CI

- Continua igual: `dotnet test Finance.Backend.slnf` (Domain, Api, Mobile.Core).
- Novo passo: `dotnet test tests/Finance.App.Ui.Tests`, que roda com o SDK comum, sem workload.
- Novo job: compilar `Finance.App` com `dotnet workload install maui-android`. Ele fecha a lacuna atual (o CI não compila o app). Medido na T003 (PR #24): cerca de 4,5 min, em paralelo com o backend, sem aumentar o tempo total; por isso roda em todo push, sem filtro por caminho.

## D6 — Biblioteca de componentes (MudBlazor etc.) ou CSS próprio

**Decidido (Pedro, 13/12/2026): CSS próprio com variáveis (`--color-primary`...) e poucos componentes feitos à mão** (FR-004). Alternativa considerada: MudBlazor (mais rápido no começo, visual Material genérico, dependência grande).

- O app tem cerca de 12 telas e poucos tipos de elemento; uma biblioteca inteira é mais dependência do que necessidade (princípio V). Datas e listas de opção usam `<input type="date">` e `<select>`, que no Android abrem o seletor nativo; as barras do fluxo mensal são `div` com largura proporcional.
- Escrever os componentes é o exercício de Blazor que você quer fazer.
- Se algum componente ficar caro de fazer bem (seletor de datas, gráfico), a decisão é revista para ele, com o pacote conferido antes de instalar.

## Dependências conferidas (13/12/2026, nuget.org)

| Pacote | Versão | Uso | Observação |
| --- | --- | --- | --- |
| `bunit` | 2.15.2 | Testes de componentes | 23 mi de downloads, mantido (egil) |
| `Microsoft.Maui.*` | do workload .NET 10 | App MAUI | vem do workload, não do NuGet avulso |
| Templates `maui-blazor` e `razorclasslib` | SDK 10.0.401 | Criar os projetos | instalados |

Workloads na máquina: `android` e `maui-windows`. Falta `maui-android` (`dotnet workload install maui-android`), T001.
