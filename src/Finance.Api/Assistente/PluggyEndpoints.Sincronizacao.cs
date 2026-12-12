using System.Text.Json;
using Finance.Domain.Assistente;
using Finance.Infrastructure.Assistente;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistente;

public static partial class PluggyEndpoints
{
    private static void MapearSincronizacao(RouteGroupBuilder grupo)
    {
        grupo.MapPost("/conexoes/{conexaoId:guid}/contas/sincronizar", SincronizarContasAsync);
        grupo.MapGet("/conexoes/{conexaoId:guid}/contas", ListarContasAsync);
        grupo.MapPost("/contas/{contaId:guid}/transacoes/sincronizar", SincronizarTransacoesAsync);
        grupo.MapGet("/contas/{contaId:guid}/transacoes", ListarTransacoesAsync);
        grupo.MapPatch("/transacoes/{transacaoId:guid}/revisao", RevisarTransacaoAsync);
    }

    private static async Task<IResult> SincronizarContasAsync(
        Guid conexaoId, AssistenteDbContext db, IPluggyClient pluggy, HttpContext context, CancellationToken ct)
    {
        var conexao = await db.ConexoesOpenFinance.SingleOrDefaultAsync(x => x.Id == conexaoId, ct);
        if (conexao is null) return NaoEncontrado(context, "A conexão não foi encontrada.");

        PluggyAccountsResponse contasExternas;
        try
        {
            contasExternas = await pluggy.ListAccountsAsync(conexao.ItemId, ct);
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyIndisponivel(context, exception, "listar contas", conexaoId,
                "Não foi possível consultar as contas agora.");
        }

        var atuais = await db.ContasOpenFinance
            .Where(x => x.ConexaoId == conexao.Id)
            .ToDictionaryAsync(x => x.AccountId, ct);
        var agora = DateTimeOffset.UtcNow;
        foreach (var externa in contasExternas.Results)
        {
            // Conta sem id ou de outro item indica resposta corrompida: aborta tudo (503 no filtro).
            if (string.IsNullOrWhiteSpace(externa.Id) || externa.ItemId != conexao.ItemId)
                throw new PluggyDependencyException("Conta externa sem vínculo válido.");

            var tipo = externa.Type ?? "desconhecido";
            if (atuais.TryGetValue(externa.Id, out var atual))
            {
                atual.Atualizar(tipo, externa.Subtype, externa.Number, externa.Name,
                    externa.MarketingName, externa.Balance, externa.CurrencyCode, agora);
            }
            else
            {
                db.ContasOpenFinance.Add(new ContaOpenFinance(
                    Guid.NewGuid(), conexao.PessoaId, conexao.Id, externa.Id,
                    tipo, externa.Subtype, externa.Number, externa.Name, externa.MarketingName,
                    externa.Balance, externa.CurrencyCode, agora));
            }
        }

        var nomeInstituicao = contasExternas.Results
            .Select(x => x.Name)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
        if (EhNomeDoProvedor(conexao.Instituicao) && nomeInstituicao is not null)
            conexao.Atualizar(nomeInstituicao, conexao.Estado, conexao.UltimaAtualizacaoExterna);

        await db.SaveChangesAsync(ct);
        return Results.Ok(new { total = contasExternas.Total });
    }

    private static async Task<IResult> ListarContasAsync(
        Guid conexaoId, AssistenteDbContext db, HttpContext context, CancellationToken ct)
    {
        if (!await db.ConexoesOpenFinance.AnyAsync(x => x.Id == conexaoId, ct))
            return NaoEncontrado(context, "A conexão não foi encontrada.");

        var contas = await db.ContasOpenFinance
            .Where(x => x.ConexaoId == conexaoId)
            .OrderBy(x => x.Nome)
            .Select(x => new
            {
                id = x.Id,
                accountId = x.AccountId,
                tipo = x.Tipo,
                subtipo = x.Subtipo,
                numero = x.Numero,
                nome = x.Nome,
                nomeComercial = x.NomeComercial,
                saldo = x.Saldo,
                moeda = x.Moeda,
                atualizadaEm = x.AtualizadaEm
            }).ToListAsync(ct);
        return Results.Ok(new { total = contas.Count, contas });
    }

