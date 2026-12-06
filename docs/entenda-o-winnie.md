# Entenda o Winnie: guia para quem vem do Delphi

Revisão: 05/12/2026. Este documento descreve o código presente no repositório, inclusive limitações. Uma tarefa planejada no Spec-Kit não significa que a funcionalidade já funciona.

## Por onde começar

Leia este guia primeiro. Depois use o [catálogo do código](catalogo/README.md) como referência: ele relaciona cada arquivo C# de `src`, seus tipos, propriedades, construtores, métodos e funções locais, com links para o código. Não é necessário decorar tudo.

Para operar o ambiente, veja o [guia de uso](guia-de-uso.md). Para acompanhar as correções desta revisão, veja [validação e decisões](../specs/007-open-finance-pluggy/validation.md).

Uma ordem prática de estudo:

1. Entender as cinco partes da aplicação e o caminho de uma atualização.
2. Abrir `Pessoa.cs`: uma classe pequena com regra de negócio.
3. Abrir `PerfilEndpoints.cs`: como uma requisição chega à API.
4. Abrir `ClienteAssistente.cs`: como o celular envia a requisição.
5. Abrir `PerfilActivity.cs`: como a tela usa esse cliente.
6. Estudar Open Finance e só depois os arquivos históricos de captura e laboratório.

## 1. Qual é o produto hoje?

O Winnie é um **assistente financeiro pessoal em desenvolvimento**. O objetivo é reunir informações financeiras para entender entradas e gastos. O fluxo principal atual usa Open Finance via Pluggy. Não realiza pagamentos nem movimenta dinheiro nos bancos.

Há três conjuntos de código convivendo no repositório:

| Conjunto | O que faz | Situação |
| --- | --- | --- |
| Assistente com Open Finance, specs 007–008 | Conexões, contas, transações importadas e dashboard Android | Caminho principal atual |
| Histórico e análise, specs 009–012 e 018 | Histórico paginado com filtros, resumo mensal, categorias com regras aprendidas, enriquecimento por CNPJ e análise por categoria | Funcionando; 018 aguarda validação visual no celular com dados reais |
| Infraestrutura, specs 013–017 | Migração do banco pessoal para PostgreSQL, preparação da publicação na Oracle Cloud e roteiros de validação local/Android | PostgreSQL em uso; publicação preparada mas não executada; 013 (Azure) foi abandonada em favor da 015 (Oracle) |
| Assistente com notificações, spec 006 | Receber notificações autorizadas, guardar uma fila, enviar e revisar observações | Código preservado; deixou de ser a entrada principal |
| Laboratório Conta, specs 001–005 | Criar uma conta fictícia, depositar, sacar e consultar extrato | Exercício de C#/orientação a objetos, separado do produto pessoal |

**IA ainda não está integrada ao fluxo financeiro.** Ter um plano para categorizar e analisar gastos não significa que o app já chama um modelo. A publicação está **preparada, não executada**: existem `Dockerfile` e `deploy/oracle/compose.yaml` (API + PostgreSQL + Caddy com HTTPS), mas nenhuma VM foi criada. Hoje a API roda no PC.

As telas de revisão da captura e a revisão das transações Open Finance são caminhos distintos. `RevisaoActivity` trabalha com observações da captura; o endpoint de revisão Open Finance trabalha com `TransacaoOpenFinance`. Ainda não há uma tela unificada que resolva automaticamente tudo isso.

## 2. As cinco partes, comparadas ao Delphi

| Projeto | Onde executa | Responsabilidade | Aproximação com Delphi |
| --- | --- | --- | --- |
| `Finance.Domain` | Dentro da API/testes | Objetos e regras de negócio | Units de classes de negócio independentes de Form e banco |
| `Finance.Infrastructure` | No PC/servidor | EF Core (PostgreSQL no assistente, SQL Server no laboratório), Pluggy, email, serviços | Units de acesso a dados e integrações |
| `Finance.Api` | No PC/servidor | Receber HTTP, autenticar, coordenar operações | Aplicação servidor que expõe serviços |
| `Finance.Mobile.Core` | Dentro do Android/testes | Sessão, cliente HTTP e lógica portátil | Units reutilizáveis sem componentes visuais |
| `Finance.Android` | No celular | Telas, armazenamento e recursos nativos Android | Aplicação com telas e ciclo de vida móvel |

