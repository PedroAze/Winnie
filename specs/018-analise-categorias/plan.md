# Plano técnico: análise de despesas por categoria

## Resumo

A API consulta transações importadas da pessoa autenticada, seleciona uma fonte e uma moeda por vez e devolve despesas agrupadas pela categoria pessoal. O Android apresenta o resultado somente para leitura, com alternância entre contas e cartões.

## Contexto técnico

- **Linguagem e versão**: C# com .NET 8 para API e domínio; Android compilado com SDK .NET 10 já fixado pelo repositório.
- **Dados**: PostgreSQL por Entity Framework Core. A análise consulta `TransacoesOpenFinance` e `ContasOpenFinance`; não cria nem altera registros.
- **API**: endpoint protegido `GET /api/assistente/open-finance/historico/resumo-categorias`.
- **Aplicativo**: `AnaliseCategoriasActivity`, aberta a partir de Movimentações.
- **Testes**: xUnit com PostgreSQL temporário, isolado do banco pessoal.

## Decisões

1. Uma consulta trabalha com uma única moeda. Se ela não for informada, BRL é preferida; na ausência de BRL, usa-se a primeira moeda disponível. Isso impede somar moedas diferentes.
2. Somente transações negativas entram como despesas. Transferências e lançamentos descartados ficam fora.
3. A fonte padrão é `contas`; `cartoes` é uma consulta separada. Isso impede interpretar gasto de cartão como saída disponível da conta corrente.
4. Transações sem categoria entram em `Sem categoria`, para que nenhum valor desapareça.
5. Pessoa, conta e transação são filtradas no servidor; uma pessoa nunca pode obter dados de outra com um identificador copiado.

## Estrutura afetada

```text
src/Finance.Api/Assistente/PluggyEndpoints.cs
src/Finance.Android/Telas/AnaliseCategoriasActivity.cs
src/Finance.Android/Telas/HistoricoActivity.cs
tests/Finance.Api.Tests/Assistente/HistoricoTransacoesTests.cs
```

## Validação

1. Executar os testes locais do assistente com PostgreSQL Docker.
2. Compilar a API e o Android em diretórios de artefatos separados.
3. No celular, abrir Movimentações, tocar em **Análise de despesas por categoria** e alternar entre contas e cartões.
