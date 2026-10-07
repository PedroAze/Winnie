# Validação — Movimentações e extrato

**Data**: 2026-10-02. **Estado**: implementação, testes e migração local concluídos.
Notas A1/I1 da análise corrigidas mediante autorização. Nenhum commit ou publicação realizado.

## Ambiente e base inicial

SDK10.0.401; C#12/net8.0; EF Core e dotnet-ef8.0.31; Finance.sln com os cinco projetos. Nenhum pacote adicionado. Domain continua sem referências de infraestrutura; propriedades de Movimentacao são somente leitura.

Restore aprovado. Base anterior:71 testes de domínio +170 de API (241), nove cenários de navegador. Evidências em TestResults/004-baseline. A configuração existente de user-secrets foi preservada.

## Testes antes da implementação e regressões

- Migração: teste falhou por colunas de referência ausentes; passou após backfill. Contas0/60/decimal.MaxValue mantiveram identidade, titular e saldo, referência exata e uma data UTC comum.
- Inicialização: teste falhou pela data default; passou após inicialização via TimeProvider. Fundação:15/15.
- US1: dez testes de domínio falharam contra assinaturas provisórias que lançavam NotImplementedException; sete testes de API falharam pela ausência de registro/atomicidade, e um cenário já era atendido. Depois, os testes passaram com a implementação.
- A FK nova exigiu adaptar o preparo do teste antigo de schema ausente para remover a tabela filha antes da conta, somente na base descartável. Teste de histórico EF passou a esperar duas migrations. A barreira concorrente antiga agora considera somente UPDATEs da conta.
- US2:14 testes falharam com404 antes da rota existir; passaram depois. Rodada dirigida com cenários anteriores relacionados:28/28.
- UI: teste falhou pela ausência do botão de extrato; passou após implementar a seção. Preservados os nove cenários anteriores de saldo após rejeição.
- Complementos de regressão:16 casos de fronteiras monetárias no histórico, falha de rollback, indisponibilidade do extrato e reaplicação de migration após movimentos foram acrescentados e aprovados. Esses complementos foram executados após a implementação central; não se afirma um ciclo vermelho anterior individual para cada um.

TRX locais: TestResults/004-red-migration, 004-foundation-red, 004-foundation-green, 004-us1-red, 004-us1-green, 004-us2-red, 004-us2-green e 004-complete. Resultados são ignorados pelo Git.

## Resultado final

| Verificação | Resultado |
| --- | --- |
| Build Release Finance.sln |0 erros,0 avisos |
| xUnit Domain |81 aprovados |
| xUnit API/SQL real |210 aprovados |
| Total xUnit |291 aprovados,0 falhas,0 ignorados |
| Domain sem FINANCE_TEST_SQLSERVER |81 aprovados |
| EF has-pending-model-changes |Nenhuma diferença entre modelo e migration |
| saldo-apos-rejeicao.py |9 cenários aprovados |
| extrato.py |Formato, histórico parcial,20+5, vazio, erro, isolamento, resposta atrasada e invalidação aprovados |
| extrato-real.ps1 |Jornada no Edge com API real e SQL descartável aprovada; script definitivo também executado |
| FinanceEstudos após migration |3 contas preservadas,3 referências corretas,0 movimentos fictícios; leituras HTTP aprovadas |

## Rastreabilidade dos12 cenários

| Aceite | Evidência principal |
| --- | --- |
| US1-AC01 |ExtratoRegistroTests: depósito100/saque40, tipos, valores, UTC e saldos100/60 |
| US1-AC02 |ExtratoRegistroTests e PrecisaoHttpTests: rejeições preservam saldo e contagem |
| US1-AC03 |ExtratoFalhasTests: falha entre salvamentos, INSERT e pré-commit; leitura independente confirma rollback conjunto |
| US1-AC04 |ExtratoConcorrenciaTests: dois hosts geram dois depósitos ou um saque aceito, saldo20 e sequência sem duplicação |
| US1-AC05 |ExtratoRegistroTests: reinício preserva IDs/datas/ordem; repetição intencional gera registros distintos |
| US2-AC01 |ExtratoHttpTests: vazio e inexistente distintos, referência/posição0 |
| US2-AC02 |ExtratoHttpTests/ExtratoPaginacaoTests: homônimos isolados, empate e retrocesso do relógio não invertem sequência |
| US2-AC03 |ExtratoPaginacaoTests:20+5 e25 IDs distintos mesmo após inserir26; repetir continuação é estável |
| US2-AC04 |ExtratoPaginacaoTests/PrecisaoHttpTests: saldo da posição congelado, refresh26, limites exatos |
| US3-AC01 |ExtratoMigracaoTests: referência60, nenhum registro fictício, depósito10 produz70 e uma linha |
| US3-AC02 |ExtratoMigracaoTests: reaplicação conserva resposta, referência, início e movimento |
| US3-AC03 |Scripts de navegador:100/40, consulta, rejeição, paginação, erro e troca de conta |

