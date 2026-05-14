namespace CurrencyRatesApi.Models;

/// <summary>
/// DTO zwracany przez endpointy /avg - średni, minimalny i maksymalny kurs
/// waluty w zadanym okresie (rok / kwartał / miesiąc).
/// </summary>
public class AggregatedRate
{
    public string CurrencyCode { get; set; } = string.Empty;
    public string CurrencyName { get; set; } = string.Empty;

    /// <summary>Średni kurs (zaokrąglony do 4 miejsc).</summary>
    public decimal AvgMid { get; set; }

    /// <summary>Minimalny kurs w okresie.</summary>
    public decimal MinMid { get; set; }

    /// <summary>Maksymalny kurs w okresie.</summary>
    public decimal MaxMid { get; set; }

    /// <summary>Liczba dni roboczych, na podstawie których wyliczono statystyki.</summary>
    public int SampleCount { get; set; }

    public int  Year    { get; set; }
    public int? Quarter { get; set; }
    public int? Month   { get; set; }
}
