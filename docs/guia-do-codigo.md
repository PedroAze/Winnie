# Entendendo C#, .NET e Android neste projeto

> **Comece pela versão ampliada:** [Entenda o Winnie](entenda-o-winnie.md) e [catálogo completo de arquivos, classes e métodos](catalogo/README.md). A explicação abaixo usa a captura de notificações (spec 006) como exemplo didático, por ser o fluxo com mais peças conhecidas do Delphi (fila, serviço, formulário). O fluxo principal atual é Open Finance via Pluggy; ele está explicado em [Entenda o Winnie](entenda-o-winnie.md) e em [Rotas e fluxos](rotas-e-fluxos.md). Revisão: 05/12/2026.

Este guia usa o código atual como exemplo e faz aproximações com Delphi.
As comparações ajudam a localizar conceitos; não significam que as plataformas funcionam de forma idêntica.
Para operar o app, leia antes o [guia de uso](guia-de-uso.md).

## 1. Como as partes conversam

```mermaid
flowchart LR
  B[Notificação bancária no Android] -.legado.-> L[Listener autorizado]
  L -.-> F[Fila SQLite local]
  F -.-> H[Cliente HTTP autenticado]
  T[Telas do aplicativo] --> H
  H --> A[Finance.Api no PC]
  A --> P[Pluggy: Open Finance]
  A --> S[Serviços de infraestrutura]
  S --> D[Objetos de domínio]
  S --> Q[(PostgreSQL pessoal)]
  A --> M[Mailpit: email de teste]
```

A seta representa fluxo de execução/dados, não necessariamente uma referência entre projetos.
O domínio não conhece SQL, Android ou HTTP. A API recebe pedidos; os serviços coordenam o
trabalho; os objetos protegem regras; a infraestrutura grava e lê dados.

Uma tela não deve alterar diretamente uma tabela SQL. Assim, o servidor consegue validar
uma solicitação mesmo se ela vier de outra versão do aplicativo ou de um teste HTTP.

## 2. Arquivos e termos que substituem referências do Delphi

| Em C#/.NET | Aproximação no Delphi | Neste repositório |
| --- | --- | --- |
| `.sln` | Grupo de projetos | `Finance.sln` reúne bibliotecas, API, app e testes |
| `.csproj` | Arquivo de projeto | Define destino, referências e opções de uma parte da solução |
| `.cs` | Arquivo de código de uma unit | Contém classes e outros tipos; pode haver mais de um tipo por arquivo |
| `namespace` | Organização lógica de nomes de units/tipos | Evita confusão entre tipos de áreas diferentes; não é uma pasta obrigatória |
| `class` e instância | Classe e objeto | A classe descreve; `new` cria um objeto |
| Propriedade | `property` | Controla leitura/escrita de estado |
| Evento `Click` | `OnClick` | Executa uma ação quando a pessoa toca no botão |
| Exceção / `try` / `catch` | `raise` / `try` / `except` | Comunica e trata falhas |
| `using` para recurso | `try/finally` com liberação | Chama `Dispose`; não confundir com `using` de namespace |
| Biblioteca `.dll` | Biblioteca compartilhada, em aproximação | Contém código compilado; não é necessariamente um programa executável sozinho |
| NuGet | Gerenciador de bibliotecas | Pacotes com versões centralizadas em `Directory.Packages.props` |
| Depurador e breakpoint | Depuração e ponto de parada | Permitem parar em uma linha e inspecionar variáveis |

O C# tem coleta automática de memória gerenciada. Isso não dispensa liberar recursos como
respostas HTTP, arquivos e conexões quando seus tipos implementam `IDisposable`.

## 3. SDK não é framework de destino

`global.json` seleciona o SDK de desenvolvimento 10.0.401: as ferramentas que compilam.
Os `.csproj` selecionam os destinos: backend e núcleo portátil usam `net8.0`; o Android usa
`net10.0-android`. Ter SDK 10 não transforma automaticamente a API em uma API de .NET 10.
O workload Android acrescenta ferramentas e referências para compilar o aplicativo.

`dotnet restore` obtém dependências. `dotnet build` compila; normalmente já restaura quando
necessário. `dotnet test` executa testes suportados pelo projeto. `dotnet run` inicia um
projeto executável, como a API. Compilar não liga o servidor, não instala o APK e não cria
automaticamente uma nova tabela no banco.

