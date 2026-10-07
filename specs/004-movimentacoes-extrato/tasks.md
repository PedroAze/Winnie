# Tarefas: Movimentações e extrato

**Entrada**: documentos de `specs/004-movimentacoes-extrato/`.
**Pré-requisitos**: [spec.md](spec.md), [plan.md](plan.md), [research.md](research.md), [data-model.md](data-model.md), [contrato](contracts/extrato.md), [quickstart.md](quickstart.md) e constituição.
**Status**: 44 tarefas concluídas; resultados e limitações registrados em [validation.md](validation.md).

Testes são exigidos pelos critérios da especificação e pela constituição. Escrever os testes de cada comportamento antes da implementação correspondente, demonstrar falha pelo comportamento ausente e registrar aprovação posterior. Falha de compilação isolada não comprova o cenário; usar apenas assinaturas mínimas quando necessárias para executar o teste.

## Formato e caminhos

- Cada tarefa possui checkbox, ID sequencial, descrição verificável e caminho relativo à raiz.
- `[P]` indica trabalho em arquivos distintos que pode ocorrer em paralelo após os pré-requisitos da fase; não autoriza alterações simultâneas nos mesmos arquivos.
- `[US1]`, `[US2]` e `[US3]` correspondem às histórias da especificação.
- Manter os cinco projetos, Finance.sln, SDK10.0.401 e destino net8.0; não criar outra solução.

## Fase 1: Preparação

**Objetivo**: confirmar a base existente e preparar evidências sem alterar o banco manual.

- [X] T001 Conferir SDK, framework, referências e ferramentas em `global.json`, `Finance.sln`, `Directory.Packages.props` e `.config/dotnet-tools.json`; restaurar dependências existentes sem adicionar pacotes e registrar versões em `specs/004-movimentacoes-extrato/validation.md`.
- [X] T002 Executar a suíte existente e a regressão `tests/Finance.Api.Tests/Browser/saldo-apos-rejeicao.py`, com SQL configurado conforme `specs/003-persistencia-contas/quickstart.md`; registrar resultado inicial em `specs/004-movimentacoes-extrato/validation.md`. Se houver DLL bloqueada, identificar a execução desta API antes de encerrá-la, sem alterar arquivos do SDK.

## Fase 2: Fundação compartilhada

**Objetivo**: preparar testes, conversão exata e esquema necessários às três histórias. Não aplicar migration no FinanceEstudos nesta fase.

