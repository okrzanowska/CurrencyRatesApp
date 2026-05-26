using CurrencyRatesApi.Data;
using CurrencyRatesApi.Models;
using CurrencyRatesApi.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Reqnroll;

namespace CurrencyRatesApi.BddTests.StepDefinitions;

/// <summary>
/// Kroki BDD dla scenariuszy pobierania kursów walut z API NBP.
/// </summary>
[Binding]
public class FetchingRatesSteps
{
    private AppDbContext      _db      = null!;
    private CurrencyService   _service = null!;
    private Mock<INbpApiService> _nbpMock = null!;

    private int        _savedCount;
    private Exception? _thrownException;

    [BeforeScenario]
    public void BeforeScenario()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db      = new AppDbContext(options);
        _nbpMock = new Mock<INbpApiService>();
        _service = new CurrencyService(_db, _nbpMock.Object);
    }

    // ------------------------------------------------------------------ Given

    [Given("API NBP zwraca kursy dla daty {string}")]
    public void GivenApiNbpZwracaKursy(string dateStr)
    {
        var date = DateOnly.Parse(dateStr);

        _nbpMock.Setup(n => n.FetchRatesForDateAsync(date))
            .ReturnsAsync(
            [
                new NbpTableResponse("A", "001/A/NBP/2026", dateStr,
                [
                    new NbpCurrencyRate("dolar amerykański", "USD", 3.65m),
                    new NbpCurrencyRate("euro",              "EUR", 4.23m),
                    new NbpCurrencyRate("frank szwajcarski", "CHF", 4.65m),
                ])
            ]);
    }

    [Given("API NBP zwraca błąd 404 dla daty {string}")]
    public void GivenApiNbpZwracaBladDlaDate(string dateStr)
    {
        var date = DateOnly.Parse(dateStr);

        _nbpMock.Setup(n => n.FetchRatesForDateAsync(date))
            .ThrowsAsync(new NbpNoDataException(
                $"NBP nie opublikował kursów dla daty {date:dd.MM.yyyy} (to weekend). " +
                "Wybierz dzień roboczy (poniedziałek-piątek)."));
    }

    [Given("w bazie istnieją kursy dla daty {string}")]
    public async Task GivenWBazieIstniejuKursy(string dateStr)
    {
        var date = DateOnly.Parse(dateStr);

        // Seedujemy te same waluty, które mock będzie zwracał - żeby test duplikatów działał poprawnie
        _db.CurrencyRates.AddRange(
            new CurrencyRate { CurrencyCode = "USD", CurrencyName = "dolar amerykański", Mid = 3.65m, EffectiveDate = date },
            new CurrencyRate { CurrencyCode = "EUR", CurrencyName = "euro",              Mid = 4.23m, EffectiveDate = date },
            new CurrencyRate { CurrencyCode = "CHF", CurrencyName = "frank szwajcarski", Mid = 4.65m, EffectiveDate = date }
        );
        await _db.SaveChangesAsync();
    }

    // ------------------------------------------------------------------ When

    [When("użytkownik wysyła żądanie pobrania kursów dla daty {string}")]
    public async Task WhenUzytkownikPobiera(string dateStr)
    {
        var date = DateOnly.Parse(dateStr);
        try
        {
            _savedCount = await _service.FetchAndSaveRatesAsync(date);
        }
        catch (Exception ex)
        {
            _thrownException = ex;
        }
    }

    // ------------------------------------------------------------------ Then

    [Then("w bazie danych istnieją kursy dla daty {string}")]
    public async Task ThenWBazieIstniejuKursy(string dateStr)
    {
        var date  = DateOnly.Parse(dateStr);
        var count = await _db.CurrencyRates.CountAsync(r => r.EffectiveDate == date);
        Assert.That(count, Is.GreaterThan(0));
    }

    [Then("liczba zapisanych kursów jest większa od zera")]
    public void ThenLiczbaZapisanychWieksza()
        => Assert.That(_savedCount, Is.GreaterThan(0));

    [Then("aplikacja zgłasza wyjątek NbpNoDataException")]
    public void ThenWyjatekNbpNoData()
        => Assert.That(_thrownException, Is.InstanceOf<NbpNoDataException>());

    [Then("komunikat błędu zawiera słowo {string}")]
    public void ThenKomunikatZawiera(string word)
        => Assert.That(_thrownException?.Message, Does.Contain(word));

    [Then("liczba nowo zapisanych kursów wynosi 0")]
    public void ThenLiczbaNowoZapisanych()
        => Assert.That(_savedCount, Is.EqualTo(0));
}