Uma DLL é código compilado. Não é um programa que você deve escolher aleatoriamente para executar. `Finance.Api` e `Finance.Android` são aplicações; `Finance.Domain` é uma biblioteca. `Azure.Core.dll`, por exemplo, não é o ponto de entrada do Winnie.

```mermaid
flowchart LR
    U[Pessoa no Android] --> T[Tela: DashboardActivity]
    T --> M[Mobile.Core: cliente e sincronização]
    M -->|HTTPS + token Winnie| A[Finance.Api]
    A --> V[Validação do usuário e da conexão]
    V --> P[PluggyClient]
    P -->|HTTPS + chave do servidor| E[Pluggy / dados autorizados dos bancos]
    A --> D[Entidades Finance.Domain]
    A --> Q[AssistenteDbContext / EF Core]
    Q --> S[(PostgreSQL)]
```

O diagrama mostra o fluxo dos dados. A dependência entre projetos é mais restrita: o domínio não referencia Android, ASP.NET ou EF Core. O Android referencia o núcleo móvel e conversa com o servidor por HTTP; não acessa o banco diretamente.

## 3. Arquivos de projeto: o que compila o quê?

| Arquivo/pasta | Para que serve |
| --- | --- |
| `global.json` | Seleciona o SDK 10.0.401 usado para construir o projeto |
| `Finance.sln` | Agrupa os projetos; aproxima-se de um grupo de projetos Delphi |
| `Finance.Backend.slnf` | Abre um subconjunto da solução, útil para trabalhar na API sem carregar Android |
| Cada `.csproj` | Define framework, dependências e opções de compilação daquele projeto |
| `Directory.Packages.props` | Centraliza versões de pacotes NuGet |
| `src` | Código da aplicação |
| `tests` | Código que exercita a aplicação e compara os resultados esperados |
| `specs` | Requisitos, planos, tarefas, contratos e instruções por funcionalidade |
| `.specify/memory/constitution.md` | Princípios arquiteturais e regras do projeto |
| `tools` | Scripts PowerShell de preparação e diagnóstico local, PostgreSQL em Docker e o migrador SQL Server → PostgreSQL |
| `Dockerfile` e `deploy/oracle` | Imagem ARM64 da API e Compose de publicação (API, PostgreSQL, Caddy). O `.env` real e o certificado ficam fora do Git |
| `.local` | Arquivos privados/temporários da máquina, ignorados pelo Git |
| `bin` e `obj` | Saídas e intermediários gerados pela compilação; não são o código-fonte |

**SDK e framework de destino são diferentes.** O SDK é a caixa de ferramentas. `net8.0` nos projetos do servidor é o alvo da compilação; `net10.0-android` é o alvo do app. Instalar SDK 10 não converte automaticamente o backend para .NET 10.

O Android usa .NET Android nativo. As telas atuais são montadas em C#, não são páginas MAUI/XAML nem React Native. O arquivo `activity_main.xml` remanescente não é o designer de todas as telas atuais.

## 4. Vocabulário C# aplicado ao nosso código