- [X] T003 Adaptar `tests/Finance.Api.Tests/SqlServerFixture.cs` para criar base própria na migration003 ou na última versão e avançar explicitamente; preservar validação de propriedade/prefixo FinanceTests_ na limpeza e permitir dois hosts compartilharem apenas a base do cenário.
- [X] T004 Preparar relógio controlável e interceptores de transação em `tests/Finance.Api.Tests/ExtratoTestSupport.cs`; permitir datas iguais/retrocesso, barreira no primeiro salvamento e falhas entre UPDATE/INSERT, no INSERT e antes/depois do commit externo, sem endpoints de teste.
- [X] T005 Escrever testes de transição003→004 em `tests/Finance.Api.Tests/ExtratoMigracaoTests.cs`, antes da migration: contas0/60/decimal.MaxValue mantêm ID/titular/saldo, copiam referência exata, recebem início UTC comum, parcial=true, sequência0 e nenhuma movimentação; reaplicação após depósito preserva referência/data/linhas. Registrar falha inicial.
- [X] T006 Extrair conversão exata em `src/Finance.Infrastructure/Persistence/ValorMonetarioPersistido.cs` e adaptar `src/Finance.Infrastructure/Persistence/ContaRegistroMapper.cs`; reutilizar testes monetários existentes antes/depois, decompor só a fração multiplicando por100 e rejeitar recomposição inexata com EstadoPersistidoInvalidoException, sem arredondamento.
- [X] T007 Acrescentar campos e mapeamento em `src/Finance.Infrastructure/Persistence/ContaRegistro.cs` e `src/Finance.Infrastructure/Persistence/ContaRegistroConfiguration.cs`: SaldoReferenciaInteiro decimal(29,0) NOT NULL “0 a decimal.MaxValue”; SaldoReferenciaCentavos tinyint NOT NULL “0 a99; inteiro máximo exige0”; InicioAcompanhamento datetimeoffset(7) NOT NULL “UTC; imutável após preparo”; HistoricoParcial bit NOT NULL “true para contas anteriores; false para novas”; UltimaSequencia bigint NOT NULL “>=0; incremento sob rowversion”; conservar os campos anteriores.
- [X] T008 Criar `src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs` e `src/Finance.Infrastructure/Persistence/MovimentacaoRegistroConfiguration.cs`: Id uniqueidentifier NOT NULL “PK; Guid não vazio gerado pela aplicação”; ContaId uniqueidentifier NOT NULL “FK Contas.Id, sem exclusão em cascata”; Sequencia bigint NOT NULL “>0; UNIQUE(ContaId, Sequencia), sem Identity”; Tipo tinyint NOT NULL “1=Deposito,2=Saque; CHECK”.
- [X] T009 Completar os campos monetários e data em `src/Finance.Infrastructure/Persistence/MovimentacaoRegistroConfiguration.cs` e `src/Finance.Infrastructure/Persistence/MovimentacaoRegistro.cs`: ValorInteiro e SaldoResultanteInteiro decimal(29,0) NOT NULL “0 a decimal.MaxValue”; ValorCentavos tinyint NOT NULL “0 a99; valor total estritamente positivo”; SaldoResultanteCentavos tinyint NOT NULL “0 a99”; OcorridaEm datetimeoffset(7) NOT NULL “UTC; instante de registro da operação, não promessa de horário exato do commit”; CHECKs de faixa e inteiro máximo implica centavos0 em todos os pares.
- [X] T010 Registrar conjunto/configurações em `src/Finance.Infrastructure/Persistence/FinanceDbContext.cs` e gerar/revisar migration AdicionarMovimentacoesEReferencia e snapshot em `src/Finance.Infrastructure/Migrations/`, após 20261002021738_CriarContas: backfill dos componentes exatos, início UTC comum, parcial=true, sequência0, colunas finais obrigatórias e tabela vazia; não introduzir migração automática no startup.
- [X] T011 Inicializar contas novas com referência0, início UTC de criação, parcial=false e sequência0 em `src/Finance.Infrastructure/Services/ContasSqlServer.cs`; registrar TimeProvider.System em `src/Finance.Api/Program.cs` e comprovar esses campos em `tests/Finance.Api.Tests/ContaPersistenciaCriacaoTests.cs`, escrevendo a asserção antes da mudança.
- [X] T012 Executar a parte estrutural de `tests/Finance.Api.Tests/ExtratoMigracaoTests.cs` e regressões de criação/conversão; registrar resultados em `specs/004-movimentacoes-extrato/validation.md`. A parte que depende de novos movimentos permanece pendente até US3.

**Checkpoint**: esquema disponível somente nas bases de testes; criação existente preservada. Histórias podem começar.

## Fase 3: US1 — Registrar movimentações confirmadas (P1)

**Objetivo**: confirmar saldo e movimento juntos, sem registros de rejeições.
**Validação independente**: usar as rotas atuais e ler os registros em conexão SQL nova; não depende da rota de extrato.

### Testes antes da implementação

