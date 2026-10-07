# Tarefas — Assistente financeiro pessoal

**Entrada**: [spec.md](spec.md), [plan.md](plan.md), [research.md](research.md), [data-model.md](data-model.md), [HTTP](contracts/http.md), [Android](contracts/android.md), [quickstart.md](quickstart.md) e constituição1.1.0.
**Status**: backend US1 validado; T003 e T032 concluidas. Telas Android e captura inicial implementadas em validacao parcial (T024-T042); homologacao bancaria e jornada completa pendentes. Ver [validation.md](validation.md).
**Escopo**: pessoa, captura autorizada, registros, resumos e IA. Nenhuma operação bancária.
**Testes**: exigidos pela constituição e pelo plano; escrever cenários antes do comportamento,
demonstrar falha executável (não apenas compilação) e depois aprovação. Cenários já existentes
são regressões, não exigem falha artificial.

## Formato e regras de execução

IDs sequenciais; [P] indica arquivos independentes após pré-requisitos da fase.
Paths relativos à raiz G:/Projetos/Winnie. Não criar uma segunda solução.
Cada tarefa inclui um resultado verificável; checkboxes só mudam durante implementação comprovada.
Modo Laboratorio e dados históricos permanecem separados do assistente.
Textos sintéticos testam contratos, mas não homologam Nubank/Itaú/Bradesco.
Amostras/aparelho/modelo de IA ausentes devem gerar dependência explícita, nunca evidência inventada.
O primeiro incremento demonstrável é US1; o MVP completo exige as quatro histórias.


## Fase 1 — Preparação

**Objetivo**: Confirmar a base e preparar os projetos sem migrar dados do laboratório.

- [X] T001 Conferir SDK10.0.401, backend C#12/net8.0 e Androidnet10.0-android em `global.json` e `specs/006-assistente-financeiro/validation.md`; registrar Android SDK/JDK/workload/aparelho disponíveis e executar a regressão histórica316 antes de mudanças.

- [X] T002 Criar `src/Finance.Mobile.Core/Finance.Mobile.Core.csproj` net8.0 e `tests/Finance.Mobile.Core.Tests/Finance.Mobile.Core.Tests.csproj` xUnit; adicionar referências em `Finance.sln`, preservando o domínio sem dependência Android.

- [X] T003 Criar `src/Finance.Android/Finance.Android.csproj` nativo net10.0-android e `tests/Finance.Android.Tests/Finance.Android.Tests.csproj` de instrumentação, com piso API26 e alvo compatível com workload instalado; demonstrar build/execução mínima e registrar comando exato, sem declarar captura implementada.

- [X] T004 Atualizar `Directory.Packages.props` com Identity.EntityFrameworkCore8.0.31 e Microsoft.Data.Sqlite8.0.31 conforme plano; criar `Finance.Backend.slnf` referenciando a única `Finance.sln`, excluindo projetos que exigem Android do build backend.

- [X] T005 Conferir `.gitignore` para keyrings, certificados/chaves privadas, bancos SQLite, payloads, segredos e artefatos; criar `tests/Fixtures/Notificacoes/README.md` com convenção de fixtures sintéticas versus anonimizadas, banco/formato/versão e resultado esperado.

**Checkpoint**: tarefas da fase verificadas e evidências registradas; resultados externos ausentes não equivalem a aprovação.


Checkpoint backend: T001/T002/T004/T005 aprovadas permitem prosseguir.
Checkpoint Android: T003 pode permanecer aberta por falta de dispositivo, sem afirmar execução validada.

## Fase 2 — Fundação compartilhada

**Objetivo**: Separar o laboratório e preparar contexto de teste, configuração e tratamento de erros antes das histórias.

- [X] T006 [P] Escrever `tests/Finance.Api.Tests/Assistente/ModoAplicacaoTests.cs`: modo pessoal não expõe /api/contas nem página antiga; conexão ausente, modos simultâneos e catálogo coincidente são rejeitados; ausência de modo mantém o laboratório.

- [X] T007 [P] Preparar `tests/Finance.Api.Tests/Assistente/AssistenteFixture.cs` e `ApiAssistenteCenario.cs` com bancos descartáveis próprios, autenticação de duas pessoas, relógio controlável e caixa de email de testes; proibir limpeza/migração de FinanceEstudos.

- [X] T008 Implementar seleção de modo em `src/Finance.Api/Program.cs` e `src/Finance.Api/Assistente/ConfiguracaoAssistente.cs`; usar somente ConnectionStrings:Assistente no modo pessoal, validar separação de catálogo e preservar inicialização antiga no modo Laboratorio.

- [X] T009 Criar `src/Finance.Api/Assistente/ProblemasAssistente.cs`, configuração Data Protection e perfil Assistente em `src/Finance.Api/Properties/launchSettings.json`; erros sanitizados, keyring fora do Git/DPAPI/ApplicationName próprio, HTTPS5081 e nenhum segredo fixo; registrar fundação validada em `specs/006-assistente-financeiro/validation.md`.

