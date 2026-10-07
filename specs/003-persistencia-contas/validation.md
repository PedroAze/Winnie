# Evidências da implementação — Persistência

Data: 2026-10-01. Concluída; tarefas marcadas com evidências de validação.

- Checklist requirements.md: 16 revisados, nenhum pendente; arquivo preservado.
- Baseline Release: build sem avisos/erros, 60 testes de domínio aprovados. TRX: TestResults/persistencia-baseline-release.trx.
- Debug bloqueado pela API do usuário (PID21844). Usar Release preserva essa execução; não encerrada.
- T001 concluída; etapas seguintes documentadas abaixo.

## Fundação e US1
- T001–T018 concluídas: biblioteca adicionada à Finance.sln, EF8.0.31 centralizado, ferramenta local restaurada, migration gerada/revisada sem aplicação ao banco manual.
- Domínio: 11 novos testes falharam com fábrica ainda não implementada; depois 71/71 aprovados. TRX restauracao-red.trx e restauracao-green.trx.
- Fixture SQL: 2/2 testes de proteção/isolamento aprovados (fixture-green.trx). Bancos descartáveis com nome gerado e prova de propriedade antes da limpeza.
- US1: 3 falhas de recuperação observadas antes da integração (404 em host novo); após implementação, 18/18 testes de criação/consulta/isolamento aprovados. TRX persistencia-us1-red.trx e persistencia-us1-green.trx.
- ApiCenario preparado antes dos testes US1; criação e consulta passam a SQL. Movimentações ainda aguardam US2.

## US2
- T019–T026 concluídas: quatro rotas persistentes, singleton de memória removido. Red: 35 falhas pertinentes e3 aprovações (persistencia-us2-red.trx).
- Regresso de movimentos/entrada/precisão:130 aprovações;5 falhas de montagem dos testes corrigidas (factory de teste e injeção de conexão), depois5/5 aprovadas em persistencia-falhas-green.trx. A execução inicial está preservada em persistencia-us2-green.trx apesar do nome.
- Quatro combinações criação/movimento × antes/depois do commit comprovam rollback pré-commit e gravação única pós-commit. Interceptor valida que atingiu a fronteira de transação exatamente uma vez.
- Precisão N01–N13, recuperação por host novo, matriz de16 rejeições e corrupção com500 verificadas em SQL real.
- Refinamento técnico: FinanceDbContext usa AutoTransactionBehavior.Always para delimitar transação EF mesmo em operação de uma linha, permitindo observar commit real com interceptores, sem retry de conexão.

## US3
- T027–T031 concluídas. Red:3 falhas de concorrência antes do retry; green:4/4 aprovados (persistencia-us3-red.trx, persistencia-us3-green.trx).
- Barreira antes de SaveChanges garante que ambos os hosts leram a versão antiga antes do UPDATE. Dois depósitos fazem3 tentativas de gravação no total; os dois saques fazem2 e a releitura rejeita o segundo por saldo.
- Conflito externo em cada tentativa confirma limite5 e503 sem alterar saldo. Repetição intencional mantém duas operações e homônimo isolado.

## US4 e verificação final

- T032–T039 concluídas. Red:2 falhas (aviso antigo da página e conexão TCP recusada ainda mapeada como500),9 aprovações. Após correções,11/11 aprovados (persistencia-us4-red.trx e persistencia-us4-green.trx).
- Código SQL10061 passou a representar indisponibilidade503; teste cobre HTTP, ausência de fallback e logs sem marcador de segredo. Valores SEGREDO_CONFIG/User ID=teste são dados fictícios exclusivamente de teste.
- Banco manual FinanceEstudos criado por migration20261002021738_CriarContas na instância existente .\SQLEXPRESS. Conexão em user-secrets Finance.Api.Local; nenhuma senha necessária ou arquivo de segredo versionado.
- Navegador Edge: criar,+100,-40, consultar60.00;400/409 preservam saldo; máximo decimal exibido exatamente; botões desabilitados enquanto aguarda; falha de rede sem reenvio; apresentação503; layout estreito e teclado, sem erros JavaScript.
- Processo de validação na5091 encerrado e reaberto; GET pela página recuperou60.00. Migration reaplicada entre execuções preservou dados.
- Artefatos locais: TestResults/persistencia-browser-results.json, persistencia-browser-restart.json e persistencia-page-*.png.
- T040: suite completa em Release: **71 domínio +170 API =241 aprovados,0 falhas,0 ignorados**. TRX persistencia-final_net8.0_20261001233038.trx (domínio) e persistencia-final_net8.0_20261001233057.trx (API).
- Após formatação, build Release novamente com0 avisos/erros. Domínio sem FINANCE_TEST_SQLSERVER:71/71 (persistencia-domain-sem-sql.trx). EF has-pending-model-changes: nenhuma alteração pendente.
- T041: instância exclusiva LocalDB17.0.4025.3 criada usando instalação já existente, sem novo servidor instalado. API criou conta e depositou60.25; API e mecanismo SQL foram encerrados e reabertos sobre os mesmos dados. sqlserver_start_time mudou de2026-10-01 23:31:56.373 para23:32:59.807. GET confirmou mesmo ID, titular, saldo60.25 e BRL. Evidências sql-restart-before.json/sql-restart-after.json.
- Limite da evidência de reinício: mecanismo LocalDB exclusivo, não reinício do serviço Windows SQLEXPRESS compartilhado. Ambos usam SQL Server17; a suite regular foi executada no SQLEXPRESS.
- Banco temporário e instância LocalDB criados para essa prova foram removidos. Instância MSSQLLocalDB preexistente preservada.
- T042: Domain sem referências a outros projetos/EF; setters continuam privados; nenhuma aritmética float/double; sem EnableRetryOnFailure/EnsureDeleted/EnsureCreated na produção; fixture valida propriedade antes da limpeza.
- Conferência final no SQLEXPRESS:0 bases FinanceTests remanescentes,2 contas de demonstração no FinanceEstudos preservadas após suite e reaplicação da migration.
- Execuções próprias5091/5092 encerradas. API preexistente do usuário na5080/PID21844 preservada; é necessário reiniciá-la para executar a versão persistente.
- git diff --check sem erros; apenas avisos de normalização de fim de linha em arquivos preexistentes. Não houve commit ou publicação.
- Hooks: .specify/extensions.yml ausente no início e no encerramento.