- [X] T013 [P] [US1] Escrever `tests/Finance.Domain.Tests/MovimentacaoTests.cs` para tipo válido, valor positivo em centavos, saldo resultante não negativo em centavos, data não default, normalização UTC e propriedades sem alteração pública; entradas inválidas devem lançar ArgumentOutOfRangeException.
- [X] T014 [P] [US1] Escrever `tests/Finance.Api.Tests/ExtratoRegistroTests.cs` para US1-AC01/02/05: depósito100/saque40, rejeições, identidade distinta, reinício de host sobre a mesma base, repetições intencionais e ausência de rotas de edição/exclusão; ler saldo, sequência e movimentos por contexto independente.
- [X] T015 [P] [US1] Escrever `tests/Finance.Api.Tests/ExtratoConcorrenciaTests.cs` com dois hosts e barreira determinística: depósitos10/10 geram sequências1/2 e saldo20; saques80/80 sobre100 geram exatamente um novo saque e saldo20, descontando do contador o depósito usado na preparação.
- [X] T016 [P] [US1] Escrever `tests/Finance.Api.Tests/ExtratoFalhasTests.cs`: falha após UPDATE, no INSERT e pré-commit preserva saldo/sequência/linhas; perda pós-commit deixa um único par confirmado sem retry; falha de rollback impede retry; esgotamento da sequência produz500 sem alterar estado, distinto de422 monetário.
- [X] T017 [P] [US1] Estender `tests/Finance.Api.Tests/PrecisaoHttpTests.cs` com N01–N13 verificando valores/resultados exatos no histórico e exatamente uma linha por operação aceita, nenhuma por rejeição; reconciliar cronologicamente sobre Conta restaurada, sem somar entradas brutas em decimal.

### Implementação

- [X] T018 [US1] Implementar `src/Finance.Domain/Entities/Movimentacao.cs` e `src/Finance.Domain/Entities/TipoMovimentacao.cs` após demonstrar falha de T013: classe sealed com propriedades somente leitura, enum Deposito/Saque, construtor validado e UTC, sem referências a EF, relógio ou identidade de armazenamento.
- [X] T019 [US1] Alterar a assinatura de MovimentarAsync em `src/Finance.Infrastructure/Services/ContasSqlServer.cs` e chamadas em `src/Finance.Api/Services/ContasService.cs` para TipoMovimentacao e Func<decimal> obterValor; executar apenas conversão exata no callback após localizar a conta, preservar404 antes do parse e usar o mesmo valor no domínio e movimento.
- [X] T020 [US1] Implementar gravação em `src/Finance.Infrastructure/Services/ContasSqlServer.cs`: contexto novo por tentativa, sequência checked, transação explícita, primeiro SaveChanges somente UPDATE saldo/sequência sob rowversion, depois construir movimento com TimeProvider/Guid e segundo SaveChanges INSERT, então commit; conservar AutoTransactionBehavior.Always e não habilitar MARS.
- [X] T021 [US1] Restringir retry em `src/Finance.Infrastructure/Services/ContasSqlServer.cs` a DbUpdateConcurrencyException do primeiro salvamento, após rollback e descarte completos, até cinco tentativas; manter503 concorrencia_persistente e classificação existente, não repetir INSERT/transporte/commit incerto/rollback falho e converter overflow de sequência em falha interna500.
- [X] T022 [US1] Adaptar interceptores/asserções de `tests/Finance.Api.Tests/ConcorrenciaPersistenciaTests.cs`, `tests/Finance.Api.Tests/ConcorrenciaHttpTests.cs` e `tests/Finance.Api.Tests/FalhasPersistenciaTests.cs` para dois salvamentos e um commit externo, preservando os comportamentos antigos; não bloquear o INSERT na barreira do UPDATE.
- [X] T023 [US1] Executar T013–T017 e as regressões adaptadas; registrar vermelho/verde e evidências de US1-AC01–05, EC-01/02/05/08 em `specs/004-movimentacoes-extrato/validation.md`, incluindo inexistência de registros parciais por leitura externa.

**Checkpoint**: US1 é o primeiro incremento funcional verificável por SQL; nenhuma exposição visual nova ainda.

## Fase 4: US2 — Consultar um extrato consistente (P1)

**Objetivo**: oferecer GET paginado com posição e saldo estáveis.
**Validação independente**: gerar movimentos pelas rotas atuais e consumir extrato via HTTP, sem página.

### Testes antes da implementação

