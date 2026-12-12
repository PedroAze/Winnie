# Tarefas: conciliação de movimentações internas

- [x] T001 Medir nos dados reais (só contagens) tipos, sinais e pares candidatos.
- [x] T002 `ValorEfetivo` no domínio: sentido pelo tipo `DEBIT`/`CREDIT`, sinal como fallback; migration preenche os dados existentes.
- [x] T003 Resumos, histórico e classificador passam a usar `ValorEfetivo`.
- [x] T004 `ConciliadorMovimentacoesInternas` no domínio, com testes de pares sintéticos (transferência, fatura, janela, ambiguidade, combinações recusadas).
- [x] T005 Persistir o par (`ContrapartidaId`) e o desfazer permanente (`ContrapartidaRecusada`).
- [x] T006 Conciliar após cada sincronização e em `POST /historico/conciliacao`; desfazer em `DELETE /transacoes/{id}/movimentacao-interna`.
- [x] T007 Resumos excluem pares; histórico indica movimentação interna.
- [x] T008 Android: marcação no histórico e botão para desfazer no detalhe.
- [x] T010 Conciliação independente da ordem de sincronização: cada rodada recalcula também os pares existentes e separa os que passaram a empatar (falha de lógica achada ao revisar a validação; nos dados reais os pares já estavam certos).
- [x] T011 Investimento como movimentação interna: aplicação/resgate em conta bancária reconhecidos pela descrição saem dos totais, com recusa no app. Rota de desfazer passou a `movimentacao-interna`.
- [ ] T009 Validar no celular com os dados reais: conferir alguns pares e o total mensal antes/depois.