    /// <summary>
    /// Importa todas as páginas de transações da conta. Cada transação recebe uma
    /// categoria sugerida: primeiro pela regra que a pessoa já ensinou para aquele
    /// estabelecimento, depois pelo classificador por palavras-chave.
    /// </summary>
    private static async Task<IResult> SincronizarTransacoesAsync(
        Guid contaId, AssistenteDbContext db, IPluggyClient pluggy, ConciliacaoService conciliacao,
        HttpContext context, CancellationToken ct)
    {
        var conta = await db.ContasOpenFinance.SingleOrDefaultAsync(x => x.Id == contaId, ct);
        if (conta is null) return NaoEncontrado(context, "A conta não foi encontrada.");

        var atuais = await db.TransacoesOpenFinance
            .Where(x => x.ContaId == conta.Id)
            .ToDictionaryAsync(x => x.TransactionId, ct);
        // Carregadas uma vez: antes era uma consulta ao banco por transação importada.
        var regras = await db.RegrasCategoriaEstabelecimento
            .ToDictionaryAsync(x => x.ChaveEstabelecimento, x => x.Categoria, StringComparer.Ordinal, ct);
        var idsProcessados = atuais.Keys.ToHashSet(StringComparer.Ordinal);
        var importadas = 0;
        try
        {
            await foreach (var externa in LeitorTransacoesPluggy.LerTodasAsync(pluggy, conta.AccountId, ct))
            {
                // Inline de propósito: assim o compilador sabe que Description/CurrencyCode não são nulos.
                if (string.IsNullOrWhiteSpace(externa.Id)
                    || !string.Equals(externa.AccountId, conta.AccountId, StringComparison.Ordinal)
                    || string.IsNullOrWhiteSpace(externa.Description)
                    || string.IsNullOrWhiteSpace(externa.CurrencyCode))
                    throw new PluggyDependencyException("Transação externa incompleta ou de outra conta.");

                var agora = DateTimeOffset.UtcNow;
                if (atuais.TryGetValue(externa.Id, out var atual))
                {
                    atual.Atualizar(externa.Date, externa.Description, externa.Amount,
                        externa.CurrencyCode, externa.Status, externa.Type, agora);
                    atual.SugerirCategoria(SugerirCategoria(atual, regras));
                }
                else if (idsProcessados.Add(externa.Id))
                {
                    var nova = new TransacaoOpenFinance(
                        Guid.NewGuid(), conta.PessoaId, conta.Id, externa.Id,
                        externa.Date, externa.Description, externa.Amount,
                        externa.CurrencyCode, externa.Status, externa.Type, agora);
                    nova.SugerirCategoria(SugerirCategoria(nova, regras));
                    db.TransacoesOpenFinance.Add(nova);
                    importadas++;
                }
            }
        }
        catch (PluggyDependencyException exception)
        {
            return PluggyIndisponivel(context, exception, "listar transações", contaId,
                "Não foi possível consultar as transações agora.");
        }

        await db.SaveChangesAsync(ct);
        // Depois de salvar: a outra ponta de uma transferência pode estar em outra conta já importada.
        var conciliacaoFeita = await conciliacao.ConciliarAsync(ct);
        return Results.Ok(new
        {
            importadas, conciliadas = conciliacaoFeita.Formados, paresDesfeitos = conciliacaoFeita.Desfeitos,
            proximaPagina = (string?)null, completa = true
        });
    }

    // Usa o ValorEfetivo: no cartão o valor do banco vem com o sinal invertido (spec 019),
    // e "salário só para entradas" precisa do sentido real.
    private static string? SugerirCategoria(TransacaoOpenFinance transacao, IReadOnlyDictionary<string, string> regras)
    {
        var chave = CategoriasPessoais.ChaveDeRegra(transacao.Descricao);
        return (chave is null ? null : regras.GetValueOrDefault(chave))
            ?? ClassificadorCategorias.Sugerir(transacao.Descricao, transacao.ValorEfetivo, transacao.Tipo);
    }

    private const int ItensPorPaginaTransacoes = 50;

