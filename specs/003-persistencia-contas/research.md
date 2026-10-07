# Pesquisa técnica — Persistência das contas

**Data**: 2026-10-01. Decisões de desenho; não equivale à implementação concluída.

## R1 — Aproveitar instalação existente

**Decisão**: SQL Server Express local, instância .\SQLEXPRESS, autenticação integrada. Banco manual proposto FinanceEstudos.
**Motivo**: serviço ativo, conexão SQLCMD confirmada, versão17.0.1000.7. Consulta somente leitura confirmou sysadmin e CREATE ANY DATABASE; nenhuma base Finance apareceu. Não criar outro servidor.
**Alternativas**: LocalDB/container/Developer adicionariam instalação sem necessidade desta entrega.

## R2 — Versões e solução

**Decisão**: manter SDK10.0.401 e net8.0/C#12, Finance.sln e centralização de pacotes. EFCore.SqlServer, EFCore.Design e dotnet-ef em8.0.31.
**Motivo**: linha8 adequada ao destino existente; índices oficiais NuGet consultados retornaram8.0.31 como última versão estável8.0 para os três componentes. Não inferir versão de biblioteca pelo SDK.
**Alternativas**: migrar framework ou usar linha mais nova do EF ampliaria o escopo.
**Fontes verificáveis**: [SqlServer](https://api.nuget.org/v3-flatcontainer/microsoft.entityframeworkcore.sqlserver/index.json), [Design](https://api.nuget.org/v3-flatcontainer/microsoft.entityframeworkcore.design/index.json), [dotnet-ef](https://api.nuget.org/v3-flatcontainer/dotnet-ef/index.json).

## R3 — Saldo exato

**Decisão**: decimal(29,0) para parte inteira e tinyint para centavos; validar exatidão antes de construir Conta.
**Motivo**: o contrato inclui decimal.MaxValue e N11. Pesquisa incluiu prova local em memória: SqlDecimal com texto79228162514264337593543950335.00 e792281625142643375935439503.40 lançou estouro ao acessar Value; o máximo inteiro sem escala converteu. SQL suporta coeficiente maior que o decimal.NET. A escolha evita esse caminho do driver.
**Alternativas**: decimal(18,2) reduz capacidade; decimal(31,2) direto pode estourar na leitura; texto exige representação monetária não numérica; adaptação específica de driver aumenta complexidade.
**Fontes**: [SqlDecimal](https://learn.microsoft.com/dotnet/api/system.data.sqltypes.sqldecimal), [decimal SQL](https://learn.microsoft.com/en-us/sql/t-sql/data-types/decimal-and-numeric-transact-sql?view=sql-server-ver17).
**Prova futura obrigatória**: round-trip real via EF dos13 casos monetários; o teste em memória não substitui essa integração.

## R4 — Concorrência e confirmação

**Decisão**: rowversion com cinco tentativas totais somente em DbUpdateConcurrencyException; contexto novo, releitura e aplicação das regras a cada tentativa.
**Motivo**: a comparação de versão impede sobrescrever alteração concorrente. Reaplicar sobre saldo atualizado resolve os dois cenários da spec.
**Alternativas**: lock C# não protege processos distintos; bloqueios pessimistas exigem transação/SQL específicos; retry de toda exceção pode duplicar operações.
**Fonte**: [concorrência no EF Core](https://learn.microsoft.com/en-us/ef/core/saving/concurrency).

**Decisão**: SaveChangesAsync transacional; sem EnableRetryOnFailure e sem retry de falha de transporte.
**Motivo**: uma confirmação perdida não prova rollback; responder genericamente e orientar consulta. Sucesso somente após retorno da gravação.
**Fontes**: [transações](https://learn.microsoft.com/en-us/ef/core/saving/transactions), [confirmação incerta](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency).

## R5 — Domínio e infraestrutura

**Decisão**: entidade de persistência separada e fábrica pública Conta.Restaurar validada; biblioteca Infrastructure referencia Domain.
**Motivo**: materialização EF não deve contornar invariantes. ID/rowversion não são regras da Conta. Exceção de estado armazenado é distinta de entrada inválida.
**Alternativas**: setters públicos/reflection para atribuir saldo quebrariam encapsulamento; depósito artificial durante carga confunde restauração com movimentação.
**Base**: constituição I–V e EC-03.

## R6 — Migrations explícitas

**Decisão**: versionar migration inicial e snapshot, aplicar dotnet ef database update de forma sequencial; sem migration automática no startup.
**Motivo**: preparação é reproduzível e não disputa entre duas instâncias da API. Histórico EF evita reaplicar migrações já concluídas.
**Alternativas**: EnsureCreated não oferece evolução por migrations; startup migrando multiplica permissões e concorrência.
**Fonte**: [aplicação de migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying).

## R7 — Testes reais e isolados

**Decisão**: manter Domain.Tests puro e usar Api.Tests com SQL real em bases exclusivas, fixture proprietária e dois hosts quando necessário.
**Motivo**: SQLite/InMemory não demonstram rowversion nem os tipos SQL escolhidos. Não limpar dados manuais.
**Alternativas**: banco compartilhado com limpeza global arrisca dados e ordem de testes; mocks não provam persistência.
**Fonte**: [estratégia de testes EF](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy).

## Registro ao concluir o planejamento

Sem ambiguidade de comportamento pendente. Instalar pacotes, gerar migrations, criar banco, executar testes e comprovar reinício SQL pertencem à implementação. Nenhuma dessas ações foi realizada pelo planejamento. A execução posterior está registrada em [validation.md](validation.md).
