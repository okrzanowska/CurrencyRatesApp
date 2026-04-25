namespace CurrencyRatesApi.Models;

/// <summary>
/// Encja reprezentująca kurs waluty dla danego dnia roboczego.
/// </summary>
public class CurrencyRate
{
    public int Id { get; set; }

    /// <summary>Trzyliterowy kod ISO waluty (np. "USD", "EUR").</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>Pełna nazwa waluty (np. "dolar amerykański").</summary>
    public string CurrencyName { get; set; } = string.Empty;

    /// <summary>Średni kurs NBP (tabela A).</summary>
    public decimal Mid { get; set; }

    /// <summary>Data obowiązywania kursu.</summary>
    public DateOnly EffectiveDate { get; set; }

    // Kolumny pochodne - ułatwiają filtrowanie bez wyrażeń w SQL
    public int Year    => EffectiveDate.Year;
    public int Quarter => (EffectiveDate.Month - 1) / 3 + 1;
    public int Month   => EffectiveDate.Month;
}
