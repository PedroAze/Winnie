using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Finance.Infrastructure.Assistant;

public static class PostgresErrors
{
    public static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
