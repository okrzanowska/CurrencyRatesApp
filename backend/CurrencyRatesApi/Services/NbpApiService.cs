using CurrencyRatesApi.Models;
using System.Text.Json;

namespace CurrencyRatesApi.Services;

/// <summary>
/// Klient HTTP do API NBP (https://api.nbp.pl).
/// Używa tabeli A - średnie kursy walut.
/// </summary>
public class NbpApiService : INbpApiService
{
    private readonly HttpClient _http;

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public NbpApiService(HttpClient http)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://api.nbp.pl/api/");
    }

    public async Task<List<NbpTableResponse>> FetchRatesForDateAsync(DateOnly date)
    {
        // Endpoint: /api/exchangerates/tables/A/{date}/?format=json
        var url = $"exchangerates/tables/A/{date:yyyy-MM-dd}/?format=json";
        var response = await _http.GetAsync(url);

        // NBP zwraca 404 dla weekendów i dni wolnych od pracy
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            var dayOfWeek = date.DayOfWeek;
            var hint = dayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
                ? "to weekend"
                : "to dzień wolny od pracy";
            throw new NbpNoDataException(
                $"NBP nie opublikował kursów dla daty {date:dd.MM.yyyy} ({hint}). " +
                $"Wybierz dzień roboczy (poniedziałek-piątek).");
        }

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<NbpTableResponse>>(json, JsonOpts)
               ?? [];
    }
}
