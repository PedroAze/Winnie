---
description: "Tarefas executáveis para implementar e validar a Conta financeira"
---

# Tarefas: Conta financeira

**Entrada**: `specs/001-conta-financeira/`.
**Pré-requisitos**: [spec.md](./spec.md), [plan.md](./plan.md), [research.md](./research.md),
[data-model.md](./data-model.md), [contrato](./contracts/conta.md) e [quickstart.md](./quickstart.md).
**Governança**: `.specify/memory/constitution.md`, versão 1.0.0.
**Testes**: Obrigatórios pelo pedido do usuário, plano e constituição; xUnit por comportamento.
**Status**: Concluído em 2026-09-30; 41 tarefas implementadas e verificadas.

## Formato e convenções

- Cada tarefa usa checkbox, ID sequencial, marcador de história quando aplicável e caminho explícito.
- [P] identifica trabalho em arquivos diferentes que pode ocorrer em paralelo após seus pré-requisitos.
- Caminhos são relativos à raiz `G:/Projetos/Winnie`.
- M nos casos numéricos significa decimal.MaxValue, igual a 79228162514264337593543950335.
- Testes monetários usam valores decimal exatos, Fact ou TheoryData/MemberData, sem passagem por double.
- Cada rejeição deve verificar tipo exato de exceção, ParamName quando aplicável e preservação de saldo e titular.
- Escrever testes antes das regras. Quando faltarem tipos ou assinaturas, a primeira falha pode ser de compilação; depois de introduzir somente o contrato mínimo, observar falha comportamental antes de completar a implementação. Não confundir falha de restore com teste vermelho.
- Tarefas de teste ficam concluídas quando os casos estão escritos e a ausência do comportamento foi demonstrada. Os checkpoints de história exigem a suíte correspondente verde.
- Não criar APIs HTTP, persistência, identificadores, moeda configurável ou abstrações adicionais.

## Fase 1: Configuração compartilhada

**Objetivo**: Criar a estrutura prevista, preservando o SDK e o gerenciamento central.

- [X] T001 Conferir `global.json`, `Directory.Packages.props`, `.editorconfig` e `Winnie.slnx`; verificar SDK 10.0.401, runtime/reference pack .NET 8 e ausência dos destinos a criar. Resultado: pré-requisitos identificados sem sobrescrever trabalho existente.
- [X] T002 Criar `Finance.sln` usando `dotnet new sln -n Finance --format sln`; manter temporariamente `Winnie.slnx` até a validação final. Resultado: arquivo no formato clássico, não XML renomeado.
- [X] T003 [P] Criar `src/Finance.Domain/Finance.Domain.csproj` com `dotnet new classlib -n Finance.Domain -o src/Finance.Domain --framework net8.0 --no-restore`; configurar LangVersion 12.0, Nullable e ImplicitUsings habilitados. Resultado: domínio sem PackageReference externo.
- [X] T004 [P] Criar `tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj` com `dotnet new xunit -n Finance.Domain.Tests -o tests/Finance.Domain.Tests --framework net8.0 --no-restore`; configurar C# 12, nullable, implicit usings, IsTestProject true e IsPackable false. Resultado: estrutura de testes net8.0 sem restore prematuro.
- [X] T005 Registrar em `Directory.Packages.props` PackageVersion de xunit 2.9.3, xunit.runner.visualstudio 3.1.1 e Microsoft.NET.Test.Sdk 17.13.0, preservando ManagePackageVersionsCentrally true. Resultado: versões fixadas em um único local.
- [X] T006 Ajustar `tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj` para os três PackageReference sem Version; remover coverlet.collector se gerado e definir PrivateAssets all para runner e Test SDK. Resultado: compatibilidade com gerenciamento central antes do restore.
- [X] T007 Adicionar em `tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj` ProjectReference para `src/Finance.Domain/Finance.Domain.csproj` com dotnet add reference. Resultado: dependência somente de Tests para Domain.
- [X] T008 Adicionar os dois csproj a `Finance.sln` com dotnet sln add e conferir com `dotnet sln Finance.sln list`. Resultado: ambos os projetos presentes uma única vez.

## Fase 2: Fundação e verificação do ambiente

**Objetivo**: Remover exemplos e comprovar que o ambiente permite iniciar as histórias.
Esta fase bloqueia a implementação das histórias.