**Checkpoint**: tarefas da fase verificadas e evidências registradas; resultados externos ausentes não equivalem a aprovação.


## Fase 3 — US1: Acessar e conferir meus registros (P1)

**Objetivo**: Entregar acesso privado e revisão com exemplos preparados, sem depender de bancos ou IA.

**Validação independente**: Duas pessoas entram e veem apenas seus registros; confirmar/corrigir/descartar/excluir preserva as invariantes. Usar fixtures pelo teste, sem criar endpoint público de carga de exemplos.

- [X] T010 [P] [US1] Escrever `tests/Finance.Domain.Tests/Assistente/MovimentacaoPessoalTests.cs` para valor positivo/centavos exatos, precisão máxima, BRL, criação válida, rejeição sem mutação e despesa independente de receitas/saldo; incluir datas explícitas, estimadas e corrigidas.

- [X] T011 [P] [US1] Escrever `tests/Finance.Api.Tests/Assistente/IdentidadeTests.cs`: cadastro, email único normalizado, perfil, confirmação/recuperação via caixa de testes, login/refresh, expiração30min/7dias e logout invalidando stamp; rate limit5/min/IP/rota canonica de identidade e lockout5falhas/5min.

- [X] T012 [P] [US1] Escrever `tests/Finance.Api.Tests/Assistente/RevisaoIsolamentoTests.cs`:401 sem acesso,404 para IDs alheios, confirmação/edição/exclusão próprias, ETag/If-Match428/412 e ausência de alteração em conflito; foto do banco antes/depois de acessos negados.

- [X] T013 [P] [US1] Escrever `tests/Finance.Api.Tests/Assistente/PersistenciaPessoalTests.cs`: FK composta/uma movimentação por observação, decomposição decimal exata, restart/perda de keyring, exclusão de texto na resolução e isolamento das migrations antigas.

- [X] T014 [US1] Criar `src/Finance.Domain/Assistente/Pessoa.cs`: “Id igual ao UserId, NomeExibicao1..100 após Trim”; setters protegidos e validação antes de mutar, sem email/senha no domínio. Criar também `src/Finance.Domain/Assistente/Instalacao.cs` com Id/PessoaId imutáveis e estado inicial inativo, para as observações e fixtures US1.

- [X] T015 [US1] Criar `src/Finance.Domain/Assistente/MovimentacaoPessoal.cs`: “entrada/saida, Valor decimal, BRL, Data DateOnly”; “Valor >0, BRL, múltiplo exato de0.01 representável em decimal; sem saldo agregado mutável”; métodos de confirmação/correção, “Confirmacao=automatica ou pessoa” e “ProcedenciaData=notificacao, estimada_recebimento ou pessoa”.

- [X] T016 [US1] Completar classificações de `src/Finance.Domain/Assistente/MovimentacaoPessoal.cs`: categoria fixa “alimentacao, moradia, transporte, saude, lazer, educacao, compras, servicos, remuneracao, outras, nao_identificada”; “Fonte é texto opcional1..200” e “descrição até500”; desconhecida não impede confirmação.

- [X] T017 [US1] Criar `src/Finance.Domain/Assistente/Observacao.cs`: “PessoaId, InstalacaoId, EventoId, banco/pacote, primeiroRecebimento DateTimeOffset, dataLocalRecebimento DateOnly, offset, parser/versão, HMAC do conteúdo, estado e motivo”; recebida→ignorada/pendente/resolvida, confirmação/descartes protegidos, sem entidade financeira parcialmente válida.

- [X] T018 [US1] Criar `src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs`, `UsuarioIdentity.cs` e configurações em `Persistence/`: “Guid, email único normalizado, hash/stamp geridos pelo Identity”; mapear Instalacao desde esta migration inicial e criar instalações inativas nas fixtures US1; FK composta com PessoaId, índice único(PessoaId,InstalacaoId,EventoId), no máximo uma movimentação por observação, “ValorInteiro decimal(29,0) e ValorCentavos tinyint0..99” e rowversion.

- [X] T019 [US1] Gerar migrations próprias em `src/Finance.Infrastructure/Assistente/Migrations/` e factory de design-time para AssistenteDbContext; aplicar primeiro em fixture própria, sem modificar snapshot/migrations do laboratório e sem auto-migrate no startup.

- [X] T020 [US1] Integrar Identity e perfil em `src/Finance.Api/Assistente/IdentidadeEndpoints.cs` e `PerfilEndpoints.cs`: register/login/refresh/confirmEmail/resend/forgot/reset/manage conforme contrato; perfil obrigatório para captura; integrar `src/Finance.Infrastructure/Assistente/EmailSender.cs` à caixa local/configuração externa, sem códigos em HTTP/logs.

