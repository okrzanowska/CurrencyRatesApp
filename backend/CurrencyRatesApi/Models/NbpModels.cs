namespace CurrencyRatesApi.Models;

/// <summary>
/// Odpowiedź z API NBP - jedna tabela kursów (np. tabela A).
/// Mapowanie JSON → C# z System.Text.Json (PropertyNameCaseInsensitive).
/// </summary>
public record NbpTableResponse(
    string Table,
    string No,
    string EffectiveDate,
    List<NbpCurrencyRate> Rates
);

/// <summary>Pojedynczy kurs waluty z tabeli NBP.</summary>
public record NbpCurrencyRate(
    string Currency,
    string Code,
    decimal Mid
);