| Conceito | Explicação e exemplo |
| --- | --- |
| `namespace` | Organiza nomes, como `Finance.Domain.Assistente`; não executa nada por si só |
| `class` | Define um tipo com dados e comportamento; `Pessoa` é uma classe |
| Instância | Um objeto concreto, criado com `new`; duas pessoas podem ser duas instâncias da mesma classe |
| Construtor | Executa durante `new` para preparar o objeto; tem o nome da classe e não declara retorno |
| Propriedade | Expõe um valor; `get` lê, `set` escreve |
| `private set` | Só a classe pode atribuir diretamente; consumidores devem usar seus métodos |
| Método | Ação de uma classe; `AlterarNome` recebe um nome e modifica a pessoa após validar |
| `void` | Não devolve um valor; ainda pode alterar estado ou lançar exceção |
| `record` | Tipo conveniente para transportar dados; comparação por valores é comum nesses contratos |
| `interface` | Contrato que uma implementação precisa cumprir; `IPluggyClient` permite trocar o provedor real pelo simulado em testes |
| `static` | Membro ligado ao tipo, não a uma instância; `DashboardAggregator.Create` |
| `sealed` | Impede herdar daquela classe; não impede criar objetos |
| `override` | Substitui comportamento virtual herdado, como `OnCreate` da Activity |
| `string?` | Pode ser texto ou `null`; `null` representa ausência, não texto vazio |
| `Guid` | Identificador técnico; não é senha e não deve ser tratado como autorização |
| `decimal` | Tipo numérico decimal usado para dinheiro; ainda tem limites e precisão finita |
| `enum` | Conjunto de opções nomeadas, como `SyncState.Partial` |
| `Task<T>` | Operação assíncrona cujo resultado será do tipo `T` |
| `async` / `await` | Permitem aguardar HTTP/banco sem bloquear a thread durante a espera; não significam uma nova thread por chamada |
| `CancellationToken` | Sinal de cancelamento cooperativo; só funciona nos pontos que consultam ou propagam o token |
| `using` no início | Importa nomes de um namespace, aproximação ao `uses` |
| `using var` | Garante `Dispose` do recurso ao sair do escopo, semelhante a liberar um recurso em `finally` |
| `throw` / `catch` | Lançar e tratar exceções, como `raise` e `except` |
| `=>` | Expressão curta ou lambda; não significa herança |
| `x => x.PessoaId == pessoa.Id` | Função anônima que testa uma condição; no EF pode virar condição SQL |
| `LINQ` | Operadores como `Where`, `Select`, `OrderBy`, `GroupBy` para filtrar e transformar sequências |

Exemplo real de leitura: em `PropriedadeOpenFinance.PertenceAPessoa`, o retorno é `bool`. O método consulta o usuário atual, compara o `clientUserId` recebido do provedor e, quando esse dado não existe, consulta o vínculo legado configurado pelo administrador. Ele não grava no banco.

Não confunda uma propriedade calculada com um campo armazenado: `DashboardSyncResult.Failures` conta resultados com falha quando é consultada. Não existe necessariamente uma coluna SQL chamada `Failures`.

## 5. O que acontece quando você inicia a API

O ponto de entrada é [Program.cs](../src/Finance.Api/Program.cs). Ele usa instruções de nível superior: o compilador cria o método de entrada, então você não vê um `Main` tradicional com todo o código dentro.

1. `WebApplication.CreateBuilder` prepara configuração, logging e registro de serviços.
2. `SelecionarModo` decide entre `Assistente` e `Laboratorio`.
3. No modo pessoal, `ValidarConexao` exige `ConnectionStrings:Assistente`. `Assistente:Banco:Provedor` escolhe `PostgreSql` ou `SqlServer` (ver `PersistenciaAssistente.cs`); sem valor, o padrão é `PostgreSql` (desde 05/12/2026). SQL Server só com declaração explícita, e gerar migration do histórico SQL Server exige `Assistente__Banco__Provedor=SqlServer` (a `AssistenteDbContextFactory` recusa sem ela, para não gravar migration de PostgreSQL na pasta errada).
4. `IdentidadeEndpoints.Registrar` configura Identity e o contexto de dados pessoal.
5. Os serviços são registrados: revisão, importação, proteção, propriedade Open Finance e cliente Pluggy.
6. `builder.Build` monta a aplicação.
7. Os middlewares de erro, autenticação e autorização são instalados.
8. Os métodos `Mapear...` registram os caminhos HTTP.
9. `app.Run` mantém o servidor atendendo requisições.

Registrar uma rota não executa a operação naquele momento. `MapPost` guarda um manipulador que será chamado quando chegar um POST naquele endereço.

**Injeção de dependências:** em vez de uma rota construir `AssistenteDbContext`, ela o recebe como parâmetro. O contêiner sabe como criá-lo. `AddScoped` costuma criar uma instância por requisição HTTP. `AddSingleton` compartilha uma instância durante a vida da aplicação. `AddHttpClient` prepara clientes HTTP; o cache de chave atual do `PluggyClient` pertence àquela instância, não é um cache global entre todas as requisições.

No modo laboratório, a API registra as rotas fictícias e serve `wwwroot`. No modo assistente, não registra essa página inicial. Portanto, **404 em `/` pode ser esperado**, sem significar que toda a API caiu.

## 6. Cadastro, login e sessão

O cadastro é o usuário do Winnie, não o cadastro do banco. O Identity armazena informações de autenticação e hash de senha. `Pessoa` guarda o perfil de negócio associado ao usuário.

