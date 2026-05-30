using CurrencyRatesApi.Models;
using CurrencyRatesApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyRatesApi.Controllers;

/// <summary>
/// REST API dla kursów walut.
/// Udostępnia dane z podziałem na daty, lata, kwartały i miesiące.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CurrenciesController : ControllerBase
{
    private readonly ICurrencyService _service;

    public CurrenciesController(ICurrencyService service) => _service = service;

    // GET /api/currencies
    [HttpGet]
    [ProducesResponseType(typeof(List<CurrencyRate>), 200)]
    public async Task<ActionResult<List<CurrencyRate>>> GetAll() =>
        Ok(await _service.GetAllRatesAsync());

    // GET /api/currencies/2024-01-15
    [HttpGet("{date}")]
    [ProducesResponseType(typeof(List<CurrencyRate>), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<List<CurrencyRate>>> GetByDate(string date)
    {
        if (!DateOnly.TryParse(date, out var parsed))
            return BadRequest("Nieprawidłowy format daty. Użyj: yyyy-MM-dd");

        return Ok(await _service.GetRatesByDateAsync(parsed));
    }

    // GET /api/currencies/year/2024
    [HttpGet("year/{year:int}")]
    [ProducesResponseType(typeof(List<CurrencyRate>), 200)]
    public async Task<ActionResult<List<CurrencyRate>>> GetByYear(int year) =>
        Ok(await _service.GetRatesByYearAsync(year));

    // GET /api/currencies/quarter/2024/1
    [HttpGet("quarter/{year:int}/{quarter:int}")]
    [ProducesResponseType(typeof(List<CurrencyRate>), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<List<CurrencyRate>>> GetByQuarter(int year, int quarter)
    {
        if (quarter is < 1 or > 4)
            return BadRequest("Kwartał musi być wartością od 1 do 4.");

        return Ok(await _service.GetRatesByQuarterAsync(year, quarter));
    }

    // GET /api/currencies/month/2024/3
    [HttpGet("month/{year:int}/{month:int}")]
    [ProducesResponseType(typeof(List<CurrencyRate>), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<List<CurrencyRate>>> GetByMonth(int year, int month)
    {
        if (month is < 1 or > 12)
            return BadRequest("Miesiąc musi być wartością od 1 do 12.");

        return Ok(await _service.GetRatesByMonthAsync(year, month));
    }

    // GET /api/currencies/avg/year/2024
    [HttpGet("avg/year/{year:int}")]
    [ProducesResponseType(typeof(List<AggregatedRate>), 200)]
    public async Task<ActionResult<List<AggregatedRate>>> GetAvgByYear(int year) =>
        Ok(await _service.GetAvgRatesByYearAsync(year));

    // GET /api/currencies/avg/quarter/2024/2
    [HttpGet("avg/quarter/{year:int}/{quarter:int}")]
    [ProducesResponseType(typeof(List<AggregatedRate>), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<List<AggregatedRate>>> GetAvgByQuarter(int year, int quarter)
    {
        if (quarter is < 1 or > 4)
            return BadRequest("Kwartał musi być wartością od 1 do 4.");
        return Ok(await _service.GetAvgRatesByQuarterAsync(year, quarter));
    }

    // GET /api/currencies/avg/month/2024/5
    [HttpGet("avg/month/{year:int}/{month:int}")]
    [ProducesResponseType(typeof(List<AggregatedRate>), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<List<AggregatedRate>>> GetAvgByMonth(int year, int month)
    {
        if (month is < 1 or > 12)
            return BadRequest("Miesiąc musi być wartością od 1 do 12.");
        return Ok(await _service.GetAvgRatesByMonthAsync(year, month));
    }

    // POST /api/currencies/fetch
    [HttpPost("fetch")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult> FetchRates([FromBody] FetchRequest request)
    {
        if (!DateOnly.TryParse(request.Date, out var date))
            return BadRequest("Nieprawidłowy format daty. Użyj: yyyy-MM-dd");

        try
        {
            int count = await _service.FetchAndSaveRatesAsync(date);
            return Ok(new { message = $"Pobrano i zapisano {count} kursów dla daty {date:dd.MM.yyyy}." });
        }
        catch (NbpNoDataException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return BadRequest(new { message = $"Błąd połączenia z API NBP: {ex.Message}" });
        }
    }

    // POST /api/currencies/fetch/range
    [HttpPost("fetch/range")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult> FetchRange([FromBody] FetchRangeRequest request)
    {
        if (!DateOnly.TryParse(request.StartDate, out var start) ||
            !DateOnly.TryParse(request.EndDate,   out var end))
            return BadRequest("Nieprawidłowy format daty. Użyj: yyyy-MM-dd");

        if (start > end)
            return BadRequest("Data poczatkowa nie moze byc pozniejsza niz data koncowa.");

        try
        {
            var result = await _service.FetchAndSaveRatesForRangeAsync(start, end);

            string msg = result.Saved > 0
                ? $"Zapisano {result.Saved} nowych kursów (pominieto {result.Skipped} dni)."
                : result.Skipped > 0
                    ? $"Pominieto {result.Skipped} dni (weekendy/swieta). Dane juz byly w bazie."
                    : "Dane juz sa zapisane w bazie danych.";

            return Ok(new { message = msg });
        }
        catch (HttpRequestException ex)
        {
            return BadRequest(new { message = $"Blad polaczenia z API NBP: {ex.Message}" });
        }
    }
}

/// <summary>Ciało żądania POST /fetch.</summary>
public record FetchRequest(string Date);

/// <summary>Ciało żądania POST /fetch/range.</summary>
public record FetchRangeRequest(string StartDate, string EndDate);
