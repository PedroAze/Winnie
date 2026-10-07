# Evidencias de implementacao - Assistente financeiro

Data: 2026-10-03 (America/Sao_Paulo).
Estado: backend US1 implementado e validado; jornada Android da US1 pendente.

## Revisao apos correcoes

- I1: contrato GET /movimentacoes aceita fonte e semFonte; igualdade ordinal apos Trim,
  caixa/acentos preservados. Plano, modelo e T052/T054/T055 coerentes; T057 cobre a UI.
- I2: Instalacao minima prevista para T014 e mapeamento previsto para T018, antes das fixtures de revisao;
  T032 acrescenta autorizacao e endpoints. T007 prepara a fixture; provisionamento completo
  depende de T018/T020. Nao e necessario implementar captura antes da revisao US1.
- 15 FR e 10 SC associados a 74 tarefas. Achados I1/I2 resolvidos nos documentos;
  essa revisao nao e evidencia de que os comportamentos foram implementados.
- Checklist de requisitos: 16 marcados, nenhum pendente; marcadores preservados.

## T001 - Base verificada

- SDK 10.0.401; backend net8.0/C#12.
- Workload Android 36.1.69 instalado; SDK Android em
  `C:/Program Files (x86)/Android/android-sdk`, plataformas 35 e 36.
- JDK em `C:/Program Files/Android/openjdk/jdk-21.0.8`.
- `adb devices -l`: nenhum dispositivo conectado; nenhum AVD encontrado no perfil.
- `dotnet test Finance.sln -c Release --logger trx --results-directory TestResults/006-baseline`
  com FINANCE_TEST_SQLSERVER apontando para master em .\SQLEXPRESS:
  **81 testes Domain + 235 testes API aprovados; zero falhas e zero ignorados.**
- Resultados TRX locais em TestResults/006-baseline (ignorados pelo Git).
- A suite usa bases descartaveis; nao houve migracao do catalogo do laboratorio.

## T002 - Projetos portateis preparados

- Finance.Mobile.Core net8.0/C#12 e Finance.Mobile.Core.Tests xUnit adicionados a Finance.sln.
- `dotnet build tests/Finance.Mobile.Core.Tests -c Release`: aprovado, zero avisos/erros.
- Ainda sem casos novos de comportamento: nao contabilizar esse build como testes executados.

## T003 - Android em preparacao

- Aplicativo nativo net10.0-android, minimo API26, pacote br.com.finance.assistente.
- Tela inicial de preparacao e projeto de instrumentacao para verificar abertura.
- Compilacao inicial falhou NETSDK1147: MonoTargets 10.0.12 exigido, somente10.0.11 instalado.
- Restauracao oficial concluida com sucesso: `dotnet workload restore src/Finance.Android/Finance.Android.csproj --skip-manifest-update`.
  O CLI tambem sincroniza workloads existentes registrados pelo Visual Studio.
- `dotnet build src/Finance.Android -c Debug`: aprovado, zero avisos/erros; APK assinado gerado.
- `dotnet build tests/Finance.Android.Tests -c Debug`: aprovado, zero avisos/erros; APK de instrumentacao gerado.
- Corrigida referencia de projeto app->instrumentacao: os APKs sao independentes,
  sem referencia de assembly do aplicativo. A referencia anterior provocava MSB4018 ao gerar runtimeconfig por RID.
- A restauracao sincronizou workloads maui-windows/maccatalyst/ios/android previamente instalados;
  o SDK global.json continua10.0.401. O projeto nao adotou essas outras plataformas.
- `adb devices -l` repetido apos retomar: nenhum celular/emulador conectado.
- Execucao em dispositivo pendente. T003 permanece aberta ate abertura comprovada.
- Comandos de instalacao e instrumentacao registrados no quickstart. Build nao prova execucao.

## Preparacao complementar

- Finance.Backend.slnf referencia a unica Finance.sln e exclui Android.
- .gitignore ampliado para chaves, keyrings, bancos locais e pacotes Android.
- T004: versoes centrais Identity.EntityFrameworkCore8.0.31 e Microsoft.Data.Sqlite8.0.31 registradas.
  Referencias de uso serao adicionadas conforme os comportamentos forem implementados.
- `dotnet build Finance.Backend.slnf -c Release`: aprovado, zero avisos/erros.
- T005: convencao de fixtures criada em tests/Fixtures/Notificacoes/README.md;
  git check-ignore confirmou exclusao de APK, keystore, keyring e SQLite.
