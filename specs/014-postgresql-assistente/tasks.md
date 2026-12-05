# Tarefas: PostgreSQL para o assistente

- [X] T001 Criar quickstart e configuração local ignorada pelo Git em `specs/014-postgresql-assistente/` e `tools/`.
- [X] T002 Adicionar provider Npgsql compatível com EF Core 8 em `Directory.Packages.props` e `src/Finance.Infrastructure/Finance.Infrastructure.csproj`.
- [X] T003 Adaptar a seleção de provider do modo Assistente em `src/Finance.Api/Program.cs` e na factory de migrations.
- [X] T004 Substituir collation, filtros, constraints e concorrência específicos do SQL Server em `src/Finance.Infrastructure/Assistente/AssistenteDbContext.cs`.
- [X] T005 Criar e aplicar migration inicial exclusiva do PostgreSQL.
- [X] T006 Ampliar os testes de integração PostgreSQL para autenticação, isolamento por pessoa e concorrência HTTP.
- [X] T007 Criar ferramenta explícita de cópia SQL Server → PostgreSQL com confirmação de backup e preservação de identificadores em `tools/`.
- [X] T008 Validar origem e destino por contagens agregadas, sem registrar conteúdo financeiro em logs.
- [X] T009 Atualizar documentação de execução, backup e retorno em `specs/014-postgresql-assistente/quickstart.md`.
- [X] T010 Executar build, teste de integração PostgreSQL e inicialização da API com o novo provider.