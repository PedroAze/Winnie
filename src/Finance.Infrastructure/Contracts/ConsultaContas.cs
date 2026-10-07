namespace Finance.Infrastructure.Contracts;
public sealed record ConsultaContas(string Busca = "", int Pagina = 1, Guid? VerificarId = null)
{
    public const int TamanhoPagina = 20;
    public const int PaginaMaxima = 107374183;
}