- T001/T002/T004/T005 concluidas. T003 parcial. Progresso da fundacao abaixo.
- I3 corrigido: checkpoint backend independente da execucao Android, conforme autorizacao do responsavel.
  T003 continua aberta; integracao movel exige dispositivo antes de declarar sua validacao concluida.
- .specify/extensions.yml ausente: nenhum hook antes/depois de implementacao a executar.

## Limites na entrega anterior da fundacao

Sem endpoints de cadastro/revisao, Identity, migrations pessoais, captura, parsers bancarios ou IA implementados.
Nubank, Itau e Bradesco continuam sem homologacao. Nenhum teste Android foi executado.

## Fundacao backend - T006 a T009

- T006:13 cenarios executados antes do codigo;11 falharam por comportamento e2 passaram
  (preservacao do laboratorio). Apos T008,13/13 aprovados. Evidencias em
  TestResults/006-modo-red e TestResults/006-modo-green.
- T008: ModoAplicacao aceita Laboratorio ou Assistente; ausencia conserva laboratorio.
  Assistente nao registra servicos/rotas/pagina do laboratorio, exige sua propria conexao e
  rejeita catalogo coincidente, sem fallback ou migracao de dados antigos.
- T007: AssistenteFixture cria banco proprio FinanceTests_GUID vazio; nenhuma migration antiga.
  ApiAssistenteCenario usa esse catalogo, HTTPS de teste, relogio controlavel e caixa de email
  isolada. Duas credenciais de teste distintas estao preparadas. Entrar exige o endpoint real;
  cadastro/confirmacao/login de ambas so serao exercitados apos T018/T020/T021.
  Nao ha autenticacao falsa e nao se declara isolamento entre pessoas ja implementado.
- T009: perfil HTTPS5081, no-store, ProblemDetails sanitizado com codigo/correlationId.
  Data Protection usa ApplicationName Finance.Assistente e DPAPI do usuario Windows;
  keyring em LocalApplicationData/FinanceAssistente/keyring ou caminho absoluto externo
  configurado por Assistente:KeyRingPath. Startup rejeita caminho dentro do repositorio.
  Duas provas falharam antes e passaram depois: erro sanitizado/correlacao e reinicio/isolamento
  do keyring. A perda de chave com dados pessoais sera validada em T013/T023.
- Regressao: `dotnet test Finance.Backend.slnf -c Release --logger trx --results-directory TestResults/006-fundacao-regressao`
  com SQL Server real em bases proprias:81 Domain +252 API =333 aprovados, zero falhas/ignorados.
  Mobile.Core.Tests ainda nao contem testes; mensagem de ausencia esperada, sem contabilizar aprovacoes.
- Nenhuma migration pessoal aplicada. Os endpoints da US1 ainda nao existem; modo pessoal
  corretamente responde404 enquanto estes endpoints nao forem implementados.
- Incremento seguinte executado: backend US1, conforme registro abaixo.

## Backend US1 - 2026-10-03

- T010-T023: modelos Pessoa/Instalacao/Observacao/MovimentacaoPessoal, Identity e perfil,
  contexto/migration pessoal, revisao e retencao implementados. Dados financeiros nao dependem de saldo.
- Valores decimais positivos/exatos, categorias fixas e setters privados no dominio; correcao
  valida todos os campos antes de alterar estado. Fonte normalizada por Trim.
- Identity8 com confirmacao de email, refresh, recuperacao e logout. Stamp checado em toda
  requisicao autenticada; testes provam revogacao de todas as sessoes e refresh no logout/reset.
  SMTP configuravel; testes usam caixa em memoria, nenhum email externo enviado.
- Migration CriarAssistentePessoal gerada somente em Infrastructure/Assistente/Migrations.
  Aplicada em bases FinanceTests_GUID; nenhuma migration aplicada ao FinanceAssistente manual.
- FK composta rejeita vinculo cruzado; observacao produz no maximo uma movimentacao.
  ValorInteiro decimal(29,0)+centavos validado com0.01, valor elevado fracionario e decimal.MaxValue.
- Leitura e escrita por proprietario, ETag/If-Match; confirmacao/exclusao e limpeza do texto
  compartilham SaveChanges transacional. Dois confirmadores concorrentes nao duplicam dados.
