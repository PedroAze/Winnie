# Modelo de dados — Movimentações e extrato

## Domínio

Conta mantém regras existentes. Movimentacao é imutável: TipoMovimentacao válido, Valor positivo em centavos, SaldoResultante não negativo em centavos e OcorridaEm não default em UTC. Identidade persistida e ordem não exigem EF no domínio. Tipos desconhecidos e estado monetário inválido são rejeitados.

## dbo.Contas — campos adicionais

| Campo | Tipo | Restrição |
| --- | --- | --- |
| SaldoReferenciaInteiro | decimal(29,0) NOT NULL |0 a decimal.MaxValue |
| SaldoReferenciaCentavos | tinyint NOT NULL |0 a99; inteiro máximo exige0 |
| InicioAcompanhamento | datetimeoffset(7) NOT NULL | UTC; imutável após preparo |
| HistoricoParcial | bit NOT NULL | true para contas anteriores; false para novas |
| UltimaSequencia | bigint NOT NULL | >=0; incremento sob rowversion |

Conservar Id, Titular, saldo atual e Versao. Referência de conta nova=0; conta antiga=cópia exata do saldo na transição. Última sequência0 significa nenhum movimento desde o início do acompanhamento, não saldo necessariamente zero. Referência não é um registro financeiro.

## dbo.Movimentacoes

| Campo | Tipo | Restrição |
| --- | --- | --- |
| Id | uniqueidentifier NOT NULL | PK; Guid não vazio gerado pela aplicação |
| ContaId | uniqueidentifier NOT NULL | FK Contas.Id, sem exclusão em cascata |
| Sequencia | bigint NOT NULL | >0; UNIQUE(ContaId, Sequencia), sem Identity |
| Tipo | tinyint NOT NULL |1=Deposito,2=Saque; CHECK |
| ValorInteiro | decimal(29,0) NOT NULL |0 a decimal.MaxValue |
| ValorCentavos | tinyint NOT NULL |0 a99; valor total estritamente positivo |
| SaldoResultanteInteiro | decimal(29,0) NOT NULL |0 a decimal.MaxValue |
| SaldoResultanteCentavos | tinyint NOT NULL |0 a99 |
| OcorridaEm | datetimeoffset(7) NOT NULL |UTC; instante de registro da operação, não promessa de horário exato do commit |

Cada par monetário tem CHECKs de faixa e inteiro máximo implica centavos0. Recomposição no .NET comprova exatidão, como na003; pares que cabem no SQL mas não em decimal são corrupção, não arredondados. Índice único composto atende filtro por conta e busca por sequência; pode ser percorrido em ordem decrescente.

Sem coluna de saldo com precisão menor, valor negativo para saque, moeda variável, tabela de tentativas rejeitadas ou edição de registros pela aplicação.

## Conversão e consistência

Extrair de ContaRegistroMapper a conversão monetária em ValorMonetarioPersistido, reaproveitando algoritmo validado: truncar inteiro, multiplicar somente fração por100; ao ler, comparar componentes após recomposição. Reutilizar em valor, referência, saldo atual e saldo resultante. Erros de dados armazenados usam EstadoPersistidoInvalidoException, nunca400 de entrada.

Atualizar saldo e UltimaSequencia antes de inserir movimento, na mesma transação externa. Restrição única é defesa adicional; resolução normal da concorrência usa rowversion no UPDATE. FK sem cascata evita remover histórico por exclusão da conta.

## Posições de consulta

Posição inicial: sequência capturada da conta e movimento âncora associado, ou referência se sequência0. Continuação: GUID da âncora e GUID do último item entregue. Ambos pertencem à conta. A resposta informa saldo da posição derivado da âncora, mantendo-o fixo durante toda navegação.

Para auditar reconciliação em testes, aplicar movimentos na ordem sobre uma Conta restaurada com saldo de referência; não somar depósitos separadamente em decimal, pois o total bruto pode exceder capacidade sem que saldo jamais a exceda.

## Transição

Migration AdicionarMovimentacoesEReferencia depois de20261002021738_CriarContas, em janela sem APIs antigas. Copiar componentes existentes sem converter para tipo monetário menor; nenhuma linha em Movimentacoes durante o backfill. Reaplicar migration não redefine referência, data, indicador parcial ou sequência. Não executar Down no ambiente manual como procedimento de atualização.