- [X] T024 [P] [US2] Escrever `tests/Finance.Api.Tests/ExtratoHttpTests.cs` conforme `specs/004-movimentacoes-extrato/contracts/extrato.md`: nova conta vazia/referência0, inexistente404, homônimos isolados, BRL, strings F2 exatas inclusive limites, datas UTC, ausência de sequência pública e precedência ID→formato da query→conta→âncoras.
- [X] T025 [P] [US2] Escrever `tests/Finance.Api.Tests/ExtratoPaginacaoTests.cs`:25 registros em20+5, inserir26 entre páginas, posição/saldo congelados, refresh inclui26, continuação repetida idêntica, fim sem link, datas iguais/retrocesso não mudam ordem; testar parâmetros ausentes/duplicados/desconhecidos, GUIDs inválidos/vazios, âncoras ausentes/cruzadas e antes posterior à posição.
- [X] T026 [P] [US2] Escrever `tests/Finance.Api.Tests/ExtratoEstadoInvalidoTests.cs` para corrupção persistida de componentes/tipo/data e âncora ausente, usando base exclusiva e contornando constraints somente dentro do teste quando necessário; esperar500 sem dados internos, não400 nem arredondamento; testar indisponibilidade503 e leitura sem modificar histórico.

### Implementação

- [X] T027 [US2] Criar resultados independentes de HTTP em `src/Finance.Infrastructure/Contracts/ExtratoArmazenado.cs`, `src/Finance.Infrastructure/Contracts/ContinuacaoExtrato.cs` e erro em `src/Finance.Infrastructure/Exceptions/ContinuacaoExtratoInvalidaException.cs`, com referência, início, parcial, posição, saldo da posição, movimentos e continuação.
- [X] T028 [US2] Implementar `src/Finance.Infrastructure/Services/ExtratosSqlServer.cs`: capturar UltimaSequencia, usar referência se0 ou movimento âncora se positiva; filtrar ambas as âncoras por ContaId, validar antes<=posição, consultar por sequência desc com Take(21) devolvendo20; reutilizar conversão exata e validar estado/domínio; sem NOLOCK, carregamento integral ou transação entre requisições.
- [X] T029 [US2] Implementar `src/Finance.Api/Serialization/LeitorExtrato.cs` para GUID D não vazio, zero parâmetros na primeira consulta ou exatamente posicao/antes na continuação; rejeitar duplicados/desconhecidos/vazios conforme códigos parametro_extrato_invalido e continuacao_extrato_invalida do contrato.
- [X] T030 [US2] Implementar `src/Finance.Api/Contracts/ExtratoResponse.cs` com campos exatos do contrato, tipos deposito/saque, dinheiro string F2, UTC roundtrip, GUIDs minúsculos e proximaPagina relativa ou null; separar saldoReferencia permanente de saldoPosicao congelado e não expor sequência como número JavaScript.
- [X] T031 [US2] Criar GET /api/contas/{id}/extrato em `src/Finance.Api/Endpoints/ExtratosEndpoints.cs` e registrar serviço/rota/erros em `src/Finance.Api/Program.cs`; preservar precedência e ProblemDetails400/404/500/503, sanitização e contratos das quatro rotas anteriores.
- [X] T032 [US2] Executar testes T024–T026 e regressões HTTP; registrar US2-AC01–04, EC-03/06/07/08 em `specs/004-movimentacoes-extrato/validation.md`, comprovando25 IDs distintos apesar do26º, saldo da posição estável e consulta limitada a21 registros.

**Checkpoint**: US1+US2 compõem o MVP consultável por API; adoção do banco manual ainda depende da validação da transição.

## Fase 5: US3 — Preservar contas existentes e experimentar pela página (P2)

**Objetivo**: completar a prova da migração e permitir consulta visual sem misturar contas.
**Validação independente**: migrar base descartável com conta60, verificar histórico parcial vazio, depositar10 e obter uma linha/saldo70; executar jornada visual100/40.