- [X] T009 Remover somente os exemplos gerados `src/Finance.Domain/Class1.cs` e `tests/Finance.Domain.Tests/UnitTest1.cs`, preservando eventual conteúdo preexistente identificado em T001. Resultado: nenhum teste vazio ou entidade de exemplo na entrega.
- [X] T010 Executar `dotnet restore Finance.sln` e `dotnet build Finance.sln --configuration Release --no-restore` para `Finance.sln`. Resultado: estrutura compila sem erros de SDK, pacotes ou referências; isso ainda não valida regras de negócio.

**Checkpoint**: Infraestrutura pronta; o domínio permanece independente de serviços externos.

## Fase 3: US1 — Abrir uma conta válida (P1; MVP)

**Objetivo**: Construção válida, titular normalizado e saldo zero, sem identificador.
**Validação independente**: Testar abertura sem movimentações; contas homônimas devem
ser objetos distintos, ambas com saldo zero.

### Testes antes da implementação

- [X] T011 [US1] Escrever em `tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs` o cenário US1-AC01, verificando titular informado e saldo inicial zero. Resultado: teste de abertura válida criado antes da regra.
- [X] T012 [US1] Acrescentar em `tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs` US1-AC02 para nulo, vazio, espaços e tabulação/quebra de linha; exigir ArgumentNullException para nulo e ArgumentException nos demais casos, ParamName titular. Resultado: rejeições do contrato demonstráveis.
- [X] T013 [US1] Acrescentar em `tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs` US1-AC03 e US1-AC04: remover espaços externos e preservar acentos, capitalização e dois espaços internos, sem documento obrigatório. Resultado: normalização limitada às extremidades.
- [X] T014 [US1] Acrescentar em `tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs` US1-AC05, verificando duas criações com mesmo nome e saldo zero, sem deduplicação ou identificador. Resultado: contas independentes por referência.

### Implementação

- [X] T015 [US1] Criar a classe pública selada Conta em `src/Finance.Domain/Entities/Conta.cs`, namespace Finance.Domain.Entities, construtor Conta(string titular), Titular string e Saldo decimal com getters públicos e setters privados; estabelecer saldo zero. Preservar as restrições do modelo: "Não nulo, não vazio após Trim; conteúdo interno preservado" e "Não negativo, centavos inteiros, resultado exato de operações aceitas". Resultado: contrato mínimo de construção, sem construtor vazio, ID, campo de moeda ou igualdade por valor.
- [X] T016 [US1] Implementar em `src/Finance.Domain/Entities/Conta.cs` as guardas de titular nulo e em branco, com os tipos e ParamName definidos em T012, antes de disponibilizar a instância. Resultado: entradas inválidas não produzem conta utilizável.
- [X] T017 [US1] Aplicar Trim ao titular em `src/Finance.Domain/Entities/Conta.cs`, sem alterar conteúdo interno nem disponibilizar troca de titular. Resultado: US1-AC03 e US1-AC04 aprovados.
- [X] T018 [US1] Executar os testes de `tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs` com filtro FullyQualifiedName~ContaCriacaoTests e revisar a API de criação. Resultado: US1-AC01 a US1-AC05 aprovados, com testes descobertos e nenhum caso ignorado.

**Checkpoint MVP**: Abertura da conta demonstrável sem implementar depósitos ou saques.

## Fase 4: US2 — Depositar recursos (P2)

**Objetivo**: Aumentar saldo exatamente, rejeitar valores inválidos e preservar estado em falhas.
**Validação independente**: Criar novas contas e realizar somente depósitos, inclusive nas fronteiras.

### Testes antes da implementação

- [X] T019 [P] [US2] Escrever em `tests/Finance.Domain.Tests/Entities/ContaDepositoTests.cs` US2-AC01, US2-AC02, US2-AC04, US2-AC07, US2-AC08 e US2-AC09: depósito inicial, acumulação, soma 0,10 + 0,20, zeros finais, isolamento de homônimos e depósito de 1.000.000.000,00. Resultado: saldos exatos e titular preservado, sem teto comercial.
- [X] T020 [US2] Acrescentar em `tests/Finance.Domain.Tests/Entities/ContaDepositoTests.cs` US2-AC03 e US2-AC05, cobrindo zero, negativos, 0,001 e 10,005 em saldos zero e 100,00; exigir ArgumentOutOfRangeException, ParamName valor e estado preservado. Resultado: todas as combinações parametrizadas; cobre a parte depósito de N12.
- [X] T021 [P] [US2] Escrever em `tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs` US2-AC06 e N04, N05, N06: aceitar depósito inicial de M e rejeitar M + 1 e M + 0,01 com OverflowException, mantendo estado. Resultado: overflow nativo e excesso arredondado cobertos por entradas públicas.
- [X] T022 [US2] Acrescentar em `tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs` N01, N02, N10 e N11: mínimo 0,01, transporte 0,99 + 0,01, rejeição de 792281625142643375935439503,35 + 0,01 e aceitação da soma com 0,05, resultando em 792281625142643375935439503,40. Resultado: PrecisaoMonetariaException no resultado inexato e ausência de teto artificial M/100.

