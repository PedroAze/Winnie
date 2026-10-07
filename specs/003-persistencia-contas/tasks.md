# Tarefas: Persistência das contas

**Entrada**: documentos de specs/003-persistencia-contas/.
**Pré-requisitos**: [spec.md](spec.md), [plan.md](plan.md), [research.md](research.md), [data-model.md](data-model.md), [contrato](contracts/persistencia.md) e [quickstart.md](quickstart.md).
**Status**: 43/43 tarefas concluídas e verificadas em 2026-10-01. Evidências e limites em [validation.md](validation.md). Branch atual: master; nenhuma branch nova criada.
**Testes**: obrigatórios por FR-015 e constituição VI; SQL Server real para integração, xUnit sem infraestrutura para domínio.
**Formato**: checkbox, ID sequencial, [P] quando independente dentro do lote, [USn] nas histórias e caminho concreto.
**Caminhos**: relativos à raiz do repositório. validation.md será criado durante a implementação; TestResults/ contém evidências locais ignoradas.

## Fase 1 — Configuração compartilhada

Preparar a solução existente; não recriar projetos já presentes. Nenhuma história começa antes da conclusão da fundação.

- [x] T001 Conferir SDK, solução única e instalação SQL existentes, registrar baseline de build e testes do domínio em specs/003-persistencia-contas/validation.md; preservar global.json (10.0.401), net8.0 e mudanças locais.

- [x] T002 Criar src/Finance.Infrastructure/Finance.Infrastructure.csproj como biblioteca net8.0/C#12 via .NET CLI e adicioná-la a Finance.sln; referenciar Finance.Domain e adicionar referência de Finance.Api para Infrastructure, sem dependência inversa.

- [x] T003 Adicionar Microsoft.EntityFrameworkCore.SqlServer e Microsoft.EntityFrameworkCore.Design 8.0.31 em Directory.Packages.props; referenciar SqlServer em src/Finance.Infrastructure/Finance.Infrastructure.csproj e Design com PrivateAssets=all em src/Finance.Api/Finance.Api.csproj.

- [x] T004 Configurar dotnet-ef 8.0.31 em .config/dotnet-tools.json e UserSecretsId em src/Finance.Api/Finance.Api.csproj; verificar dotnet tool restore e build de Finance.sln sem versionar connection strings reais.

## Fase 2 — Fundação bloqueante

Preparar restauração, mapeamento e isolamento. Testes são exigidos pela spec FR-015 e constituição VI. Escrever testes de comportamento antes da implementação correspondente; registrar falha pertinente e aprovação, sem confundir erro de compilação com evidência de regra violada.

- [x] T005 Criar testes públicos de restauração em tests/Finance.Domain.Tests/ContaRestauracaoTests.cs: titular nulo/branco/não normalizado, saldo negativo/fração de centavo, zero, máximo, Unicode e estado válido; conferir que construtor comum continua iniciando zero.

- [x] T006 Implementar Conta.Restaurar em src/Finance.Domain/Entities/Conta.cs, preservando setters privados; ArgumentNullException para nulo, ArgumentException para branco ou diferente de Trim, ArgumentOutOfRangeException para saldo inválido; executar testes de domínio.

- [x] T007 Criar src/Finance.Infrastructure/Persistence/ContaRegistro.cs e ContaRegistroConfiguration.cs: Id uniqueidentifier NOT NULL, “PK; Guid não vazio gerado pela aplicação”; Titular nvarchar(max) NOT NULL, “Unicode, sem unicidade nem limite comercial novo”; SaldoInteiro decimal(29,0) NOT NULL, “De zero a 79228162514264337593543950335”; SaldoCentavos tinyint NOT NULL, “De 0 a99”; Versao rowversion NOT NULL, “Gerada pelo servidor; token de concorrência”; CHECKs dessas faixas e inteiro máximo exige centavos zero.