O fluxo é: `CadastroActivity` envia cadastro → Identity solicita confirmação → `EmailSender` envia email → você confirma → `AcessoActivity` faz login → `Sessao` guarda tokens por meio de `CredenciaisProtegidas` → próximas chamadas incluem `Authorization: Bearer`.

Mailpit é uma caixa de emails de desenvolvimento. Ele não é o banco de dados nem um serviço de email público. Confirmação e recuperação chegam ali quando o SMTP local está configurado.

`ClienteAssistente.Enviar` tenta renovar a sessão diante de `401`. Usa um semáforo para evitar várias renovações simultâneas e verifica a geração da sessão para não mostrar a resposta de um usuário depois de uma troca de login. `Sair` limpa o acesso local e tenta revogar o acesso no servidor.

Existem credenciais diferentes: token do Winnie (celular → API), chave Pluggy (API → Pluggy) e Connect Token temporário (widget de conexão). A chave secreta da aplicação Pluggy fica no servidor, não no APK.

## 7. Como uma conta bancária chega ao app

1. `ConectarOpenFinanceActivity` solicita `POST open-finance/connect-token`.
2. A API usa o ID da pessoa autenticada no `clientUserId` do token.
3. A tela abre o widget Pluggy em uma WebView e recebe o identificador do item conectado.
4. `SalvarConexaoAsync` envia esse identificador para `POST open-finance/conexoes`.
5. O servidor busca o item no Pluggy e verifica seu dono; o JSON enviado pelo celular não é prova de propriedade.
6. O servidor grava `ConexaoOpenFinance` para aquela pessoa.
7. A sincronização busca as contas do item e grava `ContaOpenFinance`.
8. Para cada conta, busca as páginas de transações e grava `TransacaoOpenFinance`.

Uma conexão (`item`) não é a mesma coisa que uma conta. Um item pode ter vários produtos, incluindo conta bancária e cartão. Um `Guid` local também não é o `itemId`, `accountId` ou `transactionId` externo.

### Conexões antigas do Meu Pluggy

Itens criados fora do fluxo do Winnie podem não ter `clientUserId`. Nessa situação, o administrador precisa declarar o dono de cada item em `Pluggy:ProprietariosLegados:<itemId>`, usando o Guid do perfil Winnie. Não adotamos automaticamente o primeiro usuário, o primeiro login ou qualquer ID informado pelo celular.

O fallback só vale quando o provedor não tem `clientUserId`. Se existe um dono diferente no provedor, a configuração local não o sobrescreve. Registros antigos já gravados também passam pela verificação, por meio de `PropriedadeOpenFinanceFilter`.

O passo operacional está no [quickstart Open Finance](../specs/007-open-finance-pluggy/quickstart.md). Uma conexão antiga que deixa de aparecer após esta correção não foi apagada: pode estar aguardando vínculo administrativo.

## 8. O botão Atualizar dados, passo a passo

`DashboardActivity.Carregar` evita duas cargas simultâneas na mesma tela, chama `DashboardSyncService.SynchronizeAsync`, consulta os dados e monta um `DashboardSnapshot`. `Renderizar` desenha esse retrato.

O serviço de sincronização está em **Finance.Mobile.Core**, para ser testado sem celular. Ele lista as conexões, sincroniza contas e depois transações. Uma conta que falha não impede tentar as seguintes. O resultado informa quantas transações novas foram importadas e quais fontes tiveram falha.

No servidor, `LeitorTransacoesPluggy.LerTodasAsync` segue `nextCursor` até terminar. Uma página vazia com cursor não encerra a leitura. Cursor repetido ou mais de 1.000 páginas causam falha, nunca sucesso parcial. A gravação da conta ocorre depois da leitura completa; se o provedor falha, as alterações daquela importação não são salvas.

**A unidade de gravação é uma conta.** Se uma conta terminou e outra falhou, a primeira pode ter sido atualizada. Isso é mostrado como atualização parcial. Não há uma única transação SQL envolvendo todos os bancos e toda a rede.

O cliente Android tem timeout HTTP de 30 segundos. Históricos muito grandes ainda podem excedê-lo; uma solução futura é executar sincronização em trabalho de servidor com consulta de progresso. A correção atual evita declarar um histórico truncado como completo; não promete duração ilimitada.

