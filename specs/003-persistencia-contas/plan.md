# Plano de implementação: Persistência das contas

**Funcionalidade**: 003-persistencia-contas | **Data**: 2026-10-01 | **Spec**: [spec.md](spec.md)
**Branch Git verificada**: master. O identificador retornado pelo Spec-Kit não representa uma branch criada.
**Status**: Implementado e validado; evidências em [validation.md](validation.md).

## Resumo

Substituir ContasEmMemoria por persistência em SQL Server com EF Core, preservando as quatro rotas, as regras da Conta e a representação monetária HTTP. Aproveitar a instância local instalada. Confirmar respostas de sucesso somente depois de SaveChangesAsync; proteger atualizações compartilhadas com rowversion.

## Contexto técnico

- Linguagem: C# 12, nullable e implicit usings existentes.
- SDK: global.json continua em 10.0.401. Framework de todos os projetos: net8.0. SDK usado para compilar não determina o framework do aplicativo.
- Pacotes novos: Microsoft.EntityFrameworkCore.SqlServer e Microsoft.EntityFrameworkCore.Design 8.0.31; Design com PrivateAssets=all no projeto de inicialização Finance.Api. Versões em Directory.Packages.props; ferramenta local dotnet-ef 8.0.31 em .config/dotnet-tools.json. Versões confirmadas nos índices oficiais NuGet.
- Armazenamento: SQL Server Express 17.0.1000.7, instância .\SQLEXPRESS; autenticação Windows testada, serviço ativo. Permissões sysadmin e CREATE ANY DATABASE verificadas; nenhuma base Finance encontrada na consulta. Nenhum banco criado neste planejamento.
- Plataforma inicial: Windows local; sem Docker ou instalação de outro servidor.
- Testes: xUnit existente; domínio independente; integração HTTP com WebApplicationFactory e SQL Server real.
- Produto: serviço HTTP com página de experimentação existente.
- Desempenho: sem meta de throughput ou latência contratada; operações unitárias por chave primária, sem carregamento da tabela inteira.
- Escala/escopo: uma tabela de contas, quatro operações, duas instâncias concorrentes; sem extrato, autenticação, cloud ou Android.
- Restrições: preservar decimal.MaxValue e centavos exatos, não limitar titular comercialmente, não repetir gravação incerta, não limpar banco manual.

## Verificação constitucional

| Princípio | Antes da pesquisa | Após o desenho |
| --- | --- | --- |
| I — domínio independente | Obrigatório manter Domain sem EF | Aprovado: Infrastructure → Domain; Api → Infrastructure e Domain |
| II — encapsulamento | Setters privados preservados | Aprovado: restauração por fábrica validada, sem setters públicos |
| III — invariantes | Rejeições atômicas e dados carregados válidos | Aprovado: validação na restauração, SaveChanges atômico e rowversion |
| IV — decimal | Preservar limites N01–N13 | Aprovado no desenho: dois componentes numéricos e recomposição comprovadamente exata |
| V — simplicidade | Justificar toda camada | Aprovado: uma biblioteca de infraestrutura para EF; sem repositório genérico, mediator ou camada Application |
| VI — testes por comportamento | Manter testes de domínio sem banco | Aprovado: casos públicos de restauração + integração real isolada |

Gates pré e pós-design aprovados. A aprovação inicial do desenho foi posteriormente complementada pelas evidências de execução em validation.md.

## Estrutura do projeto

### Documentação

- specs/003-persistencia-contas/spec.md
- specs/003-persistencia-contas/plan.md
- specs/003-persistencia-contas/research.md
- specs/003-persistencia-contas/data-model.md
- specs/003-persistencia-contas/contracts/persistencia.md
- specs/003-persistencia-contas/quickstart.md
- [tasks.md](tasks.md): checklist gerado e revisado após análise, com implementação concluída.

### Código planejado