- [x] T008 Criar FinanceDbContext em src/Finance.Infrastructure/Persistence/FinanceDbContext.cs com Fluent API e dbo.Contas; criar tipos ContaArmazenada em src/Finance.Infrastructure/Contracts/ContaArmazenada.cs e exceções específicas em src/Finance.Infrastructure/Exceptions/EstadoPersistidoInvalidoException.cs, PersistenciaIndisponivelException.cs e ConcorrenciaPersistenteException.cs.

- [x] T009 Implementar conversão decimal/byte e restauração em src/Finance.Infrastructure/Persistence/ContaRegistroMapper.cs: decompor multiplicando apenas a fração por100, recompor comparando inteiro/fração exatamente, rejeitar overflow/arredondamento e envolver erro de estado persistido sem classificá-lo como entrada HTTP.

- [x] T010 Registrar provedor SQL e IDbContextFactory em src/Finance.Api/Program.cs, contextos novos por operação/tentativa; registrar nesta tarefa somente contexto/factory, deixando ContasSqlServer e ContasService para T016/T017; validar ConnectionStrings:Finance com erro sanitizado; sem EnableRetryOnFailure, migrations no startup ou fallback em memória.

- [x] T011 Gerar migration CriarContas em src/Finance.Infrastructure/Migrations/ e snapshot src/Finance.Infrastructure/Migrations/FinanceDbContextModelSnapshot.cs pelo CLI com startup Finance.Api; antes do comando, fornecer ConnectionStrings__Finance temporária ao processo (Server=.\SQLEXPRESS;Database=FinanceEstudos;Integrated Security=True;Encrypt=True;TrustServerCertificate=True) e ASPNETCORE_ENVIRONMENT=Development, preservando e restaurando os valores anteriores ao terminar; essa configuração serve apenas à geração, sem executar database update, criar banco ou alterar user-secrets; revisar SQL gerado para tipos, CHECKs, rowversion e ausência de alterações em tabelas alheias; não aplicar em bancos existentes indiscriminadamente.

- [x] T012 Criar fixture SQL em tests/Finance.Api.Tests/SqlServerFixture.cs: exigir FINANCE_TEST_SQLSERVER com catálogo master, criar banco FinanceTests_<GUID> exclusivo por cenário, aplicar migrations e compartilhar somente quando solicitado; antes de DROP exigir nome exato registrado como criado pela fixture, prefixo e GUID; falhar claramente sem SQL, nunca usar conexão manual como fallback.

- [x] T013 Adaptar tests/Finance.Api.Tests/ApiCenario.cs à fixture exclusiva, injetando a conexão de teste antes de inicializar o host e permitindo recriar/compartilhar hosts sem limpeza prematura; verificar isolamento da fixture em tests/Finance.Api.Tests/IsolamentoBancoTests.cs: rejeitar catálogo FinanceEstudos e nomes não pertencentes à fixture antes de comandos destrutivos, preservar banco-sentinela exclusivo de outro cenário e limpar apenas recursos próprios; registrar aprovação em specs/003-persistencia-contas/validation.md.

## Fase 3 — US1: Recuperar contas após reiniciar (P1, MVP)

Objetivo: criar e consultar contas duráveis. Teste independente: criar, descartar host, abrir outro sobre o mesmo banco e consultar ID/titular/saldo0/BRL; um banco diferente permanece isolado. Dependência: fases1–2.

- [x] T014 [P] [US1] Criar tests/Finance.Api.Tests/ContaPersistenciaCriacaoTests.cs cobrindo US1-AC01–04 e EC-07: titular normalizado/Unicode/longo sem truncamento, homônimos, criação inválida sem linha e ID desconhecido sem criação implícita; preparar uso da fixture SQL.

- [x] T015 [P] [US1] Adaptar tests/Finance.Api.Tests/IsolamentoHostTests.cs para US1-AC05: mesmo banco compartilha dados entre hosts sem reiniciar, host recriado preserva dados e bases distintas permanecem isoladas; remover somente expectativa histórica de host sempre vazio.