O `DashboardAggregator` separa contas `BANK` de cartões `CREDIT` e soma por moeda. Ele não converte dólar em real. Um saldo de cartão não é somado como dinheiro disponível na conta bancária.

## 9. Como os dados ficam no banco (PostgreSQL)

`AssistenteDbContext` representa uma sessão de acesso ao banco. `DbSet<T>` permite consultar entidades; `OnModelCreating` define tabelas, chaves, relacionamentos, tamanhos, precisão e filtros. `SaveChangesAsync` persiste as mudanças acompanhadas pelo EF Core.

```mermaid
erDiagram
    UsuarioIdentity ||--o| Pessoa : perfil
    Pessoa ||--o{ ConexaoOpenFinance : possui
    ConexaoOpenFinance ||--o{ ContaOpenFinance : contem
    ContaOpenFinance ||--o{ TransacaoOpenFinance : registra
    Pessoa ||--o{ Instalacao : autoriza
    Instalacao ||--o{ Observacao : envia
    Observacao ||--o| MovimentacaoPessoal : confirma
    Pessoa ||--o{ RegraCategoriaEstabelecimento : ensina
    TransacaoOpenFinance }o..o| EstabelecimentoCnpj : "CNPJ na descrição"
```

O diagrama é conceitual; os nomes físicos de tabelas são configurados no contexto. Os filtros por `PessoaId` limitam as consultas ao usuário atual. Os relacionamentos compostos também associam registros ao mesmo dono. A validação do item externo é uma proteção adicional: filtros locais não provam de quem é a conexão no Pluggy.

O par conta local + `TransactionId` externo possui índice único. Reimportar o mesmo identificador atualiza dados externos em vez de inserir outra linha. Categoria e descrição pessoais ficam em campos separados dos dados recebidos do provedor.

**Deduplicação técnica não é conciliação financeira.** A mesma transferência pode aparecer como saída e entrada em contas diferentes. Compra no cartão e pagamento da fatura também não são necessariamente duas despesas independentes. O projeto ainda precisa consolidar essas regras antes de produzir análises completas.

`EstabelecimentoCnpj` é um cache compartilhado de dados públicos (não tem `PessoaId`); `RegraCategoriaEstabelecimento` é por pessoa e única por (pessoa, estabelecimento).

`decimal(19,4)` é o mapeamento monetário das tabelas Open Finance atuais. O laboratório histórico usa outra estratégia para representar exatamente os limites do `decimal` do exercício. Não transplante a regra do laboratório para os extratos reais sem verificar o contrato.

### Migrations

`Up` aplica uma mudança; `Down` descreve a reversão. O `.Designer.cs` correspondente registra metadados e o modelo daquela etapa. `ModelSnapshot` representa o último modelo conhecido para gerar a próxima diferença. Não são telas nem lógica executada a cada consulta.

O EF controla o que já aplicou na tabela de histórico. Nesta revisão, a migration legada de conciliação recebeu uma guarda porque seu ID vem antes da criação da tabela. O preenchimento também ocorre após adicionar a coluna necessária. Mantivemos os IDs já existentes e validamos bancos novos; não executamos atualização no banco pessoal.

**Há dois históricos de migrations.** `Migrations/` pertence ao `AssistenteDbContext` com SQL Server (o banco pessoal até 23/10/2026). `PostgreSqlMigrations/` pertence ao `AssistentePostgreSqlDbContext`, uma subclasse vazia que existe só para o EF manter um histórico separado. Enquanto `PersistenciaAssistente` continuar aceitando `SqlServer`, uma mudança de modelo precisa de migration nas duas pastas — ou a decisão explícita de aposentar o histórico SQL Server. A cópia dos dados antigos foi feita uma vez com `tools/Finance.PostgreSqlMigrator`.

## 10. Onde ficam as telas e seus eventos?

`MainActivity` encaminha a abertura do app. `TelaBase` fornece montagem, controles, status e navegação. Cada Activity tem `OnCreate`, semelhante ao ponto em que você monta e liga eventos de um Form, mas o Android controla quando ela é destruída e recriada.