## 4. O papel de cada projeto

| Projeto | Responsabilidade | Onde começar a leitura |
| --- | --- | --- |
| Finance.Domain | Regras e estado válidos sem infraestrutura | [MovimentacaoPessoal.cs](../src/Finance.Domain/Assistente/MovimentacaoPessoal.cs) |
| Finance.Infrastructure | EF Core (PostgreSQL/SQL Server), cliente Pluggy, importação, revisão, email e proteção de textos | [RevisaoService.cs](../src/Finance.Infrastructure/Assistente/RevisaoService.cs) |
| Finance.Api | Inicialização, autenticação e rotas HTTP | [Program.cs](../src/Finance.Api/Program.cs) |
| Finance.Mobile.Core | Cliente HTTP, sessão e regras portáteis de identidade da captura | [ClienteAssistente.cs](../src/Finance.Mobile.Core/Api/ClienteAssistente.cs) |
| Finance.Android | Telas, permissões, notificações e armazenamento do aparelho | [TelaBase.cs](../src/Finance.Android/Telas/TelaBase.cs) |
| tests/ | Testes separados da aplicação | Testes de domínio, API, núcleo móvel e instrumentação Android |

As pastas históricas `Entities/Conta`, serviços de contas e especificações 001–005 pertencem
ao laboratório de depósitos/saques. O assistente pessoal está principalmente nas pastas
`Assistente`. Essa separação evita tratar uma despesa observada como um saque de conta simulada.

## 5. Program.cs: montagem da API

`WebApplication.CreateBuilder` prepara configuração e serviços. O código registra os objetos
que a aplicação precisará e escolhe o modo Assistente ou Laboratório. `builder.Build()` monta
a aplicação; os `Map...` registram rotas; `app.Run()` começa a atender pedidos.

**Injeção de dependência** significa pedir uma dependência pronta em vez de construir tudo
manualmente em cada método. Por exemplo, uma rota recebe `RevisaoService`. O contêiner usa
o registro de serviços para criá-lo com suas dependências. `AddScoped` normalmente significa
uma instância por escopo, que numa requisição web costuma ser a própria requisição.

**Middleware** é uma etapa pela qual a solicitação passa: autenticação, autorização e
tratamento de erros são exemplos. Autenticar identifica quem chegou; autorizar decide se
a pessoa pode executar a operação. As duas coisas não são sinônimos.

## 6. Endpoint, JSON, DTO e HTTP

Um endpoint é uma operação publicada em um endereço. `GET /api/assistente/perfil` consulta;
`PUT /api/assistente/perfil` salva. O cliente envia e recebe JSON, um formato de dados em texto.
Um DTO/record de entrada descreve os dados que podem atravessar esse contrato.

Rotas relevantes já mapeadas no modo Assistente:

| Operação | Finalidade |
| --- | --- |
| `POST /api/assistente/auth/register` | Cadastrar acesso |
| `POST /api/assistente/auth/login` | Obter tokens após credenciais válidas e email confirmado |
| `GET` / `PUT /api/assistente/perfil` | Consultar e salvar identificação pessoal |
| `GET /api/assistente/origens` | Consultar origens previstas e estado dos formatos |
| `PUT /api/assistente/instalacoes/{id}` | Registrar seleção e autorização de captura |
| `POST /api/assistente/observacoes` | Receber uma notificação capturada |
| `GET /api/assistente/pendencias` | Listar observações para revisão |
| `POST /api/assistente/pendencias/{id}/confirmacao` | Criar registro confirmado a partir de uma pendência |
| `GET` / `PUT` / `DELETE /api/assistente/movimentacoes/{id}` | Consultar, corrigir ou excluir um registro específico |
| `GET /api/assistente/open-finance/conexoes` | Consultar conexões Pluggy autorizadas, somente leitura |
| `POST /api/assistente/open-finance/conexoes` | Registrar o Item Pluggy autorizado da pessoa |
| `GET /api/assistente/open-finance/conexoes-salvas` | Consultar conexões Pluggy persistidas por pessoa |

