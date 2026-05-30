using CurrencyRatesApi.Data;
using CurrencyRatesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRatesApi.Services;

/// <summary>
/// Implementacja serwisu kursów walut.
/// Odpowiada za zapis/odczyt kursów w bazie danych oraz pobieranie ich z API NBP.
/// </summary>
public class CurrencyService : ICurrencyService
{
    private readonly AppDbContext _db;
    private readonly INbpApiService _nbp;

    public CurrencyService(AppDbContext db, INbpApiService nbp)
    {
        _db = db;
        _nbp = nbp;
    }

    public Task<List<CurrencyRate>> GetAllRatesAsync() =>
        _db.CurrencyRates
           .OrderByDescending(r => r.EffectiveDate)
           .ToListAsync();

    public Task<List<CurrencyRate>> GetRatesByDateAsync(DateOnly date) =>
        _db.CurrencyRates
           .Where(r => r.EffectiveDate == date)
           .OrderBy(r => r.CurrencyCode)
           .ToListAsync();

    public Task<List<CurrencyRate>> GetRatesByYearAsync(int year) =>
        _db.CurrencyRates
           .Where(r => r.EffectiveDate.Year == year)
           .OrderBy(r => r.EffectiveDate).ThenBy(r => r.CurrencyCode)
           .ToListAsync();

    public Task<List<CurrencyRate>> GetRatesByQuarterAsync(int year, int quarter)
    {
        // Obliczamy zakres miesięcy dla danego kwartału
        int startMonth = (quarter - 1) * 3 + 1;
        int endMonth   = startMonth + 2;

        return _db.CurrencyRates
                  .Where(r => r.EffectiveDate.Year == year
                           && r.EffectiveDate.Month >= startMonth
                           && r.EffectiveDate.Month <= endMonth)
                  .OrderBy(r => r.EffectiveDate).ThenBy(r => r.CurrencyCode)
                  .ToListAsync();
    }

    public Task<List<CurrencyRate>> GetRatesByMonthAsync(int year, int month) =>
        _db.CurrencyRates
           .Where(r => r.EffectiveDate.Year == year && r.EffectiveDate.Month == month)
           .OrderBy(r => r.EffectiveDate).ThenBy(r => r.CurrencyCode)
           .ToListAsync();

    public async Task<List<AggregatedRate>> GetAvgRatesByYearAsync(int year) =>
        await Aggregate(
            _db.CurrencyRates.Where(r => r.EffectiveDate.Year == year),
            year, null, null);

    public async Task<List<AggregatedRate>> GetAvgRatesByQuarterAsync(int year, int quarter)
    {
        int startMonth = (quarter - 1) * 3 + 1;
        int endMonth   = startMonth + 2;
        return await Aggregate(
            _db.CurrencyRates.Where(r => r.EffectiveDate.Year  == year
                                      && r.EffectiveDate.Month >= startMonth
                                      && r.EffectiveDate.Month <= endMonth),
            year, quarter, null);
    }

    public async Task<List<AggregatedRate>> GetAvgRatesByMonthAsync(int year, int month) =>
        await Aggregate(
            _db.CurrencyRates.Where(r => r.EffectiveDate.Year  == year
                                      && r.EffectiveDate.Month == month),
            year, null, month);

    /// <summary>
    /// Grupuje zapytanie po kodzie waluty i zwraca statystyki AVG/MIN/MAX.
    /// </summary>
    private static async Task<List<AggregatedRate>> Aggregate(
        IQueryable<CurrencyRate> query, int year, int? quarter, int? month) =>
        await query
            .GroupBy(r => new { r.CurrencyCode, r.CurrencyName })
            .Select(g => new AggregatedRate
            {
                CurrencyCode = g.Key.CurrencyCode,
                CurrencyName = g.Key.CurrencyName,
                AvgMid       = g.Average(r => r.Mid),
                MinMid       = g.Min(r => r.Mid),
                MaxMid       = g.Max(r => r.Mid),
                SampleCount  = g.Count(),
                Year         = year,
                Quarter      = quarter,
                Month        = month,
            })
            .OrderBy(r => r.CurrencyCode)
            .ToListAsync();

    public async Task<FetchRangeResult> FetchAndSaveRatesForRangeAsync(DateOnly startDate, DateOnly endDate)
    {
        int saved   = 0;
        int skipped = 0;
        var today   = DateOnly.FromDateTime(DateTime.UtcNow.Date);

        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            // Pomijamy weekendy i daty przyszłe
            if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || date > today)
            {
                skipped++;
                continue;
            }

            try
            {
                int count = await FetchAndSaveRatesAsync(date);
                saved += count;
            }
            catch (NbpNoDataException)
            {
                // Święto lub dzień bez publikacji NBP - pomijamy
                skipped++;
            }
        }

        return new FetchRangeResult(saved, skipped);
    }

    public async Task<int> FetchAndSaveRatesAsync(DateOnly date)
    {
        var tables = await _nbp.FetchRatesForDateAsync(date);
        int saved = 0;

        foreach (var table in tables)
        {
            foreach (var rate in table.Rates)
            {
                // Pomijamy duplikaty - ten sam kurs na tę samą datę już istnieje
                bool exists = await _db.CurrencyRates
                    .AnyAsync(r => r.CurrencyCode == rate.Code && r.EffectiveDate == date);

                if (!exists)
                {
                    _db.CurrencyRates.Add(new CurrencyRate
                    {
                        CurrencyCode   = rate.Code,
                        CurrencyName   = rate.Currency,
                        Mid            = rate.Mid,
                        EffectiveDate  = date
                    });
                    saved++;
                }
            }
        }

        await _db.SaveChangesAsync();
        return saved;
    }
}
