using CurrencyRatesApi.Models;

namespace CurrencyRatesApi.Services;

/// <summary>
/// Interfejs klienta API NBP - umożliwia mockowanie w testach jednostkowych.
/// </summary>
public interface INbpApiService
{
    /// <summary>Pobiera wszystkie kursy walut z tabeli A dla podanej daty roboczej.</summary>
    Task<List<NbpTableResponse>> FetchRatesForDateAsync(DateOnly date);
}
