# Pesquisa técnica: Conta financeira

**Data**: 2026-09-30
**Entrada**: [spec.md](./spec.md), constituição 1.0.0 e inspeção do repositório.
**Resultado**: Decisões técnicas resolvidas; nenhuma pergunta de negócio pendente.

## 1. SDK, linguagem e framework

**Decisão**: Preservar `global.json` com SDK 10.0.401. Os dois projetos usarão
`net8.0`, C# 12, nullable e implicit usings habilitados.

**Justificativa**: SDK escolhe as ferramentas de construção; TargetFramework escolhe
as APIs e o runtime de destino. A inspeção encontrou SDK 10.0.401, runtime
Microsoft.NETCore.App 8.0.31 e reference pack 8.0.31, além de versões anteriores.

**Alternativas**: Migrar para net10.0 mudaria o objetivo solicitado; alterar o SDK para
8.0.401 seria desnecessário. Não haverá multitargeting nesta etapa.

Fonte: [Seleção de versões .NET](https://learn.microsoft.com/en-us/dotnet/core/versions/selection).

## 2. Uma única solução

**Decisão**: A implementação criará `Finance.sln`, adicionará os dois projetos,
validará sua compilação e removerá a antiga `Winnie.slnx` vazia no mesmo conjunto
de alterações. Os comandos e referências passarão a apontar para `Finance.sln`.

**Justificativa**: A inspeção confirmou que Winnie.slnx contém apenas Solution vazio.
`dotnet new sln --help` no SDK instalado confirmou `--format sln` e padrão slnx.
Não existe conteúdo de projetos a migrar. Antes da remoção, conferir novamente
que o arquivo continua vazio e que eventuais referências foram atualizadas.

**Alternativas**: Manter as duas soluções criaria ambiguidade; apenas renomear a
extensão não converteria o formato XML em formato de solução clássico.

## 3. Precisão monetária sem teto artificial

**Decisão**: Manter estado, parâmetros e todos os cálculos monetários em `decimal`.
Validar centavos pelo valor, não pela quantidade de zeros finais ou pela escala
armazenada. Usar decomposição em parte inteira e fracionária para verificar exatidão.

**Justificativa**: Decimal tem coeficiente de 96 bits e escala de 0 a 28. Sua aritmética
pode arredondar quando o resultado exato não cabe. Apenas `checked` ou a ausência de
OverflowException não prova exatidão. O maior valor positivo é
79228162514264337593543950335; nem todos os centavos próximos desse número são
representáveis. O menor valor monetário positivo aceito pelo negócio é 0,01.

Fontes: [Tipo decimal na especificação C#](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/types#838-the-decimal-type)
e [representação de Decimal](https://learn.microsoft.com/en-us/dotnet/api/system.decimal.getbits?view=net-8.0).

### Algoritmo escolhido — decisão de projeto

Esta decomposição foi deduzida das propriedades do tipo; não é um algoritmo copiado
da documentação. Todas as variáveis monetárias abaixo são decimal.

1. Para cada valor não negativo x, obter I = Truncate(x) e F = x - I.
2. Validar a entrada positiva e exigir F * 100 = Truncate(F * 100).
   A fração F é menor que 1; multiplicá-la por 100 é seguro. Não multiplicar o valor
   monetário completo por 100. Não rejeitar 10,000 apenas por sua escala.
3. No depósito, somar as frações e transferir a parte inteira dessa soma para
   a soma das partes inteiras. O resultado esperado tem I inteiro e 0 <= F < 1.
4. No saque, validar antes se há saldo; subtrair as partes inteiras e fracionárias.
   Se a fração for negativa, retirar 1 da parte inteira e acrescentar 1 à fração.
5. Overflow na soma inteira ou no transporte representa limite de magnitude.
   Também rejeitar explicitamente I = decimal.MaxValue com F > 0, mesmo que
   a soma nativa pudesse arredondar para decimal.MaxValue.
6. Recompor um candidato local I + F. Separar novamente sua parte inteira e fração.
   Exigir igualdade de AMBAS com as partes esperadas. Divergência dentro do intervalo
   é perda de precisão; rejeitar. Não confiar em inverter a operação arredondada.
7. Somente depois de todas as verificações atribuir o candidato a Saldo.

Inteiros representáveis são exatos. As frações intermediárias são pequenas e têm
no máximo duas casas após a validação. O teste das duas partes detecta arredondamento
na recomposição. O algoritmo não limita o saldo a decimal.MaxValue / 100.

**Alternativas rejeitadas**: double perde a garantia decimal; BigInteger para os
cálculos monetários contraria a constituição IV; multiplicar todo o saldo por 100
reduz a faixa útil; impor duas casas na representação elimina valores válidos com
zeros finais; um teto comercial arbitrário contradiz FR-016.

**Experimento isolado**: Chamadas Decimal.Add e Decimal.Subtract com decimal.MaxValue
e 0,01 retornaram decimal.MaxValue nos dois casos no PowerShell local. Isso confirma
o risco; não substitui os testes futuros no runtime net8.0. Nenhum código de aplicação
foi produzido para o experimento.

## 4. Erros explícitos

**Decisão**: Exceções padrão para argumentos inválidos e overflow; exceções nomeadas
SaldoInsuficienteException e PrecisaoMonetariaException para as demais falhas.
Contrato completo em [contracts/conta.md](./contracts/conta.md).

**Justificativa**: Cada motivo é observável, e a validação anterior à mutação garante
preservação de estado. O .NET não fornece uma DomainException padrão.

**Alternativas**: Retorno booleano perde a distinção entre motivos; uma hierarquia
adicional de DomainException não é necessária. Não capturar exceções para ocultar falhas.

Fonte: [Boas práticas de exceções .NET](https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions).

## 5. Testes e pacotes

**Decisão**: xUnit v2 com VSTest, seguindo o template instalado `dotnet new xunit`.
Baseline explícita: xunit 2.9.3, xunit.runner.visualstudio 3.1.1 e
Microsoft.NET.Test.Sdk 17.13.0. Fixar essas versões em Directory.Packages.props.
São versões de referência documentadas, não uma afirmação de serem as mais recentes.

**Justificativa**: Essa combinação é exemplificada oficialmente para net8.0 e permite
Fact, Theory e dotnet test. As versões devem ser restauradas e verificadas na implementação;
nenhum pacote foi restaurado nesta fase. O framework v2 está em manutenção; uma adoção
futura de v3 pode ser tratada separadamente. Não há recurso de v3 exigido pelo escopo.

**Alternativas**: v3 é a linha com novas funcionalidades, mas requer configuração diferente
do template local; mocks e bibliotecas adicionais de asserção são desnecessários.

Fontes: [Guia xUnit v2](https://xunit.net/docs/getting-started/v2/getting-started)
e [gerenciamento central de pacotes](https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management).
