> **Etapa atual:** a funcionalidade 003 adicionou persistência em SQL Server. Consulte o [guia/contrato atualizado](../003-persistencia-contas/quickstart.md). As referências abaixo à memória e à perda de dados após reinício descrevem a etapa histórica anterior.

> **Contexto atualizado em03/10/2026:** esta etapa pertence ao laboratório de contas já implementado. A direção atual é o [assistente financeiro pessoal](../visao-produto.md), especificado na [funcionalidade006](../006-assistente-financeiro/spec.md). Os comportamentos abaixo registram o exercício histórico; não representam captura bancária, cadastro de pessoas ou IA já disponíveis.

> A API e a página visual já estão disponíveis. Para experimentar por botões, veja o [guia da API](../002-contas-api/quickstart.md). Este documento registra a etapa de fundação do domínio.

# Guia de execução e validação: Conta financeira

A funcionalidade está implementada em Finance.Domain, com testes em Finance.Domain.Tests.
A única solução na raiz é Finance.sln. A solução anterior Winnie.slnx estava vazia e foi
removida após a validação, sem referências operacionais encontradas para atualizar.

## Pré-requisitos

- Executar na raiz G:/Projetos/Winnie.
- SDK 10.0.401, selecionado pelo global.json preservado.
- Runtime e reference pack .NET 8 (8.0.31 disponíveis no ambiente validado).
- Acesso ao NuGet durante o primeiro restore.

O SDK é a ferramenta de compilação; os dois projetos têm TargetFramework net8.0 e
LangVersion 12.0. Usar o SDK 10 não muda o framework de destino para .NET 10.

## Executar a validação

```powershell
Set-Location G:/Projetos/Winnie
dotnet restore Finance.sln
dotnet build Finance.sln --configuration Release --no-restore
dotnet test Finance.sln --configuration Release --no-build --logger "trx;LogFileName=finance-final.trx" --results-directory TestResults
dotnet sln Finance.sln list
```

Validação executada em 2026-09-30: restore bem-sucedido, compilação com zero avisos
e zero erros, **60 testes aprovados, zero falhas e zero ignorados**.
Resultado local: TestResults/finance-final.trx. Arquivos gerados não são versionados.

## Organização

- src/Finance.Domain/Entities/Conta.cs: construção, depósitos, saques e invariantes.
- src/Finance.Domain/Exceptions/: erros específicos de saldo e precisão.
- tests/Finance.Domain.Tests/Entities/: quatro classes de testes por comportamento.
- Directory.Packages.props: xunit 2.9.3, xunit.runner.visualstudio 3.1.1 e
  Microsoft.NET.Test.Sdk 17.13.0, com versões centralizadas.
- Finance.Domain não possui pacotes externos; apenas os testes referenciam o domínio.

Não repetir os comandos de geração dos projetos: a estrutura já existe.
O escopo permanece em memória, sem endpoints, persistência ou concorrência.

## Rastreabilidade e testes por grupo

Os atributos Trait identificam os 24 cenários US1-AC01 a US1-AC05,
US2-AC01 a US2-AC09 e US3-AC01 a US3-AC10, além das fronteiras N01 a N13
do [contrato](./contracts/conta.md). Nas teorias, os atributos identificam o conjunto
de casos parametrizados. Os resultados esperados usam valores decimais literais.

```powershell
dotnet test tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj --filter FullyQualifiedName~ContaPrecisaoTests
```

O filtro ajuda durante o desenvolvimento; a validação completa usa a solução.
A cobertura registrada é dos cenários de comportamento, não um percentual de linhas.

## Evidências de desenvolvimento

Os testes foram escritos antes das regras de cada história. Após introduzir o contrato
mínimo compilável, foram observadas falhas comportamentais e depois execuções verdes:

| Etapa | Aprovados | Falhas esperadas | Resultado local |
| --- | ---: | ---: | --- |
| US1 antes das regras | 0 | 11 | TestResults/us1-red.trx |
| US1 concluída | 11 | 0 | TestResults/us1-green.trx |
| US2 antes das regras | 11 | 25 | TestResults/us2-red.trx |
| US2 concluída | 36 | 0 | TestResults/us2-green.trx |
| US3 antes das regras | 36 | 24 | TestResults/us3-red.trx |
| US3 concluída | 60 | 0 | TestResults/us3-green.trx |
| Validação final | 60 | 0 | TestResults/finance-final.trx |

Os resultados vermelhos são históricos de TDD; a execução final está integralmente verde.