### Implementação

- [X] T023 [US2] Criar `src/Finance.Domain/Exceptions/PrecisaoMonetariaException.cs`, namespace Finance.Domain.Exceptions, derivando de ArithmeticException, com construtor sem parâmetros e mensagem em português conforme contrato. Resultado: tipo distinguível de OverflowException e de argumento inválido.
- [X] T024 [US2] Introduzir Depositar(decimal valor), retornando void, e validação privada em `src/Finance.Domain/Entities/Conta.cs`; respeitar "Valor estritamente positivo: zero, zero negativo e valores negativos são inválidos" e "Valor equivalente a centavos inteiros: 10,000 é válido; 10,005 é inválido". Validar F * 100 inteiro após separar a fração F, sem multiplicar o valor completo nem arredondar. Resultado: entradas inválidas rejeitadas antes de qualquer mutação.
- [X] T025 [US2] Implementar o cálculo local de depósito em `src/Finance.Domain/Entities/Conta.cs`: decompor saldo e valor em partes inteiras/fracionárias, somar frações e transportar a unidade; detectar overflow inteiro e I = M com F > 0. Resultado: excesso de magnitude lança OverflowException sem modificar Saldo.
- [X] T026 [US2] Completar em `src/Finance.Domain/Entities/Conta.cs` a recomposição local e comparação das partes inteira e fracionária com as esperadas; lançar PrecisaoMonetariaException na divergência e atribuir Saldo somente após sucesso. Resultado: cálculos exclusivamente decimal, sem perda silenciosa ou teto comercial.
- [X] T027 [US2] Executar os testes existentes em `tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj`, incluindo criação, depósitos e precisão de depósitos. Resultado: US2-AC01 a US2-AC09 e N01, N02, N04, N05, N06, N10, N11 e parte depósito de N12 aprovados, sem regressão de US1.

**Checkpoint**: Depósitos completos, sem necessidade de implementar Sacar para demonstrá-los.

## Fase 5: US3 — Sacar recursos disponíveis (P3)

**Objetivo**: Descontar valores válidos até o saldo, com exatidão e rejeições sem efeitos parciais.
**Validação independente**: Para cada teste, criar conta nova e preparar saldo usando Depositar;
não depender da ordem de execução ou dos objetos de outros testes.

### Testes antes da implementação

- [X] T028 [P] [US3] Escrever em `tests/Finance.Domain.Tests/Entities/ContaSaqueTests.cs` US3-AC01, US3-AC02, US3-AC06, US3-AC09 e US3-AC10: saque parcial, total, centavos, zeros finais e saque de 1.000.000.000,00. Resultado: saldos esperados e titular preservado; cobre N13.
- [X] T029 [US3] Acrescentar em `tests/Finance.Domain.Tests/Entities/ContaSaqueTests.cs` US3-AC05 e US3-AC08, combinando saldos zero/100,00 e valores zero, negativos, 0,001 e 10,005. Resultado: ArgumentOutOfRangeException com ParamName valor precede saldo insuficiente; estado preservado; cobre a parte saque de N12.
- [X] T030 [US3] Acrescentar em `tests/Finance.Domain.Tests/Entities/ContaSaqueTests.cs` US3-AC03, US3-AC04 e US3-AC07: saldo insuficiente, conta zerada e sequência com rejeição intermediária terminando em 85,50. Resultado: SaldoInsuficienteException específica e operações seguintes usando o saldo preservado.
- [X] T031 [P] [US3] Acrescentar em `tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs` N03, N07, N08 e N09: empréstimo 10,00 - 0,01 = 9,99, rejeição de M - 0,01 por PrecisaoMonetariaException, aceitação de M - 1 e saque total de M. Resultado: fronteiras de subtração cobertas sem calcular expectativas pelo algoritmo da entidade.

### Implementação

