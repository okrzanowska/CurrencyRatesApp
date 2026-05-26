using CurrencyRatesApi.Data;
using CurrencyRatesApi.Models;
using CurrencyRatesApi.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Reqnroll;

namespace CurrencyRatesApi.BddTests.StepDefinitions;

/// <summary>
/// Kroki BDD dla scenariuszy filtrowania kursów walut według zakresu dat.
/// </summary>
[Binding]
public class QueryingRatesSteps
{
    private AppDbContext    _db      = null!;
    private CurrencyService _service = null!;

    private List<CurrencyRate> _results = [];

    [BeforeScenario]
    public void BeforeScenario()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _service = new CurrencyService(_db, new Mock<INbpApiService>().Object);
    }

    // ------------------------------------------------------------------ Given

    [Given("w bazie danych istnieją kursy dla dat {string}, {string} i {string}")]
    public async Task GivenWBazieIstniejuKursyDlaTrzechDat(string d1, string d2, string d3)
    {
        foreach (var dateStr in new[] { d1, d2, d3 })
        {
            var date = DateOnly.Parse(dateStr);
            _db.CurrencyRates.AddRange(
                new CurrencyRate { CurrencyCode = "USD", CurrencyName = "dolar amerykański", Mid = 3.65m, EffectiveDate = date },
                new CurrencyRate { CurrencyCode = "EUR", CurrencyName = "euro",              Mid = 4.23m, EffectiveDate = date }
            );
        }
        await _db.SaveChangesAsync();
    }

    // ------------------------------------------------------------------ When

    [When("użytkownik pobiera kursy dla daty {string}")]
    public async Task WhenPobieraDlaDate(string dateStr)
    {
        var date = DateOnly.Parse(dateStr);
        _results = await _service.GetRatesByDateAsync(date);
    }

    [When("użytkownik pobiera kursy dla roku {int}")]
    public async Task WhenPobieraDlaRoku(int year)
        => _results = await _service.GetRatesByYearAsync(year);

    [When("użytkownik pobiera kursy dla kwartału {int} roku {int}")]
    public async Task WhenPobieraDlaKwartalu(int quarter, int year)
        => _results = await _service.GetRatesByQuarterAsync(year, quarter);

    [When("użytkownik pobiera kursy dla miesiąca {int} roku {int}")]
    public async Task WhenPobieraDlaMiesiaca(int month, int year)
        => _results = await _service.GetRatesByMonthAsync(year, month);

    // ------------------------------------------------------------------ Then

    [Then("wyniki zawierają wyłącznie rekordy z datą {string}")]
    public void ThenWynikiMajaDatę(string dateStr)
    {
        var date = DateOnly.Parse(dateStr);
        Assert.That(_results.All(r => r.EffectiveDate == date), Is.True);
    }

    [Then("wszystkie wyniki mają rok {int}")]
    public void ThenWynikiMajaRok(int year)
        => Assert.That(_results.All(r => r.EffectiveDate.Year == year), Is.True);

    [Then("wszystkie wyniki mają miesiąc z zakresu {int} do {int}")]
    public void ThenWynikiMajaMiesiacZZakresu(int from, int to)
        => Assert.That(_results.All(r => r.EffectiveDate.Month >= from && r.EffectiveDate.Month <= to), Is.True);

    [Then("wszystkie wyniki mają miesiąc {int} i rok {int}")]
    public void ThenWynikiMajaMiesiacIRok(int month, int year)
        => Assert.That(_results.All(r => r.EffectiveDate.Month == month && r.EffectiveDate.Year == year), Is.True);

    [Then("wyniki nie są puste")]
    public void ThenWynikiNieSaPuste()
        => Assert.That(_results, Is.Not.Empty);

    [Then("wyniki są puste")]
    public void ThenWynikiSaPuste()
        => Assert.That(_results, Is.Empty);
}