- Teste concorrente reproduziu500 por indice unico; corrigido para412; rerun aprovou os8 cenarios.
- Texto bruto cifrado com finalidade vinculada a pessoa/observacao. Perda de keyring retorna
  erro sanitizado e preserva o estado, sem reinterpretar/apagar evidencia. Expiracao em30dias,
  verificada no acesso e por manutencao em lotes a cada minuto; descartar/confirmar apaga imediatamente.
- Evidencias de falha inicial:006-us1-domain-red (17),006-us1-auth-red (1),
  006-us1-persistencia-revisao-red (4). Os demais cenarios foram ampliados durante a implementacao.
- Regressao completa em TestResults/006-us1-regressao:103 Domain +272 API =375 aprovados,
  zero falhas/ignorados. Apos acrescentar transicao ignorada, dominio reexecutado em
  TestResults/006-us1-domain-final:104/104 aprovados.
- Correcao adicional: variantes de maiusculas/barra final da rota de login agora usam a
  mesma politica de cookies e particao do limitador. Teste reproduziu200 indevido antes
  da correcao (006-us1-rota-red); suite API final em TestResults/006-us1-api-final:
  273/273 aprovados. Total final das suites verificadas:377 casos (104 Domain +273 API),
  zero falhas ou ignorados. Contagens conferidas nos arquivos TRX em2026-10-04.
- Mobile.Core.Tests ainda vazio. Builds/testes acima sao backend, nao comprovam a jornada Android.
- T003 e T024-T027 pendentes: dispositivo, cliente/telas e jornada integrada. Nenhuma captura,
  parser bancario, resumo ou IA declarados concluidos. Amostras reais continuam pendentes por banco.
- .specify/extensions.yml ausente; nenhum hook de encerramento registrado.

## Correcao da inicializacao local - 2026-10-04

- F5 falhava por ausencia de ConnectionStrings:Assistente em user-secrets.
- Configurada conexao integrada Windows ao catalogo separado FinanceAssistente, em .\SQLEXPRESS.
- Migration20261004005958_CriarAssistentePessoal aplicada nesse catalogo; confirmadas12 tabelas.
  FinanceEstudos preservado. Nenhuma migration automatica adicionada ao startup.
- Corrigidos avisos CA2208, RCS1001 e RCS1251 indicados em ConfiguracaoAssistente e Program.
- Build aprovado e13/13 ModoAplicacaoTests aprovados. Perfil Assistente iniciou em HTTPS5081;
  processo de verificacao encerrado para liberar F5. SMTP permanece sem configuracao nesta etapa.

## Jornada com SMTP local real - 2026-10-04

- Mailpit1.31.4 Windows amd64 instalado em .local/mailpit e validado pelo SHA256 oficial:
  0dd6ec909a6f5b2b66682b22d82abce97ab793e30766bf2f642b691e70a4a16b.
- SMTP127.0.0.1:1025 e caixa web127.0.0.1:8025; nenhum relay externo configurado.
  Configuracao de email salva em user-secrets; ferramentas/emails locais ignorados pelo Git.
- tools/Testar-AcessoLocal.ps1 executado contra HTTPS5081 e FinanceAssistente no SQL Express,
  com certificado validado normalmente. Cadastro200; login antes da confirmacao401;
  link recebido por SMTP200; login200; perfil PUT/GET200 com nome persistido;
  recuperacao/reset200; senha anterior401; acesso/refresh anteriores401;
  novo login200; logout204; acesso/refresh apos logout401.
- Corrigida leitura dos destinatarios no script para Windows PowerShell5.1 (Address do array
  conflita com metodo interno; agora enumera cada destinatario explicitamente).
- Uma jornada final integral aprovada; duas tentativas anteriores deixaram pessoas ficticias
  sem confirmacao. Emails e perfis ficticios mantidos para inspecao; nenhuma senha/token salvo.
- API temporaria encerrada para liberar F5. Mailpit permanece em segundo plano.
- Validacao manual automatizada adicional, sem alterar a contagem anterior de testes xUnit.
  Android, captura e IA continuam pendentes.

## Primeiro aparelho conectado - 2026-10-04

- Samsung SM-S928B, Android16/API36, autorizado via USB.
- Build Debug do app e do projeto de instrumentacao: zero avisos/erros.
- Instalacao inicial reproduziu crash por ausencia de assemblies (Fast Deployment).
  Ambos os csproj agora definem EmbedAssembliesIntoApk=true para APK completo via adb.
  Referencia: https://learn.microsoft.com/en-us/dotnet/android/messages/xa0130