    /// <summary>Transações de uma conta, da mais recente para a mais antiga, 50 por página.</summary>
    private static async Task<IResult> ListarTransacoesAsync(
        Guid contaId, string? estado, string? revisao, int? pagina,
        AssistenteDbContext db, HttpContext context, CancellationToken ct)
    {
        var numeroPagina = pagina ?? 1;
        if (numeroPagina is < 1 or > 10_000)
            return DadosInvalidos(context, "A página deve estar entre 1 e 10000.");
        if (!await db.ContasOpenFinance.AnyAsync(x => x.Id == contaId, ct))
            return NaoEncontrado(context, "A conta não foi encontrada.");

        var consulta = db.TransacoesOpenFinance.Where(x => x.ContaId == contaId);
        if (!string.IsNullOrWhiteSpace(estado))
            consulta = consulta.Where(x => x.Estado == estado);
        if (!string.IsNullOrWhiteSpace(revisao))
            consulta = consulta.Where(x => x.Revisao == revisao);

        var total = await consulta.CountAsync(ct);
        // O Id desempata transações com a mesma data; sem ele, a mesma linha poderia
        // aparecer em duas páginas (ou em nenhuma).
        var transacoes = await consulta
            .OrderByDescending(x => x.Data).ThenByDescending(x => x.Id)
            .Skip((numeroPagina - 1) * ItensPorPaginaTransacoes).Take(ItensPorPaginaTransacoes)
            .Select(x => new
            {
                id = x.Id,
                transactionId = x.TransactionId,
                data = x.Data,
                descricao = x.Descricao,
                valor = x.Valor,
                moeda = x.Moeda,
                estado = x.Estado,
                tipo = x.Tipo,
                categoria = x.CategoriaPessoal,
                descricaoPessoal = x.DescricaoPessoal,
                revisao = x.Revisao,
                requerConciliacao = x.RequerConciliacao,
                atualizadaEm = x.AtualizadaEm
            }).ToListAsync(ct);
        return Results.Ok(new
        {
            total,
            pagina = numeroPagina,
            itensPorPagina = ItensPorPaginaTransacoes,
            temPaginaAnterior = numeroPagina > 1,
            temProximaPagina = numeroPagina * ItensPorPaginaTransacoes < total,
            transacoes
        });
    }

    /// <summary>
    /// Aplica a revisão da pessoa. Quando ela escolhe uma categoria, o sistema
    /// "aprende" uma regra para o estabelecimento, usada nas próximas importações.
    /// </summary>
    /// <remarks>
    /// O corpo é lido manualmente para devolver 422 com mensagem própria em JSON
    /// inválido, em vez do 400 genérico do binding automático.
    /// </remarks>
    private static async Task<IResult> RevisarTransacaoAsync(
        Guid transacaoId, HttpRequest httpRequest, AssistenteDbContext db,
        IPessoaAtual pessoa, HttpContext context, CancellationToken ct)
    {
        RevisarTransacaoRequest? request;
        try
        {
            request = await httpRequest.ReadFromJsonAsync<RevisarTransacaoRequest>(cancellationToken: ct);
        }
        catch (Exception exception) when (exception is JsonException or BadHttpRequestException or InvalidOperationException)
        {
            return DadosInvalidos(context, "O corpo da revisão contém JSON inválido.");
        }

        if (request is null) return DadosInvalidos(context, "Informe os dados da revisão.");
        var categoria = CategoriasPessoais.Canonica(request.Categoria);
        if (!string.IsNullOrWhiteSpace(request.Categoria) && categoria is null)
            return DadosInvalidos(context, "Informe uma categoria válida.");

        var transacao = await db.TransacoesOpenFinance
            .SingleOrDefaultAsync(x => x.Id == transacaoId && x.PessoaId == pessoa.Id, ct);
        if (transacao is null) return NaoEncontrado(context, "A transação não foi encontrada.");

        try
        {
            transacao.Revisar(request.Revisao, categoria, request.DescricaoPessoal, request.RequerConciliacao);
            if (categoria is not null)
                await AprenderRegraCategoriaAsync(db, pessoa.Id, transacao.Descricao, categoria, ct);
        }
        catch (ArgumentException)
        {
            return DadosInvalidos(context, "Os dados de revisão são inválidos.");
        }

        await db.SaveChangesAsync(ct);
        return Results.Ok(new
        {
            id = transacao.Id,
            revisao = transacao.Revisao,
            categoria = transacao.CategoriaPessoal,
            descricaoPessoal = transacao.DescricaoPessoal,
            requerConciliacao = transacao.RequerConciliacao
        });
    }

    private static async Task AprenderRegraCategoriaAsync(
        AssistenteDbContext db, Guid pessoaId, string descricao, string categoria, CancellationToken ct)
    {
        var chave = CategoriasPessoais.ChaveDeRegra(descricao);
        if (chave is null) return; // A categoria vale só para esta transação.

        var regra = await db.RegrasCategoriaEstabelecimento
            .SingleOrDefaultAsync(x => x.PessoaId == pessoaId && x.ChaveEstabelecimento == chave, ct);
        if (regra is null)
            db.RegrasCategoriaEstabelecimento.Add(new RegraCategoriaEstabelecimento(Guid.NewGuid(), pessoaId, chave, categoria));
        else
            regra.AtualizarCategoria(categoria);
    }
}
