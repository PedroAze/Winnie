# Modelo de dados: Contas pela API

**Data**: 2026-10-01. Desenho planejado, sem banco.

## Conta do domínio

Finance.Domain.Entities.Conta permanece com Titular e Saldo privados para escrita.
Construção, normalização, depósitos e saques continuam no domínio. Não acrescentar ID,
moeda configurável, setters públicos ou dependência HTTP.

## Registro em memória

ContasEmMemoria mantém um dicionário privado de Guid para Conta e um objeto de lock privado.
Tempo de vida singleton por host, sem estado static. Uma conta só é inserida após
construção válida. Guid.NewGuid gera identificador, com proteção de colisão na inserção.
Não há expiração ou exclusão individual; encerrar o host elimina todos os registros.
Consultas retornam snapshots imutáveis, não a Conta ou o dicionário.

| Dado | Tipo interno | Restrição |
| --- | --- | --- |
| Identificador externo | Guid | Não vazio; distinto; atribuído pela integração |
| Titular | string | Regra do domínio, normalizado nas extremidades |
| Saldo | decimal | Não negativo, centavos e resultado exato |
| Moeda da resposta | string constante | BRL; não armazenada como escolha do usuário |

## Entrada e saída

- Criação: objeto com somente titular do tipo string obrigatório.
- Movimentação: objeto com somente valor do tipo string obrigatório.
- Consulta: identificador na rota; não precisa de sessão ou corpo.
- Resposta: id, titular, saldo e moeda; saldo textual com ponto e duas casas.
- Erro: Problem Details com extensão codigo, conforme contrato HTTP.
- Não guardar histórico de solicitações, extrato ou chaves de idempotência.

## Transições

1. Inexistente → criação válida → conta identificada com saldo zero.
2. Existente → depósito válido → mesmo ID/titular, novo saldo exato.
3. Existente → saque válido → mesmo ID/titular, novo saldo não negativo.
4. Existente → erro de entrada/negócio → estado inalterado.
5. Inexistente → consulta/movimentação → não encontrada; permanece inexistente.
6. Host encerrado → todos os registros descartados.

Busca, movimento e captura do snapshot são uma única seção crítica. Leitura de JSON
ocorre antes do lock. Consultas usam a mesma proteção para observar estado consistente.
Resposta HTTP é serializada após liberar o lock; reflete o instante da operação,
não promete refletir outra operação concorrente posterior.

## Validação

A leitura HTTP garante forma, tipos e representação exata; a Conta continua garantindo
as regras monetárias. Detalhes de formato, precedência e erros estão em
[contracts/http.md](./contracts/http.md). Nenhuma rejeição chama setter privado ou tenta
restaurar estado manualmente após uma mutação.
