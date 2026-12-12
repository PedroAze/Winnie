using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Finance.Infrastructure.Assistente;

public static class ErrosPersistenciaAssistente
{
    public static bool EhViolacaoDeUnicidade(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
