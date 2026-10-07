using Finance.Domain.Exceptions;

namespace Finance.Domain.Entities;

public sealed class Conta
{
    public string Titular { get; private set; }
    public decimal Saldo { get; private set; }

    public Conta(string titular)
    {
        ArgumentNullException.ThrowIfNull(titular);
        if (string.IsNullOrWhiteSpace(titular))
        {
            throw new ArgumentException("O titular deve possuir um nome.", nameof(titular));
        }

        Titular = titular.Trim();
        Saldo = 0m;
    }
    public static Conta Restaurar(string titular, decimal saldo)
    {
        ArgumentNullException.ThrowIfNull(titular);
        if (string.IsNullOrWhiteSpace(titular) || titular != titular.Trim())
            throw new ArgumentException("O titular armazenado deve estar normalizado.", nameof(titular));
        var centavos = (saldo - decimal.Truncate(saldo)) * 100m;
        if (saldo < 0m || centavos != decimal.Truncate(centavos))
            throw new ArgumentOutOfRangeException(nameof(saldo), "O saldo armazenado é inválido.");
        return new Conta(titular) { Saldo = saldo };
    }

    public void Depositar(decimal valor)
    {
        ValidarValor(valor);

        var inteiroSaldo = decimal.Truncate(Saldo);
        var inteiroValor = decimal.Truncate(valor);
        var somaFracoes = (Saldo - inteiroSaldo) + (valor - inteiroValor);
        var transporte = decimal.Truncate(somaFracoes);
        var inteiro = inteiroSaldo + inteiroValor + transporte;
        var fracao = somaFracoes - transporte;

        Saldo = RecomporExatamente(inteiro, fracao);
    }

    public void Sacar(decimal valor)
    {
        ValidarValor(valor);
        if (valor > Saldo)
            throw new SaldoInsuficienteException();

        var inteiroSaldo = decimal.Truncate(Saldo);
        var inteiroValor = decimal.Truncate(valor);
        var inteiro = inteiroSaldo - inteiroValor;
        var fracao = (Saldo - inteiroSaldo) - (valor - inteiroValor);
        if (fracao < 0m)
        {
            inteiro -= 1m;
            fracao += 1m;
        }

        Saldo = RecomporExatamente(inteiro, fracao);
    }

    private static void ValidarValor(decimal valor)
    {
        if (valor <= 0m)
            throw new ArgumentOutOfRangeException(nameof(valor), valor, "O valor deve ser positivo.");

        // Multiplicar somente a fração evita limitar valores inteiros válidos.
        var centavos = (valor - decimal.Truncate(valor)) * 100m;
        if (centavos != decimal.Truncate(centavos))
            throw new ArgumentOutOfRangeException(nameof(valor), valor, "O valor não pode conter fração de centavo.");
    }

    private static decimal RecomporExatamente(decimal inteiro, decimal fracao)
    {
        if (inteiro == decimal.MaxValue && fracao > 0m)
            throw new OverflowException("O saldo excederia a capacidade numérica.");

        // A soma nativa pode arredondar silenciosamente perto do limite de decimal.
        var resultado = inteiro + fracao;
        var inteiroObtido = decimal.Truncate(resultado);
        if (inteiroObtido != inteiro || resultado - inteiroObtido != fracao)
            throw new PrecisaoMonetariaException();

        return resultado;
    }
}
