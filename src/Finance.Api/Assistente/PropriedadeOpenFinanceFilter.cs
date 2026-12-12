using Finance.Infrastructure.Assistant;
using Finance.Infrastructure.Pluggy;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistente;

// Revalida também registros antigos: um vínculo local preexistente não prova propriedade.
public sealed class PropriedadeOpenFinanceFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext invocation, EndpointFilterDelegate next)
    {
        var context = invocation.HttpContext;
        var db = context.RequestServices.GetRequiredService<AssistantDbContext>();
        var ct = context.RequestAborted;
        string? itemId = null;
        var temId = false;
        if (context.Request.RouteValues.TryGetValue("conexaoId", out var conexao))
        {
            temId = true;
            var id = Guid.Parse(conexao!.ToString()!);
            itemId = await db.OpenFinanceConnections.Where(x => x.Id == id).Select(x => x.ProviderItemId).SingleOrDefaultAsync(ct);
        }
        else if (context.Request.RouteValues.TryGetValue("contaId", out var conta))
        {
            temId = true;
            var id = Guid.Parse(conta!.ToString()!);
            itemId = await (from a in db.OpenFinanceAccounts join c in db.OpenFinanceConnections on a.ConnectionId equals c.Id
                where a.Id == id select c.ProviderItemId).SingleOrDefaultAsync(ct);
        }
        else if (context.Request.RouteValues.TryGetValue("transacaoId", out var transacao))
        {
            temId = true;
            var id = Guid.Parse(transacao!.ToString()!);
            itemId = await (from t in db.OpenFinanceTransactions
                join a in db.OpenFinanceAccounts on t.AccountId equals a.Id
                join c in db.OpenFinanceConnections on a.ConnectionId equals c.Id
                where t.Id == id select c.ProviderItemId).SingleOrDefaultAsync(ct);
        }
        if (temId && itemId is null)
            return ProblemasAssistente.Erro(context, 404, "nao_encontrado", "Registro não encontrado.");
        try
        {
            if (itemId is not null)
            {
                var item = await context.RequestServices.GetRequiredService<IPluggyClient>().GetItemAsync(itemId, ct);
                var propriedade = context.RequestServices.GetRequiredService<OpenFinanceOwnership>();
                if (item.Id != itemId || !propriedade.BelongsToCurrentPerson(item))
                    return ProblemasAssistente.Erro(context, 403, "conexao_nao_autorizada", "A conexão não está vinculada à sua pessoa.");
            }
            return await next(invocation);
        }
        catch (Exception ex) when (ex is PluggyDependencyException or HttpRequestException
            || ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            return ProblemasAssistente.Erro(context, 503, "pluggy_indisponivel", "Não foi possível validar ou sincronizar a conexão agora.");
        }
    }
}