- [X] T021 [US1] Implementar validação de security stamp em cada rota pessoal e logout em `src/Finance.Api/Assistente/AutorizacaoPessoal.cs`; extrair PessoaId das claims, token30min/refresh7dias, filtro EF complementar e predicados de propriedade em todas as consultas; comprovar invalidação de tokens antigos.

- [X] T022 [US1] Implementar `src/Finance.Infrastructure/Assistente/RevisaoService.cs` e `src/Finance.Api/Assistente/RevisaoEndpoints.cs`: listar/detalhar pendências, confirmar/descartar, detalhar/editar/excluir movimentação, DTO monetário stringF2, ETag e validação antes da mutação; exclusão retém tombstone mínimo, sem dados descritivos/financeiros.

- [X] T023 [US1] Implementar proteção/remoção de texto em `src/Finance.Infrastructure/Assistente/ProtecaoObservacoes.cs` e `ExpiracaoPendenciasService.cs`: cifrar pendentes, apagar texto ao resolver/descartar e expirar em30dias; checar expiração também no acesso,410; reprocessamento não altera confirmados/corrigidos/descartados.

- [ ] T024 [P] [US1] Escrever `tests/Finance.Mobile.Core.Tests/SessaoTests.cs` e `tests/Finance.Android.Tests/AcessoRevisaoTests.cs` para encerramento local offline, isolamento de telas/token entre pessoas, perfil e revisão; demonstrar falha de comportamento antes da UI.

- [ ] T025 [US1] Implementar `src/Finance.Mobile.Core/Api/ClienteAssistente.cs` e `src/Finance.Android/Seguranca/CredenciaisProtegidas.cs`: bearer/refresh único, tokens protegidos por Keystore, TLS sem bypass; logout local limpa credenciais/telas e informa revogação remota pendente offline.

- [ ] T026 [US1] Construir telas de acesso/perfil e pendências/detalhe em `src/Finance.Android/Telas/AcessoActivity.cs`, `PerfilActivity.cs` e `RevisaoActivity.cs`, com layouts em `Resources/layout/`; estado vazio/carregando/erro, correção e exclusão, marcas de confirmação automática/data estimada e conflito412 com recarga.

- [ ] T027 [US1] Executar testes e jornada independente US1 com duas pessoas/fixtures em `specs/006-assistente-financeiro/validation.md`; não marcar captura/IA disponíveis. Confirmar modos separados e regressão histórica preservada.

**Checkpoint**: tarefas da fase verificadas e evidências registradas; resultados externos ausentes não equivalem a aprovação.


## Fase 4 — US2: Acompanhar notificações autorizadas (P1)

**Objetivo**: Capturar, importar e revisar observações sem duplicação, preservando pessoa e data do primeiro recebimento.

**Validação independente**: Notificação de origem autorizada e formato validado vira registro automático se completa; dúvida vira pendência. Dez reenvios geram um resultado; duas ocorrências distintas iguais permanecem duas; fila offline não muda de pessoa ou data.

- [ ] T028 [P] [US2] Escrever `tests/Finance.Mobile.Core.Tests/IdentidadeObservacaoTests.cs`: callback repetido, remoção/nova publicação, mudança de conteúdo, duas despesas iguais e retomada ambígua; primeiro recebimento/data local imutáveis.

- [ ] T029 [P] [US2] Escrever `tests/Finance.Api.Tests/Assistente/ImportacaoTests.cs`:201/200/409, corrida de reenvios, rollback, tombstones, evento relacionado da mesma pessoa/instalação, pacote não autorizado e cliente tentando escolher confirmado/parser.

- [ ] T030 [P] [US2] Escrever `tests/Finance.Api.Tests/Assistente/InterpretacaoTests.cs`: formato validado completo automático, desconhecido/ambíguo pendente, propaganda ignorada, ausência de data estimada e data explícita inválida pendente; corrigir data depois sem duplicar.

- [ ] T031 [P] [US2] Escrever `tests/Finance.Android.Tests/CapturaFilaTests.cs` e `tests/Finance.Mobile.Core.Tests/SincronizacaoTests.cs`: permissão negada/revogada, conexão/timeout/restart, retry, fila cheia, perda de chave, logout/troca de pessoa e exclusão de payload só após reconhecimento.

- [X] T032 [US2] Completar os comportamentos de autorização de `src/Finance.Domain/Assistente/Instalacao.cs` e sua persistência, já criadas em T014/T018: “Id Guid gerado no celular, PessoaId, ativa, origens autorizadas e instante de consentimento; ID do aparelho não autentica sozinho”; implementar PUT /instalacoes e GET /origens em `src/Finance.Api/Assistente/OrigensEndpoints.cs`,409 para ID de outra pessoa.

