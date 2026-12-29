using System.Globalization;

namespace Gora.Core.Services;

public static class Peso
{
    public static string Format(decimal amount) =>
        "₱" + amount.ToString("#,##0.##", CultureInfo.InvariantCulture);
}
