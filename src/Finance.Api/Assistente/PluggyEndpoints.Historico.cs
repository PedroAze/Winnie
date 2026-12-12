using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistente;

public static partial class PluggyEndpoints
{
    private const int ItensPorPaginaHistorico = 25;
    private const string ObservacaoDadosImportados =
        "Dados importados; não representam saldo oficial. Transferências entre suas contas e pagamento de fatura não entram no total.";

    private static void MapearHistorico(RouteGroupBuilder grupo)
    {
        grupo.MapGet("/historico/opcoes-filtro", ListarOpcoesFiltroAsync);
        grupo.MapGet("/historico/transacoes", ConsultarHistoricoAsync);
        grupo.MapGet("/historico/resumo-categorias", ResumirPorCategoriaAsync);
        grupo.MapGet("/historico/resumo-mensal", ResumirPorMesAsync);
    }

    /// <summary>
    /// Oferece só instituições, contas e categorias que já têm movimentações,
    /// para o filtro nunca levar a uma lista vazia.
    /// </summary>
    private static async Task<IResult> ListarOpcoesFiltroAsync(
        AssistantDbContext db, ICurrentPerson pessoa, CancellationToken ct)
    {
        var instituicoes = await db.OpenFinanceConnections
            .Where(x => x.PersonId == pessoa.Id && db.OpenFinanceAccounts.Any(a => a.ConnectionId == x.Id
                && db.OpenFinanceTransactions.Any(t => t.AccountId == a.Id)))
            .OrderBy(x => x.Institution)
            .Select(x => new { id = x.Id, nome = x.Institution ?? "Instituição conectada" })
            .ToListAsync(ct);
        var contas = await db.OpenFinanceAccounts
            .Where(x => x.PersonId == pessoa.Id && db.OpenFinanceTransactions.Any(t => t.AccountId == x.Id))
            .OrderBy(x => x.Name)
            .Select(x => new { id = x.Id, conexaoId = x.ConnectionId, nome = x.Name ?? "Conta", tipo = x.Type })
            .ToListAsync(ct);
        // A lista completa de categorias fica no detalhe da movimentação, onde a pessoa classifica.
        var categoriasSalvas = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == pessoa.Id && x.PersonalCategory != null)
            .Select(x => x.PersonalCategory!)
            .Distinct()
            .ToListAsync(ct);
        var categorias = categoriasSalvas
            .Select(CategoriasPessoais.Canonica)
            .OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x)
            .ToArray();
        return Results.Ok(new { instituicoes, contas, categorias });
    }

    private static async Task<IResult> ConsultarHistoricoAsync(
        [AsParameters] HistoricoTransacoesQuery request, AssistantDbContext db,
        ICurrentPerson pessoa, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        if (pessoa.Id == Guid.Empty) return NaoAutenticado(context);
        if (request.Pagina is < 1 or > 10_000)
            return DadosInvalidos(context, "A página deve ser maior que zero.");
        if (!HistoricoTransacoesQuery.SentidoValido(request.Sentido)
            || !HistoricoTransacoesQuery.RevisaoValida(request.Revisao))
            return DadosInvalidos(context, "Os filtros informados são inválidos.");

        var hoje = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var dataInicial = request.DataInicial ?? hoje.AddDays(-30);
        var dataFinal = request.DataFinal ?? hoje;
        if (dataInicial > dataFinal)
            return DadosInvalidos(context, "A data inicial deve ser anterior ou igual à data final.");

        if (request.InstituicaoId.HasValue && !await db.OpenFinanceConnections
            .AnyAsync(x => x.Id == request.InstituicaoId && x.PersonId == pessoa.Id, ct))
            return NaoEncontrado(context, "A instituição não foi encontrada.");
        if (request.ContaId.HasValue && !await db.OpenFinanceAccounts
            .AnyAsync(x => x.Id == request.ContaId && x.PersonId == pessoa.Id
                && (!request.InstituicaoId.HasValue || x.ConnectionId == request.InstituicaoId), ct))
            return NaoEncontrado(context, "A conta não foi encontrada.");

        var categoria = CategoriasPessoais.Canonica(request.Categoria);
        if (!string.IsNullOrWhiteSpace(request.Categoria) && categoria is null)
            return DadosInvalidos(context, "A categoria informada é inválida.");

        var (inicio, fimExclusivo) = IntervaloUtc(dataInicial, dataFinal);
        var consulta = from transacao in db.OpenFinanceTransactions
                       join conta in db.OpenFinanceAccounts on transacao.AccountId equals conta.Id
                       join conexao in db.OpenFinanceConnections on conta.ConnectionId equals conexao.Id
                       where transacao.PersonId == pessoa.Id && transacao.Date >= inicio && transacao.Date < fimExclusivo
                       select new { transacao, conta, conexao };
        if (request.InstituicaoId.HasValue) consulta = consulta.Where(x => x.conexao.Id == request.InstituicaoId.Value);
        if (request.ContaId.HasValue) consulta = consulta.Where(x => x.conta.Id == request.ContaId.Value);
        if (request.Sentido == "entrada") consulta = consulta.Where(x => x.transacao.SignedAmount > 0m);
        if (request.Sentido == "saida") consulta = consulta.Where(x => x.transacao.SignedAmount < 0m);
        if (!string.IsNullOrWhiteSpace(request.Revisao)) consulta = consulta.Where(x => x.transacao.Review == request.Revisao);
        if (categoria is not null)
        {
            // Aceita tanto a grafia oficial ("saúde") quanto a sem acento ("saude").
            var semAcento = CategoriasPessoais.ChaveDeComparacao(categoria);
            var minuscula = categoria.ToLowerInvariant();
            consulta = consulta.Where(x => x.transacao.PersonalCategory != null
                && (x.transacao.PersonalCategory.ToLower() == minuscula
                    || x.transacao.PersonalCategory.ToLower() == semAcento));
        }
        var busca = string.IsNullOrWhiteSpace(request.Busca) ? null : request.Busca.Trim().ToLowerInvariant();
        if (busca is not null) consulta = consulta.Where(x => x.transacao.Description.ToLower().Contains(busca)
            || (x.transacao.PersonalDescription != null && x.transacao.PersonalDescription.ToLower().Contains(busca)));

        var total = await consulta.CountAsync(ct);
        var itens = await consulta.OrderByDescending(x => x.transacao.Date).ThenByDescending(x => x.transacao.Id)
            .Skip((request.Pagina - 1) * ItensPorPaginaHistorico).Take(ItensPorPaginaHistorico)
            .Select(x => new
            {
                id = x.transacao.Id, data = x.transacao.Date, descricao = x.transacao.Description,
                descricaoPessoal = x.transacao.PersonalDescription, valor = x.transacao.Amount,
                valorEfetivo = x.transacao.SignedAmount, moeda = x.transacao.Currency,
                movimentacaoInterna = x.transacao.CounterpartId != null || x.transacao.IsInvestment,
                investimento = x.transacao.IsInvestment,
                estado = x.transacao.Status, tipo = x.transacao.Type, categoria = x.transacao.PersonalCategory,
                revisao = x.transacao.Review, requerConciliacao = x.transacao.NeedsReconciliation,
                contaId = x.conta.Id, contaNome = x.conta.Name, contaTipo = x.conta.Type, contaNumero = x.conta.Number,
                instituicaoId = x.conexao.Id, instituicaoNome = x.conexao.Institution
            }).ToListAsync(ct);

        return Results.Ok(new
        {
            total,
            pagina = request.Pagina,
            itensPorPagina = ItensPorPaginaHistorico,
            temPaginaAnterior = request.Pagina > 1,
            temProximaPagina = request.Pagina * ItensPorPaginaHistorico < total,
            filtrosAplicados = new
            {
                dataInicial, dataFinal, request.InstituicaoId, request.ContaId, request.Sentido, request.Revisao,
                categoria = request.Categoria?.Trim(), busca = request.Busca?.Trim()
            },
            transacoes = itens.Select(x => new
            {
                // valor: como o banco enviou; valorEfetivo e sentido: do ponto de vista da pessoa (spec 019).
                x.id, x.data, x.descricao, x.descricaoPessoal, x.valor, x.valorEfetivo, x.moeda,
                sentido = x.valorEfetivo > 0m ? "entrada" : x.valorEfetivo < 0m ? "saida" : "neutro",
                x.estado, x.tipo, x.categoria, x.revisao, x.requerConciliacao, x.movimentacaoInterna,
                tipoMovimentacaoInterna = x.investimento ? "investimento" : x.movimentacaoInterna ? "entre_contas" : null,
                conta = new { id = x.contaId, nome = x.contaNome ?? "Conta", tipo = x.contaTipo, numeroMascarado = MascararNumero(x.contaNumero) },
                instituicao = new { id = x.instituicaoId, nome = x.instituicaoNome ?? "Instituição conectada" }
            })
        });
    }

    /// <summary>
    /// Soma as saídas do período por categoria. Ignora entradas, descartadas e
    /// movimentações internas (transferência entre contas próprias, pagamento de fatura, investimento).
    /// </summary>
    private static async Task<IResult> ResumirPorCategoriaAsync(
        DateOnly? dataInicial, DateOnly? dataFinal, Guid? contaId, string? fonte, string? moeda,
        AssistantDbContext db, ICurrentPerson pessoa, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        var fim = dataFinal ?? DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var inicio = dataInicial ?? fim.AddMonths(-1);
        if (inicio > fim) return DadosInvalidos(context, "A data inicial deve ser anterior à data final.");

        var fonteEscolhida = NormalizarFonte(fonte);
        if (fonteEscolhida is null) return DadosInvalidos(context, "Informe uma fonte válida para a análise.");

        var (inicioUtc, fimExclusivo) = IntervaloUtc(inicio, fim);
        var consulta = from transacao in db.OpenFinanceTransactions
                       join conta in db.OpenFinanceAccounts on transacao.AccountId equals conta.Id
                       where transacao.PersonId == pessoa.Id && conta.PersonId == pessoa.Id
                           && transacao.SignedAmount < 0m && transacao.Review != "descartada"
                           && transacao.CounterpartId == null && !transacao.IsInvestment
                           && (transacao.Type == null || transacao.Type.ToUpper() != "TRANSFER")
                           && transacao.Date >= inicioUtc && transacao.Date < fimExclusivo
                       select new { transacao, conta };

        if (contaId.HasValue)
        {
            if (!await ContaPertenceAPessoaAsync(db, contaId.Value, pessoa.Id, ct))
                return NaoEncontrado(context, "A conta não foi encontrada.");
            consulta = consulta.Where(x => x.conta.Id == contaId.Value);
        }
        else if (TipoContaDaFonte(fonteEscolhida) is { } tipo)
        {
            consulta = consulta.Where(x => x.conta.Type == tipo);
        }

        var moedas = await consulta.Select(x => x.transacao.Currency).Distinct().OrderBy(x => x).ToListAsync(ct);
        if (!TentarEscolherMoeda(moedas, moeda, out var moedaEscolhida))
            return NaoEncontrado(context, "A moeda não possui movimentações disponíveis.");

        var grupos = await consulta
            .Where(x => x.transacao.Currency == moedaEscolhida)
            .GroupBy(x => x.transacao.PersonalCategory ?? "Sem categoria")
            .Select(x => new { Categoria = x.Key, Valor = x.Sum(item => -item.transacao.SignedAmount) })
            .OrderByDescending(x => x.Valor)
            .ToListAsync(ct);
        var total = grupos.Sum(x => x.Valor);
        return Results.Ok(new
        {
            fonte = fonteEscolhida, moeda = moedaEscolhida, dataInicial = inicio, dataFinal = fim, total,
            categorias = grupos.Select(x => new
            {
                categoria = x.Categoria,
                valor = x.Valor,
                percentual = total == 0m ? 0m : decimal.Round(x.Valor * 100m / total, 2)
            }),
            observacao = ObservacaoDadosImportados
        });
    }

    /// <summary>Entradas, saídas e resultado de cada um dos últimos N meses (meses sem dados aparecem zerados).</summary>
    private static async Task<IResult> ResumirPorMesAsync(
        int? meses, string? moeda, Guid? contaId, string? fonte, AssistantDbContext db,
        ICurrentPerson pessoa, TimeProvider clock, HttpContext context, CancellationToken ct)
    {
        var quantidadeMeses = meses ?? 6;
        if (quantidadeMeses is < 1 or > 24) return DadosInvalidos(context, "Informe entre 1 e 24 meses.");

        var fonteEscolhida = NormalizarFonte(fonte);
        if (fonteEscolhida is null) return DadosInvalidos(context, "Informe uma fonte válida para o resumo.");

        var transacoes = db.OpenFinanceTransactions.Where(x => x.PersonId == pessoa.Id);
        if (contaId.HasValue)
        {
            if (!await ContaPertenceAPessoaAsync(db, contaId.Value, pessoa.Id, ct))
                return NaoEncontrado(context, "A conta não foi encontrada.");
            transacoes = transacoes.Where(x => x.AccountId == contaId.Value);
        }
        else if (TipoContaDaFonte(fonteEscolhida) is { } tipoConta)
        {
            var contasDaFonte = db.OpenFinanceAccounts
                .Where(x => x.PersonId == pessoa.Id && x.Type == tipoConta)
                .Select(x => x.Id);
            transacoes = transacoes.Where(x => contasDaFonte.Contains(x.AccountId));
        }

        var moedas = await transacoes.Select(x => x.Currency).Distinct().OrderBy(x => x).ToListAsync(ct);
        if (!TentarEscolherMoeda(moedas, moeda, out var moedaEscolhida))
            return NaoEncontrado(context, "A moeda não possui movimentações disponíveis.");

        var hoje = clock.GetUtcNow().UtcDateTime;
        var primeiroMes = new DateTimeOffset(hoje.Year, hoje.Month, 1, 0, 0, 0, TimeSpan.Zero)
            .AddMonths(1 - quantidadeMeses);
        var dados = await transacoes
            .Where(x => x.Currency == moedaEscolhida && x.Date >= primeiroMes
                && x.Review != "descartada" && x.CounterpartId == null && !x.IsInvestment
                && (x.Type == null || x.Type.ToUpper() != "TRANSFER"))
            .GroupBy(x => new { x.Date.Year, x.Date.Month })
            .Select(x => new
            {
                x.Key.Year,
                x.Key.Month,
                entradas = x.Sum(t => t.SignedAmount > 0m ? t.SignedAmount : 0m),
                saidas = x.Sum(t => t.SignedAmount < 0m ? -t.SignedAmount : 0m)
            }).ToListAsync(ct);
        var resumo = Enumerable.Range(0, quantidadeMeses).Select(indice =>
        {
            var mes = primeiroMes.AddMonths(indice);
            var encontrado = dados.SingleOrDefault(x => x.Year == mes.Year && x.Month == mes.Month);
            var entradas = encontrado?.entradas ?? 0m;
            var saidas = encontrado?.saidas ?? 0m;
            return new { mes = mes.ToString("yyyy-MM"), entradas, saidas, resultado = entradas - saidas };
        });
        return Results.Ok(new { fonte = fonteEscolhida, moeda = moedaEscolhida, meses = quantidadeMeses, resumo, moedas });
    }

    /// <summary>Dias inteiros em UTC: [início 00:00, dia seguinte ao fim 00:00).</summary>
    private static (DateTimeOffset Inicio, DateTimeOffset FimExclusivo) IntervaloUtc(DateOnly inicio, DateOnly fim)
        => (new DateTimeOffset(inicio.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero),
            new DateTimeOffset(fim.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero));

    /// <summary>"contas" (padrão), "cartoes" ou "todas"; null quando o valor não é reconhecido.</summary>
    private static string? NormalizarFonte(string? fonte)
    {
        var normalizada = string.IsNullOrWhiteSpace(fonte) ? "contas" : fonte.Trim().ToLowerInvariant();
        return normalizada is "contas" or "cartoes" or "todas" ? normalizada : null;
    }

    /// <summary>Tipo de conta do Pluggy para a fonte; null em "todas" (sem filtro).</summary>
    private static string? TipoContaDaFonte(string fonte) => fonte switch
    {
        "contas" => "BANK",
        "cartoes" => "CREDIT",
        _ => null
    };

    /// <summary>
    /// Sem moeda pedida, prefere BRL; senão a primeira disponível.
    /// Falha só quando a pessoa pede uma moeda que não aparece nas movimentações.
    /// </summary>
    private static bool TentarEscolherMoeda(IReadOnlyList<string> disponiveis, string? pedida, out string? escolhida)
    {
        escolhida = string.IsNullOrWhiteSpace(pedida)
            ? disponiveis.FirstOrDefault(x => x == "BRL") ?? disponiveis.FirstOrDefault()
            : pedida.Trim().ToUpperInvariant();
        return escolhida is null || disponiveis.Contains(escolhida, StringComparer.OrdinalIgnoreCase);
    }

    private static Task<bool> ContaPertenceAPessoaAsync(AssistantDbContext db, Guid contaId, Guid pessoaId, CancellationToken ct)
        => db.OpenFinanceAccounts.AnyAsync(x => x.Id == contaId && x.PersonId == pessoaId, ct);
}
