# Plano de implementação: Conta financeira

**Funcionalidade**: `001-conta-financeira` | **Data**: 2026-09-30
**Branch Git observada**: `master`; este planejamento não criou nem trocou branch.
**Spec**: [spec.md](./spec.md)
**Entrada**: `specs/001-conta-financeira/spec.md`, com cinco esclarecimentos concluídos.

## Resumo

Implementar a biblioteca Finance.Domain e testes Finance.Domain.Tests com a entidade
Conta, titular obrigatório e saldo inicial zero. Depósitos e saques preservam as
invariantes, aceitam somente centavos inteiros em BRL e não impõem teto comercial.
A API usa decimal, getters públicos, setters privados e métodos síncronos.
Toda falha preserva o estado anterior.

Este plano contém decisões e contratos, sem implementação. A pesquisa está em
[research.md](./research.md); o modelo em [data-model.md](./data-model.md);
a API pública em [contracts/conta.md](./contracts/conta.md).

## Contexto técnico

| Aspecto | Decisão |
| --- | --- |
| SDK de desenvolvimento | 10.0.401, preservando global.json |
| Framework de destino | net8.0 nos dois projetos |
| Linguagem | C# 12, LangVersion 12.0 explícito |
| Configuração | Nullable e ImplicitUsings habilitados; respeitar .editorconfig |
| Dependências do domínio | Somente biblioteca padrão do .NET |
| Testes | xUnit 2.9.3, runner Visual Studio 3.1.1, Microsoft.NET.Test.Sdk 17.13.0 |
| Pacotes | Versões centralizadas em Directory.Packages.props; sem Version nos PackageReference |
| Plataforma | Windows local; biblioteca compatível com runtimes .NET 8 suportados |
| Persistência | Não aplicável; estado em memória |
| Tipo de projeto | Biblioteca de classes e testes unitários |
| Desempenho | Operações locais com quantidade limitada de cálculos; sem I/O ou SLA adicional |
| Escopo | Uma entidade, três histórias, 16 requisitos e 24 cenários da spec |
| Concorrência | Operações sequenciais; nenhuma garantia de thread safety |

SDK, runtime e reference pack foram inspecionados. Há SDK 10.0.401 e runtime/reference
pack 8.0.31 instalados. Isso não equivale a restore/build dos projetos futuros.
A escolha net8.0 mantém o objetivo educacional original; não haverá migração automática
para net10.0 nem alteração de global.json.

## Verificação da constituição

**Constituição de referência**: `.specify/memory/constitution.md`, versão 1.0.0.
Gates avaliados antes da pesquisa e reavaliados após este desenho.

| Princípio | Antes | Após desenho e evidência |
| --- | --- | --- |
| I. Domínio independente | Conforme | Domain sem referências externas; testes referenciam Domain |
| II. Encapsulamento | Conforme | Construtor obrigatório, setters privados e somente dois métodos de movimentação |
| III. Invariantes | Conforme | Validar e calcular localmente antes de atribuir Saldo; falhas têm contrato |
| IV. Decimal | Exatidão exigia pesquisa | Resolvido com decomposição decimal e verificação da recomposição |
| V. Simplicidade | Conforme | Dois projetos; sem repositório, serviço, interface artificial ou pacote de domínio |
| VI. Testes por comportamento | Conforme | 24 cenários rastreados e fronteiras numéricas verificadas pela API pública |

**Resultado**: Todos os gates de desenho atendidos; a conformidade do código dependerá
da revisão e dos testes na implementação. Nenhuma exceção à constituição é necessária.

## Estrutura do projeto

### Documentação desta funcionalidade

- `specs/001-conta-financeira/spec.md`: requisitos existentes.
- `specs/001-conta-financeira/plan.md`: este plano.
- `specs/001-conta-financeira/research.md`: decisões, alternativas e fontes.
- `specs/001-conta-financeira/data-model.md`: estado e transições.
- `specs/001-conta-financeira/contracts/conta.md`: contrato público da biblioteca.
- `specs/001-conta-financeira/quickstart.md`: preparação e validação futuras.
- `specs/001-conta-financeira/checklists/requirements.md`: checklist existente.
- `tasks.md` será produzido somente por `$speckit-tasks`.

### Código planejado a partir da raiz

- `Finance.sln`: única solução após a migração.
- `global.json`: SDK existente preservado.
- `Directory.Packages.props`: versões dos três pacotes de testes.
- `src/Finance.Domain/Finance.Domain.csproj`
- `src/Finance.Domain/Entities/Conta.cs`
- `src/Finance.Domain/Exceptions/SaldoInsuficienteException.cs`
- `src/Finance.Domain/Exceptions/PrecisaoMonetariaException.cs`
- `tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj`
- `tests/Finance.Domain.Tests/Entities/ContaCriacaoTests.cs`
- `tests/Finance.Domain.Tests/Entities/ContaDepositoTests.cs`
- `tests/Finance.Domain.Tests/Entities/ContaSaqueTests.cs`
- `tests/Finance.Domain.Tests/Entities/ContaPrecisaoTests.cs`