- APKs reinstalados com adb install --no-incremental -r.
- Abertura explicita no perfil principal aprovada: Status:ok, Activity MainActivity,
  processo permaneceu ativo apos a abertura. Comando (acrescentar -s SERIAL se necessario):
  adb shell am start --user 0 -W -n br.com.finance.assistente/crc64b4a018fdb7c8f864.MainActivity
- Instrumentacao ainda falha com UnsatisfiedLinkError em AberturaInstrumentation.n_onCreate;
  INSTRUMENTATION_CODE:0 nao e aprovacao. T003 continua aberta ate corrigir esse runner.
- App instalado e aberto na tela de preparacao. Cadastro/captura/IA ainda nao implementados no app.

## Incremento Android e captura inicial - 2026-10-04

- Retomado apos reinicio do PC. Samsung SM-S928B, Android16/API36 conectado e autorizado.
- T003 resolvida: ponte Java InstrumentacaoNativa evita callback Mono antes da inicializacao.
  APK completo instalado; instrumentacao retornou PASS. Runner antigo C# removido da compilacao.
- Telas nativas de acesso/cadastro/recuperacao, perfil, revisao e origens/fila implementadas.
  Teste no aparelho revelou ActivityNotFoundException apos login; Activities receberam nomes
  explicitos e navegacao explicita. Reexecucao passou com login real e abertura de perfil.
- TLS no aparelho validado com HttpsURLConnection e cliente real, sem bypass de certificado.
  Certificado publico local embarcado apenas em Debug, confianca restrita a localhost.
  USB: adb reverse tcp:5081 tcp:5081. Preparacao reproduzivel em tools/Preparar-AndroidLocal.ps1.
- tools/Testar-Android.ps1 criou pessoa ficticia, confirmou email no Mailpit e executou login
  pela UI; instrumentacao encontrou o perfil e acionou Sair. Nenhuma permissao de notificacoes
  foi concedida por script; nenhuma captura bancaria real declarada validada.
- Sessao e cliente: tokens cifrados AES-GCM/Keystore, logout limpa acesso antes da rede,
  refresh unico por chamada e serializado, geracao da sessao impede devolver resposta de
  pessoa anterior apos logout/troca. Falhas nao exibem senhas/tokens.
- Pacotes instalados constatados: com.nu.production, com.itau, com.bradesco.
  Origens dependem de perfil e consentimento por instalacao; ID alheio retorna409.
- Migration20261004154339_AutorizarCaptura aplicada somente a FinanceAssistente.
  Chave HMAC aleatoria de32bytes salva em user-secrets, nao exposta em logs ou no repositorio.
- Importacao valida envelope/limites/pacote/autorizacao, cifra texto e cria pendencia.
  Reenvio identico retorna200; payload conflitante409; concorrencia nao duplica;
  tombstone descartado nao ressuscita. Todos os formatos permanecem para revisao manual.
- Listener, fila SQLite cifrada, pausa/selecao e JobScheduler implementados; callbacks sem HTTP.
  Esta implementacao ainda exige a matriz de testes de fila/restart/revogacao/perda de chave
  e prova ponta a ponta do listener autorizado. Nao equivale a homologacao de banco.
- Testes antes do comportamento:006-mobile-sessao-red (4 falhas),006-identidade-red (3 falhas),
  006-importacao-red (2 falhas404). Correspondentes passaram apos implementacao.
- Uma regressao inicial falhou por ausencia da variavel FINANCE_TEST_SQLSERVER apos reinicio;
  rerun com conexao explicita aprovado. Evidencias finais:
  TestResults/006-domain-captura-final:106/106;
  TestResults/006-api-captura-final:280/280;
  TestResults/006-mobile-captura-final:10/10. Total396 testes xUnit aprovados, zero ignorados.
  Instrumentacao de tela/TLS/login e adicional a essa contagem.
- Builds Debug do app e runner:zero avisos/erros. API local e Mailpit usados nos testes.
- T003 e T032 marcadas; demais tarefas ampliadas permanecem abertas onde a matriz de
  aceite nao foi integralmente executada. Resumos/IA/interpretacao automatica nao entregues.
- .specify/extensions.yml ausente; nenhum hook de encerramento a executar.

## Correcao de perfil de depuracao - 2026-10-04

