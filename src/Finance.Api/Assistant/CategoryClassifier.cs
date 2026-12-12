namespace Finance.Api.Assistant;

/// <summary>
/// Local, explainable and conservative suggestions. They never replace a category the
/// person already chose in the app.
/// </summary>
/// <remarks>
/// Terms are compared as <b>whole words</b>, after removing accents and case: "tim" matches
/// "TIM S/A" but not "estimativa". A trailing "*" marks a stem: "supermerc*" matches
/// "supermercado". Terms with more than one word ("uber eats") need the words in sequence.
/// Rule order matters: the first match wins, which is why food ("uber eats") comes
/// before transport ("uber"). Payment intermediary names are ignored
/// (<see cref="PaymentIntermediaries"/>).
/// </remarks>
internal static class CategoryClassifier
{
    private const string ProviderTransferType = "TRANSFER";

    private sealed record Rule(string Category, string[] Terms, bool IncomingOnly = false);

    // Terms are Portuguese because they match Brazilian bank statements.
    private static readonly Rule[] Rules =
    [
        new(PersonalCategories.Food, ["ifood", "uber eats", "rappi", "mercado", "supermerc*", "restaurante*", "lanch*", "padaria", "acougue"]),
        new(PersonalCategories.Transport, ["uber", "99", "metro", "onibus", "posto", "combust*", "shell", "ipiranga"]),
        new(PersonalCategories.Subscriptions, ["netflix", "spotify", "youtube", "prime video", "disney*", "hbo", "steam", "playstation"]),
        new(PersonalCategories.Housing, ["aluguel", "condominio", "energia", "enel", "cemig", "sabesp", "copasa", "internet", "vivo", "claro", "tim"]),
        new(PersonalCategories.Health, ["farmacia*", "drogaria*", "hospital", "clinica*", "consulta", "odonto*"]),
        new(PersonalCategories.Education, ["escola", "faculdade", "curso*", "udemy", "alura", "livraria"]),
        new(PersonalCategories.Leisure, ["cinema", "teatro", "show", "bar", "viagem", "hotel", "airbnb"]),
        // No "pagamento": on an incoming transaction it may be a sale, a refund or someone's PIX.
        new(PersonalCategories.Salary, ["salario", "provento*"], IncomingOnly: true),
        new(PersonalCategories.Investments, ["invest*", "tesouro", "cdb", "renda fixa", "corretora"]),
    ];

    public static string? Suggest(string description, decimal signedAmount, string? type)
    {
        if (string.Equals(type, ProviderTransferType, StringComparison.OrdinalIgnoreCase))
            return PersonalCategories.Transfer;

        // The intermediary name says nothing about the purchase ("mercado" in "MERCADO PAGO"
        // is not a supermarket); the seller that comes after it still counts.
        var words = PaymentIntermediaries.WithoutIntermediaries(PersonalCategories.Words(description));
        return Rules
            .Where(rule => !rule.IncomingOnly || signedAmount > 0m)
            .FirstOrDefault(rule => rule.Terms.Any(term => ContainsTerm(words, term)))
            ?.Category;
    }

    private static bool ContainsTerm(string[] words, string term)
    {
        var parts = term.Split(' ');
        for (var start = 0; start + parts.Length <= words.Length; start++)
        {
            var allMatch = true;
            for (var i = 0; i < parts.Length && allMatch; i++)
                allMatch = MatchesWord(words[start + i], parts[i]);
            if (allMatch) return true;
        }
        return false;
    }

    private static bool MatchesWord(string word, string part)
        => part.EndsWith('*')
            ? word.StartsWith(part[..^1], StringComparison.Ordinal)
            : word == part;
}