- [x] T016 [US1] Implementar CriarAsync e ConsultarAsync em src/Finance.Infrastructure/Services/ContasSqlServer.cs: Guid novo não vazio, domínio validado antes da gravação, saldo inicial0, sucesso após SaveChangesAsync, leitura por PK sem cache e restauração validada; ausência retorna null; registrar ContasSqlServer como scoped em src/Finance.Api/Program.cs após criar o tipo.

- [x] T017 [US1] Criar adaptador src/Finance.Api/Services/ContasService.cs e atualizar POST/GET em src/Finance.Api/Endpoints/ContasEndpoints.cs e registrar ContasService como scoped em src/Finance.Api/Program.cs, preservando 201/Location, 200/404, JSON, BRL e respostas em strings; etapa incremental ainda não libera movimentações como persistentes.

- [x] T018 [US1] Executar testes US1 e criação/consulta anteriores usando tests/Finance.Api.Tests/ApiCenario.cs preparado em T013; registrar aprovação e compará-la à falha de comportamento observada antes de T016/T017 em specs/003-persistencia-contas/validation.md.

## Fase 4 — US2: Preservar movimentações e rejeições (P1)

Objetivo: confirmar apenas movimentos gravados, preservando precisão e estado em rejeições. Teste independente: +100,+25.50, saque200 rejeitado,-40 →85.50 após recriar host. Depende de US1.

- [x] T019 [P] [US2] Criar tests/Finance.Api.Tests/ContaPersistenciaMovimentoTests.cs para US2-AC01–03: sequência85.50, matriz saldos0/100 × depósito/saque × valores0,-10,.001,10.005, saque integral; cada rejeição verificada por leitura independente após host recriado.

- [x] T020 [P] [US2] Adaptar tests/Finance.Api.Tests/PrecisaoHttpTests.cs para US2-AC04/EC-01: executar N01–N13 em SQL real e consultar após recriar host; expectativas literais para máximo, N11 e erros, sem reduzir magnitude ou arredondar.

- [x] T021 [P] [US2] Criar tests/Finance.Api.Tests/FalhasPersistenciaTests.cs para US2-AC05/EC-02: falha depois do envio e antes do commit em transação real comprovada, criação sem linha/atualização intacta; falha após commit com resposta perdida e exatamente uma gravação, comprovada por conexão independente; interceptores apenas de teste, sem retry.

- [x] T022 [P] [US2] Criar tests/Finance.Api.Tests/EstadoPersistidoInvalidoTests.cs para EC-03: inserir titular não normalizado e par monetário não representável no banco exclusivo; GET e movimentos retornam500 sem correção/gravação e sem expor detalhes; conferir também constraints rejeitando componentes fora das faixas.

- [x] T023 [US2] Implementar tentativa de MovimentarAsync em src/Finance.Infrastructure/Services/ContasSqlServer.cs: localizar antes da conversão, restaurar objeto novo, executar Action<Conta>, salvar campos com rowversion, confirmar snapshot após SaveChangesAsync; preservar atomicidade e descartar contexto após falha.

- [x] T024 [US2] Integrar Depositar/Sacar assíncronos em src/Finance.Api/Services/ContasService.cs e src/Finance.Api/Endpoints/ContasEndpoints.cs, mantendo precedência e exceções de negócio; remover src/Finance.Api/Services/ContasEmMemoria.cs e seu registro em src/Finance.Api/Program.cs após migrar todas as quatro rotas.

- [x] T025 [US2] Classificar falhas operacionais conhecidas em src/Finance.Infrastructure/Services/ContasSqlServer.cs e mapear503 persistencia_indisponivel/500 erro_interno em src/Finance.Api/Errors/ProblemasHttp.cs e src/Finance.Api/Program.cs; não converter todo DbUpdateException em503, não repetir timeout/commit incerto, sanitizar inclusive logs do EF.

