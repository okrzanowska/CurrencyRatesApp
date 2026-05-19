using CurrencyRatesApi.Controllers;
using CurrencyRatesApi.Models;
using CurrencyRatesApi.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CurrencyRatesApi.Tests.Controllers;

/// <summary>
/// Testy jednostkowe kontrolera CurrenciesController.
/// Serwis ICurrencyService jest mockowany - testy nie wymagają bazy danych.
/// </summary>
[TestFixture]
public class CurrenciesControllerTests
{
    private Mock<ICurrencyService> _serviceMock = null!;
    private CurrenciesController _controller = null!;

    // Przykładowe dane testowe
    private static readonly List<CurrencyRate> SampleRates =
    [
        new() { Id = 1, CurrencyCode = "USD", CurrencyName = "dolar amerykański",
                Mid = 4.10m, EffectiveDate = new DateOnly(2024, 1, 15) },
        new() { Id = 2, CurrencyCode = "EUR", CurrencyName = "euro",
                Mid = 4.30m, EffectiveDate = new DateOnly(2024, 1, 15) }
    ];

    [SetUp]
    public void SetUp()
    {
        _serviceMock = new Mock<ICurrencyService>();
        _controller  = new CurrenciesController(_serviceMock.Object);
    }

    // --- GET /api/currencies ---

    [Test]
    public async Task GetAll_ReturnsOk_WithAllRates()
    {
        _serviceMock.Setup(s => s.GetAllRatesAsync()).ReturnsAsync(SampleRates);

        var result = await _controller.GetAll();

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null, "Oczekiwano 200 OK.");
        Assert.That(ok!.Value, Is.EqualTo(SampleRates));
    }

    // --- GET /api/currencies/{date} ---

    [Test]
    public async Task GetByDate_ValidDate_ReturnsOk_WithRates()
    {
        var date = new DateOnly(2024, 1, 15);
        _serviceMock.Setup(s => s.GetRatesByDateAsync(date)).ReturnsAsync(SampleRates);

        var result = await _controller.GetByDate("2024-01-15");

        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo(SampleRates));
    }

    [Test]
    public async Task GetByDate_InvalidFormat_ReturnsBadRequest()
    {
        var result = await _controller.GetByDate("nie-data");

        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>(),
            "Nieprawidłowy format daty powinien zwrócić 400.");
    }

    // --- GET /api/currencies/year/{year} ---

    [Test]
    public async Task GetByYear_ReturnsOk()
    {
        _serviceMock.Setup(s => s.GetRatesByYearAsync(2024)).ReturnsAsync(SampleRates);

        var result = await _controller.GetByYear(2024);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    // --- GET /api/currencies/quarter/{year}/{quarter} ---

    [Test]
    public async Task GetByQuarter_ValidQuarter_ReturnsOk()
    {
        _serviceMock.Setup(s => s.GetRatesByQuarterAsync(2024, 1)).ReturnsAsync(SampleRates);

        var result = await _controller.GetByQuarter(2024, 1);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetByQuarter_InvalidQuarter_ReturnsBadRequest()
    {
        // Kwartał 5 nie istnieje
        var result = await _controller.GetByQuarter(2024, 5);

        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>(),
            "Kwartał > 4 powinien zwrócić 400.");
    }

    [Test]
    public async Task GetByQuarter_ZeroQuarter_ReturnsBadRequest()
    {
        var result = await _controller.GetByQuarter(2024, 0);

        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
    }

    // --- GET /api/currencies/month/{year}/{month} ---

    [Test]
    public async Task GetByMonth_ValidMonth_ReturnsOk()
    {
        _serviceMock.Setup(s => s.GetRatesByMonthAsync(2024, 3)).ReturnsAsync(SampleRates);

        var result = await _controller.GetByMonth(2024, 3);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
    }

    [Test]
    public async Task GetByMonth_InvalidMonth_ReturnsBadRequest()
    {
        var result = await _controller.GetByMonth(2024, 13);

        Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>(),
            "Miesiąc > 12 powinien zwrócić 400.");
    }

    // --- POST /api/currencies/fetch ---

    [Test]
    public async Task FetchRates_ValidDate_ReturnsOk_WithCount()
    {
        _serviceMock.Setup(s => s.FetchAndSaveRatesAsync(It.IsAny<DateOnly>()))
                    .ReturnsAsync(35);

        var result = await _controller.FetchRates(new FetchRequest("2024-01-15"));

        Assert.That(result, Is.InstanceOf<OkObjectResult>(),
            "Pomyślne pobranie powinno zwrócić 200 OK.");
    }

    [Test]
    public async Task FetchRates_InvalidDate_ReturnsBadRequest()
    {
        var result = await _controller.FetchRates(new FetchRequest("zla-data"));

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task FetchRates_NbpApiError_ReturnsBadRequest()
    {
        _serviceMock.Setup(s => s.FetchAndSaveRatesAsync(It.IsAny<DateOnly>()))
                    .ThrowsAsync(new HttpRequestException("NBP API niedostępne"));

        var result = await _controller.FetchRates(new FetchRequest("2024-01-15"));

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>(),
            "Błąd HTTP z NBP powinien zwrócić 400 z komunikatem błędu.");
    }
}
