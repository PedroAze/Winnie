# Guia de validacao - Assistente financeiro pessoal

## Estado atual

Backend da US1 implementado: cadastro, confirmacao de email, login/refresh/logout, perfil,
consulta/revisao de pendencias e detalhe/correcao/exclusao de movimentacoes.
App Android com acesso, perfil, revisao e captura inicial implementados. Importacao conservadora
encaminha formatos ainda nao homologados para revisao manual. Login/TLS validados em aparelho;
captura real e matriz completa de fila/revogacao ainda precisam ser validadas. Resumos e IA pendentes.

O modo Laboratorio continua separado. Dados de FinanceEstudos nao sao importados para pessoas.
Resultados efetivos e limites: [validation.md](validation.md). Tarefas: [tasks.md](tasks.md).

## Compilar e executar os testes

SDK10.0.401; backendnet8.0/C#12; Androidnet10.0-android. SQL Server Express real para integracao.
O filtro Finance.Backend.slnf permite trabalhar sem celular ou workload Android.

```powershell
dotnet build Finance.Backend.slnf -c Release
dotnet test tests/Finance.Domain.Tests -c Release
$env:FINANCE_TEST_SQLSERVER = 'Server=.\SQLEXPRESS;Database=master;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
dotnet test tests/Finance.Api.Tests -c Release --logger trx --results-directory TestResults/006-us1-manual
```

Os testes criam e removem somente seus catalogos FinanceTests_GUID. Usam duas pessoas ficticias,
email em memoria e tokens reais do Identity. Nao enviam email externo nem exigem o app Android.
Mobile.Core.Tests possui testes de sessao, cliente HTTP e identidade de observacoes.
Execute `dotnet test tests/Finance.Mobile.Core.Tests -c Release`; consulte validation.md para evidencias.

## Preparar a API pessoal no PC

Neste PC, em2026-10-04, FinanceAssistente foi criado no SQL Express e a migration
CriarAssistentePessoal foi aplicada. ConnectionStrings:Assistente foi salva em user-secrets
do projeto Finance.Api. O perfil Assistente iniciou em https://localhost:5081.
Para executar pelo VS Code, encerre a depuracao anterior com Shift+F5 e inicie novamente
com F5 usando o perfil Assistente. A raiz / retorna404; ainda nao existe tela web pessoal.

Em outro ambiente, escolha um catalogo diferente do laboratorio e confira os destinos:

```powershell
$env:ConnectionStrings__Assistente = 'Server=.\SQLEXPRESS;Database=FinanceAssistente;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
$env:ConnectionStrings__Finance = 'Server=.\SQLEXPRESS;Database=FinanceEstudos;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
dotnet ef database update --context AssistenteDbContext --project src/Finance.Infrastructure --startup-project src/Finance.Api
dotnet user-secrets set 'ConnectionStrings:Assistente' $env:ConnectionStrings__Assistente --project src/Finance.Api
```

Se o laboratorio usa outro catalogo, ajustar ConnectionStrings__Finance para o destino real.
A factory de migrations le ConnectionStrings__Assistente do ambiente; nao depende de user-secrets.
Nao usar --connection para apontar ao laboratorio. O servidor nunca executa migration no startup.

## Caixa de email local (Mailpit)

Neste PC, o SMTP de desenvolvimento ja esta configurado em user-secrets e validado.
O Mailpit1.31.4 foi instalado em `.local/mailpit/` (ignorado pelo Git), com checksum
SHA256 da distribuicao oficial. Escuta somente127.0.0.1, SMTP1025 e interface8025;
nao foi configurado encaminhamento externo. Mensagens ficam no banco local do Mailpit.

