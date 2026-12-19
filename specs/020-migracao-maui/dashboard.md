# Dashboard: comportamentos da tela antiga e como ficaram no app novo

Lista da T012 (regra (a) do `tasks.md`), feita lendo `DashboardActivity.cs` antes da extração.
A coluna "App novo" diz onde o comportamento está agora ou por que saiu.

| # | Comportamento da `DashboardActivity` | App novo |
|---|---|---|
| 1 | Ao abrir, carrega dados locais (`local-connections`), sem consultar os bancos | Igual (`DashboardLoader`) |
| 2 | "Atualizar dados" sincroniza (`DashboardSyncService`) e relê por `saved-connections` | Igual; botão fica ocupado enquanto roda |
| 3 | Um toque a mais enquanto carrega é ignorado (`_syncing`) | Igual (`loading` + `PrimaryButton`) |
| 4 | Falha ao ler as contas de uma conexão não para as outras; estado "Atualização parcial" | Igual, coberto por teste no Mobile.Core e no bUnit |
| 5 | Sem sincronizar, o aviso diz "Dados locais carregados" mesmo com falha parcial | Mantido (limitação conhecida, registrada em teste) |
| 6 | Nome do provedor ("Pluggy") ou vazio vira o `marketingName` da conta, depois o nome da conta | Igual (`DashboardLoader.InstitutionName`) |
| 7 | A mesma conta vinda de duas conexões aparece uma vez | Igual |
| 8 | Falha ao listar as conexões mantém os dados anteriores como "Dados desatualizados" | Igual; a mensagem de erro continua na tela (a antiga trocava pelo texto cru da API) e só promete "dados anteriores" se havia dados |
| 9 | Contas e cartões separados, 10 primeiros, número mascarado | Igual (`AccountList`) |
| 10 | Card "Totais por moeda" | Removido: o card do patrimônio já lista cada moeda |
| 11 | Indicador e card "Pendências" | Removidos: sempre 0, resto da captura de notificações (descontinuada) |
| 12 | Fluxo mensal: contas bancárias, cartões, ou uma conta/cartão; textos mudam para cartão | Igual (`MonthlyFlowService`); seletor virou `<select>` |
| 13 | Se a fonte escolhida some, o gráfico volta para "todas as contas bancárias" | Igual |
| 14 | Falha no fluxo mensal não derruba o painel: gráfico vazio | Igual |
| 15 | Ocultar valores (preferência salva em outra tela) | Botão no próprio painel, salvo no aparelho (`IDisplaySettings`), enquanto a tela de preferências não migra |
| 16 | Menu com Contas, Movimentações, Organização, Perfil, Sair | Só telas migradas (T016): "Conectar banco" (T022), "Movimentações" (T018), "Contas conectadas" (T021), "Regras de categoria" (T020), "Perfil e preferências" (T023) e "Sair" |
| 17 | Sessão expirada mostra "Sua sessão expirou" e fica na tela | Igual (não muda o fluxo de sessão nesta fase) |

Diferença de requisição: escolher um cartão específico envia `source=cards&accountId=...`
(a antiga enviava `source=accounts`). A API ignora `source` quando há `accountId`, então os
dados são os mesmos.
