namespace Finance.Infrastructure.Exceptions;
public sealed class ConcorrenciaPersistenteException() : Exception("Não foi possível concluir devido a alterações concorrentes.");