- [X] T032 [US3] Criar `src/Finance.Domain/Exceptions/SaldoInsuficienteException.cs`, namespace Finance.Domain.Exceptions, derivando de Exception, com construtor sem parâmetros e mensagem em português. Resultado: erro de disponibilidade distinguível dos erros de argumento e precisão.
- [X] T033 [US3] Introduzir Sacar(decimal valor), retornando void, em `src/Finance.Domain/Entities/Conta.cs`; reutilizar validação de valor e centavos antes de comparar com Saldo, lançando SaldoInsuficienteException somente para valor válido acima do disponível. Resultado: ordem de erros conforme contrato e sem mutação prematura.
- [X] T034 [US3] Implementar em `src/Finance.Domain/Entities/Conta.cs` a subtração por partes e empréstimo de uma unidade quando a fração for negativa; reutilizar a verificação de recomposição exata antes de atribuir Saldo. Resultado: saldo não negativo, saque total permitido e rejeição de perda de precisão sem alteração de estado.
- [X] T035 [US3] Executar a suíte de `tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj`. Resultado: US3-AC01 a US3-AC10 e N03, N07, N08, N09, N12 e N13 aprovados, mantendo US1 e US2 verdes.

**Checkpoint**: Todos os comportamentos da Conta implementados e testados isoladamente.

## Fase 6: Revisão e conclusão da solução

- [X] T036 Revisar `src/Finance.Domain/Entities/Conta.cs` e `src/Finance.Domain/Finance.Domain.csproj` contra `specs/001-conta-financeira/contracts/conta.md`: getters públicos/setters privados, BRL fixo, ausência de ID, igualdade por referência, domínio sem infraestrutura e helpers privados com cálculos decimal. Resultado: conformidade com FR-013, FR-015 e constituição, sem ampliar a API para testar.
- [X] T037 Executar restore, build Release e teste completo de `Finance.sln` conforme `specs/001-conta-financeira/quickstart.md`, com saída TRX em `TestResults/`. Resultado: testes descobertos, zero falhas e nenhum cenário obrigatório ignorado; validar cobertura dos 24 cenários e N01 a N13.
- [X] T038 Conferir novamente `Winnie.slnx` e procurar referências operacionais à solução antiga nos arquivos existentes de `.vscode/`, `.github/` e `README.md`; atualizar as referências encontradas para `Finance.sln`. Resultado: se houver projetos novos na solução antiga, migrá-los e validar a nova solução antes da remoção; não criar arquivos de configuração ausentes apenas para esta tarefa.
- [X] T039 Remover somente `Winnie.slnx`, após confirmar que seu conteúdo foi preservado ou está vazio e que `Finance.sln` foi validada. Resultado: uma única solução na raiz, com substituição registrada na mesma mudança de código, sem renomear XML para .sln.
- [X] T040 Conferir `Finance.sln` com dotnet sln list e revisar as referências ajustadas em T038. Resultado: os dois projetos permanecem incluídos e não há referência operacional quebrada; repetir build/test apenas se a migração tiver modificado projetos ou configurações que afetem sua execução.
- [X] T041 Registrar em `specs/001-conta-financeira/tasks.md` as evidências de conclusão e ajustar `specs/001-conta-financeira/quickstart.md` ao estado implementado, incluindo contagem de testes, comandos executados e caminho dos resultados. Resultado: tarefas marcadas apenas com evidência, eventuais impedimentos descritos e rastreabilidade completa.

## Dependências e ordem de execução

```text
T001 → T002 → (T003 || T004) → T005 → T006 → T007 → T008
  → T009 → T010
  → US1: T011 → T012 → T013 → T014 → T015 → T016 → T017 → T018
  → US2: [(T019 → T020) || (T021 → T022)] → T023 → T024 → T025 → T026 → T027
  → US3: [(T028 → T029 → T030) || T031] → T032 → T033 → T034 → T035
  → T036 → T037 → T038 → T039 → T040 → T041
```

- Configuração e fundação bloqueiam todas as histórias.
- US1 não depende de movimentações; US2 depende da criação válida; US3 usa depósitos
  para preparar saldos. Cada teste cria seus próprios objetos.
- O contrato mínimo para compilar os testes pode ser introduzido no início das tarefas
  de implementação; antes de completar as regras, executar os testes para observar a falha
  comportamental. Tipos de exceção devem existir antes dessa execução compilável.
- Conta.cs é compartilhado: implementação das histórias deve ser sequencial.
- ContaPrecisaoTests.cs é compartilhado entre US2 e US3: T031 só começa após T027.
- Não registrar a migração como concluída enquanto Winnie.slnx ainda for uma solução concorrente.

## Oportunidades e exemplos de execução paralela

- Configuração: T003 e T004 geram projetos diferentes e ambos usam --no-restore.
- US1: sem paralelismo de edição recomendado; testes e implementação usam os mesmos
  arquivos dentro de cada grupo e formam um incremento pequeno.