Esta tabela não anuncia uma rota de listagem geral de movimentações: ela ainda está pendente.
O [contrato HTTP](../specs/006-assistente-financeiro/contracts/http.md) também contém planejamento;
para confirmar o que já existe, veja o mapeamento em `Program.cs` e os arquivos `*Endpoints.cs`.

A integração Pluggy mantém a `ApiKey` (ou, como alternativa, `ClientId` e `ClientSecret`)
nos User Secrets do backend. Quando a `ApiKey` está configurada, ela é enviada no header
`X-API-KEY`; sem ela, a API obtém uma chave temporária em `POST /auth` e a reutiliza até
perto do vencimento. A chave nunca é enviada ao aplicativo Android e não deve ser confundida
com o `Authorization: Bearer` usado pelo token de login do Winnie. A rota de conexões exige
login e traduz falhas do fornecedor para `503`, sem retornar detalhes da conta bancária na
mensagem de erro.

Status `200` indica sucesso com resposta; `201`, criação; `204`, sucesso sem corpo. `401` indica
que o pedido não tem acesso aceito; `404`, recurso não encontrado/disponível para essa pessoa;
`422`, conteúdo rejeitado; `412`, versão desatualizada; `503`, dependência indisponível.
Um erro HTTP recebido é diferente de não conseguir conectar ao servidor.

## 7. Orientação a objetos aplicada

[Pessoa](../src/Finance.Domain/Assistente/Pessoa.cs) identifica o dono dos dados.
[Instalacao](../src/Finance.Domain/Assistente/Instalacao.cs) controla a autorização de uma
instalação do app. [Observacao](../src/Finance.Domain/Assistente/Observacao.cs) representa a
informação recebida para tratamento. `MovimentacaoPessoal` representa dados financeiros confirmados.

`public decimal Valor { get; private set; }` permite ler o valor externamente, mas restringe a
escrita à classe. Isso evita que qualquer tela altere o estado ignorando as regras.
O método `Corrigir` primeiro valida os dados e só depois os aplica. Se a validação lança
exceção, o estado anterior deve continuar intacto. Isso é proteger uma **invariante**:
uma condição que todo objeto válido precisa manter.

`decimal` é usado para dinheiro. Não é o mesmo tipo que `double` e não significa precisão
infinita. O domínio rejeita valores não positivos e frações além dos centavos previstos,
em vez de arredondar silenciosamente. `Guid` é um identificador técnico, não um número que
a pessoa deveria decorar. A navegação deve esconder essa necessidade.

Um `record`, como `DadosMovimentacao`, agrupa os valores de uma operação. Ele não substitui
o objeto de domínio responsável por validar e controlar as alterações.

## 8. PostgreSQL, EF Core e migrations

O banco pessoal é PostgreSQL, rodando em container Docker (`winnie-postgres`). Até 23/10/2026 era SQL Server; o laboratório histórico continua em SQL Server. Para inspecionar o PostgreSQL use um cliente como pgAdmin ou DBeaver — o SSMS não abre PostgreSQL. O EF Core é a
biblioteca que faz a ponte entre objetos e tabelas. O
[AssistenteDbContext](../src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs)
descreve o conjunto de dados e seus mapeamentos. `SaveChangesAsync` persiste alterações rastreadas.

