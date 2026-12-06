namespace Finance.Api.Assistente;

/// <summary>
/// Empresas que processam o pagamento no lugar do vendedor (Mercado Pago, PicPay...).
/// O nome delas na fatura não diz o que foi comprado: atrás de "MERCADO PAGO" pode
/// estar uma padaria, um vendedor do Mercado Livre ou um PIX para uma pessoa.
/// </summary>
internal static class IntermediariosPagamento
{
    // Palavras já normalizadas (sem acento, minúsculas). "pag" e "mp" são os prefixos
    // que PagSeguro e Mercado Pago põem na fatura do cartão ("PAG*LOJA", "MP *LOJA").
    private static readonly string[][] Nomes =
    [
        ["mercado", "pago"], ["mercadopago"], ["mercado", "livre"], ["mercadolivre"], ["mp"],
        ["picpay"], ["pagseguro"], ["pagbank"], ["pag"], ["sumup"], ["paypal"],
    ];

    // Palavras de extrato que não identificam ninguém: "PIX ENVIADO MERCADO PAGO"
    // continua sendo só o intermediário.
    private static readonly HashSet<string> PalavrasGenericas = new(StringComparer.Ordinal)
    {
        "pix", "ted", "doc", "compra", "pagamento", "enviado", "enviada", "recebido", "recebida", "debito", "credito",
    };

    /// <summary>"MP *POSTO SHELL" → ["posto", "shell"]: tira o intermediário e deixa o vendedor.</summary>
    public static string[] SemIntermediarios(IReadOnlyList<string> palavras)
    {
        var restantes = new List<string>(palavras.Count);
        for (var i = 0; i < palavras.Count;)
        {
            var nome = Nomes.FirstOrDefault(nome => ComecaEm(palavras, i, nome));
            if (nome is null) restantes.Add(palavras[i++]);
            else i += nome.Length;
        }
        return restantes.ToArray();
    }

    /// <summary>
    /// Verdadeiro quando a descrição tem um intermediário e nada que identifique o
    /// vendedor ("MERCADO PAGO 1234"). Falso para "MERCADOPAGO*PADARIAZE".
    /// </summary>
    public static bool EscondeOVendedor(string descricao)
    {
        var palavras = CategoriasPessoais.Palavras(descricao);
        var restantes = SemIntermediarios(palavras);
        return restantes.Length < palavras.Length
            && restantes.All(palavra => palavra.All(char.IsDigit) || PalavrasGenericas.Contains(palavra));
    }

    private static bool ComecaEm(IReadOnlyList<string> palavras, int inicio, string[] nome)
        => inicio + nome.Length <= palavras.Count
            && nome.Select((parte, i) => palavras[inicio + i] == parte).All(casou => casou);
}
