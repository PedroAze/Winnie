namespace Finance.Infrastructure.Exceptions;
public sealed class PersistentConcurrencyException() : Exception("Could not complete because of concurrent changes.");
