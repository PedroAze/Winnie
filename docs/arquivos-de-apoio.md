# Arquivos de apoio, testes e recursos

Complemento do [catálogo C#](catalogo/README.md) e do [guia explicado](entenda-o-winnie.md). Revisão: 05/12/2026.

## Configuração e build

| Arquivo | Como participa |
| --- | --- |
| `global.json` | Seleção do SDK |
| `Directory.Packages.props` | Versões NuGet centralizadas |
| `Finance.sln` / `Finance.Backend.slnf` | Solução completa / seleção para backend; não são dois sistemas distintos |
| `src/*/*.csproj` | Define alvo e referências de cada projeto |
| `src/Finance.Api/appsettings.json` | Valores base de configuração, não é local apropriado para segredos pessoais |
| `appsettings.Development.json` | Complemento para ambiente de desenvolvimento |
| `src/Finance.Api/Properties/launchSettings.json` | Perfis de execução e URLs locais |
| `.vscode/launch.json` | Configuração local de depuração; deve iniciar `Finance.Api.dll`, não uma biblioteca aleatória |
| `.vscode/tasks.json` | Tarefas locais usadas antes de depurar/compilar |
| `.gitignore` | Evita versionar saídas, segredos e arquivos locais |
| `.config/dotnet-tools.json`, quando presente | Ferramentas locais do .NET utilizadas no repositório |
| `Dockerfile` / `.dockerignore` | Imagem ARM64 da API para publicação |
| `deploy/oracle/compose.yaml`, `Caddyfile`, `.env.example` | Publicação: API, PostgreSQL interno e Caddy (HTTPS). O `.env` real e `secrets/` são ignorados pelo Git |
| `.github/workflows/ci.yml` | CI no GitHub Actions: build e testes do backend em Linux, com PostgreSQL e SQL Server em containers descartáveis e certificado do keyring gerado na hora. As senhas ali valem só para esses containers |
| `tools/postgres/compose.yaml`, `postgres.local.env.example` | PostgreSQL local de desenvolvimento em Docker; o `postgres.local.env` real é ignorado |

User Secrets ficam fora do repositório. Para este projeto, o identificador é `Finance.Api.Local`. Não cole seu arquivo completo em issues, guias ou commits. A configuração de desenvolvimento não substitui um cofre e uma política de implantação para produção.

## Scripts PowerShell

| Script | Efeito | Quando usar |
| --- | --- | --- |
| [Iniciar-EmailLocal.ps1](../tools/Iniciar-EmailLocal.ps1) | Prepara/inicia Mailpit local | Para receber confirmação e recuperação no desenvolvimento |
| [Preparar-AndroidLocal.ps1](../tools/Preparar-AndroidLocal.ps1) | Exporta certificado público local para o APK Debug, gera configuração HTTPS local e prepara ponte USB | Ao preparar/recriar o ambiente Android |
| [Conectar-AndroidLocal.ps1](../tools/Conectar-AndroidLocal.ps1) | Executa `adb reverse tcp:5081 tcp:5081` | Ao reconectar celular ou reiniciar PC/aparelho |
| [Testar-ConexaoAndroid.ps1](../tools/Testar-ConexaoAndroid.ps1) | Prepara ponte e consulta endpoint de perfil; `401` é esperado sem login | Para separar problema de rede de problema de acesso |
| [Testar-AcessoLocal.ps1](../tools/Testar-AcessoLocal.ps1) | Exercita o fluxo de acesso local | Com API/email configurados, seguindo o quickstart |
| [Testar-Android.ps1](../tools/Testar-Android.ps1) | Cria usuário fictício, confirma pelo Mailpit e roda instrumentação no aparelho | Para testar login nativo; não é apenas uma compilação |
| [Instalar-AndroidLocal.ps1](../tools/Instalar-AndroidLocal.ps1) | Compila o APK Debug em `.local/android-install` e instala com `adb install -r` | Para atualizar o app no celular (USB ou depuração sem fio) |
| [postgres/Iniciar-PostgreSql.ps1](../tools/postgres/Iniciar-PostgreSql.ps1) | Sobe o container `winnie-postgres`; com `-CriarConfiguracao`, cria o `postgres.local.env` a partir do exemplo | Antes de usar a API ou rodar os testes do assistente |
| [postgres/Parar-PostgreSql.ps1](../tools/postgres/Parar-PostgreSql.ps1) | Derruba o container (o volume com os dados permanece) | Para liberar recursos |
| [postgres/Aplicar-Migrations-PostgreSql.ps1](../tools/postgres/Aplicar-Migrations-PostgreSql.ps1) | Aplica as migrations PostgreSQL no banco local | Depois de criar o banco ou receber uma migration nova |
| [Testar-AssistenteLocal.ps1](../tools/Testar-AssistenteLocal.ps1) | Confere Docker/PostgreSQL, define `FINANCE_TEST_POSTGRES` só no processo e roda domínio, núcleo móvel e testes do assistente | Validação principal do dia a dia |
| [Testar-LaboratorioSqlServer.ps1](../tools/Testar-LaboratorioSqlServer.ps1) | Roda só os testes do laboratório histórico; exige `FINANCE_TEST_SQLSERVER` | Ao mexer no laboratório |

O migrador SQL Server → PostgreSQL (`Migrar-SqlServer-Para-PostgreSql.ps1` e `tools/Finance.PostgreSqlMigrator`) foi usado uma vez em 23/10/2026 e removido em 06/12/2026, junto com o SQL Server do assistente; continua no histórico do Git.

Scripts podem ter efeitos no ambiente e criar dados fictícios. Abra o arquivo antes de executá-lo. O parâmetro `-Serial`, nos scripts que o declaram, escolhe um dispositivo quando há mais de um.

## Recursos Android

| Arquivo/grupo | Papel |
| --- | --- |
| `Properties/AndroidManifest.xml` | Identidade, permissões e opções do aplicativo; atributos C# também participam do manifesto final gerado |
| `Resources/values/strings.xml` | Textos de recursos, como nome do app |
| `Resources/values/styles.xml` | Tema nativo |
| `Resources/values/ic_launcher_background.xml` | Cor/fundo do ícone |
| `Resources/xml/network_security_config.xml` | Política de rede/certificados; Debug pode usar a versão gerada em `.local` |
| `Resources/layout/activity_main.xml` | Layout remanescente; telas atuais são construídas por `ScreenBase` e Activities |
| `Resources/mipmap-*/appicon*.png` | Imagens do ícone nas densidades do Android |
| `Resources/mipmap-anydpi-v26/appicon*.xml` | Definição do ícone adaptativo |
| `Resources/AboutResources.txt` | Instruções do template sobre recursos |

Arquivos de `obj/` são gerados. Alterar o manifesto gerado ali perde efeito na próxima compilação; altere o código/manifesto de origem.

## Página web do laboratório

[index.html](../src/Finance.Api/wwwroot/index.html) define os formulários e áreas da página. [styles.css](../src/Finance.Api/wwwroot/styles.css) define apresentação. [app.js](../src/Finance.Api/wwwroot/app.js) liga eventos e chama as rotas fictícias. [account-list.js](../src/Finance.Api/wwwroot/account-list.js) cuida da busca/listagem separadamente da conta selecionada.

| Função em `app.js` | Responsabilidade |
| --- | --- |
| `byId` | Localiza um elemento da página pelo ID |
| `clearBalance` | Remove a apresentação do saldo selecionado |
| `showAccount` | Confere formato/identidade da resposta e aceita o estado da conta |
| `invalidateSelection` | Invalida leitura anterior quando a seleção muda |
| `openAccount` | Consulta e apresenta a conta escolhida; a função local `isCurrent` confere se a resposta ainda corresponde à seleção |
| `send` | Envia operação HTTP e trata resposta/falha |
| `isMovementRejection` | Identifica rejeições esperadas de depósito/saque |
| `refreshBalanceAfterRejection` | Consulta o saldo após uma rejeição para manter estado compreensível na tela |
| `accountPath` | Monta caminho da conta selecionada |
| `updateButtons` | Habilita/desabilita ações conforme o estado da interface |
| `clearStatement` | Limpa a apresentação do extrato |
| `invalidateStatement` | Cancela/invalida leitura antiga do extrato |
| `loadStatement` | Busca, valida e apresenta movimentos e continuação |

| Função em `account-list.js` | Responsabilidade |
| --- | --- |
| `el` | Localiza controle pelo ID |
| `createAccountList` | Cria controlador da lista e recebe callback para abrir uma conta |
| `updateButtons` | Sincroniza habilitação de controles com leitura/escrita em andamento |
| `render` | Monta a lista de contas, identificadores e botões Abrir |
| `invalidate` | Invalida a versão anterior e cancela requisição pendente |
| `load` | Busca e valida página de resultados |
| `refresh` | Reinicia a consulta a partir da busca atual |

Callbacks de `addEventListener` são funções anônimas, equivalentes à ideia de handlers de evento. Não são rotas de servidor. Essa página não é a interface web atual do assistente pessoal.

## Testes: leia os nomes como cenários

O [índice completo dos testes](catalogo/testes.md) relaciona cada arquivo e seus métodos nomeados. Os arquivos `*Fixture*` e `*Cenario*` preparam recursos e clientes; os `*Tests` contêm cenários e verificações. Um método com `Theory` pode gerar vários casos executados.

Os testes de banco criam bancos temporários com nomes controlados, aplicam migrations e removem os bancos que eles próprios criaram. Há duas variáveis:

- `FINANCE_TEST_POSTGRES`: testes do assistente; conexão administrativa com a base `postgres`.
- `FINANCE_TEST_SQLSERVER`: testes do laboratório; conexão administrativa com `master`.

Nunca aponte nenhuma delas para o banco pessoal. Sem a variável correspondente, os testes falham com mensagem explícita (não são pulados).

```powershell
# Na raiz do repositório
dotnet test .\tests\Finance.Domain.Tests\Finance.Domain.Tests.csproj
dotnet test .\tests\Finance.Mobile.Core.Tests\Finance.Mobile.Core.Tests.csproj

# Assistente (PostgreSQL): o script define FINANCE_TEST_POSTGRES a partir do postgres.local.env
.\tools\postgres\Iniciar-PostgreSql.ps1
.\tools\Testar-AssistenteLocal.ps1

# Laboratório (SQL Server Express)
$env:FINANCE_TEST_SQLSERVER = 'Server=.\SQLEXPRESS;Database=master;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
.\tools\Testar-LaboratorioSqlServer.ps1
```

Com as duas variáveis definidas na mesma sessão, `dotnet test Finance.Backend.slnf` roda tudo (548 testes em 06/12/2026). O CI roda essa mesma suíte em Linux a cada push; se um teste passa no PC e falha lá, a diferença costuma ser de sistema operacional (veja a seção "Integração contínua" do README).

Pare sua API antes de recompilar se o Windows reportar DLL bloqueada. Os testes não precisam que a API do F5 esteja rodando: criam seus próprios servidores de teste. Já os scripts de diagnóstico do aparelho consultam a API real local.

## Documentação do Spec-Kit

| Arquivo | Pergunta respondida |
| --- | --- |
| `spec.md` | O que o usuário precisa e quais comportamentos devem ser aceitos? |
| `plan.md` | Como organizar a implementação e as decisões técnicas? |
| `tasks.md` | Qual trabalho verificável ainda falta? |
| `data-model.md` | Quais dados, vínculos e invariantes são previstos? |
| `contracts/` | Como consumidores e API trocam dados? |
| `quickstart.md` | Como executar e conferir a funcionalidade? |
| `research.md` | Quais decisões foram pesquisadas e por quê? |
| `checklists/` | Qualidade dos requisitos e revisões específicas |
| `validation.md` | O que foi efetivamente testado e quais limitações restam? |

O guia descreve o código; o checklist registra trabalho. Se estiverem em desacordo, investigue em vez de assumir que o `[X]` prova um comportamento.