Uma **migration** registra uma alteração de estrutura: criar tabela, adicionar coluna etc.
Ela é versionada junto do código, para que outro ambiente possa receber a mesma mudança.
Alterar uma classe não basta para atualizar uma base já existente. A aplicação atual não
executa migrations automaticamente ao iniciar: use `.\tools\postgres\Aplicar-Migrations-PostgreSql.ps1`. As migrations PostgreSQL ficam em `Assistente/PostgreSqlMigrations`, separadas das antigas de SQL Server em `Assistente/Migrations` ([detalhes](entenda-o-winnie.md#migrations)).

Uma **transação** agrupa gravações que precisam acontecer juntas. Confirmar uma observação
não pode deixar metade da operação persistida. Um **ETag**, devolvido na consulta e enviado
como `If-Match`, informa qual versão você editou. Se ela mudou, o servidor rejeita a gravação
antiga, evitando sobrescrever silenciosamente uma edição mais recente.

## 9. Android: onde estão as telas e o equivalente ao Form

Uma `Activity` é o componente Android responsável por uma tela/interação. É uma aproximação
ao Form para começar a estudar, mas o Android pode pausar e recriar Activities, e serviços
podem trabalhar sem tela aberta. Não suponha que um objeto da tela viverá para sempre.

`OnCreate` monta a tela. `OnResume` é chamado quando ela volta a interagir com a pessoa.
`Intent` solicita navegação ou uma ação do sistema. `MainActivity` é a entrada do aplicativo.

Hoje as telas são criadas por código C#: `LinearLayout` organiza controles em coluna,
`ScrollView` permite rolar, `TextView` mostra texto, `EditText` recebe entrada e `Button`
aciona eventos. Não há um arquivo DFM nem um designer visual responsável por essas telas.
O antigo `activity_main.xml` não controla as telas atuais montadas por `TelaBase`.

| Arquivo | Papel |
| --- | --- |
| `Telas/TelaBase.cs` | Aparência compartilhada, criação de controles, tratamento de ações e navegação |
| `Telas/AcessoActivity.cs` | Login e navegação para cadastro/recuperação |
| `Telas/CadastroActivity.cs` | Cadastro e reenvio de confirmação |
| `Telas/RecuperacaoActivity.cs` | Solicitação de código, nova senha e remoção local do acesso |
| `Telas/PerfilActivity.cs` | Nome da pessoa e acesso à captura/revisão |
| `Telas/OrigensActivity.cs` | Bancos, permissão Android, captura e fila |
| `Telas/RevisaoActivity.cs` | Lista de pendências, detalhe, confirmação e correção |
| `Resources/values/styles.xml` | Tema visual nativo |
| `Properties/AndroidManifest.xml` | Declarações e configurações que o Android lê sobre o app |
| `AppServices.cs` | Montagem do cliente HTTP e da sessão usados pelas telas |

`dp` dimensiona espaços conforme a densidade da tela; `sp` dimensiona texto considerando
a preferência de fonte. Usar pixels crus costuma produzir controles pequenos em celulares
de alta densidade. Este foi um dos ajustes feitos na base visual.

Na revisão, `Spinner` apresenta rótulos como Alimentação, enquanto a requisição envia
o código `alimentacao`. `DatePickerDialog` abre o calendário: o dia escolhido continua
um `DateOnly` e é enviado como ano-mês-dia, sem converter fuso horário.
O conversor [ValorDigitado.cs](../src/Finance.Mobile.Core/Apresentacao/ValorDigitado.cs) aceita
vírgula ou ponto, valida a precisão e produz texto com ponto para o contrato HTTP. Ele compara
o resultado exato para detectar arredondamento em valores grandes. Sua regra é testada em
xUnit sem Android; isso não substitui conferir seleção, teclado e toque no aparelho.

## 10. async/await e por que a tela não deve travar

Uma chamada HTTP leva tempo. Um método que retorna `Task` representa um trabalho que pode
terminar depois. `await` espera sua conclusão sem bloquear aquela thread durante a espera
assíncrona. Isso não significa criar uma nova thread para cada operação.

No evento de botão, o app impede outro clique concorrente enquanto aguarda. A operação pode
falhar: o `catch` converte a falha em uma mensagem. Código de negócio não deve ficar inteiro
no evento da tela, assim como não é bom concentrar toda a regra em `OnClick` no Delphi.

## 11. Captura e sincronização legadas: as peças móveis

[FinanceNotificationListener](../src/Finance.Android/Captura/FinanceNotificationListener.cs)
recebe callbacks de notificações, conforme permissão e seleção.
[EstadoCaptura](../src/Finance.Android/Captura/EstadoCaptura.cs) controla a autorização local.
[FilaSqlite](../src/Finance.Android/Persistencia/FilaSqlite.cs) mantém itens para envio.
[EnvioJobService](../src/Finance.Android/Sincronizacao/EnvioJobService.cs) tenta sincronizá-los.

SQLite é um banco local embarcado; não é outra instalação do SQL Server. A fila permite
separar receber uma notificação de conseguir enviá-la. O Android controla quando trabalhos
em segundo plano podem rodar, por isso é necessário testar restrições, reinícios e falta de rede.

**Idempotência** significa que reenviar o mesmo evento não deve criar outro registro para
aquele evento. Identificadores de ocorrência e verificação no servidor ajudam nisso.
Duas notificações iguais nem sempre são a mesma compra: deduplicar só pelo texto perderia
eventos legítimos. A matriz completa desses cenários ainda está nas tarefas pendentes.

## 12. Credenciais, configuração e email

Um token de acesso acompanha pedidos autenticados; um token de renovação permite obter
novo acesso sem pedir senha toda hora. Não presuma que esses tokens do Identity sejam JWT.
[Sessao.cs](../src/Finance.Mobile.Core/Api/Sessao.cs) controla o acesso local;
[CredenciaisProtegidas](../src/Finance.Android/Seguranca/CredenciaisProtegidas.cs) usa proteção
com chaves do Android para armazenar tokens.

`appsettings.json` contém configuração da aplicação. User Secrets contém configurações
locais que não devem ir ao Git, como a conexão e chaves. Não é um cofre de produção.
`launchSettings.json` define perfis de execução; as configurações `.vscode` são locais e
uma extensão pode escolher outra forma de iniciar o processo.

No celular, `localhost` significa o próprio celular. Nesta configuração, `adb reverse`
cria a ponte da porta 5081 do aparelho para a do PC. HTTPS protege a conexão e valida o
certificado; o certificado de desenvolvimento confiado pelo APK Debug não é uma estratégia
de publicação para usuários finais.

Mailpit recebe emails só no ambiente local. O banco não envia emails e o celular não precisa
conectar diretamente ao SMTP. A API solicita o envio quando você cadastra ou recupera acesso.

## 13. Testar e depurar sem misturar responsabilidades

**Teste unitário:** executa uma regra em memória; por exemplo, valor inválido não altera o objeto.
**Teste de integração:** executa rotas e persistência reais de teste; exige PostgreSQL (assistente) e SQL Server Express (laboratório) configurados.
**Instrumentação Android:** executa no aparelho/emulador e verifica a interação nativa.
**Teste manual:** você confere legibilidade, teclado e facilidade de navegação; build não substitui isso.

```powershell
dotnet test tests/Finance.Domain.Tests -c Release
dotnet test tests/Finance.Mobile.Core.Tests -c Release
```

Esses dois projetos não exigem banco nem celular. Os testes da API exigem as variáveis
`FINANCE_TEST_POSTGRES` e `FINANCE_TEST_SQLSERVER`; veja [Arquivos de apoio](arquivos-de-apoio.md).
`.\tools\Testar-AssistenteLocal.ps1` prepara a de PostgreSQL e roda domínio, núcleo móvel e assistente.
Um APK que compila não prova captura de um banco. Um teste com texto inventado não homologa
o formato real daquele banco. Uma tarefa marcada concluída precisa da evidência correspondente.

Para depurar uma gravação: coloque um breakpoint em `RevisaoEndpoints`, confirme uma
pendência no app e acompanhe `RevisaoService` até o domínio. Evite copiar tokens ou textos
financeiros para logs. Para depurar uma tela Android é necessário iniciar uma sessão de
depuração do projeto Android; F5 na API para apenas no código do servidor.

## 14. Ordem de leitura sugerida

1. `MovimentacaoPessoal.cs`: propriedades, construtor, validação e encapsulamento.
2. Testes de domínio: entrada, ação e resultado esperado.
3. `RevisaoEndpoints.cs`: transformar um pedido HTTP em uma operação.
4. `RevisaoService.cs` e `AssistenteDbContext.cs`: coordenação e persistência.
5. `ClienteAssistente.cs`: JSON, token, requisição e tratamento de retorno.
6. `PerfilActivity.cs` e `TelaBase.cs`: eventos e controles nativos.
7. Listener, fila e sincronizador: fluxo em segundo plano, depois de entender os anteriores.
8. Open Finance: `PluggyEndpoints.cs` (registro do grupo) e um arquivo parcial por vez, começando por `PluggyEndpoints.Sincronizacao.cs`.

No Spec-Kit, `spec.md` descreve o comportamento; `plan.md`, as decisões técnicas;
`tasks.md`, os passos verificáveis; `validation.md`, o que foi efetivamente testado;
`quickstart.md`, como executar. Documentação planejada não é prova de implementação.