- [ ] T033 [US2] Implementar `src/Finance.Api/Assistente/LeitorObservacao.cs`: Guid, banco nubank/itau/bradesco, pacote/key/postTime, primeiroRecebimento com offset/data local consistentes, título256/texto12000 UTF-16 e body32KiB;400/413 sem truncar e sem aceitar PessoaId como autoridade.

- [ ] T034 [US2] Implementar `src/Finance.Infrastructure/Assistente/ImportacaoService.cs`: transação observação+resultado, índice composto, HMAC canônico com segredo persistido, reentrega idêntica retorna resultado e conteúdo diferente409; capturar conflito único sem500 e reconhecer eventos excluídos/descartados sem recriá-los.

- [ ] T035 [US2] Implementar registro de parsers em `src/Finance.Infrastructure/Assistente/Interpretacao/CatalogoFormatos.cs` e POST /observacoes em `src/Finance.Api/Assistente/ObservacoesEndpoints.cs`: parser determinístico versionado, pacote permitido, candidato com motivos; sem IA para valores e sem habilitar parser sintético como banco real.

- [ ] T036 [US2] Implementar `src/Finance.Domain/Assistente/DataMovimentacao.cs` e integrar à interpretação: data ausente usa dia local do primeiro recebimento marcado estimado; explícita inválida exige revisão; upload, reenvio/fuso não mudam data; correção marca procedência pessoa.

- [ ] T037 [US2] Implementar identidade portátil em `src/Finance.Mobile.Core/Captura/IdentidadeObservacao.cs`: UUID persistido por ocorrência, identidade separada de transação bancária, atualização relacionada pendente e incerteza de repetição em revisão, nunca deduplicação global por texto/valor.

- [ ] T038 [US2] Implementar `src/Finance.Android/Captura/FinanceNotificationListener.cs` e manifesto `src/Finance.Android/Properties/AndroidManifest.xml`: BIND_NOTIFICATION_LISTENER_SERVICE, início após conexão, selecionar pacotes verificados, filtrar agrupadores/propaganda/códigos, callbacks sem HTTP/IA; revogação interrompe coleta/envio.

- [ ] T039 [US2] Implementar `src/Finance.Android/Persistencia/FilaSqlite.cs` e `Seguranca/PayloadProtegido.cs`: “PessoaId, InstalacaoId, EventoId, payload cifrado, status, tentativas/próxima tentativa e primeiroRecebimento imutável”; transação local, AES-GCM/Keystore/nonces únicos e exclusão de backups; limite10000 sem apagar pendências, erro explícito se chave perdida.

- [ ] T040 [US2] Implementar `src/Finance.Mobile.Core/Sincronizacao/Sincronizador.cs` e `src/Finance.Android/Sincronizacao/EnvioJobService.cs`: app aberto+JobScheduler com conectividade/boot quando necessário, timeout30s/backoff30s..1h, Retry-After, refresh401 uma vez,4xx visível; pause por pessoa e descarte de fila apenas por ação explícita.

- [ ] T041 [US2] Construir `src/Finance.Android/Telas/OrigensActivity.cs` e `FilaActivity.cs`: autorização do sistema distinta de seleção interna, status por banco/formato, pendências/envio/retomada/descartar, suporte indisponível em perfil/aparelho incompatível sem prometer histórico retroativo.

- [ ] T042 [US2] Criar emissor de exemplos sintéticos em `tests/Finance.Android.Tests/EmissorNotificacoes.cs` e validar listener/fila/importação fim a fim; registrar em `specs/006-assistente-financeiro/validation.md` que simulação não homologa bancos.

- [ ] T043 [P] [US2] Obter exemplos anonimizados de Nubank em `tests/Fixtures/Notificacoes/Nubank/` e registrar pacote/versão/aparelho/procedência e formatos/esperados; dados faltantes mantêm esta tarefa aberta, sem inventar payloads reais.

- [ ] T044 [P] [US2] Obter exemplos anonimizados de Itaú em `tests/Fixtures/Notificacoes/Itau/` com mesma matriz de origem, entrada/despesa/data/repetição/truncamento; marcar ausência de exemplos explicitamente.

- [ ] T045 [P] [US2] Obter exemplos anonimizados de Bradesco em `tests/Fixtures/Notificacoes/Bradesco/` com mesma matriz e resultados esperados; preservar anonimização e separar amostra real de fixture sintética.

- [ ] T046 [P] [US2] Implementar `src/Finance.Infrastructure/Assistente/Interpretacao/NubankParser.cs` após testes das fixtures correspondentes em `tests/Finance.Api.Tests/Assistente/NubankParserTests.cs`; auto-confirmação somente dos formatos comprovados, demais pendentes.

- [ ] T047 [P] [US2] Implementar `src/Finance.Infrastructure/Assistente/Interpretacao/ItauParser.cs` após testes das fixtures correspondentes em `tests/Finance.Api.Tests/Assistente/ItauParserTests.cs`; não inferir formato por semelhança com outro banco.

