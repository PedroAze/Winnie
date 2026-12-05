# Validação manual no Android

Use este roteiro depois de executar a API local e preparar a ponte ADB (USB ou depuração sem fio) com `.\tools\Preparar-AndroidLocal.ps1`. Não anote valores, nomes de estabelecimentos ou capturas de dados reais.

## Preparação

1. Abra Docker Desktop e execute `.\tools\postgres\Iniciar-PostgreSql.ps1`.
2. Inicie a API com F5 na configuração **Finance Assistente (Android - HTTPS 5081)**.
3. Confirme no navegador do PC que `https://localhost:5081/health` responde `{"status":"ok"}`.
4. Abra o Winnie no Android e entre com sua conta.

## Cenários

| Cenário | Como testar | Resultado esperado |
|---|---|---|
| Carregamento | Abra a visão geral ou toque em **Atualizar dados**. | A faixa de status mostra que os dados estão carregando ou atualizando. |
| Dados vazios | Use uma conta sem conexão Open Finance ou remova somente uma conexão de teste. | A tela orienta conectar um banco; não apresenta saldo como oficial. |
| Falha de rede | Com dados já visíveis, pare a API (ou desconecte o ADB); toque em atualizar. | A tela informa falta de conexão e mantém os cartões já renderizados, identificando-os como desatualizados. |
| Recuperação | Inicie a API / reconecte o ADB e toque em atualizar outra vez. | A atualização volta a funcionar sem reinstalar o aplicativo. |
| Sessão expirada | Saia da conta ou deixe a sessão inválida e abra uma área protegida. | A mensagem pede para entrar novamente, sem confundir com falha de rede. |

| Histórico e categoria | Abra Histórico, toque numa transação, escolha uma categoria e salve. Sincronize de novo. | Novas compras no mesmo estabelecimento chegam com a categoria escolhida. |
| Análise por categoria | Abra Análise por categoria e alterne entre contas e cartões. | Totais por categoria sem transferências; percentuais somam ~100%. |

Registre apenas “aprovado”, “falhou” e uma descrição sintética do comportamento observado.