| Tela | Responsabilidade |
| --- | --- |
| `AcessoActivity` | Entrar e navegar para cadastro/recuperação |
| `CadastroActivity` | Registrar e reenviar confirmação |
| `RecuperacaoActivity` | Solicitar recuperação e definir nova senha |
| `DashboardActivity` | Visão geral, atualização, cartões e menu |
| `ConectarOpenFinanceActivity` | Abrir widget e registrar conexão concluída |
| `OpenFinanceActivity` | Percorrer instituições, contas e transações importadas |
| `PreferenciasActivity` | Opções visuais e ocultação de valores |
| `PerfilActivity` | Nome e acesso a outras áreas |
| `RevisaoActivity` | Pendências originadas da captura de notificações |
| `OrigensActivity` | Configuração da captura legada e permissão do Android |
| `HistoricoActivity` | Histórico paginado com filtros; botões para sugerir categorias e enriquecer CNPJ |
| `DetalheMovimentacaoActivity` | Categoria, descrição pessoal e revisão de uma movimentação |
| `AnaliseCategoriasActivity` | Despesas por categoria no período, por fonte e moeda |
| `RegrasCategoriaActivity` | Ver, remover e reaplicar regras de categoria aprendidas |

`Button.Click` equivale à ideia de `OnClick`. O código associa lambdas que chamam a API. `LinearLayout`, `ScrollView`, `TextView` e `EditText` são componentes nativos. `dp` dimensiona espaço conforme a densidade; `sp` é apropriado para texto respeitando escala de fonte.

Não existe uma persistência automática de todos os campos de uma Activity. Rotação, retorno do segundo plano e troca de usuário precisam ser testados. Compilar não prova que a tela ficou confortável.

## 11. O que ficou da captura de notificações?

O Android chama `FinanceNotificationListener` quando existe permissão. `EstadoCaptura` verifica autorização local, usuário e bancos escolhidos. `FilaSqlite` guarda itens protegidos no aparelho. `EnvioJobService` agenda envios, confirma itens recebidos e aumenta o intervalo depois de falhas.

Na API, `ImportacaoService` valida o envelope, instalação e identidade da ocorrência. `ProtecaoObservacoes` protege o texto. `RevisaoService` permite confirmar, corrigir, descartar e excluir; usa versão/ETag para evitar sobrescrever edição concorrente. `ExpiracaoPendenciasService` trata pendências vencidas.

Essas peças continuam no código para preservar o trabalho e os dados existentes. O novo fluxo Pluggy não depende de capturar uma notificação de compra no celular. O fato de um banco existir no catálogo não prova interpretação automática homologada de seus textos.

## 12. HTTP, erros e depuração

| Resultado | Como interpretar |
| --- | --- |
| `200` | Operação concluída com resposta |
| `201` | Recurso criado |
| `400` / `422` | Entrada inválida, conforme o contrato da rota |
| `401` | Login/token não aceito |
| `403` | Usuário identificado, mas sem autorização para aquela conexão |
| `404` | Rota/recurso não encontrado ou não visível para aquele usuário |
| `412` | Versão de edição ficou antiga, nos endpoints com ETag |
| `429` | Limite de chamadas; aguardar |
| `503` | Dependência indisponível ou sincronização não concluída |

Um erro de conexão ocorre antes de obter uma resposta HTTP. Pode ser API desligada, porta, cabo, `adb reverse`, certificado ou endereço. Não significa automaticamente senha errada.

No aparelho, `localhost` é o próprio aparelho. O ambiente atual usa `https://localhost:5081` com `adb reverse` para encaminhar ao PC. O APK Debug confia no certificado preparado localmente. Publicação exigirá endereço e certificado apropriados, além de email e banco persistentes.

Para acompanhar uma atualização, coloque breakpoints nesta ordem:

1. `DashboardActivity.Carregar` — exige depuração Android.
2. `DashboardSyncService.SynchronizeAsync` — veja qual conta está sendo atualizada.
3. `PluggyEndpoints.SincronizarTransacoesAsync`, em `PluggyEndpoints.Sincronizacao.cs` — depuração da API.
4. `LeitorTransacoesPluggy.LerTodasAsync` — confira a paginação.
5. `TransacaoOpenFinance.Atualizar` — confira campos externos versus pessoais.
6. `SaveChangesAsync` no endpoint — ponto da gravação.