### Testes antes da implementação visual

- [X] T033 [P] [US3] Completar `tests/Finance.Api.Tests/ExtratoMigracaoTests.cs` preparado em T005 com consulta HTTP antes/depois de depósito10 e reaplicação da migration após movimentos: ID/titular/saldo preservados, referência60, saldoPosicao70, um movimento e nenhum depósito fictício; incluir conta decimal.MaxValue e conta criada após a transição com parcial=false.
- [X] T034 [P] [US3] Criar `tests/Finance.Api.Tests/Browser/extrato.py` com jornada na API real sobre base de teste e cenários de rede simulados:100/40, histórico parcial,20+5, erro de consulta, estados vazio/carregando/fim, troca/edição/criação de conta, movimento concluído invalidando extrato e resposta atrasada ignorada; demonstrar falha antes da UI.

### Implementação e validação

- [X] T035 [US3] Acrescentar seção de extrato em `src/Finance.Api/wwwroot/index.html` e estilos em `src/Finance.Api/wwwroot/styles.css`: Consultar/Atualizar, Próxima página, referência/início/aviso parcial/saldo da posição, tabela com Data/hora (UTC), área própria de erro e estados acessíveis de carregamento/vazio/fim.
- [X] T036 [US3] Implementar consulta e navegação em `src/Finance.Api/wwwroot/app.js`, seguindo proximaPagina e posição congelada; renderizar valores como strings com textContent, sem Number/parseFloat, e habilitar próxima página somente quando houver continuação.
- [X] T037 [US3] Implementar invalidação e proteção contra respostas atrasadas em `src/Finance.Api/wwwroot/app.js` usando versão de requisição ou AbortController; limpar ao editar/trocar/criar conta e após movimento concluído, não mostrar dados antigos como atualizados após erro e preservar recuperação de saldo/mensagem original após rejeição sem repetir POST.
- [X] T038 [US3] Executar `tests/Finance.Api.Tests/Browser/extrato.py` e preservar os nove cenários de `tests/Finance.Api.Tests/Browser/saldo-apos-rejeicao.py`; ajustar seletores apenas quando necessário à nova UI, manter bloqueio de ações durante requisições e comprovar que erros de extrato não apagam erros de movimento.
- [X] T039 [US3] Executar integralmente `tests/Finance.Api.Tests/ExtratoMigracaoTests.cs` e registrar evidências US3-AC01–03/EC-04 em `specs/004-movimentacoes-extrato/validation.md`, incluindo reaplicação que não redefine referência, data, indicador parcial, sequência ou linhas.

**Checkpoint**: todas as histórias verificadas em ambiente descartável; banco manual ainda não atualizado.

## Fase 6: Validação final e entrega local

- [X] T040 Revisar implementação contra os14 FR,12 AC,8 EC e7 SC de `specs/004-movimentacoes-extrato/spec.md` e gates de `specs/004-movimentacoes-extrato/plan.md`; completar matriz com testes/resultados em `specs/004-movimentacoes-extrato/validation.md`, sem declarar aprovação por mera existência de código.
- [X] T041 Executar build Release de `Finance.sln`, testes de `tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj` sem SQL, suíte completa com SQL real e verificações de navegador pendentes; registrar contagens/falhas/limitações em `specs/004-movimentacoes-extrato/validation.md`, corrigindo regressões antes da atualização manual.
- [X] T042 Atualizar `specs/004-movimentacoes-extrato/quickstart.md` com comandos efetivamente validados, exemplos da rota/continuação, uso visual, distinção saldo atual/posição/referência, confirmação incerta sem retry, janela sem hosts antigos e atualização para frente sem Down; conferir `specs/004-movimentacoes-extrato/contracts/extrato.md` contra respostas verificadas.
- [X] T043 Executar a transição local descrita em `specs/004-movimentacoes-extrato/quickstart.md` somente após T039–T042: identificar e parar todas as execuções antigas desta API que usam FinanceEstudos, manter SQL Server ativo, conferir migration pendente, aplicar avanço via ferramenta local e iniciar apenas versão nova; preservar user-secrets e dados existentes, registrar resultado em `specs/004-movimentacoes-extrato/validation.md`. Se não for possível excluir um escritor antigo/remoto, registrar bloqueio e não aplicar.
- [X] T044 Validar leitura das contas existentes e da página após atualização, sem movimentar contas do usuário só para demonstrar, em `specs/004-movimentacoes-extrato/quickstart.md`; registrar evidência final em `specs/004-movimentacoes-extrato/validation.md` e marcar em `specs/004-movimentacoes-extrato/tasks.md` somente tarefas comprovadamente concluídas.

