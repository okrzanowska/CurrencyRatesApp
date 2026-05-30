namespace CurrencyRatesApi.Models;

/// <summary>
/// Wynik pobierania kursów za zakres dat z API NBP.
/// </summary>
public record FetchRangeResult(int Saved, int Skipped);
