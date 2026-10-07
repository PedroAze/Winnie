# Contrato HTTP e interface — Extrato

**Status**: implementado e validado; ver ../validation.md.
As quatro rotas existentes e seus formatos/erros permanecem. POST de movimento não recebe data, sequência, ID ou saldo resultante; não acrescenta campos à ContaResponse.

## Consulta

GET /api/contas/{id}/extrato inicia consulta nova. GET /api/contas/{id}/extrato?posicao={movimentacaoId}&antes={movimentacaoId} continua a posição.

ID da conta e âncoras: Guid no formatoD, não vazio; saída minúscula. Sem parâmetros significa primeira página; continuação exige exatamente os dois parâmetros, não vazios e sem duplicatas. Parâmetros extras (inclusive tamanho/página) são400 parametro_extrato_invalido. Tamanho fixo20.

Precedência: formato do ID da conta → nomes/duplicatas/presença/formato de parâmetros → localizar e validar conta → verificar âncoras pertencentes à conta e ordem → consultar itens. ID inválido usa400 identificador_invalido. Conta inexistente usa404 conta_nao_encontrada. Âncoras inexistentes, de outra conta ou antes posterior à posição usam400 continuacao_extrato_invalida, sem revelar a outra conta. Falhas operacionais preservam503/500 da003.

Âncoras são referências verificadas, não credenciais. Não há chave de assinatura, sessão de navegação ou autenticação nova.

## Resposta200

- contaId: string Guid.
- moeda: "BRL".
- inicioAcompanhamento: string ISO8601, UTC com offset +00:00.
- historicoParcial: boolean; true significa indisponibilidade dos movimentos anteriores à adoção.
- saldoReferencia: string monetária com duas casas.
- posicaoId: string Guid do movimento âncora ou null se nenhum movimento.
- saldoPosicao: string monetária da âncora, ou referência se posição vazia.
- movimentos: lista de0 a20 objetos { id, tipo, valor, ocorridaEm, saldoResultante }.
- proximaPagina: URL relativa com conta/posicao/antes, ou null no fim.

tipo é "deposito" ou "saque"; valor sempre positivo e string de duas casas; saldoResultante é string. Datas UTC usam formato round-trip de DateTimeOffset. Sequência interna não é exposta nem convertida em Number no navegador.

Exemplo conceitual de conta nova após depósito100 e saque40: saldoReferencia="0.00", saldoPosicao="60.00", movimentos em ordem saque40/saldo60 e depósito100/saldo100. Em conta antiga60 após depósito10: historicoParcial=true, saldoReferencia="60.00", um depósito10/saldo70.

Não retornar “saldo atual” nesse contrato: saldoPosicao descreve a posição congelada. GET /api/contas/{id} continua sendo a consulta do saldo atual.

## Paginação

Primeira leitura captura a sequência confirmada da conta, resolve sua âncora e busca até21 registros para detectar continuação. Retornar os primeiros20 e usar o ID do vigésimo como antes. Páginas posteriores restringem sequência <= posição e < antes. Não usar offset.

Com25 movimentos: primeira página25..6; segunda5..1. Se26 for confirmado entre páginas, a segunda continua5..1; nova consulta sem parâmetros passa a incluir26. Reutilizar a URL de continuação retorna a mesma página enquanto o histórico não sofrer alteração externa.

Conta sem movimentos retorna itens vazios, posicaoId=null e proximaPagina=null. Nunca fabricar âncora para referência inicial.

## Interface

Seção Extrato com Consultar/Atualizar extrato e Próxima página; esta só ativa quando há continuação. Exibir dados da posição, referência e aviso de histórico parcial; tabela com tipo, valor, data/hora (UTC) e saldo resultante. Identificar quando há mais páginas.

Editar o ID, criar/trocar conta ou confirmar movimento invalida a consulta exibida. Ignorar respostas atrasadas de consultas canceladas. Mensagens próprias do extrato não substituem a mensagem de rejeição de movimento. Preservar a consulta única de saldo após400/409/422 e nunca repetir POST automaticamente.

Erro de consulta remove registros antigos da área que seria atualizada e oferece nova consulta; não rotular dados anteriores como atuais. Usar textContent, sem montar HTML a partir dos campos recebidos.
