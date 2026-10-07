# Plano de implementação: Contas pela API

**Branch Git**: master (sem criação de branch nesta etapa).
**Funcionalidade**: 002-contas-api | **Data**: 2026-10-01 | **Spec**: [spec.md](./spec.md)
**Entrada**: specs/002-contas-api/spec.md.
**Status**: Implementação concluída e validada em 2026-10-01; evidências em quickstart.md.

## Resumo

Adicionar Finance.Api à Finance.sln, expondo quatro operações HTTP e uma página de
experimentação na mesma origem. A API reutiliza Finance.Domain e mantém contas em memória
durante uma execução. Identificadores pertencem à integração. Dinheiro trafega como texto
decimal exato; cálculos continuam exclusivamente decimal no domínio.
Banco e Android serão funcionalidades posteriores.

## Contexto técnico

- Linguagem: C# 12; TargetFramework net8.0; nullable e implicit usings habilitados.
- SDK: preservar global.json em 10.0.401. SDK de compilação não é framework de destino.
- Plataforma: desenvolvimento Windows local; Kestrel vinculado a localhost:5080.
  Runtime Microsoft.AspNetCore.App 8.0.31 observado no ambiente.
- Tipo: serviço ASP.NET Core 8 com Minimal APIs, System.Text.Json e arquivos estáticos.
- Dependências: Finance.Api referencia Finance.Domain; sem pacotes externos de produção.
- Armazenamento: serviço singleton ContasEmMemoria, dicionário privado de Guid → Conta,
  lock privado para criação, consulta e movimentação; sem coleção estática global.
- Testes: Finance.Api.Tests em net8.0, xUnit 2.9.3, runner 3.1.1, Test SDK 17.13.0
  já centralizados. Adicionar Microsoft.AspNetCore.Mvc.Testing 8.0.31 em
  Directory.Packages.props; PackageReference sem Version.
- Página: HTML/CSS/JavaScript nativos, sem npm, CDN ou framework adicional.
- Escala: uma execução local, quatro operações e uma página; sem SLO de latência ou
  carga definido na spec. Serialização global é suficiente para este escopo educacional.
- Restrições: preservar exatidão, estado e regras existentes; sem autenticação,
  persistência, acesso distribuído ou retentativa automática.

## Verificação da constituição

| Princípio | Antes da pesquisa | Após o desenho |
| --- | --- | --- |
| I — Domínio independente | API dependerá do domínio | Domain mantém referências atuais; HTTP, identidade e memória ficam na API |
| II — Encapsulamento | Usar métodos públicos da Conta | Dicionário privado, sem retorno da entidade mutável; DTOs imutáveis de resposta |
| III — Invariantes | Reutilizar construtor, Depositar e Sacar | Validação externa não substitui domínio; operação e snapshot no mesmo lock |
| IV — Decimal | Não converter dinheiro para double | Texto no transporte, parse exato e decimal no domínio; testes de fronteira na integração |
| V — Simplicidade | Dois projetos novos justificados | API executável e testes de integração; nenhuma camada ou interface de repositório antecipada |
| VI — Testes por comportamento | Manter suite do domínio | xUnit/HTTP para cenários, estado após falhas e concorrência; jornada visual verificada no navegador |

Resultado das duas avaliações: conforme, sem exceções constitucionais.
Sem esclarecimentos impeditivos; premissas A-001–A-006 da spec continuam explícitas.

## Estrutura do projeto

### Documentação desta funcionalidade

- spec.md e checklists/requirements.md: requisitos e revisão existentes.
- plan.md: este plano.
- research.md: decisões e fontes.
- data-model.md: estado, entrada e invariantes.
- contracts/http.md: contrato HTTP normativo.
- contracts/interface.md: contrato da página.
- quickstart.md: execução futura e validação.
- tasks.md: gerado por speckit-tasks, com 51 tarefas concluídas e evidências de execução.

### Código planejado

```text
Finance.sln
src/
  Finance.Domain/                         # existente, preservado
  Finance.Api/
    Finance.Api.csproj
    Program.cs                           # composição, pipeline e entrada pública para testes
    Endpoints/ContasEndpoints.cs
    Contracts/ContaResponse.cs
    Services/ContasEmMemoria.cs
    Serialization/LeitorRequisicao.cs
    Serialization/ValorMonetarioTexto.cs
    Errors/ProblemasHttp.cs
    Properties/launchSettings.json
    wwwroot/index.html
    wwwroot/app.js
    wwwroot/styles.css
tests/
  Finance.Domain.Tests/                   # regressão existente
  Finance.Api.Tests/
    Finance.Api.Tests.csproj
    ApiCenario.cs                        # host isolado e asserções HTTP compartilhadas
    ContaCriacaoHttpTests.cs
    ContaConsultaHttpTests.cs
    ContaMovimentacaoHttpTests.cs
    ContratoEntradaTests.cs
    PrecisaoHttpTests.cs
    ConcorrenciaHttpTests.cs
    IsolamentoHostTests.cs
    PaginaTests.cs
```