**Decisão de estrutura**: Domain é independente; Tests possui ProjectReference para Domain.
Helpers de cálculo permanecem privados em Conta, evitando uma abstração pública
sem necessidade atual. Não criar identificador, objeto Pessoa ou campo Moeda configurável.

## Organização da solução

Na implementação, criar Finance.sln no formato clássico com
`dotnet new sln -n Finance --format sln`, usando o SDK existente.
Após adicionar os projetos e validar a nova solução, remover Winnie.slnx, confirmada
vazia na inspeção. Antes dessa remoção, verificar novamente seu conteúdo e referências
em configurações locais. Se novos projetos tiverem sido adicionados, migrá-los primeiro.

A criação de Finance.sln e a remoção de Winnie.slnx devem integrar a mesma mudança
versionada. Haverá uma única solução final; não renomear XML para .sln.
Nenhuma solução foi criada ou removida durante este planejamento.

## Decisões da entidade e dos erros

Conta será uma classe pública selada no namespace Finance.Domain.Entities.
Titular será string e Saldo será decimal, ambos com leitura pública e setter privado.
Construtor Conta(string titular): rejeitar nulo e texto em branco, aplicar Trim,
preservar conteúdo interno e estabelecer saldo zero.
Métodos públicos: Depositar(decimal valor) e Sacar(decimal valor), ambos void.

| Falha | Exceção |
| --- | --- |
| Titular nulo | ArgumentNullException, ParamName titular |
| Titular vazio ou somente espaços | ArgumentException, ParamName titular |
| Valor não positivo ou fração de centavo | ArgumentOutOfRangeException, ParamName valor |
| Saque válido maior que o saldo | SaldoInsuficienteException : Exception |
| Resultado acima de decimal.MaxValue | OverflowException |
| Resultado dentro do intervalo, mas não exatamente representável | PrecisaoMonetariaException : ArithmeticException |

As duas exceções próprias pertencem a Finance.Domain.Exceptions. Não criar uma base
DomainException adicional. Mensagens descrevem a causa em português; testes não dependem
do texto literal de mensagens padrão do runtime.

## Precisão e preservação do estado

Faixa de saldo: zero até decimal.MaxValue = 79228162514264337593543950335,
restrita aos valores representáveis equivalentes a centavos inteiros. Não confundir
esse máximo com garantia de representar todos os centavos no intervalo.

Aplicar o algoritmo decimal descrito em research.md: validar parte fracionária,
calcular partes inteira e fracionária com transporte/empréstimo, verificar magnitude,
recompor localmente e comparar as duas partes com o resultado esperado.
Saldo só recebe atribuição após todas as verificações. Não usar double, BigInteger,
arredondamento corretivo, divisão do limite por 100 ou inversão do cálculo como prova.

Ordem de rejeição: valor inválido; saldo insuficiente no saque; magnitude excedida;
perda de precisão. Um valor com fração de centavo continua inválido mesmo sem saldo.

## Estratégia de validação

Testes independentes, Arrange–Act–Assert, Fact e Theory. Usar TheoryData/MemberData
com valores decimal para os casos monetários; não passar por double em InlineData.
Preparar saldos apenas por Depositar. Verificar tipo de exceção, ParamName quando
aplicável e preservação de saldo e titular em toda rejeição.

| Arquivo de testes | Cobertura mínima |
| --- | --- |
| ContaCriacaoTests.cs | US1-AC01 a US1-AC05; FR-001, FR-002, FR-010, FR-015 |
| ContaDepositoTests.cs | US2-AC01 a US2-AC09; FR-003, FR-004, FR-008, FR-012 a FR-016 |
| ContaSaqueTests.cs | US3-AC01 a US3-AC10; FR-005 a FR-009, FR-011, FR-014, FR-016 |
| ContaPrecisaoTests.cs | Fronteiras de overflow e perda de precisão de FR-012; precisão sem teto artificial |

BRL é semântica fixa do contrato, não uma propriedade configurável. FR-013 é verificado
pela revisão contratual. Setters privados e ausência de métodos extras são conferidos
pela revisão da API pública; não usar reflexão para forçar estados inválidos.

Escrever os testes por comportamento antes da respectiva implementação, observar a
falha esperada e então implementar/refatorar. Não criar testes que apenas espelhem
helpers privados. Os 24 cenários não impõem um número fixo de métodos de teste:
Theories podem expandir combinações e os casos numéricos acrescentam verificações.

A validação final deve passar restore, build Release e dotnet test pela Finance.sln,
com descoberta de testes, nenhum teste falhando e nenhum cenário requerido ignorado.
Comandos e fronteiras estão em quickstart.md e contracts/conta.md.

## Controle de complexidade

Não há violações constitucionais a justificar. A decomposição numérica é necessária
para FR-012 e FR-016: a operação decimal nativa isolada não assegura exatidão.
A complexidade fica privada à entidade e demonstrada por testes de comportamento.