- [ ] T048 [P] [US2] Implementar `src/Finance.Infrastructure/Assistente/Interpretacao/BradescoParser.cs` após testes das fixtures correspondentes em `tests/Finance.Api.Tests/Assistente/BradescoParserTests.cs`; preservar origem, completude e revisão quando não reconhecido.

- [ ] T049 [US2] Homologar captura real de cada banco separadamente e atualizar `src/Finance.Infrastructure/Assistente/Interpretacao/CatalogoFormatos.cs` apenas para formatos aprovados; registrar matriz banco/aparelho/OS/pacote/versão e limitações em `specs/006-assistente-financeiro/validation.md`.

- [ ] T050 [US2] Executar US2-AC01–07 com reenvio10vezes, duas ocorrências iguais, offline/restart/troca de pessoa, data estimada, revogação e expiração; registrar em `specs/006-assistente-financeiro/validation.md` resultados sintéticos versus reais e tarefas externas ainda abertas.

**Checkpoint**: tarefas da fase verificadas e evidências registradas; resultados externos ausentes não equivalem a aprovação.


## Fase 5 — US3: Entender entradas e despesas (P2)

**Objetivo**: Consultar registros e agrupamentos corretos sem depender de IA.

**Validação independente**: Com entrada1000 e despesas100/40, obter1000/140/860; corrigir data/categoria ou excluir recalcula uma única contribuição, sem chamar diferença de saldo.

- [ ] T051 [P] [US3] Escrever `tests/Finance.Domain.Tests/Assistente/ResumoPrecisaoTests.cs`: exatidão, capacidade, perda de centavo sem overflow e diferença negativa; ausência de saldo não impede despesas.

- [ ] T052 [P] [US3] Escrever `tests/Finance.Api.Tests/Assistente/ResumoListagemTests.cs`: proprietário, período inclusivo366dias, filtros/categorias/banco/fonte (igualdade ordinal após Trim, caixa/acentos, semFonte, combinação inválida e navegação por grupo),20+5 e além-fim, limites de query, vazio, pendentes/descartados/excluídos fora do total, correção de data/categoria/fonte.

- [ ] T053 [US3] Implementar `src/Finance.Domain/Assistente/ResumoFinanceiro.cs`: cálculos decimal com verificador inteiro exato auxiliar,422 sem total parcial em capacidade/representabilidade excedida; retornar entradas/despesas/diferença e quantidades.

- [ ] T054 [US3] Implementar consultas em `src/Finance.Infrastructure/Assistente/ConsultaMovimentacoes.cs`: filtrar por pessoa/data/situação, grupo nao_identificada explícito, filtro fonte/semFonte e agrupamentos com igualdade ordinal após Trim (independente da collation SQL), data desc/Id, paginação20 e filtros preservados; resumo consistente sem somar pendentes.

- [ ] T055 [US3] Implementar `src/Finance.Api/Assistente/ResumoEndpoints.cs` e `ListagemMovimentacoesEndpoints.cs`: GET /resumo e /movimentacoes, stringsF2, datasEstimadas, coberturaParcial e validação explícita de intervalo/query, incluindo fonte/semFonte; não retornar saldo.

- [ ] T056 [US3] Escrever `tests/Finance.Android.Tests/ResumoTests.cs` antes de construir `src/Finance.Android/Telas/InicioActivity.cs` e `MovimentacoesActivity.cs`; provar navegação por grupo para registros, estados vazio/erro e atualização após correção/exclusão.

- [ ] T057 [US3] Implementar telas e layouts de início/listagem em `src/Finance.Android/Telas/InicioActivity.cs`, `MovimentacoesActivity.cs` e `Resources/layout/`: período/categoria/fonte/banco, marca de data estimada e cobertura parcial; proteger contra respostas antigas ao mudar pessoa ou filtros.

- [ ] T058 [US3] Executar US3-AC01–04 e cenário de correção entre períodos em `specs/006-assistente-financeiro/validation.md`, comparando todos os totais às fixtures, inclusive capacidade máxima e ausência de arredondamento.

**Checkpoint**: tarefas da fase verificadas e evidências registradas; resultados externos ausentes não equivalem a aprovação.


## Fase 6 — US4: Receber ajuda da IA (P3)

**Objetivo**: Sugerir categorias e interpretar grupos próprios com evidência, mantendo o produto útil sem IA.

**Validação independente**: Para as duas perguntas-base, cada número/referência confere com registros confirmados; sem consentimento ou provedor disponível, revisão/resumo continuam e nenhuma movimentação é alterada.

- [ ] T059 [P] [US4] Escrever `tests/Finance.Api.Tests/Assistente/AnaliseAutorizacaoTests.cs`: consentimento concedido/revogado, isolamento de pessoa, versão da finalidade e nenhum envio de email/token/texto bruto ao fake do provedor.