- [x] T026 [US2] Executar US2, corrupção e regressão de contratos de entrada/movimentos/precisão em tests/Finance.Api.Tests/ e registrar evidências de rollback real, confirmação incerta sem retransmissão e preservação de saldos em specs/003-persistencia-contas/validation.md.

## Fase 5 — US3: Movimentar sem perder atualizações (P2)

Objetivo: concorrência correta entre execuções. Teste independente: dois hosts com banco compartilhado fazem dois saques80 de100 (200+409) ou dois depósitos10 de0 (200+200); saldo final20 em ambos e após reinício. Depende de US2.

- [x] T027 [P] [US3] Adaptar tests/Finance.Api.Tests/ConcorrenciaHttpTests.cs para US3-AC01/02 com dois hosts e barreira de leitura em interceptor exclusivo de testes; garantir disputa real de rowversion sem sleeps, prazos limitados e liberação da barreira em falha.

- [x] T028 [P] [US3] Criar tests/Finance.Api.Tests/ConcorrenciaPersistenciaTests.cs para US3-AC03/04 e EC-04: homônimos independentes, depósito intencional repetido soma20 e conflitos provocados em cinco tentativas geram503 concorrencia_persistente sem movimento indevido.

- [x] T029 [US3] Adicionar tratamento de DbUpdateConcurrencyException em src/Finance.Infrastructure/Services/ContasSqlServer.cs: no máximo cinco tentativas totais, contexto novo/releitura/novo objeto/reaplicação a cada uma; não reaproveitar saldo antigo, não repetir outros erros nem rejeições de domínio.

- [x] T030 [US3] Mapear ConcorrenciaPersistenteException em src/Finance.Api/Errors/ProblemasHttp.cs e src/Finance.Api/Endpoints/ContasEndpoints.cs para503 concorrencia_persistente; manter409 apenas para saldo insuficiente e não introduzir deduplicação ou Retry-After para POST.

- [x] T031 [US3] Executar testes concorrentes de tests/Finance.Api.Tests/ConcorrenciaHttpTests.cs e ConcorrenciaPersistenciaTests.cs com SQL real e consultas pelos dois hosts/host recriado; registrar resultados e ausência de atualização perdida em specs/003-persistencia-contas/validation.md.

## Fase 6 — US4: Reproduzir e experimentar a persistência (P2)

Objetivo: projeto reproduzível e jornada visual com dados preservados. Teste independente: preparar banco novo, usar página, reiniciar API e consultar60.00; reaplicar migration mantém dados. Depende de US1–US3 para validação completa.

- [x] T032 [P] [US4] Criar tests/Finance.Api.Tests/ConfiguracaoPersistenciaTests.cs para US4-AC03: configuração ausente/malformada falha no startup sem segredo; destino indisponível mantém página acessível e operações503 sem fallback; schema ausente retorna500, não404; erros estruturais de entrada mantêm precedência.

- [x] T033 [P] [US4] Criar tests/Finance.Api.Tests/MigrationsTests.cs para US4-AC02: aplicar migrations em base nova, criar/movimentar, reaplicar sequencialmente e comparar todos IDs/titulares/saldos e contagens; validar histórico sem EnsureCreated.

- [x] T034 [P] [US4] Adaptar tests/Finance.Api.Tests/PaginaTests.cs para US4-AC04: aviso de persistência, ausência de aviso de perda ao reiniciar e resposta operacional sanitizada; manter testes existentes de página/rotas.

- [x] T035 [US4] Atualizar src/Finance.Api/wwwroot/index.html e src/Finance.Api/wwwroot/app.js com aviso persistente e apresentação503/500, preservando strings monetárias, botões desabilitados durante requisição, limpeza de saldo antigo e ausência de reenvio automático.

