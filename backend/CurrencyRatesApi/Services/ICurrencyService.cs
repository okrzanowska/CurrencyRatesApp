using CurrencyRatesApi.Models;

namespace CurrencyRatesApi.Services;

/// <summary>
/// Kontrakt serwisu kursów walut - oddziela logikę biznesową od kontrolera.
/// </summary>
public interface ICurrencyService
{
    Task<List<CurrencyRate>> GetAllRatesAsync();
    Task<List<CurrencyRate>> GetRatesByDateAsync(DateOnly date);
    Task<List<CurrencyRate>> GetRatesByYearAsync(int year);
    Task<List<CurrencyRate>> GetRatesByQuarterAsync(int year, int quarter);
    Task<List<CurrencyRate>> GetRatesByMonthAsync(int year, int month);

    // --- Agregaty (AVG / MIN / MAX) ---
    Task<List<AggregatedRate>> GetAvgRatesByYearAsync(int year);
    Task<List<AggregatedRate>> GetAvgRatesByQuarterAsync(int year, int quarter);
    Task<List<AggregatedRate>> GetAvgRatesByMonthAsync(int year, int month);

    /// <summary>Pobiera dane z API NBP i zapisuje nowe kursy do bazy. Zwraca liczbę zapisanych rekordów.</summary>
    Task<int> FetchAndSaveRatesAsync(DateOnly date);

    /// <summary>
    /// Pobiera dane z API NBP dla zakresu dat (dni robocze).
    /// Weekendy, święta i daty przyszłe są automatycznie pomijane.
    /// </summary>
    Task<FetchRangeResult> FetchAndSaveRatesForRangeAsync(DateOnly startDate, DateOnly endDate);
}