- [ ] T060 [P] [US4] Escrever `tests/Finance.Api.Tests/Assistente/AnaliseFundamentacaoTests.cs`: schema/IDs/categorias inválidos, instruções maliciosas no texto, recusa/timeout, falta de dados, mudança durante geração409, limites100registros/50grupos e números sempre do resumo exato.

- [ ] T061 [US4] Criar `src/Finance.Domain/Assistente/AutorizacaoAnalise.cs` e mapeamento: “PessoaId, habilitada, versão da finalidade, data de concessão/revogação”; implementar PUT /preferencias/analise em `src/Finance.Api/Assistente/AnaliseEndpoints.cs` e migration incremental pessoal.

- [ ] T062 [US4] Definir `src/Finance.Infrastructure/Assistente/IA/IAnaliseFinanceira.cs` e DTOs de saída estruturada no mesmo módulo; API já referencia Infrastructure e pode orquestrar o contrato, sem referência inversa nem dependência nova no domínio.

- [ ] T063 [US4] Implementar `src/Finance.Infrastructure/Assistente/IA/OllamaAnaliseClient.cs` e schema fechado: HttpClient, modelo/baseURL configurados no servidor, timeout30s, sem tools/SQL/escritas/download automático; mapear recusas/falhas sem inventar narrativa.

- [ ] T064 [US4] Implementar `src/Finance.Api/Assistente/AnaliseService.cs`: snapshot próprio, totais exatos, projeção mínima, perguntas maiores_gastos/origem_entradas, validação de IDs/códigos e templates factuais; sem persistir prompts, detectar edição concorrente e recusar projeção excedente sem truncar.

- [ ] T065 [US4] Completar POST /analises e /movimentacoes/{id}/sugestao-categoria em `src/Finance.Api/Assistente/AnaliseEndpoints.cs`:200 insuficiente,403 consentimento,409 dados alterados,422 período amplo,503 falha; sugestão não muda valor/data/direção/categoria sem ação da pessoa.

- [ ] T066 [US4] Escrever `tests/Finance.Android.Tests/AnaliseTests.cs` antes de construir `src/Finance.Android/Telas/AnaliseActivity.cs` e integrar sugestão à revisão; provar consentimento, referências, aceitar/corrigir/rejeitar e continuação do uso sem IA.

- [ ] T067 [US4] Implementar `src/Finance.Android/Telas/AnaliseActivity.cs` e controles em `RevisaoActivity.cs`: perguntas-base/período, resultado com referências, estado insuficiente/indisponível, sugestão aplicada via PUT explícito com If-Match; invalidar análise ao corrigir registros.

- [ ] T068 [US4] Validar adaptador real com modelo local configurado e conjunto sintético conhecido, registrando modelo/versão/hardware/schema/latência em `specs/006-assistente-financeiro/validation.md`; fake comprova contrato, mas não substitui essa execução. Não baixar modelo ou declarar qualidade sem evidência.

**Checkpoint**: tarefas da fase verificadas e evidências registradas; resultados externos ausentes não equivalem a aprovação.


## Fase 7 — Revisão e documentação final

**Objetivo**: Verificar todas as histórias e tornar a entrega reproduzível, distinguindo impedimentos de conclusão.

- [ ] T069 Conferir matriz15FR/19AC/10EC/10SC e gates constitucionais em `specs/006-assistente-financeiro/validation.md`; provar ausência de referência Android/EF/IA em Domain e nenhuma mistura com Conta/FinanceEstudos.

- [ ] T070 Executar builds Release backend/Android, suíte xUnit sem SQL para domínio e com SQL real para integração, instrumentação API26/36 e jornada real em `specs/006-assistente-financeiro/quickstart.md`; registrar resultados efetivos e limitações de aparelho.

- [ ] T071 Medir lista/resumo com10000 registros/pessoa e p95 proposto1s em `tests/Finance.Api.Tests/Assistente/DesempenhoCenario.cs`; conferir não bloqueio do callback, limites de fila/body/projeção e logs sem dados pessoais em `specs/006-assistente-financeiro/validation.md`.

- [ ] T072 Validar migrations/rollback operacional em catálogo descartável, preservação do laboratório, reinício/chaves/permissões/TLS em `tests/Finance.Api.Tests/Assistente/EntregaTests.cs` e `tests/Finance.Android.Tests/EntregaTests.cs`; limpar apenas recursos criados pelos cenários.

- [ ] T073 Atualizar `specs/006-assistente-financeiro/quickstart.md`, `contracts/http.md`, `contracts/android.md` e `README.md` com comandos executados e formatos realmente homologados; não publicar hospedagem nem dados nesta entrega.

- [ ] T074 Marcar em `specs/006-assistente-financeiro/tasks.md` somente tarefas com evidência concluída; atualizar status de `spec.md`, `plan.md` e `validation.md`. Sem amostras reais de um banco, manter sua homologação aberta e relatar entrega parcial.