## Rastreabilidade dos18 cenários de aceite

| Cenário | Evidência principal |
| --- | --- |
| US1-AC01 | IsolamentoHostTests.ReiniciarHost_PreservaContas |
| US1-AC02 | ContaPersistenciaCriacaoTests.HomonimosEUnicodePersistemSemTruncar |
| US1-AC03 | ContaPersistenciaCriacaoTests.RejeicaoENaoEncontradaNaoCriamLinhas |
| US1-AC04 | Mesmo teste, ID desconhecido sem registro |
| US1-AC05 | IsolamentoHostTests.HostsCompartilhamSomenteOMesmoBanco |
| US2-AC01 | ContaPersistenciaMovimentoTests.MovimentosConfirmadosSobrevivemAoReinicio |
| US2-AC02 | ContaPersistenciaMovimentoTests.RejeicaoPreservaEstadoPersistido (16 combinações) |
| US2-AC03 | MovimentosConfirmadosSobrevivemAoReinicio, saque integral e consulta0 |
| US2-AC04 | PrecisaoHttpTests N01–N11; RejeicaoPreservaEstadoPersistido N12; ZerosFracionariosNaoMudamValor N13 |
| US2-AC05 | FalhasPersistenciaTests.FalhaNaoRepeteGravacao, variantes pré-commit |
| US3-AC01 | ConcorrenciaHttpTests.HostsConcorrentesPreservamSaldo, saque |
| US3-AC02 | Mesmo teste, depósito |
| US3-AC03 | ConcorrenciaPersistenciaTests.RepeticaoIntencionalNaoDeduplicaNemAfetaHomonimo |
| US3-AC04 | Mesmo teste, duas solicitações intencionais |
| US4-AC01 | Edge com API real, saldo60 após reinício |
| US4-AC02 | MigrationsTests.ReaplicarMigrationsPreservaTodasAsContas e CLI reaplicado no banco manual |
| US4-AC03 | ConfiguracaoPersistenciaTests, configuração inválida/indisponibilidade/schema ausente |
| US4-AC04 | PaginaTests, Edge, quickstarts e revisão de segredos |

EC-01: PrecisaoHttpTests; EC-02: FalhasPersistenciaTests pós-commit e navegador sem retry; EC-03: EstadoPersistidoInvalidoTests; EC-04: concorrência coordenada e cinco conflitos; EC-05: reinício API/LocalDB descrito acima; EC-06: IsolamentoBancoTests e conferência dos bancos; EC-07: titular Unicode/longo e normalização.

SC-001:18 cenários acima cobertos; SC-002: rejeições e rollback verificados; SC-003:N01–N13; SC-004:dois cenários saldo20; SC-005:guia e jornada visual saldo60; SC-006:reaplicação mantém todos registros/valores/versões; SC-007:fixture e revisão de credenciais.

**Conclusão**: T001–T043 concluídas, com limites das evidências operacionais explicitados. Nenhum cenário removido para obter aprovação.

## Correção visual — 2026-10-02

Reproduzida em Edge a ausência de saldo após rejeição antes da correção. Depois:9 cenários visuais aprovados, cobrindo400/409/422, falha de consulta, resposta de consulta inválida e ausência de consulta automática em404/500/503. Status/detalhe original preservados, botões desabilitados até concluir e um único POST, sem reenvio. Respostas simuladas em navegador, sem alterar dados reais. Script reproduzível: tests/Finance.Api.Tests/Browser/saldo-apos-rejeicao.py; executar com Python, Playwright e Edge disponíveis. No ambiente atual, Playwright está em TestResults/browser-tools. Este ajuste altera somente a interface; não adiciona extrato.
