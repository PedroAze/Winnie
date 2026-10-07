# Pesquisa e decisões: Contas pela API

**Data**: 2026-10-01. Pesquisa concluída; sem decisões impeditivas pendentes.

## 1. Plataforma e dependências

**Decisão**: ASP.NET Core 8 Minimal APIs, C# 12, net8.0; manter SDK 10.0.401 e
Finance.sln. API usa Microsoft.NET.Sdk.Web e referência ao domínio.
**Motivo**: Quatro rotas não exigem controllers ou frameworks adicionais. O SDK
existente não obriga migrar o destino da aplicação.
**Alternativas**: Controllers são válidos, mas acrescentam convenções sem necessidade
atual; net10.0 alteraria o objetivo estabelecido.
**Fonte**: [global.json e distinção SDK/framework](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json).

## 2. Página visual

**Decisão**: Página própria pequena em wwwroot, UseDefaultFiles antes de UseStaticFiles.
**Motivo**: Formulários e botões atendem diretamente ao estudante sem ferramenta externa.
**Alternativas**: Swagger UI permitiria enviar pedidos, mas requer dependência adicional;
SPA completa e aplicativo Android antecipariam escopo.
**Fonte**: [Arquivos estáticos no ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/static-files?view=aspnetcore-8.0).
A escolha da página própria é uma decisão deste projeto, não recomendação obrigatória
da documentação. Não usar MapStaticAssets de versões posteriores.

## 3. Dinheiro textual e parse exato

**Decisão**: JSON usa strings para valor e saldo. No servidor, validar gramática,
converter para decimal e comparar texto normalizado com a representação exata obtida.
**Motivo**: Navegadores podem perder dígitos em números grandes; decimal.TryParse
também pode arredondar entradas com dígitos demais. O contrato não pode aceitar um valor
diferente daquele enviado. Textos preservam dígitos para o futuro cliente Android também.
**Alternativas**: Número JSON com DTO decimal padrão não prova exatidão de entrada;
centavos inteiros restringiriam representação ou exigiriam transformação adicional.
Não usar BigInteger para dinheiro nem float/double intermediários.
**Fonte**: [Comportamento de Decimal.TryParse](https://learn.microsoft.com/en-us/dotnet/api/system.decimal.tryparse?view=net-8.0).
A escolha de strings e comparação canônica decorre dos requisitos do projeto.
Testar zeros finais, zero negativo, limite máximo, frações pequenas e entradas
arredondáveis. Somente o domínio decide positividade e centavos depois do parse exato.

## 4. JSON estrito e erros

**Decisão**: Ler JSON explicitamente com JsonDocument em um leitor compartilhado,
rejeitando propriedades extras/duplicadas, tipos errados e conteúdo inválido.
Retornar Problem Details com codigo estável e mensagens em português.
**Motivo**: Evitar defaults que confundam ausência com zero e manter precedência de erros.
**Alternativas**: Binding automático com DTO simplifica casos comuns, mas precisaria
customizações para duplicados, precisão e ordem; permissividade contrariaria EC-03.
**Fontes**: [Binding de Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding?view=aspnetcore-8.0),
[Erros de API](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-8.0).
AddProblemDetails não define sozinho todos os códigos de negócio.
Os status específicos são decisões do contrato deste projeto.

## 5. Identidade, memória e atomicidade

**Decisão**: Guid externo em serviço singleton com Dictionary privado e lock global.
Ler e movimentar sob o mesmo lock, retornando snapshot.
**Motivo**: Atende múltiplas requisições e protege a classe existente sem introduzir
infraestrutura no domínio. Simplicidade prevalece sobre vazão no estudo local.
**Alternativas**: ConcurrentDictionary sozinho não protege operações compostas na Conta;
lock por conta aumenta complexidade desnecessária; banco e repositório genérico são prematuros.
Sem garantia distribuída, persistência ou execução única em retentativas.

## 6. Testes

**Decisão**: Novo Finance.Api.Tests com WebApplicationFactory<Program> e xUnit.
Microsoft.AspNetCore.Mvc.Testing 8.0.31 será registrado centralmente, sem referência
direta adicional a TestHost. Manter versões existentes de xUnit/runner/Test SDK.
**Motivo**: Testar pipeline HTTP real da aplicação em host de testes, sem iniciar
servidor externo ou acessar detalhes privados da Conta.
**Alternativas**: Chamar handlers diretamente não cobre JSON, status e serialização.
**Fontes**: [Testes de integração](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-8.0),
[Pacote 8.0.31](https://www.nuget.org/packages/Microsoft.AspNetCore.Mvc.Testing/8.0.31).
Jornada de JavaScript exige navegador; testes HTTP de HTML não a substituem.

## Conclusão da pesquisa

Decisões refletem os requisitos e a constituição. Fontes verificam capacidades;
nenhum restore, execução da nova API ou teste de implementação foi realizado nesta etapa.
