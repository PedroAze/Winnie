using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Assistente;

// Existe somente para manter um histórico de migrations separado do SQL Server.
// A API continua usando AssistenteDbContext em tempo de execução.
public sealed class AssistentePostgreSqlDbContext(
    DbContextOptions<AssistentePostgreSqlDbContext> options,
    IPessoaAtual? pessoa = null) : AssistenteDbContext(options, pessoa);