- Erro de conexao Android reproduzido com API apenas em HTTP5080; USB5081 ja correto.
- Criada configuracao local coreclr explicita para modo Assistente em HTTPS5081.
- API iniciada temporariamente no perfil correto; instrumentacao no Samsung retornou PASS
  para tela de acesso e HTTPS com certificado validado. Nao houve teste de login nesse rerun.
- API temporaria encerrada para liberar5081 para a depuracao do usuario. Processo anterior
  em5080 nao foi encerrado pelo agente; usuario deve parar a depuracao antiga pelo VS Code.

## Reconexao USB - 2026-10-04

- API do usuario corretamente em HTTPS5081, mas adb reverse --list vazio apos reconexao.
- Restabelecido tcp:5081; instrumentacao no aparelho aprovou HTTPS sem alterar a API.
- Configuracao local de depuracao agora prepara USB antes do build. Script reutilizavel
  tools/Conectar-AndroidLocal.ps1 para reconexoes com API em execucao.

## Link de confirmacao em texto simples - 2026-10-04

- Email real de desenvolvimento mostrou &amp; no link enviado em text/plain.
- Corrigida decodificacao HTML dos links de confirmacao/recuperacao antes do envio;
  quoted-printable permanece codificacao normal de transporte MIME.
- EmailSenderTransportTests recebe SMTP em loopback efemero, sem caixa externa;
  2 cenarios falharam antes (006-email-texto-red) e passaram depois (006-email-texto-green).
- API que ja estava em execucao precisa ser reiniciada para usar a correcao.
  Reenviar confirmacao do cadastro existente; nao criar outro cadastro.

## Causa recorrente do F5 da extensao - 2026-10-04

- API novamente em5080 com USB correto. Inspecao do codigo instalado de
  soubhikdevtools.csharp-custom-debugger1.0.1 confirmou atalhoF5 proprio e launchDebugSession
  com argumentos de csharpCustom.runArgs/ambiente de .vscode/csharp-custom.json.
- Configurados ambos os mecanismos locais; nao alterado codigo da extensao nem padrao do dominio.
- Processo antigo7824 confirmado pela linha de comando da Finance.Api e encerrado; buildDebug
  aprovado sem avisos. Inicializacao direta com os novos argumentos confirmou HTTPS5081/Development.
- Testar-ConexaoAndroid.ps1 aprovado e instrumentacao HTTPS no aparelho retornou PASS.
- Instancia temporaria encerrada. Recarregar janela do VS Code e iniciar pelo F5 continua sendo
  a acao do usuario para validar o atalho dentro da IDE; nao se declara que o agente pressionou F5.


## Apresentação e guias de aprendizado — 04/10/2026

- Solicitação: melhorar apresentação do mobile e explicar uso/arquitetura para iniciante vindo do Delphi.
- Base nativa ajustada: espaçamento em dp, texto em sp, rótulos associados aos campos,
  tema claro explícito, estados de botões, destaque para ações principais/destrutivas e seções.
  Handlers e contratos HTTP preservados. Sem novas dependências ou regras de negócio.
- `dotnet build src/Finance.Android -c Debug --nologo`: sucesso, zero erros e zero avisos,
  incluindo a versão final com destaque das ações de confirmação/captura/exclusão.
- `adb devices -l`: nenhum aparelho conectado nesta execução. APK gerado, não instalado.
  Não foi repetida instrumentação nem conferência visual de fonte ampliada/teclado/rolagem.
  T075 permanece aberta até essas verificações; build não é homologação visual.
- Criados docs/guia-de-uso.md, docs/guia-do-codigo.md e docs/proximos-passos.md.
  README atualizado para não afirmar que Android/cadastro estão ausentes; quickstart corrigido
  quanto à existência de testes Mobile.Core. Verificados 34 links locais dos guias e README.
- T076 concluída. Nenhuma tarefa funcional anterior foi marcada por causa desta documentação.
- Não foi executada a suíte backend: não houve mudança em domínio, serviços, rotas ou contratos.
  As evidências anteriores continuam históricas, não foram contadas como uma execução nova.
- Próxima UX proposta (não implementada): telas distintas de acesso/cadastro/recuperação,
  seletores de tipo/categoria, calendário e entrada monetária brasileira. Histórico/resumos/IA
  permanecem tarefas funcionais pendentes conforme o roteiro.


## Retomada UX01–UX05 — 05/10/2026

- Retomada do trabalho interrompido pelo limite de uso. Alterações que não chegaram a ser
  executadas foram conferidas no disco e finalizadas, sem tratar o build anterior como atual.
