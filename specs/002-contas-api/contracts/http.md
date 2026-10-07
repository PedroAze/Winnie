> **Etapa atual:** a funcionalidade 003 adicionou persistência em SQL Server. Consulte o [guia/contrato atualizado](../../003-persistencia-contas/contracts/persistencia.md). As referências abaixo à memória e à perda de dados após reinício descrevem a etapa histórica anterior.

# Contrato HTTP — Contas

**Status**: Implementado e validado em 2026-10-01. Base local: http://localhost:5080.
API sem autenticação para estudo local. Prefixo /api/contas. JSON UTF-8.

## Operações

| Método e caminho | Corpo | Sucesso |
| --- | --- | --- |
| POST /api/contas | {"titular":"Ana Silva"} | 201; ContaResponse e Location: /api/contas/{id} |
| GET /api/contas/{id} | Nenhum | 200; ContaResponse |
| POST /api/contas/{id}/depositos | {"valor":"100.00"} | 200; ContaResponse |
| POST /api/contas/{id}/saques | {"valor":"40.00"} | 200; ContaResponse |

ContaResponse:

```json
{
  "id": "98c081ed-1f25-43dc-ae81-928b2c07b1ee",
  "titular": "Ana Silva",
  "saldo": "60.00",
  "moeda": "BRL"
}
```

ID é Guid no formato D (36 caracteres com hífens); entrada aceita letras maiúsculas
ou minúsculas, saída minúscula. Guid vazio e formatos alternativos são inválidos.
Não usar ID conhecido como mecanismo de autenticação.

## Corpos e dinheiro

POST exige Content-Type application/json, opcionalmente charset=utf-8.
Rejeitar raiz diferente de objeto, corpo vazio, JSON inválido, propriedades duplicadas,
nomes diferentes do contrato (inclusive outra capitalização) e propriedades adicionais.
Titular ausente/nulo ou tipo errado → titular_invalido; valor ausente/nulo ou tipo errado
→ valor_invalido. Propriedades extras/duplicadas e raiz inválida → requisicao_invalida.

Valor é **string JSON**, nunca number. Gramática: sinal negativo opcional, um ou mais
dígitos ASCII, seguidos opcionalmente por ponto e um ou mais dígitos.
Não aceitar espaço, sinal +, separador de milhar, vírgula, expoente, NaN ou Infinity.
Exemplos sintaticamente válidos: "100", "100.00", "10.000", "-10", "0.001".
Os dois últimos serão rejeitados pelas regras de negócio para conta existente.
Zeros à esquerda são aceitos. Zero negativo equivale a zero e será rejeitado.

Interpretar exatamente: valores que não cabem em decimal ou sofreriam arredondamento
na leitura são valor_invalido. Isso difere de um resultado de movimentação exceder
capacidade/precisão após entradas válidas. Não usar double nem Number no cliente.
Saída saldo sempre string com ponto e duas casas, inclusive
"79228162514264337593543950335.00"; zeros de apresentação não limitam a magnitude.

## Ordem de validação

1. Verificar mídia e estrutura JSON; conferir campos/tipos e gramática do valor.
2. Validar o formato do identificador, quando houver.
3. Localizar conta; se ausente, retornar 404.
4. Converter valor com prova de exatidão; rejeitar não representável.
5. Invocar domínio: positividade, centavos, disponibilidade e cálculo exato.
6. Capturar resposta somente após sucesso, mantendo proteção contra concorrência.

Assim, conta inexistente com texto "-10" recebe 404; com valor numérico JSON recebe
400 por tipo inválido. Conta existente com "-10" recebe 400 antes de verificar saldo.
Se houver vários erros estruturais, verificar extras/duplicados antes dos campos.

## Erros

Content-Type application/problem+json. Campos obrigatórios: type ("about:blank"), title,
status, detail e codigo. Title/detail em português, sem stack trace, caminhos ou dados
de exceções internas. O texto pode evoluir; consumidores usam status e codigo.

| HTTP | codigo | Situação |
| --- | --- | --- |
| 400 | requisicao_invalida | Estrutura JSON, campos extras/duplicados |
| 400 | titular_invalido | Titular ausente, incompatível, nulo, vazio ou branco |
| 400 | identificador_invalido | Formato inválido ou Guid vazio |
| 400 | valor_invalido | Tipo, gramática, parse inexato, valor não positivo ou fração de centavo |
| 404 | conta_nao_encontrada | ID válido inexistente |
| 409 | saldo_insuficiente | Valor válido superior ao saldo |
| 422 | capacidade_excedida | OverflowException na operação de domínio |
| 422 | precisao_insuficiente | PrecisaoMonetariaException na operação de domínio |
| 415 | tipo_conteudo_invalido | POST sem application/json |
| 500 | erro_interno | Falha inesperada; detalhe genérico |

Exemplo:

```json
{
  "type": "about:blank",
  "title": "Saldo insuficiente",
  "status": 409,
  "detail": "O saldo disponível é insuficiente para realizar o saque.",
  "codigo": "saldo_insuficiente"
}
```

Mapear ArgumentNullException/ArgumentException do construtor para titular_invalido,
ArgumentOutOfRangeException do movimento para valor_invalido. Mapear tipos específicos
antes de seus tipos base. Não usar catch genérico de ArithmeticException para ambos os
erros numéricos. Respostas 500 não prometem desfazer uma operação cujo sucesso já ocorreu
antes de uma falha de entrega; a página não repete automaticamente a solicitação.

## Estado e concorrência

As operações rejeitadas por entrada/negócio não alteram dados. Repetições válidas
são operações novas. Não há chaves de idempotência.
Consulta após reinício retorna 404 para IDs antigos. POST de criação nunca aceita
saldo ou ID enviados pelo cliente. Duas movimentações sobrepostas são serializadas;
consultas veem snapshots consistentes. Não há contrato de ordem de chegada entre
duas solicitações simultâneas.

## Validação obrigatória

Cobrir os 24 cenários da spec e EC-01–06. Reexecutar N01–N13 do contrato da Conta via
HTTP usando strings de entrada e expectativas literais. Acrescentar:

- Número JSON 100.00, string "1e2", "10,00" e valor ausente → 400.
- "79228162514264337593543950335.01" e
  "0.01000000000000000000000000001" → 400, sem arredondamento.
- M e N11 retornados como strings sem alteração dos dígitos.
- Estado após rejeição confirmado por GET independente.
- Host novo sem dados do anterior; dois clientes no mesmo host veem a mesma conta.