Decisão: separar funções em arquivos dentro da API, sem criar projetos Application ou
Infrastructure agora. Duas novas entradas na solução existente; nenhuma nova solução.

## Fase 0 — Decisões de pesquisa

Consolidadas em [research.md](./research.md). Escolhas: Minimal APIs, leitura estrita
explícita de JSON, dinheiro textual com verificação de exatidão, armazenamento singleton
com exclusão mútua, página própria pequena e testes HTTP com WebApplicationFactory.

## Fase 1 — Desenho e contratos

1. Criar conta válida antes de registrá-la; gerar Guid e usar inserção que não sobrescreva
   outra conta. Em colisão de identificador, gerar outro. Titular nunca é chave.
2. Ler corpos com JsonDocument, exigir objeto com nomes exatos e campos permitidos;
   detectar repetição de propriedades. Ausência, nulo, tipo errado e extras são erros
   contratuais. Não usar binding que transforme valor ausente em zero.
3. Conferir formato do ID sem route constraint guid, para distinguir 400 de 404.
4. Localizar a conta; interpretar texto monetário exatamente; invocar métodos do domínio.
   Positividade e centavos continuam responsabilidade final da Conta.
5. Abranger busca, operação e cópia de resposta pelo mesmo lock. Consultas também usam
   o lock. Nenhum await dentro dele; ler corpo antes. Serializar DTO fora do lock.
6. Normalizar exceções conhecidas no ponto que conhece sua origem; não tratar qualquer
   ArgumentException interna como erro do usuário. Tratador global devolve erro 500
   genérico e registra diagnóstico no servidor, inclusive em Development.
7. Montar UseDefaultFiles antes de UseStaticFiles e mapear as quatro rotas;
   não usar fallback de SPA que devolva HTML para uma rota de API inexistente.
8. Página envia fetch à mesma origem, mantém apenas ID e respostas para visualização,
   não calcula saldo. Escapar por textContent; nenhuma inserção de resposta com innerHTML.
9. Perfil Finance.Api em launchSettings usa localhost:5080 e launchBrowser=true.
   Página não requer terminal após iniciar pela IDE.

### Precisão na fronteira

Formato monetário e rejeições em [contracts/http.md](./contracts/http.md).
Normalizar texto removendo zeros à esquerda da parte inteira, zeros finais fracionários
e sinal de zero, sem operações de ponto flutuante. Após decimal.TryParse com cultura
invariante e somente sinal inicial/ponto decimal, formatar o resultado sem expoente
com até 28 casas (sem remover casas significativas) e comparar as representações
normalizadas. Falha no parse ou divergência → valor_invalido, nunca aceitar arredondamento.
O formatter de saída usa exatamente duas casas, seguro porque o domínio garante centavos.
Não impor limite artificial decimal.MaxValue/100.

### Estratégia de testes e rastreabilidade

| Cobertura | Verificação planejada |
| --- | --- |
| US1-AC01–07; FR-001–004,009 | Criação, Location, consulta separada, nomes iguais, 400/404 e novo host vazio |
| US2-AC01–06; FR-005–008 | Depósitos pelo HTTP; consulta após cada rejeição; isolamento de homônimos |
| US3-AC01–07; FR-005–008 | Saques parciais/totais, falhas e jornada 85,50 |
| US4-AC01–04; FR-010,011,014 | GET da página/arquivos e jornada real em navegador; ver interface.md |
| EC-01,03; FR-015 | JSON vazio/malformado, root incorreto, campos nulos, extras e duplicados |
| EC-02; FR-012 | N01–N13 pelo HTTP, textos grandes e valores que TryParse arredondaria |
| EC-04; FR-013 | Requisições liberadas juntas, Task.WhenAll; dois saques e dois depósitos |
| EC-05; FR-016 | Repetição produz duas operações |
| EC-06; FR-015 | Falha inesperada injetada só no host de testes, sem endpoint de produção; resposta sem detalhes internos |

Cada teste usa WebApplicationFactory/host próprio ou isolamento equivalente demonstrado,
sem dependência de ordem nem acesso aos campos privados do domínio.
Testes HTTP inspecionam saldo como string; expectativas são literais.
Manter os 60 testes atuais; contagem futura será registrada apenas após execução.
A validação da página inclui usar o navegador; GET do HTML não prova execução de JavaScript.

## Acompanhamento de complexidade

Sem violações a justificar. O lock global é uma limitação deliberada para uma execução
local. Banco futuro exigirá outro mecanismo de atomicidade; a troca será planejada
com migração e testes próprios. Contrato estável ajuda clientes futuros, sem antecipar Android.