- US2: T019 pode ocorrer com T021; em seguida T020 e T022 continuam em seus respectivos
  arquivos. Concluir a escrita dos testes antes das regras T024 a T026.
- US3: T028 pode ocorrer com T031; T029 e T030 continuam no arquivo de saques enquanto
  o arquivo de precisão é preparado. Concluir os testes antes de T033 e T034.
- Os marcadores [P] representam possibilidades de organização, não uma obrigação
  de usar agentes paralelos ou de executar testes durante edições concorrentes.

## Rastreabilidade

| Requisito | Tarefas principais |
| --- | --- |
| FR-001 | T011, T012, T015, T016 |
| FR-002 | T011, T015 |
| FR-003 | T019, T025, T026 |
| FR-004 | T020, T024 |
| FR-005 | T028, T033, T034 |
| FR-006 | T029, T033 |
| FR-007 | T030, T032, T033 |
| FR-008 | T020, T021, T022, T029, T030, T031, T026, T034 |
| FR-009 | T028, T030, T034 |
| FR-010 | T013, T017 |
| FR-011 | T019, T020, T028, T029, T030, T036 |
| FR-012 | T021, T022, T023, T025, T026, T031, T034 |
| FR-013 | T036 |
| FR-014 | T019, T020, T024, T028, T029, T033 |
| FR-015 | T014, T015, T019, T036 |
| FR-016 | T019, T021, T022, T026, T028, T031, T034 |

| Grupo de cenários | Tarefas de teste |
| --- | --- |
| US1-AC01, US1-AC02, US1-AC03, US1-AC04, US1-AC05 | T011, T012, T013, T014 |
| US2-AC01, US2-AC02, US2-AC04, US2-AC07, US2-AC08, US2-AC09 | T019 |
| US2-AC03, US2-AC05 | T020 |
| US2-AC06 | T021 |
| US3-AC01, US3-AC02, US3-AC06, US3-AC09, US3-AC10 | T028 |
| US3-AC05, US3-AC08 | T029 |
| US3-AC03, US3-AC04, US3-AC07 | T030 |
| N01, N02, N10, N11 | T022 |
| N04, N05, N06 | T021 |
| N03, N07, N08, N09 | T031 |
| N12 | T020 e T029 |
| N13 | T028 |

## Estratégia de implementação

1. Entregar configuração, fundação e US1 como MVP de abertura de conta.
2. Acrescentar US2 mantendo os testes de US1 aprovados.
3. Acrescentar US3 mantendo a suíte anterior aprovada.
4. Revisar invariantes, precisão e encapsulamento, validar a solução e concluir sua migração.
5. Registrar evidências e atualizar a documentação junto ao resultado implementado.

**Resumo**: 41 tarefas: 8 de configuração, 2 de fundação, 8 de US1, 9 de US2,
8 de US3 e 6 de conclusão. Seis tarefas possuem [P], em três pares iniciais de trabalho.
Não há tarefa de deploy ou publicação neste escopo.

## Evidências de conclusão — 2026-09-30

- T001–T010: SDK 10.0.401 preservado; projetos net8.0/C# 12 criados, pacotes centralizados,
  dependência Tests → Domain e compilação inicial validada.
- T011–T018: 11 testes de criação aprovados após falhas comportamentais observadas.
- T019–T027: 25 casos de depósitos acrescentados; suíte com 36 aprovados.
- T028–T035: 24 casos de saques acrescentados; suíte com 60 aprovados.
- T036: API revisada contra o contrato; classe selada, setters privados, sem ID,
  helpers privados, cálculos decimal e domínio sem referências externas.
- T037: dotnet restore Finance.sln; dotnet build Finance.sln --configuration Release
  --no-restore; dotnet test Finance.sln --configuration Release --no-build
  --logger "trx;LogFileName=finance-final.trx" --results-directory TestResults.
  Resultado: zero avisos/erros de compilação, 60 aprovados, zero falhas e zero ignorados.
- Os quatro arquivos de teste cobrem os 24 cenários de aceite e N01–N13,
  identificados por Trait. Cobertura por comportamento; não foi medida cobertura de linhas.
- T038–T040: Winnie.slnx reconferida vazia e removida; nenhuma referência operacional
  encontrada nos caminhos existentes pesquisados. Finance.sln é a única solução na raiz,
  contendo Finance.Domain e Finance.Domain.Tests uma vez cada.
- T041: quickstart.md atualizado com comandos, contagens e evidências TRX locais
  em TestResults/; resultados gerados ignorados pelo Git.
- Sem impedimentos pendentes. Não houve commit, publicação ou implantação.