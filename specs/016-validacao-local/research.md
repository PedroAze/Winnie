# Pesquisa técnica

## Decisão 1 — PostgreSQL é o banco do perfil principal de testes

**Decisão**: usar `FINANCE_TEST_POSTGRES` e bancos `finance_tests_<guid>` para a suíte do assistente.

**Motivo**: o aplicativo pessoal já executa em PostgreSQL local. A fixture existente de PostgreSQL cria uma base temporária, aplica migrations e a remove com `WITH (FORCE)`, portanto evita o banco pessoal.

**Alternativas descartadas**:

- Manter SQL Server como requisito de todos os testes: diverge do ambiente atual e produz centenas de falhas sem relação com o comportamento testado.
- Testar diretamente no banco pessoal: expõe dados reais e impede repetibilidade.
- Usar InMemory do EF Core: não verifica migrations, restrições e comportamento real do PostgreSQL.

## Decisão 2 — Dois perfis de validação explícitos

**Decisão**: fornecer `Testar-AssistenteLocal.ps1` como entrada normal e `Testar-LaboratorioSqlServer.ps1` como entrada opcional.

**Motivo**: o laboratório de Conta é histórico e ainda usa SQL Server; o assistente não pode parar quando ele estiver desligado.

**Alternativas descartadas**:

- Um comando que tenta ambos automaticamente: mistura erros e dificulta o aprendizado.
- Remover os testes SQL Server: elimina material de estudo ainda útil.

## Decisão 3 — Artefatos em `.local/`

**Decisão**: cada script passa `--artifacts-path .local/...` aos comandos `dotnet`.

**Motivo**: o F5 pode manter DLLs em `bin/Debug`, gerando MSB3021/MSB3027. Diretórios alternativos evitam a disputa e já são ignorados pelo Git.

## Decisão 4 — Configuração sigilosa somente em memória

**Decisão**: o script lê o arquivo local ignorado pelo Git, monta a conexão administrativa com banco `postgres` em variável de processo e nunca a escreve na saída.

**Motivo**: a fixture precisa criar bases descartáveis, mas senha e dados pessoais não devem aparecer em script, logs ou documentação.
