# Modelo de dados — Persistência das contas

## Conta de domínio

Titular string com setters privados; Saldo decimal não negativo em BRL, equivalente a centavos inteiros. Criação pública continua iniciando zero. Nova fábrica Restaurar(titular, saldo) valida todo estado antes de construir; não aceita titular a ser corrigido por Trim. ID e metadados SQL continuam fora do domínio.

## dbo.Contas

| Coluna | Tipo SQL | Regra |
| --- | --- | --- |
| Id | uniqueidentifier NOT NULL | PK; Guid não vazio gerado pela aplicação |
| Titular | nvarchar(max) NOT NULL | Unicode, sem unicidade nem limite comercial novo |
| SaldoInteiro | decimal(29,0) NOT NULL | De zero a 79228162514264337593543950335 |
| SaldoCentavos | tinyint NOT NULL | De 0 a99 |
| Versao | rowversion NOT NULL | Gerada pelo servidor; token de concorrência |

CHECKs: Id diferente de Guid.Empty; faixa do inteiro e centavos; quando inteiro é decimal.MaxValue, centavos devem ser zero. Demais condições de representabilidade e titular são verificadas pela restauração. Não confiar em restrição SQL para substituir domínio. Sem índice único de titular, relacionamentos ou tabela de movimentações. BRL é constante da funcionalidade.

Titular preserva acentos, caixa e espaços internos; nvarchar(max) evita adicionar teto comercial, embora limites físicos do servidor/transporte continuem existindo.

## Codificação monetária exata

Na gravação: obter inteiro por decimal.Truncate(saldo); centavos por (saldo - inteiro) *100, após validar integridade da fração. Nunca multiplicar saldo inteiro por100. Campos persistidos são decimal e byte; não usar float/double.

Na leitura: validar componentes antes da soma, formar fração centavos/100m, rejeitar inteiro máximo com fração positiva; recompor e comparar parte inteira e fracionária do resultado aos componentes originais. Overflow ou arredondamento tornam o registro inválido. Só então chamar Conta.Restaurar. Essa validação alcança combinações válidas em SQL que não cabem exatamente no decimal .NET.

Exemplos:
- 60.25 → inteiro60 e centavos25.
- decimal.MaxValue → inteiro79228162514264337593543950335 e centavos0.
- 792281625142643375935439503.40 → inteiro792281625142643375935439503 e centavos40.
- inteiro792281625142643375935439503 e centavos36 → rejeitar se recomposição não for exata; nunca arredondar para carregar.

A representação é interna; HTTP mantém saldo string com duas casas. Não executar aritmética de negócio em SQL.

## Transições

Criação válida → inserir saldo0 e IDnovo → confirmar commit →201.
Consulta → ler linha → validar/reconstituir →200; ausência→404.
Movimento → ler linha/versão → restaurar → aplicar regra → atualizar componentes onde ID e versão coincidirem → confirmar →200.
Conflito comprovado → recomeçar com estado atual, até cinco tentativas.
Rejeição → nenhuma gravação. Erro de commit incerto → falha operacional, nenhuma repetição automática.

ContaRegistro pertence exclusivamente à infraestrutura e é mapeada por Fluent API; não mapear Conta diretamente contornando seu construtor.