- [x] T036 [US4] Revisar configuração e logging em src/Finance.Api/Program.cs e src/Finance.Api/appsettings.json conforme testes de configuração: diagnóstico útil sem connection string, parâmetros ou exceção contendo segredos; manter autenticação Windows em exemplo local e nenhum segredo versionado.

- [x] T037 [P] [US4] Atualizar specs/003-persistencia-contas/quickstart.md com comandos efetivamente disponíveis, testes isolados, passos visuais/F5/SSMS e explicação de migrations; atualizar ponte em specs/001-conta-financeira/quickstart.md e notas históricas em specs/002-contas-api/quickstart.md e contracts/http.md.

- [x] T038 [US4] Configurar user-secrets de Finance.Api para FinanceEstudos e aplicar migration revisada conforme specs/003-persistencia-contas/quickstart.md, conferindo previamente se banco já existe e sem sobrescrever configuração válida ou apagar dados; registrar somente evidências sanitizadas em specs/003-persistencia-contas/validation.md.

- [x] T039 [US4] Validar US4-AC01–04 pelo navegador com API real: criar,+100,-40,reiniciar apenas processo iniciado para teste,consultar60.00; verificar botões pendentes, falha de transporte sem retry e reaplicação da preparação; registrar evidências em specs/003-persistencia-contas/validation.md.

## Fase 7 — Revisão e validação transversal

Encerrar somente com evidências. Um impedimento operacional fica explícito e a tarefa correspondente permanece aberta; não inventar aprovação ou substituir reinício SQL por reinício de host.

- [x] T040 Executar dotnet build Finance.sln e dotnet test Finance.sln com SQL real e TRX em TestResults/; executar também Finance.Domain.Tests sem configuração SQL, conferir todos os cenários anteriores não substituídos e consolidar totais/falhas em specs/003-persistencia-contas/validation.md.

- [x] T041 Verificar EC-05 reiniciando serviço SQL somente em instância dedicada ou janela autorizada: comparar IDs/titulares/saldos antes e depois; documentar procedimento e resultado em specs/003-persistencia-contas/validation.md, mantendo tarefa pendente se a instância compartilhada não puder ser interrompida.

- [x] T042 Revisar referências de src/Finance.Domain/Finance.Domain.csproj, encapsulamento/restauração, decimal ponta a ponta, ausência de retry incerto e escopo de limpeza em tests/Finance.Api.Tests/SqlServerFixture.cs; verificar arquivos versionáveis e evidências sem credenciais, documentando em specs/003-persistencia-contas/validation.md.

- [x] T043 Conferir rastreabilidade dos18 critérios de aceite, sete casos-limite e N01–N13 em specs/003-persistencia-contas/tasks.md e validation.md; atualizar status documental com resultados reais, sem marcar tarefas bloqueadas como concluídas.

## Dependências e ordem de execução

Fluxo principal: T001–T004 → T005–T013 → US1 (T014–T018) → US2 (T019–T026) → US3 (T027–T031) → US4 (T032–T039) → T040–T043.

- Fundação: T005→T006; T007→T008→T009; T010 depende dos tipos de contexto; T011 depende de T007–T010; T012 depende de migrations; T013 valida a fixture e prepara ApiCenario antes de usar histórias; T011 usa configuração temporária, sem depender de T038.
- US1: após T013, escrever T014/T015 em paralelo e executar o lote para demonstrar falha de persistência antes de T016/T017; falha de configuração ou compilação não conta. T016→T017 implementa e registra os serviços; T018 comprova aprovação com o mesmo helper. A infraestrutura de testes já deve estar funcional ao iniciar a história.
- US2: T019–T022 são arquivos independentes após US1; T023→T024→T025→T026 integra e valida. T022 não altera constraints para fabricar corrupção: usa estados que SQL permite mas o domínio rejeita.
- US3: T027/T028 após US2; T029→T030→T031. Não marcar testes concorrentes como aprovados apenas por chamadas sequenciais.
- US4: T032/T033/T034 podem ser escritos em paralelo após US3; T035 altera página, T036 configuração. T037 pode ser escrito paralelamente a T035/T036, mas comandos só são declarados validados após T038/T039.
- Transversal: T040 e T042 após todas as histórias. T041 depende de ambiente operacional disponível e não autoriza parar a instância compartilhada. T043 só conclui a revisão final com pendências explícitas.