## Dependências e ordem

`Preparação → Fundação → US1 → US2 → US3 → Validação → Transição local`.

- T003 precede T005; T004 prepara injeções usadas nas histórias. T005 é escrito antes de T007–T010, mas sua prova com novos movimentos só fecha em T033/T039.
- T006 precede uso da conversão nos modelos/serviços; T007–T009 precedem T010; T010 e T011 precedem T012.
- Após fundação, T013–T017 podem ser preparados em paralelo; demonstrar falhas de cada comportamento antes de T018–T021. T019–T021 alteram o mesmo serviço e são sequenciais.
- US2 depende da gravação US1 para suas jornadas; T024–T026 são independentes entre si, seguidos de T027–T031 e T032.
- US3 depende de US1/US2; T033 e T034 usam arquivos distintos. T035–T037 são sequenciais e antecedem T038/T039.
- T043 depende das provas completas de migração e regressão, não apenas da existência do esquema. Nenhuma tarefa anterior modifica FinanceEstudos.
- Os checkpoints são pontos de verificação, não pedidos automáticos de autorização. Respeitar o escopo já autorizado e registrar impedimentos reais.

## Exemplos de paralelismo

- **US1**: após T012, escrever T013 (domínio), T014 (registro), T015 (concorrência), T016 (falhas) e T017 (precisão) em arquivos distintos; integrar antes de modificar o serviço compartilhado.
- **US2**: após T023, preparar T024 (contrato), T025 (paginação) e T026 (corrupção), cada cenário com sua própria base.
- **US3**: após T032, T033 (migração) e T034 (navegador) podem avançar separadamente; não compartilhar base de cenário durante migração.
- Não executar atualizações do banco manual em paralelo a hosts antigos, nem compartilhar banco entre cenários independentes.

## Rastreabilidade

| Requisitos e critérios | Tarefas de prova principais |
| --- | --- |
| FR-001/003/013/014; US1-AC01/02/05; EC-02/05/08 | T013, T014, T016, T023 |
| FR-002; US1-AC03; SC-002 | T016, T020–T023 |
| FR-005; US1-AC04; SC-003 | T015, T021–T023 |
| FR-004; EC-01; SC-007 | T006, T017, T024, T026 |
| FR-006/007; US2-AC01/02; EC-03 | T024, T025, T032 |
| FR-008/009; US2-AC03/04; EC-06/07; SC-004 | T025, T028, T032 |
| FR-010/011; US3-AC01/02; EC-04; SC-005 | T005, T010, T033, T039, T043 |
| FR-012; US3-AC03; SC-006 | T034–T038 |
| SC-001 (todos os12 aceites) | T023, T032, T039–T041 |

## Estratégia de implementação

1. Entregar US1 como primeiro incremento técnico: saldo e registro atomicamente confirmados, verificados por SQL.
2. Acrescentar US2 para o MVP de extrato consumível por HTTP; não antecipar migração do banco manual.
3. Completar US3 com página e prova de preservação dos dados antigos.
4. Validar a solução inteira, atualizar documentação e realizar a transição local controlada.

As suposições A-001–A-006 continuam identificadas na especificação; este checklist implementa o desenho adotado e não inventa respostas do usuário. Autenticação, Android, hospedagem, filtros e estornos permanecem fora desta entrega.