F5 na API não depura automaticamente o Android. Se a DLL estiver bloqueada por `Finance.Api`, pare a execução anterior antes de recompilar. Não edite `Microsoft.Common.CurrentVersion.targets`: é um arquivo do SDK que reporta a falha, não a causa do bloqueio.

## 13. Testes: o que cada conjunto comprova?

| Projeto | O que verifica | Dependências |
| --- | --- | --- |
| `Finance.Domain.Tests` | Regras e estados das entidades | Nenhum banco/celular |
| `Finance.Mobile.Core.Tests` | Sessão, valores, agregação e sincronização simulada | Nenhum celular |
| `Finance.Api.Tests` | HTTP, persistência, isolamento, migrations, integração simulada Pluggy | SQL Server Express (`FINANCE_TEST_SQLSERVER`) para laboratório e compatibilidade; PostgreSQL local (`FINANCE_TEST_POSTGRES`) para o assistente |
| `Finance.Android.Tests` | Instrumentação nativa | Aparelho/emulador e ferramentas Android |

`Fact` representa um caso; `Theory` repete um teste com entradas diferentes. Um `Assert` compara o resultado com a regra esperada. A estrutura comum é preparar → executar → verificar. Os testes Pluggy novos usam dados sintéticos e não consultam seus bancos reais.

Os testes de laboratório agora selecionam explicitamente `ModoAplicacao=Laboratorio`. Os pessoais selecionam `Assistente`. Assim, a configuração que você usa no F5 não decide qual conjunto de rotas um teste recebe.

## 14. Limitações e próximos passos reais

As correções desta revisão cobrem propriedade, paginação da importação, falhas parciais e preparação dos testes. Depois disso vieram histórico paginado com filtros de período, resumos e categorias (specs 009–018). Ainda faltam: sincronização longa em segundo plano no servidor, conciliação entre origens (transferência entre contas próprias, pagamento de fatura) e publicação real.

`OpenFinanceActivity` recebe a lista e mostra até 100 transações; para navegar por tudo, use `HistoricoActivity`, que pagina no servidor. Isso é uma limitação da apresentação/consulta, distinta do antigo corte de importação em 20 páginas. Importar todo o histórico não faz a tela automaticamente mostrar tudo.

A validação de domínio das novas entidades, a precisão monetária nos limites do provedor, a concorrência na revisão e a acessibilidade ainda merecem evolução. Não trate esta correção como homologação de todas as tarefas de 007 e 008.

Antes de IA, precisamos de dados cuja origem, período, completude e conciliação sejam compreensíveis. Depois disso, as explicações poderão apontar para transações concretas e números verificáveis.

## 15. Como encontrar o arquivo certo para mudar algo

| Quero mudar… | Começo por… |
| --- | --- |
| Layout e botões comuns | `TelaBase.cs` |
| Conteúdo da visão geral | `DashboardActivity.cs` e `DashboardAggregator.cs` |
| Ordem e tratamento da sincronização no celular | `DashboardSyncService.cs` |
| Endereço da API usado pelo APK | `AppServices.cs` |
| Cadastro/login | `IdentidadeEndpoints.cs`, `AcessoActivity.cs`, `CadastroActivity.cs` |
| Quem pode acessar um item Pluggy | `PropriedadeOpenFinance.cs` e `PropriedadeOpenFinanceFilter.cs` |
| Chamadas ao provedor | `PluggyClient.cs` e seus contratos |
| Regras de uma transação importada | `TransacaoOpenFinance.cs` |
| Colunas/tabelas | `AssistenteDbContext.cs`, depois migrations (ver "dois históricos de migrations" na seção 9) |
| Categorias e sugestão automática | `CategoriasPessoais.cs` e `ClassificadorCategorias.cs` |
| Banco usado pela API | `PersistenciaAssistente.cs` e a configuração `Assistente:Banco:Provedor` |
| Publicação | `Dockerfile`, `deploy/oracle/` e `specs/015-publicacao-oracle/quickstart.md` |
| Tratamento HTTP de uma operação | Arquivo `...Endpoints.cs` correspondente |
| Entender uma função específica | [Catálogo por arquivo e método](catalogo/README.md) |

Para aprender sem se perder, siga um comportamento de ponta a ponta. “Alterar meu nome” é menor que “entender todas as classes”; depois de acompanhar esse caminho, o fluxo de uma sincronização fica mais fácil de reconhecer.