Marcadores [P] indicam possibilidade de execução paralela com pré-requisitos concluídos, não autorização para antecipar fases ou editar o mesmo arquivo simultaneamente. A ordem numérica é a alternativa sequencial padrão.

## Exemplos de execução paralela por história

| História | Lote independente | Ponto de integração |
| --- | --- | --- |
| US1 | T014 criação e T015 isolamento após helper preparado em T013 | Executar falha antes de T016/T017; aprovação em T018 |
| US2 | T019 movimentos, T020 precisão, T021 falhas e T022 corrupção | T026 executa após T023–T025 |
| US3 | T027 disputa e T028 repetição/esgotamento | T031 executa após retry e mapeamento |
| US4 | T032 configuração, T033 migrations e T034 página | T039 comprova jornada; T037 pode acompanhar alterações da UI |

## Rastreabilidade

| Requisito/cenário | Tarefas principais |
| --- | --- |
| FR-001/002; US1-AC01/02 | T014–T018, T041 |
| FR-003; US1-AC03/04; EC-07 | T005–T009, T014, T016–T018 |
| FR-004/005; US2-AC01/02/03/05 | T019, T021, T023–T026 |
| FR-006; US2-AC04; EC-01; N01–N13 | T007–T009, T020, T026 |
| FR-007; US1-AC05 | T015–T018 |
| FR-008; US3-AC01/02/03; EC-04 | T027–T031 |
| FR-009; contratos herdados | T017, T024–T026, T040 |
| FR-010; falhas operacionais | T021/022, T025, T028–T032, T036 |
| FR-011; US4-AC03 | T010, T024, T032, T036 |
| FR-012; US4-AC01/04 | T034/035, T037–T039 |
| FR-013; US4-AC02 | T011/012, T033, T038/039 |
| FR-014; US4-AC04 | T004, T025, T036–T039, T042 |
| FR-015; integração real | T012, T018, T026, T031, T039/040 |
| FR-016; US3-AC04; EC-02 | T021, T025, T028–T031, T035, T039 |
| FR-017; EC-03 | T005/006, T009, T022, T025/026 |
| FR-018; EC-06 | T012/013, T042 |
| EC-05; reinício API e SQL | T015/018, T019/026, T039, T041 |

Critérios mensuráveis: SC-001 em T043; SC-002 em T019/T021/T026; SC-003 em T020/T026; SC-004 em T027–T031; SC-005 em T037–T039; SC-006 em T033/T039; SC-007 em T012/T013/T042.

## Estratégia de entrega

1. Concluir setup e fundação mantendo domínio puro e banco de testes protegido.
2. Entregar MVP de US1: criação e consulta duráveis, validáveis sem movimentos. Esse checkpoint não representa conclusão da integração inteira nem deve apresentar movimentos ainda em memória como persistentes.
3. Adicionar US2 e remover totalmente o armazenamento em memória do caminho de produção.
4. Entregar US3, comprovando concorrência entre hosts.
5. Concluir US4 com preparação reproduzível e jornada visual.
6. Executar revisão transversal e registrar evidências. Não realizar publicação, commit ou instalação de outro servidor por consequência deste checklist.

## Critérios de conclusão

As 43 tarefas foram concluídas conforme validation.md. Na execução de cada tarefa: Marcar individualmente somente após obter a evidência descrita. Falha de ambiente não é sucesso nem motivo para remover cenário. Para reinício SQL, registrar a limitação de forma específica e manter T041 aberta até comprovação.