- Finance.sln: única solução; adicionar Finance.Infrastructure, sem recriar Winnie.slnx.
- src/Finance.Domain/Entities/Conta.cs: fábrica Restaurar; regras existentes preservadas.
- src/Finance.Infrastructure/Finance.Infrastructure.csproj: biblioteca net8.0.
- src/Finance.Infrastructure/Persistence/: FinanceDbContext, ContaRegistro, configuração Fluent API e conversão dos componentes monetários.
- src/Finance.Infrastructure/Services/ContasSqlServer.cs: operações e concorrência.
- src/Finance.Infrastructure/Contracts/ContaArmazenada.cs: snapshot com ID e Conta independente do HTTP.
- src/Finance.Infrastructure/Exceptions/: falha operacional e estado persistido inválido.
- src/Finance.Infrastructure/Migrations/: CriarContas e snapshot gerados pelo EF.
- src/Finance.Api/: composição DI, serviço adaptador ContasService, endpoints assíncronos, ProblemDetails e página atualizados.
- tests/Finance.Domain.Tests/: testes de restauração pela API pública.
- tests/Finance.Api.Tests/: fixture SQL, testes existentes adaptados e novos cenários de persistência.
- .config/dotnet-tools.json: ferramenta EF fixada.
- Directory.Packages.props: versões centralizadas.

Manter os dois projetos de testes atuais. Não criar abstração de repositório apenas para simular banco; os requisitos pedem testes no provedor real.

## Fase 0 — Pesquisa e decisões

Concluída em [research.md](research.md): instalação reaproveitada, versões compatíveis, representação monetária, concorrência, restauração, migrations e testes. Não restam decisões de comportamento abertas.

## Fase 1 — Desenho

### Fluxo de aplicação

ContasService na API preserva leitura/exatidão monetária e transforma ContaArmazenada em ContaResponse. ContasSqlServer recebe criação, consulta e movimentação; não conhece HTTP nem JSON. Remover o singleton de memória do caminho de produção.

Na fundação, registrar somente provedor SQL e IDbContextFactory/DbContext. Registrar ContasSqlServer e ContasService como scoped quando seus tipos forem implementados em T016 e T017, respectivamente. Cada tentativa de atualização deve usar contexto novo via IDbContextFactory, sem compartilhar contexto entre requisições. Consultas sem cache; devolver objetos destacados, sem estado global mutável.

Contrato interno: CriarAsync(titular, cancellationToken), ConsultarAsync(id, cancellationToken) e MovimentarAsync(id, Action<Conta>, cancellationToken). A ação é síncrona e restrita à conversão exata do valor e chamada a Depositar/Sacar; não faz I/O nem envia resposta. Pode ser reexecutada em conflito comprovado. Ausência retorna null antes da conversão exata, preservando precedência HTTP. Cada tentativa restaura objeto novo.

### Restauração e dinheiro

Conta.Restaurar(titular, saldo) distingue recuperação de criação: construtor continua sempre iniciando zero. Rejeitar titular inválido ou não normalizado e saldo negativo/fração de centavo. Não corrigir silenciosamente dados externos. ArgumentNullException para titular nulo; ArgumentException para titular branco ou diferente de Trim; ArgumentOutOfRangeException para saldo inválido.

Infraestrutura converte componentes com checagem de exatidão e envolve falhas de materialização/invariantes em EstadoPersistidoInvalidoException. Nunca convertê-las em erro de entrada do cliente. Detalhes em [data-model.md](data-model.md).

### Atomicidade e concorrência

Uma gravação por SaveChangesAsync usa transação gerenciada pelo EF com AutoTransactionBehavior.Always, explicitando a fronteira de commit mesmo em uma única linha e permitindo verificar falhas antes/depois do commit real. Não habilitar EnableRetryOnFailure. Sucesso após retorno confirmado; erro após resultado incerto não promete rollback.

Configurar rowversion como token de concorrência. Em DbUpdateConcurrencyException, descartar o contexto e reler, reconstituir e reaplicar o movimento. Máximo de cinco tentativas totais. Na disputa de dois saques, a segunda tentativa rejeita saldo insuficiente; em dois depósitos, reaplica sobre saldo atualizado. Esgotamento retorna falha operacional. Não capturar exceções de domínio para retry nem repetir erros SQL/timeout/commit. Não há deduplicação de solicitações distintas.