**Checkpoint**: tarefas da fase verificadas e evidências registradas; resultados externos ausentes não equivalem a aprovação.



## Dependências e ordem de execução

```mermaid
flowchart TD
  S[Preparação backend T001 T002 T004 T005] --> F[Fundação T006–T009]
  S --> A[Validação Android T003]
  A --> M[Integração Android T024–T027]
  F --> U1[US1 T010–T027]
  U1 --> U2[US2 núcleo T028–T042]
  U2 --> B[Fixtures e parsers T043–T048]
  B --> H[Homologação T049–T050]
  U2 --> U3[US3 T051–T058]
  U3 --> U4[US4 T059–T068]
  H --> V[Final T069–T074]
  U4 --> V
```

- T001 antecede modificações; T002 e a criação dos projetos T003 antecedem referências/filtro T004. A execução em dispositivo de T003 não bloqueia fundação nem backend US1; permanece obrigatória antes da validação Android e da conclusão da US1.
- T006/T007 podem ser preparados em paralelo; T008 depende do teste T006; T009 fecha a fundação.
- US1: testes T010–T013 precedem os comportamentos. T014 cria a instalação mínima; T007 prepara a fixture, cujo provisionamento completo é validado após T018/T020. Modelos T014–T017 precedem contexto/migration T018/T019. Identidade T020/T021 precede rotas de revisão T022 e integração Android T025/T026. T023 garante retenção antes da entrega.
- US2: T028–T031 precedem T032–T042. Importação depende de instalação/leitor T032/T033; parser-base T035 usa transação T034. Datas T036 complementam confirmação; não anunciar automático antes de sua validação.
- Identidade portátil T037 precede listener/fila T038/T039; sincronizador T040 usa fila persistente e cliente autenticado US1; telas T041 dependem dessas ações.
- T043→T046 (Nubank), T044→T047 (Itaú), T045→T048 (Bradesco). A ordem entre bancos segue disponibilidade de evidência, sem preferência atribuída ao usuário. T049 depende de cada parser/amostra homologado; registrar resultados por origem, sem marcar toda a tarefa se faltar um banco.
- Para não bloquear trabalho independente por ausência de aparelho/amostra, US3 pode avançar após núcleo sintético T042 usando fixtures próprias; isso não conclui US2. US4 depende dos registros/resumos US1/US3, não da disponibilidade de cada banco.
- US4: testes T059/T060 precedem autorização T061, contrato T062 e adaptador T063; serviço T064 depende de resumos, consentimento e contrato; UI T067 depende de testes T066 e rotas T065; teste real T068 não é substituído pelo fake.
- Revisão final depende de todas as histórias. Gates externos incompletos impedem declarar a funcionalidade inteira concluída; concluir os demais trabalhos independentes e registrar o impedimento.

## Exemplos de paralelismo

- US1: testes T010/T011/T012/T013 em arquivos e bases independentes, depois da fixture compartilhada. Não editar simultaneamente AssistenteDbContext nem Program.cs.
- US2: T028/T029/T030/T031 são cenários independentes. Fixtures T043/T044/T045 e parsers T046/T047/T048 podem avançar por banco após sua própria evidência; catálogo compartilhado só em T049.
- US3: T051/T052 são testes distintos. UI só começa após contrato e teste correspondentes.
- US4: T059/T060 separados; serviço e UI dependem de contrato/consentimento, não são liberados pelo marcador[P].
- [P] permite paralelizar trabalho; não exige agentes adicionais nem autoriza compartilhar dados de teste.

## Rastreabilidade de requisitos

| Cobertura | Tarefas principais |
| --- | --- |
| FR-001; US1-AC01 | T011, T014, T018–T021, T024–T027 |
| FR-002; US1-AC02; SC-001 | T007, T012, T021–T022, T024–T027, T031, T039–T040, T059 |
| FR-003; US1-AC03/04 | T010, T012–T013, T015–T023, T026–T027 |
| FR-004; US2-AC04/07; SC-005/010 | T010, T015, T030, T033, T035–T036, T050, T052, T058 |
| FR-005; US2-AC01/02; SC-007 | T031–T032, T038–T042, T049–T050 |
| FR-006; SC-009 | T030, T034–T036, T046–T050 |
| FR-007; US2-AC03; SC-003 | T028–T029, T034, T037, T039–T040, T050 |
| FR-008; US2-AC05 | T031, T039–T042, T050 |
| FR-009/010; US3-AC01–04; SC-004 | T051–T058 |
| FR-011; US4-AC01–03; SC-006 | T060, T062–T068 |
| FR-012; US4-AC04 | T059, T061, T063–T068 |
| FR-013; EC-10 | T012, T059–T060, T064–T068 |
| FR-014; SC-008 | T006, T008, T013, T019, T069, T072 |
| FR-015; US2-AC06; SC-002 | T043–T050; integração final com resumo T070/T074 |
| EC-01/02/03/04/08 | T028–T031, T034–T050 |
| EC-05/06/07 | T010, T015, T030, T036, T051–T058 |
| EC-09 | T052, T058, T060, T064, T067 |
| Constituição, precisão, privacidade e gates técnicos | T001–T009, T013, T023, T031, T059–T060, T069–T074 |

