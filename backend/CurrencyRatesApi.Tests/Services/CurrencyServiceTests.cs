using CurrencyRatesApi.Data;
using CurrencyRatesApi.Models;
using CurrencyRatesApi.Services;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace CurrencyRatesApi.Tests.Services;

/// <summary>
/// Testy jednostkowe serwisu CurrencyService.
/// Baza danych - InMemory (nie wymaga PostgreSQL).
/// API NBP - mockowane przez INbpApiService.
/// </summary>
[TestFixture]
public class CurrencyServiceTests
{
    private AppDbContext _db = null!;
    private Mock<INbpApiService> _nbpMock = null!;
    private CurrencyService _service = null!;

    [SetUp]
    public void SetUp()
    {
        // Każdy test dostaje świeżą bazę danych InMemory z unikalną nazwą
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db      = new AppDbContext(options);
        _nbpMock = new Mock<INbpApiService>();
        _service = new CurrencyService(_db, _nbpMock.Object);
    }

    [TearDown]
    public void TearDown() => _db.Dispose();

    // --- GetAllRatesAsync ---

    [Test]
    public async Task GetAllRatesAsync_ReturnsAllSavedRates()
    {
        // Arrange
        await SeedRatesAsync(
            ("USD", 4.10m, new DateOnly(2024, 1, 15)),
            ("EUR", 4.30m, new DateOnly(2024, 1, 16))
        );

        // Act
        var result = await _service.GetAllRatesAsync();

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task GetAllRatesAsync_EmptyDb_ReturnsEmptyList()
    {
        var result = await _service.GetAllRatesAsync();

        Assert.That(result, Is.Empty);
    }

    // --- GetRatesByDateAsync ---

    [Test]
    public async Task GetRatesByDateAsync_ReturnsOnlyRatesForThatDate()
    {
        // Arrange
        var target = new DateOnly(2024, 1, 15);
        await SeedRatesAsync(
            ("USD", 4.10m, target),
            ("EUR", 4.30m, new DateOnly(2024, 1, 16)) // inny dzień
        );

        // Act
        var result = await _service.GetRatesByDateAsync(target);

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].CurrencyCode, Is.EqualTo("USD"));
    }

    // --- GetRatesByYearAsync ---

    [Test]
    public async Task GetRatesByYearAsync_ReturnsOnlyRatesFromThatYear()
    {
        // Arrange
        await SeedRatesAsync(
            ("USD", 4.10m, new DateOnly(2024, 6, 1)),
            ("USD", 4.20m, new DateOnly(2023, 6, 1)) // inny rok
        );

        // Act
        var result = await _service.GetRatesByYearAsync(2024);

        // Assert - tylko kurs z 2024
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].EffectiveDate.Year, Is.EqualTo(2024));
    }

    // --- GetRatesByQuarterAsync ---

    [Test]
    [TestCase(1, 1, 3)]  // Q1: styczeń-marzec
    [TestCase(2, 4, 6)]  // Q2: kwiecień-czerwiec
    [TestCase(3, 7, 9)]  // Q3: lipiec-wrzesień
    [TestCase(4, 10, 12)] // Q4: październik-grudzień
    public async Task GetRatesByQuarterAsync_ReturnsCorrectMonths(
        int quarter, int firstMonth, int lastMonth)
    {
        // Arrange - po jednym kursie na każdy miesiąc roku 2024
        var rates = Enumerable.Range(1, 12)
            .Select(m => ("USD", 4.0m + m * 0.01m, new DateOnly(2024, m, 15)))
            .ToArray();
        await SeedRatesAsync(rates);

        // Act
        var result = await _service.GetRatesByQuarterAsync(2024, quarter);

        // Assert - tylko miesiące należące do kwartału
        Assert.That(result.Count, Is.EqualTo(3));
        Assert.That(result.All(r => r.EffectiveDate.Month >= firstMonth
                                 && r.EffectiveDate.Month <= lastMonth), Is.True);
    }

    // --- FetchAndSaveRatesAsync ---

    [Test]
    public async Task FetchAndSaveRatesAsync_SavesNewRates_AndReturnsCount()
    {
        // Arrange
        var date = new DateOnly(2024, 1, 15);
        _nbpMock.Setup(n => n.FetchRatesForDateAsync(date))
                .ReturnsAsync([BuildNbpResponse(date, ("USD", 4.10m), ("EUR", 4.30m))]);

        // Act
        int saved = await _service.FetchAndSaveRatesAsync(date);

        // Assert
        Assert.That(saved, Is.EqualTo(2));
        Assert.That(await _db.CurrencyRates.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task FetchAndSaveRatesAsync_SkipsDuplicates()
    {
        // Arrange - USD dla tej daty już jest w bazie
        var date = new DateOnly(2024, 1, 15);
        await SeedRatesAsync(("USD", 4.10m, date));

        _nbpMock.Setup(n => n.FetchRatesForDateAsync(date))
                .ReturnsAsync([BuildNbpResponse(date, ("USD", 4.10m))]);

        // Act
        int saved = await _service.FetchAndSaveRatesAsync(date);

        // Assert - duplikat pominięty, baza nadal ma 1 rekord
        Assert.That(saved, Is.EqualTo(0));
        Assert.That(await _db.CurrencyRates.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task FetchAndSaveRatesAsync_CallsNbpApi_ExactlyOnce()
    {
        var date = new DateOnly(2024, 1, 15);
        _nbpMock.Setup(n => n.FetchRatesForDateAsync(date))
                .ReturnsAsync([]);

        await _service.FetchAndSaveRatesAsync(date);

        // Weryfikacja: NBP API wywołane dokładnie raz
        _nbpMock.Verify(n => n.FetchRatesForDateAsync(date), Times.Once);
    }

    // --- Helpers ---

    private async Task SeedRatesAsync(params (string code, decimal mid, DateOnly date)[] rates)
    {
        foreach (var (code, mid, date) in rates)
        {
            _db.CurrencyRates.Add(new CurrencyRate
            {
                CurrencyCode  = code,
                CurrencyName  = code,
                Mid           = mid,
                EffectiveDate = date
            });
        }
        await _db.SaveChangesAsync();
    }

    private static NbpTableResponse BuildNbpResponse(
        DateOnly date,
        params (string code, decimal mid)[] currencies)
    {
        var nbpRates = currencies
            .Select(c => new NbpCurrencyRate(c.code, c.code, c.mid))
            .ToList();

        return new NbpTableResponse("A", "001/A/NBP/2024", date.ToString("yyyy-MM-dd"), nbpRates);
    }
}