- Login separado de CadastroActivity e RecuperacaoActivity. Auxiliares não exportadas no
  manifesto gerado; senhas/códigos não são transmitidos em Intent/Bundle. Cadastro informa
  requisitos de senha; recuperação mantém mensagem que não revela existência de email.
- Revisão: seleção obrigatória de entrada/saída, categorias com rótulos legíveis e calendário;
  datas ISO e códigos do backend preservados. DateSetEventArgs.Month substitui MonthOfYear
  obsoleto. O campo monetário mantém texto digitado para validação, sem filtro numérico que
  remova caracteres silenciosamente e transforme um valor inválido em outro número.
- ValorDigitado: aceita vírgula/ponto, rejeita sinais/expoentes/milhar/mais de duas casas,
  valores não positivos e perda de precisão decimal; saída canônica F2 sem arredondamento.
- Evidência RED anterior em TestResults/006-ux-red: 7 falhas de comportamento, 16 aprovados;
  não foi falha de compilação. GREEN anterior: 33 aprovados, incluindo 10 regressões.
- Execução nesta retomada: dotnet test tests/Finance.Mobile.Core.Tests -c Release --logger trx
  --results-directory TestResults/006-ux-retomada --nologo: 33 aprovados, zero falhas/ignorados.
- dotnet build src/Finance.Android -c Debug --nologo: zero erros/avisos.
- dotnet build tests/Finance.Android.Tests -c Debug --nologo: zero erros/avisos.
- Cenário nativo acrescentado antes das telas: entrada sem código de recuperação,
  navegação a cadastro/recuperação e retorno. Modo somenteUi não requer API nem envia dados.
- adb devices -l: nenhum aparelho conectado. Instrumentação não executada e APK não instalado
  nesta retomada. Não há evidência de RED/GREEN nativo; T078/T079 permanecem abertas.
- Pendências nativas: navegação, revisão autenticada, vírgula/ponto, opções e calendário,
  cancelamento de data, preservação do preenchimento em falha, teclado/fonte/rolagem.
  Recriação da Activity/processo permanece limitação explicitada no plano.
- Guias atualizados, 40 links locais válidos; manifesto gerado confirma auxiliares não exportadas.
  git diff --check sem erros (aviso de normalização LF/CRLF em .gitignore preexistente).
- T077/T080 concluídas. T075/T078/T079 seguem aguardando evidência em aparelho.
  Sem alterações no backend ou banco; suíte backend não foi repetida. Nenhum formato bancário
  foi homologado por este incremento. .specify/extensions.yml continua ausente: sem hooks.


## Aparelho reconectado — 05/10/2026

- Samsung SM-S928B reconhecido como device; APK do app e APK de testes atualizados via
  adb install -r, ambos Success, sem desinstalar nem solicitar limpeza de dados.
- InstrumentacaoNativa com -e somenteUi true: PASS para entrada, cadastro, recuperação
  e retorno, sem envio de credenciais. T078 concluída.
- Ponte adb reverse tcp:5081 restaurada. API inicialmente desligada; diagnóstico falhou
  por indisponibilidade. Iniciada temporariamente com dotnet run --no-build --project
  src/Finance.Api --launch-profile Assistente, escutando HTTPS5081 em Development.
- InstrumentacaoNativa sem argumentos: PASS para navegação e HTTPS com certificado validado.
  Não foram fornecidos email/senha: o ramo de login/perfil autenticado NÃO foi executado,
  embora a mensagem genérica do runner mencione esse ramo condicional.
- API temporária encerrada após o teste para liberar porta/DLLs para F5. Ponte USB mantida.
- Não houve cadastro, envio de email ou concessão de permissão para notificações.
  T079 (revisão autenticada/calendário/falhas) e T075 (conferência visual) permanecem abertas.


## Diagnóstico F5 — 05/10/2026

Log exthost da sessão 20261005T085027: C# Dev Kit não ativou por ausência de
ms-dotnettools.csharp. Diretório de extensões confirmou ausência; extensão personalizada
converte execução para coreclr e também depende dela. Instalação via code --install-extension
ms-dotnettools.csharp concluída com sucesso (v2.160.4). Build Debug Finance.Api: zero
avisos/erros. Nenhuma API estava ouvindo em5080/5081 durante o diagnóstico. Não houve
alteração em código de negócio ou atalhos globais. Recarregar VS Code é ação pendente
na interface; não afirmar teste efetivo do F5 antes disso.
