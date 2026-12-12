using Finance.Infrastructure.Assistant;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Assistant;

public static partial class OpenFinanceEndpoints
{
    private static void MapCategories(RouteGroupBuilder group)
    {
        group.MapPost("/historico/categorias/sugerir", SuggestCategoriesAsync);
        group.MapPost("/historico/estabelecimentos/enriquecer", EnrichMerchantsAsync);
        group.MapGet("/historico/regras-categoria", ListCategoryRulesAsync);
        group.MapPost("/historico/regras-categoria/reaplicar", ReapplyCategoryRulesAsync);
        group.MapDelete("/historico/regras-categoria/{id:guid}", DeleteCategoryRuleAsync);
    }

    /// <summary>Runs the keyword classifier on transactions that still have no category.</summary>
    private static async Task<IResult> SuggestCategoriesAsync(
        AssistantDbContext db, ICurrentPerson person, HttpContext context, CancellationToken ct)
    {
        if (person.Id == Guid.Empty) return NotAuthenticated(context);

        var uncategorized = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == person.Id && x.PersonalCategory == null)
            .ToListAsync(ct);
        var classified = 0;
        foreach (var transaction in uncategorized)
        {
            var suggestion = CategoryClassifier.Suggest(transaction.Description, transaction.SignedAmount, transaction.Type);
            if (transaction.SuggestCategory(suggestion)) classified++;
        }
        if (classified > 0) await db.SaveChangesAsync(ct);
        return Results.Ok(new { classificadas = classified, semSugestao = uncategorized.Count - classified });
    }

    /// <summary>Looks up BrasilAPI for descriptions that contain a CNPJ (results are cached in the database).</summary>
    private static async Task<IResult> EnrichMerchantsAsync(
        AssistantDbContext db, ICurrentPerson person, CnpjEnrichmentService enrichment,
        HttpContext context, CancellationToken ct)
    {
        if (person.Id == Guid.Empty) return NotAuthenticated(context);

        var descriptions = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == person.Id)
            .Select(x => x.Description)
            .Distinct()
            .ToListAsync(ct);
        var enriched = 0;
        foreach (var description in descriptions)
        {
            if (await enrichment.EnrichAsync(description, ct) is not null) enriched++;
        }
        return Results.Ok(new { enriquecidos = enriched, analisados = descriptions.Count });
    }

    private static async Task<IResult> ListCategoryRulesAsync(AssistantDbContext db, CancellationToken ct)
    {
        var rules = await db.MerchantCategoryRules
            .OrderBy(x => x.MerchantKey)
            .Select(x => new { id = x.Id, estabelecimento = x.MerchantKey, categoria = x.Category })
            .ToListAsync(ct);
        return Results.Ok(new { regras = rules });
    }

    /// <summary>Applies the learned rules to transactions that still have no category.</summary>
    private static async Task<IResult> ReapplyCategoryRulesAsync(
        AssistantDbContext db, ICurrentPerson person, CancellationToken ct)
    {
        var rules = await db.MerchantCategoryRules
            .ToDictionaryAsync(x => x.MerchantKey, x => x.Category, StringComparer.Ordinal, ct);
        var uncategorized = await db.OpenFinanceTransactions
            .Where(x => x.PersonId == person.Id && x.PersonalCategory == null)
            .ToListAsync(ct);
        var applied = 0;
        foreach (var transaction in uncategorized)
        {
            var key = PersonalCategories.RuleKey(transaction.Description);
            if (key is not null && rules.TryGetValue(key, out var category)
                && transaction.SuggestCategory(category)) applied++;
        }
        if (applied > 0) await db.SaveChangesAsync(ct);
        return Results.Ok(new { aplicadas = applied });
    }

    private static async Task<IResult> DeleteCategoryRuleAsync(
        Guid id, AssistantDbContext db, HttpContext context, CancellationToken ct)
    {
        var rule = await db.MerchantCategoryRules.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (rule is null) return NotFound(context, "A regra de categoria não foi encontrada.");

        db.MerchantCategoryRules.Remove(rule);
        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
