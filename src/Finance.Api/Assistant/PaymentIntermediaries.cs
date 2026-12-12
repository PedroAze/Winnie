namespace Finance.Api.Assistant;

/// <summary>
/// Companies that process the payment on behalf of the seller (Mercado Pago, PicPay...).
/// Their name on the bill says nothing about what was bought: behind "MERCADO PAGO" there
/// may be a bakery, a Mercado Livre seller or a PIX to a person.
/// </summary>
internal static class PaymentIntermediaries
{
    // Already normalized words (no accents, lowercase). "pag" and "mp" are the prefixes
    // PagSeguro and Mercado Pago put on the card bill ("PAG*LOJA", "MP *LOJA").
    private static readonly string[][] Names =
    [
        ["mercado", "pago"], ["mercadopago"], ["mercado", "livre"], ["mercadolivre"], ["mp"],
        ["picpay"], ["pagseguro"], ["pagbank"], ["pag"], ["sumup"], ["paypal"],
    ];

    // Statement words that identify nobody: "PIX ENVIADO MERCADO PAGO" is still only the intermediary.
    private static readonly HashSet<string> GenericWords = new(StringComparer.Ordinal)
    {
        "pix", "ted", "doc", "compra", "pagamento", "enviado", "enviada", "recebido", "recebida", "debito", "credito",
    };

    /// <summary>"MP *POSTO SHELL" → ["posto", "shell"]: removes the intermediary and keeps the seller.</summary>
    public static string[] WithoutIntermediaries(IReadOnlyList<string> words)
    {
        var remaining = new List<string>(words.Count);
        for (var i = 0; i < words.Count;)
        {
            var name = Names.FirstOrDefault(name => StartsAt(words, i, name));
            if (name is null) remaining.Add(words[i++]);
            else i += name.Length;
        }
        return remaining.ToArray();
    }

    /// <summary>
    /// True when the description has an intermediary and nothing that identifies the seller
    /// ("MERCADO PAGO 1234"). False for "MERCADOPAGO*PADARIAZE".
    /// </summary>
    public static bool HidesTheSeller(string description)
    {
        var words = PersonalCategories.Words(description);
        var remaining = WithoutIntermediaries(words);
        return remaining.Length < words.Length
            && remaining.All(word => word.All(char.IsDigit) || GenericWords.Contains(word));
    }

    private static bool StartsAt(IReadOnlyList<string> words, int start, string[] name)
        => start + name.Length <= words.Count
            && name.Select((part, i) => words[start + i] == part).All(matched => matched);
}