### Configuração e migrations

ConnectionStrings:Finance obrigatória; user-secrets ou variável ConnectionStrings__Finance. String ausente/malformada impede startup com mensagem sem credenciais. Banco inacessível durante requisição produz 503, nunca fallback em memória.

Banco manual FinanceEstudos; autenticação integrada, Encrypt=True e TrustServerCertificate=True somente no exemplo local. Não registrar connection string, parâmetros sensíveis ou EnableSensitiveDataLogging. Logar categoria, código operacional e correlação; não serializar exceções que possam carregar segredos.

Para gerar a migration inicial antes de configurar o ambiente manual, fornecer ConnectionStrings__Finance e ASPNETCORE_ENVIRONMENT=Development temporariamente ao processo, restaurando os valores anteriores ao concluir. Usar o exemplo local do quickstart sem gravar segredos nem executar database update nessa etapa; geração de arquivos não é aplicação ao banco. A configuração persistente por user-secrets e a aplicação local ficam em T038.

Migrations explícitas pelo CLI; nenhum Migrate/EnsureCreated no startup. Reaplicação sequencial é idempotente pelo histórico do EF; não executar migradores concorrentes. Não usar EnsureDeleted no ambiente manual. Preservar commit durável normal do SQL Server, sem habilitar delayed durability.

### Validação planejada

| Cobertura | Evidência esperada |
| --- | --- |
| US1-AC01–05 | Hosts recriados/compartilhados, criação inválida sem linha, homônimos, inexistente |
| US2-AC01–05 | Sequência 85.50, matriz de rejeições, saque total, N01–N13 e falha pré-commit |
| US3-AC01–04 | Dois hosts, disputa coordenada de leitura, saldo final20, isolamento e repetição intencional |
| US4-AC01–04 | Jornada visual saldo60 após reinício, migration reaplicada, configuração/falha e documentos |
| EC-01–07 | Limites exatos, confirmação incerta sem retry, corrupção, conflitos esgotados, durabilidade, isolamento e Unicode |

Preservar os testes existentes, alterando somente a expectativa histórica de perda de dados após reinício. Cada teste ganha banco exclusivo FinanceTests_<GUID>, criado pela fixture a partir de conexão administrativa de teste explícita; os dois hosts de um cenário usam a mesma base. A fixture valida prefixo, GUID e registro de propriedade antes de qualquer DROP, e nunca usa ConnectionStrings:Finance como origem.

Preparar ApiCenario com injeção de conexão e ciclo de vida dos hosts em T013, antes dos testes US1. Executar T014/T015 para observar falha de persistência antes de implementar T016/T017; confirmar aprovação em T018.

Aplicar migrations reais. Sem SQL configurado, testes de integração falham com orientação clara, sem skip silencioso; testes de domínio continuam executáveis sozinhos. Coordenar concorrência com interceptor de testes/barreira, sem sleeps nem pontos de teste em produção.

Falha antes do commit: interceptor em transação real aborta após envio de comando e antes do commit; leitura por contexto novo prova rollback de criação e atualização. Confirmação incerta: injetar falha após commit e confirmar uma única alteração por leitura independente, sem retransmissão. Corrupção: inserir titular não normalizado e combinação monetária não representável diretamente no banco exclusivo e exigir 500. Indisponibilidade: destino inválido/servidor inexistente na fixture, sem parar a instância compartilhada.

Reinício real do serviço SQL é validação operacional controlada, somente em instância dedicada ou janela autorizada, sem interromper outros bancos locais. Até ocorrer, registrar essa evidência como pendente, não confundir com recriar WebApplicationFactory.

## Controle de complexidade

Sem violação constitucional. A tabela possui dois componentes do saldo porque decimal SQL de escala fixa não preserva diretamente toda a capacidade .NET no driver; rowversion atende concorrência entre processos. A biblioteca Infrastructure concentra essas decisões e mantém Domain puro.
