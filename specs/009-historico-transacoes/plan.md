# Plano de implementação: Histórico financeiro filtrável

**Branch**: `009-historico-transacoes` | **Data**: 2026-10-14 | **Spec**: [spec.md](spec.md)

## Resumo

Criar uma consulta paginada e somente leitura das movimentações Open Finance já importadas da pessoa autenticada, consolidando contas e cartões. A API aceitará período, instituição, produto, sentido, estado de revisão, categoria e texto de busca; retornará metadados de paginação e origem. O Android ganhará uma tela de histórico a partir do dashboard, com filtros básicos, indicação do recorte e botões para avançar e voltar de página.

Não haverá nova importação, mudança de categoria/revisão nem alteração de entidades de domínio. A funcionalidade consulta os registros atuais preservando o filtro de propriedade já aplicado ao grupo Open Finance.

## Contexto técnico

**Linguagem/versão**: C# 12 nos projetos `net8.0`; C# do SDK 10.0.401 para o aplicativo Android `net10.0-android`.

**Dependências principais**: ASP.NET Core Minimal API, Entity Framework Core já presentes na solução, `System.Text.Json` no cliente Android e controles Android nativos existentes.

**Armazenamento**: SQL Server, pelas entidades existentes `TransacaoOpenFinance`, `ContaOpenFinance` e `ConexaoOpenFinance`; não requer migração de esquema.

**Testes**: xUnit em `tests/Finance.Api.Tests`; testes de apresentação somente se a lógica reutilizável for extraída para `Finance.Mobile.Core.Tests`; validação manual no Android conectado.

**Plataformas-alvo**: API `net8.0` e Android API 26 ou superior, com acesso autenticado à API pessoal local/remota.

**Tipo de projeto**: Aplicativo móvel nativo que consome uma API web autenticada.

**Objetivo de desempenho**: A primeira página de 25 itens deve ficar disponível para uma base pessoal de pelo menos 436 movimentações em até 5 segundos em condições normais; a consulta nunca traz a coleção inteira para o celular.

**Restrições**: Consulta somente leitura; isolamento por pessoa obrigatório; valores monetários permanecem `decimal`; dados incompletos não podem ser apresentados como saldo oficial; sem dependências novas.

**Escopo**: Um endpoint consolidado, uma consulta somente leitura de opções de filtro, contrato documentado, tela Android acessível pelo dashboard, paginação de 25 itens, filtros e testes de contrato/isolamento. Edição de categorias e revisões, análise de gastos e mudanças no provedor ficam fora do escopo.

## Verificação constitucional

| Princípio | Aplicação nesta funcionalidade | Situação |
|---|---|---|
| Domínio independente de infraestrutura | Nenhuma regra nova é inserida no projeto de domínio; a consulta é composição de dados persistidos na API. | Conforme |
| Encapsulamento | Não haverá setters públicos ou mutação de `TransacaoOpenFinance`; a consulta projeta dados para leitura. | Conforme |
| Invariantes protegidas | Filtros inválidos são rejeitados antes da consulta; os dados existentes não são alterados. | Conforme |
| Valores monetários decimais | `Valor` continua `decimal`, acompanhado da moeda; filtros de sentido usam comparação decimal e não arredondam. | Conforme |
| Simplicidade orientada ao aprendizado | Reutiliza entidades, autenticação, filtro de propriedade e cliente já existentes; não adiciona biblioteca ou camada genérica. | Conforme |
| Testes xUnit por comportamento | Cobrirá paginação, filtros, erros de entrada, isolamento e ausência de escrita pelo contrato HTTP. | Conforme |

**Reavaliação após o desenho**: Conforme. O desenho usa os projetos existentes e não introduz abstrações ou dependências extras.

## Estrutura do projeto

### Documentação desta funcionalidade

```text
specs/009-historico-transacoes/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── historico-transacoes.md
└── tasks.md
```

### Código-fonte

```text
src/
├── Finance.Api/Assistente/PluggyEndpoints.cs
├── Finance.Domain/Assistente/TransacaoOpenFinance.cs
├── Finance.Infrastructure/Assistente/AssistenteDbContext.cs
├── Finance.Mobile.Core/Api/ClienteAssistente.cs
└── Finance.Android/Telas/
    ├── DashboardActivity.cs
    └── HistoricoActivity.cs

tests/Finance.Api.Tests/HistoricoTransacoesTests.cs
```

**Decisão de estrutura**: A funcionalidade é transversal, mas pequena. O endpoint fica junto aos demais endpoints Open Finance e a nova Activity concentra a interface nativa. Não será criada uma camada ou projeto adicional.

## Estratégia de implementação

1. Acrescentar um endpoint consolidado e uma consulta de opções de filtro, ambos partindo da pessoa autenticada e juntando movimentação, produto e instituição já armazenados.
2. Validar filtros antes de executar a consulta e limitar as opções de instituição/produto ao conjunto pertencente à pessoa.
3. Aplicar ordenação estável por data e identificador, contar o recorte filtrado e buscar somente os 25 itens da página solicitada.
4. Expor metadados de resultado, página, filtros aplicados e dados de origem necessários ao Android, sem identificadores secretos ou números completos de conta.
5. Criar a Activity de histórico com estado de filtros e página; cada alteração de filtro reinicia na primeira página; avançar/voltar preserva o mesmo recorte.
6. Ligar o item de navegação do dashboard à Activity e apresentar estados de carregamento, vazio, filtro inválido e indisponibilidade.
7. Provar o contrato com xUnit e validar manualmente em um aparelho com dados já importados.

## Complexidade

Nenhuma exceção constitucional ou complexidade adicional precisa ser justificada.
