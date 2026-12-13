using System.Globalization;

namespace Finance.Mobile.Core.Presentation;

/// <summary>
/// How a money amount is written on screen: "1.234,56 BRL", or a mask when the person hid the values.
/// </summary>
/// <remarks>
/// The old Android screens repeat this format in six places; new screens use only this one.
/// The currency goes as a code after the number because an account may not be in reais.
/// </remarks>
public static class AmountText
{
    public const string Mask = "••••";

    private static readonly CultureInfo Brazilian = CultureInfo.GetCultureInfo("pt-BR");

    public static string Format(decimal amount, string currency, bool hidden = false) =>
        hidden ? Mask : $"{amount.ToString("N2", Brazilian)} {currency}";
}