## Requisitos, limites e critérios mensuráveis

- FR-001/003/013/014: registros somente confirmados, reinício, rejeições e repetição intencional verificados em ExtratoRegistroTests; perda pós-commit e ausência de retry em ExtratoFalhasTests.
- FR-002/005: dois SaveChanges na mesma transação externa, UPDATE sob rowversion antes do INSERT. Concorrência, rollback falho, esgotamento de sequência e falhas de gravação cobertos por ExtratoConcorrenciaTests, ExtratoFalhasTests, ExtratoRollbackTests e regressões anteriores.
- FR-004/EC-01/05/07/SC-007: N01–N13 preservados nos16 cenários adicionais de PrecisaoHttpTests; uma linha por operação aceita, nenhuma por rejeição. Reconciliação sequencial pelo domínio, sem soma bruta que exceda decimal.
- FR-006/007/008/009 e EC-03/06: contratos, precedência de erros, âncoras cruzadas/ausentes/invertidas, paginação e datas em ExtratoHttpTests/ExtratoPaginacaoTests. Revisão do serviço confirma filtro por conta, índice único de sequência e Take(21), sem carregar o histórico inteiro. Nenhum SLA de latência ou ensaio de carga é declarado.
- FR-010/011 e EC-04: transição em ExtratoMigracaoTests e na janela local abaixo. A exclusão de escritores antigos é operacional; não há suporte a versões antigas gravando simultaneamente.
- FR-012: seção visual própria, dinheiro mantido como string, textContent e proteção contra resposta atrasada verificados nos scripts.
- EC-02: falha depois do commit preserva exatamente um par saldo/movimento, sem reenvio. EC-08: sem rota de edição/exclusão de histórico; consulta usa AsNoTracking. Alterações administrativas externas não estão protegidas pelo produto.
- Corrupção monetária, tipo/data inválidos e âncora ausente retornam500 nos testes de estado inválido. Indisponibilidade retorna503 sem divulgar a conexão.
- SC-001 a SC-007: atendidos pelas12 jornadas acima, rollback/rejeições, concorrência com saldo20,25 IDs únicos, migração60→70, navegador100/40 e N01–N13.

## Transição do banco local

A primeira tentativa foi impedida pelo limite de uso na revisão automática do Codex e não executou a migração. Após autorização de retomada, a revisão voltou a funcionar.

Foi conferido o destino existente .\SQLEXPRESS/FinanceEstudos com autenticação integrada, sem imprimir segredo. Não havia processo Finance.Api nem sessão ativa nesse banco na verificação prévia. Mantido SQL Server em execução.

Aplicada a migration20261002124337_AdicionarMovimentacoesEReferencia, depois de20261002021738_CriarContas. Comparação antes/depois confirmou os mesmos IDs, titulares e componentes do saldo nas três contas. Todas receberam referência igual ao saldo anterior e histórico parcial; tabela de movimentos permaneceu vazia. Reaplicação de database update concluída sem alteração adicional.

A API nova foi iniciada temporariamente em porta livre: página com seção de extrato e GET de conta/extrato para as três contas aprovados. Nenhum POST foi feito no banco manual. O processo temporário foi encerrado após a conferência, evitando deixar uma execução concorrente ao F5 do usuário.

## Uso e limites da entrega

Ver [quickstart.md](quickstart.md) para iniciar pelo F5 ou terminal e consultar a página. Histórico anterior à adoção não pode ser reconstruído a partir do saldo. Autenticação, Android, cloud, filtros e estornos seguem fora do escopo. Não foram feitas alterações nos arquivos do SDK do .NET.

T001–T044 concluídas com as evidências registradas acima. Checklists de qualidade existentes não foram modificados; não há hooks de extensão configurados.
