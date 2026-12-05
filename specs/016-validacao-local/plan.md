# Plano técnico: validação local e documentação atualizada

**Funcionalidade**: 016-validacao-local  
**Data**: 23/10/2026  
**Especificação**: [spec.md](spec.md)

## Resumo

A validação normal do Winnie passará a usar PostgreSQL temporário em Docker, o mesmo provedor adotado pelo assistente pessoal. A fixture de integração deixará de exigir o SQL Server histórico. Um script PowerShell prepara a variável de ambiente somente em memória, compila em `.local/` para não disputar DLLs com o F5 e executa a suíte atual. O laboratório de Conta e SQL Server continuará em perfil separado e opcional.

## Contexto técnico

**Linguagem/versão**: C# 12, SDK 10.0.401, destino `net8.0`; SDK e framework de destino são distintos.  
**Dependências principais**: ASP.NET Core, EF Core, Npgsql, xUnit, Docker Desktop e PostgreSQL 16 local.  
**Armazenamento**: PostgreSQL local no contêiner `winnie-postgres`; bancos de testes descartáveis `finance_tests_<guid>`. SQL Server permanece no laboratório histórico.  
**Testes**: xUnit; integração HTTP pela `WebApplicationFactory`; testes de domínio e núcleo móvel sem infraestrutura.  
**Plataformas**: Windows para scripts, API em .NET 8 e Android como consumidor da API.  
**Tipo de projeto**: API + bibliotecas + aplicativo Android.  
**Meta de desempenho**: validação local com saída objetiva; não há meta de produção nesta funcionalidade.  
**Restrições**: não registrar conexão, senha ou dados financeiros; nunca criar, consultar ou remover o banco pessoal; funcionar com artefatos padrão bloqueados pelo F5.  
**Escopo**: fixtures, perfis de teste, scripts locais e documentação de entrada. Não altera endpoints, esquema do banco pessoal nem interface Android.

## Verificação constitucional

| Princípio | Aplicação nesta funcionalidade | Situação |
|---|---|---|
| Domínio independente | Não acrescenta dependências ao `Finance.Domain`. | Conforme |
| Encapsulamento e invariantes | Não modifica objetos de domínio; os testes continuam exercitando rotas e contratos públicos. | Conforme |
| Valores decimais | Não altera regras monetárias; testes existentes continuam verificando persistência decimal. | Conforme |
| Simplicidade orientada ao aprendizado | Dois perfis explícitos evitam uma abstração nova e escondida para dois bancos. | Conforme |
| Testes xUnit por comportamento | A fixture PostgreSQL passa a cobrir os cenários reais do assistente em banco isolado. | Conforme |

Revisão após o desenho: sem divergências ou novas camadas de produção.

## Estrutura do projeto

```text
specs/016-validacao-local/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── perfis-validacao.md
└── tasks.md

src/
├── Finance.Api/
├── Finance.Domain/
├── Finance.Infrastructure/
├── Finance.Mobile.Core/
└── Finance.Android/
tests/
├── Finance.Api.Tests/Assistente/
├── Finance.Domain.Tests/
└── Finance.Mobile.Core.Tests/
tools/
├── postgres/
├── Testar-AssistenteLocal.ps1
└── Testar-LaboratorioSqlServer.ps1
```

**Decisão de estrutura**: os testes e scripts permanecem nas pastas existentes. A funcionalidade adiciona somente comandos de orquestração local e documentação, pois não há necessidade de novo projeto ou camada.

## Estratégia de implementação

1. Tornar `AssistenteFixture` uma fixture PostgreSQL temporária, preservando seus contratos atuais (`IAssistenteFixture`, relógio, caixa de email e pessoas sintéticas).
2. Ajustar testes que consultam tipos específicos de SQL Server para usar EF Core ou Npgsql, sem depender de tabelas de sistema SQL Server.
3. Garantir que as factories HTTP sempre informem `Assistente:Banco:Provedor=PostgreSql` quando testarem o modo Assistente.
4. Criar o script principal que lê `tools/postgres/postgres.local.env` apenas em memória, valida o serviço, define `FINANCE_TEST_POSTGRES`, usa diretório de artefatos isolado e executa os projetos/integrações do assistente.
5. Criar o roteiro opcional do laboratório que exige `FINANCE_TEST_SQLSERVER` e não é chamado pelo roteiro principal.
6. Atualizar README, roteiro de próximos passos e quickstart com capacidades atuais, limites locais e comandos corretos.

## Complexidade

Não há violações constitucionais a justificar.