1. Abra [a caixa de email no navegador](http://127.0.0.1:8025).
2. Depois de reiniciar o PC, inicie a caixa pelo script abaixo.
3. Inicie a API com F5 no perfil Assistente; se ja estava aberta antes de configurar SMTP,
   encerre com Shift+F5 e inicie novamente.
4. Execute a jornada automatizada abaixo para criar uma pessoa ficticia e testar todo o acesso.
   Os emails de confirmacao e recuperacao aparecem na caixa. O script usa esses codigos
   automaticamente; ao terminar, o codigo de recuperacao ja foi utilizado.

```powershell
.\tools\Iniciar-EmailLocal.ps1 -Abrir
# Inicie a API pelo F5 antes do proximo comando:
.\tools\Testar-AcessoLocal.ps1
```

A jornada verifica bloqueio antes de confirmar, confirmacao, login, perfil, recuperacao,
senha anterior rejeitada, revogacao apos troca e logout (acesso/refresh).
Usa HTTPS com validacao de certificado normal, sem bypass TLS.
Cria uma pessoa ficticia nova em FinanceAssistente por execucao, mantendo o perfil e os emails
para inspecao; senhas aleatorias e tokens nao sao salvos nem mostrados.
Aguarde ao menos60segundos entre execucoes: o limite de login continua ativo.
Contas ficticias de tentativas interrompidas podem ficar sem confirmacao.

Para outro PC, configure tambem o SMTP local:

```powershell
dotnet user-secrets set 'Assistente:Email:Host' '127.0.0.1' --project src/Finance.Api
dotnet user-secrets set 'Assistente:Email:Port' '1025' --project src/Finance.Api
dotnet user-secrets set 'Assistente:Email:From' 'finance@example.test' --project src/Finance.Api
dotnet user-secrets set 'Assistente:Email:EnableSsl' 'false' --project src/Finance.Api
```

Para encerrar a caixa, use o Gerenciador de Tarefas e encerre o processo mailpit.exe.
O script nao instala servico nem inicializacao automatica com o Windows.
Referencia: [instalacao oficial do Mailpit](https://mailpit.axllent.org/docs/install/).

SSL desabilitado aqui serve somente a caixa local com dados ficticios. Para SMTP externo,
configurar Host/Port/From/Username/Password com TLS, usando segredos; nenhum provedor foi contratado.
Sem SMTP, cadastro/recuperacao retornam503; o Identity pode ja ter criado o cadastro nao confirmado.
Apos configurar o email, usar resendConfirmationEmail para reenviar a confirmacao.
A API nao retorna codigos de email em HTTP nem os escreve em logs.

A API pessoal usa https://localhost:5081. A pagina antiga e /api/contas retornam404 neste modo.
As rotas pessoais exigem bearer; o keyring fica em LocalApplicationData/FinanceAssistente/keyring,
protegido por DPAPI do usuario Windows. Preservar esse diretorio entre reinicios. Pode configurar
Assistente:KeyRingPath com caminho absoluto fora do repositorio; nao apagar para resolver erros.

## Jornada HTTP implementada

1. POST /api/assistente/auth/register com email/password; abrir a confirmacao recebida na caixa local.
2. POST /api/assistente/auth/login?useCookies=false com email/password. Guardar accessToken/refreshToken
   no cliente; enviar Authorization: Bearer accessToken nas rotas pessoais. Nao ha cookies/JWT.
3. PUT /api/assistente/perfil com nomeExibicao; GET consulta apenas o proprio perfil.
4. GET /api/assistente/pendencias lista candidatos proprios,20 por pagina. O banco novo fica vazio:
   importacao agora exige instalacao autorizada; nao existe endpoint publico para inserir fixtures.
5. GET /pendencias/{id} retorna evidencia propria e ETag; POST /pendencias/{id}/confirmacao exige
   If-Match com esse ETag e valor(string),moeda(BRL),tipo(entrada/saida),data(yyyy-MM-dd),categoria,
   fonte/descricao opcionais. Todos esses recursos ficam sob /api/assistente.
6. GET /movimentacoes/{id} e PUT /movimentacoes/{id} permitem corrigir o registro; DELETE exclui.
   DELETE /pendencias/{id} descarta. Mutacoes exigem If-Match:428 ausente,400 malformado,412 antigo.
7. IDs alheios retornam404; sem token401. Confirmar/corrigir valor invalido retorna422 sem mutar.
   Exclusao remove dados financeiros/descritivos; permanece marcador de importacao sem texto bruto.
8. Texto pendente fica cifrado, e e apagado na mesma transacao de confirmacao/descarte.
   Aos30dias, acesso retorna410 e apaga texto. Manutencao verifica lotes a cada minuto, mesmo sem consulta.
9. POST /auth/logout revoga todas as sessoes dessa pessoa, inclusive refresh. Acesso expira em30min,
   refresh em7dias. Cinco tentativas por minuto/IP/rota de identidade; cinco senhas incorretas bloqueiam5min.

Cenarios completos de revisao com registros preparados estao em RevisaoIsolamentoTests;
continuam a forma reproduzivel de testar revisao independentemente da captura. Resumo de totais pertence a US3.

## Validar a estrutura Android

Conectar celular Android8/API26+ por USB, habilitar Depuracao USB e autorizar o PC,
ou iniciar emulador. Com apenas um dispositivo conectado:

```powershell
$adbFinance = 'C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe'
& $adbFinance devices -l
# Continuar apenas se o estado for device, nao unauthorized/offline.
dotnet build src/Finance.Android -c Debug
dotnet build tests/Finance.Android.Tests -c Debug
& $adbFinance install -r 'src/Finance.Android/bin/Debug/net10.0-android/br.com.finance.assistente-Signed.apk'
& $adbFinance install -r 'tests/Finance.Android.Tests/bin/Debug/net10.0-android/br.com.finance.assistente.tests-Signed.apk'
& $adbFinance shell am instrument -w 'br.com.finance.assistente.tests/br.com.finance.assistente.tests.InstrumentacaoNativa'
```

Esperado PASS e termino bem-sucedido da instrumentacao; alguns aparelhos omitem a linha INSTRUMENTATION_CODE. Crash/ausencia de resultado nao concluem T003.
Abrir Assistente Financeiro no aparelho mostra a tela inicial. Com varios aparelhos, acrescentar
-s SERIAL a cada comando adb. Este teste nao e executado por dotnet test.

T003 validada com runner corrigido no Samsung SM-S928B, Android16/API36.
O teste de acesso agora exige API em5081 e redirecionamento USB; veja abaixo.


## Usar as telas novas e preparar a captura

1. Conecte o celular com depuracao USB autorizada. Apos reiniciar o PC ou desconectar o cabo:
   `.\tools\Preparar-AndroidLocal.ps1`. Se houver varios aparelhos, use `-Serial SERIAL`.
2. Inicie Mailpit: `.\tools\Iniciar-EmailLocal.ps1 -Abrir`.
3. Inicie a API no perfil Assistente pelo F5. Deve anunciar HTTPS5081, nao HTTP5080.
   Alternativa: `dotnet run --project src/Finance.Api --launch-profile Assistente`.
4. Abra Assistente Financeiro no celular. Toque Criar cadastro, preencha email e senha
   com maiuscula, minuscula, numero e simbolo na nova tela e toque Cadastrar.
5. No PC, abra http://127.0.0.1:8025 e clique no link de confirmacao do email.
6. No celular, toque Voltar para entrar, informe email/senha e toque Entrar. Salve seu nome em Meu perfil.
7. Abra Configurar captura. Selecione os bancos instalados. Toque Autorizar acesso no Android
   e conceda o acesso somente se concordar. Volte ao app e toque Ativar bancos selecionados.
   O acesso do sistema e a selecao interna sao autorizacoes distintas.
8. Notificacoes futuras aceitas entram na fila cifrada. Enviar pendencias agora permite tentar
   envio imediato; o sistema tambem agenda envio eventual em segundo plano. PC/API e USB precisam
   permanecer disponiveis nesta configuracao local. Nenhum historico anterior e recuperado.
9. Use Revisar notificacoes > Carregar pendencias para conferir texto, informar valor/tipo/data
   e confirmar. Sem formato homologado, nao existe inclusao automatica. Nao confunda com saldo bancario.
10. Pausar captura interrompe coleta/envio; Sair limpa acesso local e pausa captura.
    Sem rede, a revogacao remota nao e garantida. Descartar fila exige confirmacao explicita.

A permissao do Android e concedida pela pessoa no aparelho; os scripts nao a concedem.
Captura real de cada banco ainda precisa de exemplos anonimizados e validacao independente.
A UI permite testes iniciais; nao declarar US1/US2 integralmente concluidas antes das tarefas restantes.

Teste de login pela tela, com cadastro ficticio e confirmacao automatizada no Mailpit:

```powershell
.\tools\Testar-Android.ps1
```

Esse teste exige ambos os APKs instalados e API/Mailpit iniciados. Cria pessoa ficticia,
confirma email, verifica TLS e login/perfil e solicita logout. Nao autoriza notificacoes reais.

A migration AutorizarCaptura ja foi aplicada ao FinanceAssistente deste PC. Em outro ambiente,
aplique `dotnet ef database update` com o contexto/conexao pessoais, conforme acima, e configure
uma chave aleatoria Base64 de32bytes em user-secrets sob Assistente:Importacao:ChaveHmac.
Nao publicar ou regenerar essa chave ao reiniciar a API. Sem ela, importacao retorna503.

## Android informa sem conexao, mas a API esta aberta

Confira a porta: o app usa HTTPS5081. HTTP5080 nao atende esse cliente, mesmo com o USB conectado.
Neste PC foram criados .vscode/launch.json e tasks.json (configuracao local ignorada pelo Git).
Use Ctrl+Shift+D, selecione Finance Assistente (Android - HTTPS 5081) e clique no triangulo verde.
Encerre a depuracao anterior com Shift+F5 antes de iniciar. Essa configuracao explicita modo,
ambiente e URL, sem depender do perfil que uma extensao de depuracao personalizada escolheu.
O terminal precisa mostrar Now listening on: https://localhost:5081.
Se desconectar/reiniciar o celular, execute novamente tools/Preparar-AndroidLocal.ps1.

### Reconexao USB durante o uso

O redirecionamento adb reverse desaparece quando o celular desconecta/reconecta.
A configuracao local Finance Assistente (Android - HTTPS 5081) agora executa
Conectar Android por USB antes da compilacao. Se reconectar com a API ja aberta,
nao precisa recompilar/reiniciar: execute `.\tools\Conectar-AndroidLocal.ps1`.
Isso apenas restabelece a ponte USB, sem alterar certificados ou dados.

### F5 da extensao C# Custom Build & Debug

A extensao SoubhikDevTools intercepta F5 e cria sua propria configuracao, ignorando o perfil
selecionado no launch.json nesse comando. Neste PC, .vscode/csharp-custom.json e settings.json
agora configuram explicitamente HTTPS5081, modo Assistente e ambiente Development.
Execute Developer: Reload Window uma vez apos criar esses arquivos; a extensao descobre
csharp-custom.json apenas na inicializacao. Depois use F5 com Program.cs da API aberto.
Esses ajustes sao locais (.vscode ignorado pelo Git).

Diagnostico unico se o celular informar falta de conexao:
`.\tools\Testar-ConexaoAndroid.ps1` (repara ponte USB e exige401 da rota de perfil anonima).
Se a API estiver fechada ou em5080, o diagnostico informa o problema sem criar outra instancia.


## Guias de aprendizado e uso

Para explicações passo a passo, consulte [o guia de uso](../../docs/guia-de-uso.md),
[o guia de C#/Android para quem vem do Delphi](../../docs/guia-do-codigo.md) e
[o roteiro das próximas entregas](../../docs/proximos-passos.md).


## Validar a navegação nova sem API — UX01/UX02

Depois de compilar e instalar ambos os APKs conforme este guia, com um aparelho conectado:

```powershell
$adbFinance = 'C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe'
& $adbFinance shell am instrument --user 0 -w -e somenteUi true 'br.com.finance.assistente.tests/br.com.finance.assistente.tests.InstrumentacaoNativa'
```

Esse modo abre entrada/cadastro/recuperação e verifica retorno, sem enviar emails ou credenciais.
Não valida envio de cadastro nem revisão autenticada. A execução completa com API continua
em tools/Testar-Android.ps1. Nesta retomada, o aparelho não estava conectado para executar.

Na revisão, conferir manualmente: escolher Entrada/Saída e categoria, valor 32,50 e 32.50,
rejeitar 0/0,001/1.234,56 sem perder preenchimento, cancelar calendário sem alterar a data,
salvar e reabrir detalhe com data/categoria preservadas, erro de rede e versão antiga.
Conferir teclado, fonte ampliada e rolagem. Recriação da Activity ainda não preserva o rascunho.


### F5 sem iniciar: dependência do depurador

Em 05/10/2026, o log do VS Code registrou falha na ativação do C# Dev Kit:
`C# extension (ms-dotnettools.csharp) is not installed or not activated.`
A extensão oficial C# v2.160.4 foi instalada pelo CLI; API compilada com zero erros/avisos.
Recarregue a janela pelo comando Developer: Reload Window (Ctrl+Shift+P), aguarde a ativação
do C# e use Ctrl+Shift+D → Finance Assistente (Android - HTTPS 5081) → botão verde.
Depois confira F5 com Program.cs aberto. A extensão personalizada também depende do
mesmo depurador coreclr; ter apenas Dev Kit/Custom Build não substitui essa dependência.
Esta correção foi validada pela instalação e build; a execução do F5 na interface ainda
precisa ser conferida após recarregar. Não alterar arquivos .targets do SDK.


## Configuração atual das extensões — 05/10/2026

Esta orientação substitui os ajustes anteriores de C# Custom Build & Debug descritos acima.
Por solicitação do usuário, foram removidos C# Custom Build & Debug, C# Dev Tools e C# API
Console. Mantidos C# e C# Dev Kit da Microsoft e seu .NET Install Tool. A extensão C# foi
reinstalada, pois estava novamente ausente do inventário. Outras linguagens não foram alteradas.
Configurações csharpCustom e seu arquivo local foram removidos; launch.json volta a apontar
para a DLL da API via workspaceFolder, usando o depurador oficial e a tarefa de preparação USB.

Recarregar a janela é necessário para descarregar as extensões antigas. Depois abrir
Executar e Depurar (Ctrl+Shift+D), selecionar Finance Assistente (Android - HTTPS 5081)
e iniciar pelo triângulo verde ou F5. Se houver depuração ativa, pará-la antes de recompilar.
A instalação foi verificada pelo CLI; F5 precisa de confirmação na interface após recarregar.