## Estratégia de entrega

1. Fechar preparação/fundação e US1: pessoa e revisão reais com exemplos preparados.
2. Integrar a captura sintética e homologar cada banco conforme evidência disponível.
3. Entregar resumos exatos e correções; a UI não depende de IA para utilidade básica.
4. Acrescentar IA opcional, limitada a sugestões e explicações verificáveis.
5. Executar quickstart e revisão final; registrar resultados, sem converter documentos em prova de execução.

**Contagem**:74 tarefas: preparação5, fundação4, US1=18, US2=23, US3=8, US4=10, revisão6.
**Continuidade**: speckit-implement a partir da primeira tarefa pendente; evidências em validation.md.


## Incremento Android de2026-10-04

- T003: runner nativo corrigido e executado; tela de acesso, TLS e login/perfil validados no aparelho.
- T024/T025:10 testes portateis aprovados; credenciais Keystore e cliente HTTP implementados.
  Validacao completa de isolamento visual/offline e revisao no aparelho ainda pendente.
- T026: telas acesso/perfil/revisao/origens em C# nativo; ainda falta a matriz de revisao em aparelho.
- T028/T037: identidade portatil e persistencia implementadas;3 cenarios unitarios iniciais aprovados.
- T029/T033/T034:7 testes HTTP de importacao aprovados (reentrega, concorrencia, tombstone,
  identidade/pacote/data/campos indevidos). Contrato e matriz completos ainda em validacao.
- T032: autorizacao por instalacao, perfil obrigatorio, origens e conflito entre pessoas validados.
- T035/T038-T041: caminho inicial de captura/fila/envio/revisao implementado; catalogo apenas
  de pacotes observados no aparelho. Nenhum parser automatico ou formato homologado.
- T031/T042/T043-T050: faltam prova ponta a ponta do listener com permissao concedida,
  matriz de fila/restart/revogacao e amostras anonimizadas dos bancos. Nao marcar US2 concluida.


## Incremento solicitado: apresentação e guia de aprendizado

- [ ] T075 Ajustar apresentação compartilhada em TelaBase e seções das telas existentes conforme
  seção de apresentação da spec: compilar Android, repetir instrumentação e conferir fonte
  ampliada/teclado/rolagem em aparelho antes de aprovar visualmente. Não alterar contratos.
- [X] T076 Criar guias em docs/ para uso, arquitetura C#/Android com comparação Delphi e roteiro
  rastreado às tarefas existentes; corrigir README e links, distinguindo implementado de validado.

Total atualizado: 76 tarefas (74 originais e 2 deste incremento). Este bloco não conclui US1/US2.

Evidência do incremento: T076 concluída com três guias e 34 links locais conferidos.
T075 implementada e compilada, mas permanece aberta por falta de validação em aparelho.

## Incremento de usabilidade UX01–UX05

- [X] T077 Escrever testes e implementar conversão exata do valor no núcleo móvel, cobrindo vírgula/ponto, entradas inválidas e perda de centavo por capacidade; executar RED/GREEN (UX04).
- [X] T078 Escrever cenário nativo de navegação e implementar telas separadas de cadastro/recuperação, sem senhas em Intent (UX01/UX02); compilar e executar no aparelho quando disponível.
- [ ] T079 Substituir campos técnicos da revisão por seleção de tipo/categoria e calendário, aplicar conversor, preservar edição em falhas e validar no aparelho (UX03–UX05).
- [X] T080 Atualizar guias/contrato e registrar resultados de build/testes e limitações do incremento.

Total: 80 tarefas. T078/T079 não fecham sem evidência nativa; não marcar T024–T027 por inferência.


### Retomada em 05/10/2026 — evidências UX

T077 concluída: RED com 7 falhas executáveis e GREEN/regressão com 33 testes aprovados.
T078/T079 implementadas e APKs compilados sem avisos/erros; permanecem abertas porque
nenhum aparelho apareceu em adb devices. O teste nativo de navegação está escrito e compilado,
mas não foi executado. Revisão/calendário/falhas ainda exigem conferência no aparelho.
T080 concluída: guias/contrato/quickstart atualizados, 40 links locais conferidos.

Atualização em 05/10/2026 após reconexão: T078 concluída no Samsung SM-S928B; navegação
entrada/cadastro/recuperação/retorno e HTTPS aprovados. T075/T079 seguem pendentes de
conferência visual ampliada e revisão autenticada; não foram concluídas por este teste.
