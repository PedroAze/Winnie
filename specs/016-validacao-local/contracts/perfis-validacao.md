# Contrato dos perfis de validação

## `Testar-AssistenteLocal.ps1`

**Objetivo**: validar o assistente financeiro que usa PostgreSQL local.

**Entrada**:

- Docker Desktop em execução.
- `tools/postgres/postgres.local.env` presente somente no computador local.
- Contêiner PostgreSQL iniciado pelo roteiro `tools/postgres/Iniciar-PostgreSql.ps1`.

**Comportamento**:

1. Verifica os pré-requisitos antes de compilar.
2. Cria `FINANCE_TEST_POSTGRES` somente no processo atual, apontando para a base administrativa `postgres`.
3. Executa testes de domínio, núcleo móvel e API do assistente em bases temporárias.
4. Escreve artefatos apenas em `.local/assistente-validation`.
5. Não imprime a string de conexão, senha, token ou dados financeiros.

**Saída**:

- Sucesso: resumo por grupo e código de saída zero.
- Pré-requisito ausente: uma mensagem com ação corretiva e código de saída diferente de zero.
- Regressão: nome do grupo de testes que falhou, preservando a saída do `dotnet test`.

## `Testar-LaboratorioSqlServer.ps1`

**Objetivo**: validar separadamente o exercício histórico de Conta e persistência SQL Server.

**Entrada**: variável `FINANCE_TEST_SQLSERVER` apontando para o catálogo administrativo `master` de uma instância local isolada.

**Garantia**: não é chamado pelo perfil do assistente e não reutiliza a conexão PostgreSQL pessoal.
