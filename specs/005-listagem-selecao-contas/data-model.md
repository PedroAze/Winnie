# Modelo de dados — Listagem e seleção de contas

## Persistência

Nenhuma nova tabela, coluna, índice ou migration. dbo.Contas mantém Id único, Titular nvarchar(max), saldo em dois componentes e demais campos004. dbo.Movimentacoes não é alterada.

Conta continua encapsulada; a listagem não chama Depositar/Sacar e não edita entidade. Retornar ContaArmazenada após restauração validada pelo mapper existente.

## ConsultaContas — valor de consulta, não entidade persistida

| Campo | Tipo lógico | Regra |
| --- | --- | --- |
| Busca | string | Trim; vazio significa sem filtro; até4000 unidades UTF-16; sem U+0000 |
| Pagina | inteiro | De1 a107374183; tamanho fixo20; offset=(pagina-1)*20 verificado |
| VerificarId | Guid opcional | Se informado, formatoD não vazio; inexistente produz corresponde=false |

Identificadores não são credenciais. Pagina é posição numérica, não cursor nem garantia de fotografia congelada. Alterar busca com pagina>1 é consulta válida da nova busca; a interface reinicia em1 ao editar o termo.

## PaginaContasArmazenada — resultado não persistido

| Campo | Regra |
| --- | --- |
| Contas | Lista de0 a20 ContaArmazenada; IDs distintos, titular completo e dinheiro exato |
| TemProxima | Derivado da21ª linha; sem totalização |
| Verificacao | Nula sem VerificarId; caso contrário id e correspondeBusca booleano calculado pelo mesmo filtro |
| Busca/Pagina | Eco dos valores normalizados utilizados |

No limite técnico máximo de página, não emitir link com número inválido: se houver21ª linha, rejeitar com erro400 de limite de navegação em vez de truncar a continuação silenciosamente. Essa fronteira não muda a capacidade monetária.

## Estado efêmero da interface

- Lista: busca aplicada, página atual, proximaPagina, itens, status, versão e cancelamento.
- Seleção: ID completo, titular/saldo confirmados, status vazia/carregando/pronta/erro e versão. Pode existir mesmo quando a conta não está na lista filtrada.
- Escrita: nenhuma/criação/movimento/recuperação. Sem persistência no navegador.
- Extrato: estado004 associado também à versão da seleção.

Transições: Abrir incrementa versão e limpa detalhes → saldo aprovado confirma seleção → leitura de extrato. Saldo rejeitado mantém seleção não pronta. Falha só no extrato preserva conta pronta. Outra seleção invalida todos os resultados anteriores. Escrita bloqueia mudança de seleção até terminar, incluindo recuperação após rejeição.

Resumo não é fonte autorizadora de saque; domínio e transação existentes continuam responsáveis por validar cada movimento. Saldos da lista são observações, distintos do saldo atual posteriormente consultado e da posição congelada do extrato.
