# Modelo de domínio: Conta

**Referência**: [spec.md](./spec.md) e [contrato público](./contracts/conta.md).

## Entidade e campos

Classe pública selada Conta, namespace Finance.Domain.Entities.

| Elemento | Tipo | Acesso | Invariante |
| --- | --- | --- | --- |
| Titular | string | Getter público; setter privado | Não nulo, não vazio após Trim; conteúdo interno preservado |
| Saldo | decimal | Getter público; setter privado | Não negativo, centavos inteiros, resultado exato de operações aceitas |

Moeda fixa: BRL. Não há campo de moeda, identificador, número bancário ou saldo inicial
informado pelo chamador. Titular é um nome, não uma entidade Pessoa relacionada.

## Construção

Conta(string titular) rejeita nulo e espaços em branco antes de disponibilizar a instância.
Trim remove espaços das extremidades, incluindo tabulações e quebras de linha externas;
acentos, maiúsculas e espaços internos permanecem como informados.
Titular é atribuído somente na construção e Saldo começa em zero.
Não há construtor público vazio nem método para alterar titular.

## Identidade e igualdade

Duas criações produzem contas independentes, mesmo com nomes e saldos iguais.
Não implementar igualdade por nome ou saldo, record ou deduplicação. A classe usa
identidade de referência nesta etapa; não representa uma identidade bancária persistente.
A inexistência de identificador foi confirmada pelo usuário.

## Transições

| Estado e entrada | Resultado | Mutação |
| --- | --- | --- |
| Abertura com nome válido | Conta com saldo zero | Inicialização |
| Abertura com nome inválido | Exceção de argumento | Nenhuma instância utilizável |
| Depósito válido com resultado exato representável | Saldo anterior mais valor | Somente Saldo |
| Saque válido até o saldo, com resultado exato representável | Saldo anterior menos valor | Somente Saldo |
| Qualquer movimentação inválida | Exceção definida no contrato | Nenhuma |

Depositar e Sacar são síncronos. Calcular um candidato local e validar sua exatidão
antes da única atribuição ao saldo. Não há transação de banco, lock ou garantia
para chamadas simultâneas.

## Validações e limites

1. Valor estritamente positivo: zero, zero negativo e valores negativos são inválidos.
2. Valor equivalente a centavos inteiros: 10,000 é válido; 10,005 é inválido.
3. No saque, disponibilidade do saldo, depois da validação do valor.
4. Magnitude do resultado: até 79228162514264337593543950335.
5. Exatidão: o resultado matemático deve ser representável sem arredondamento.

O saldo zero é válido; o menor valor positivo de movimentação é 0,01.
Não há teto comercial. Valores muito grandes podem ser representáveis como inteiros,
mas não aceitar uma operação de um centavo: a capacidade fracionária varia com a magnitude.
O comportamento deve ser rejeitar essa operação, preservando o saldo.

## Responsabilidades internas

A decomposição decimal de [research.md](./research.md) é uma responsabilidade privada
de Conta. Os resultados intermediários não são estado persistente nem parte da API.
Não expor setters, helpers ou construtores adicionais para facilitar testes.
