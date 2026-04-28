namespace CurrencyRatesApi.Models;

/// <summary>
/// Rzucany gdy API NBP nie ma kursów dla podanej daty (weekend, święto).
/// </summary>
public class NbpNoDataException(string message) : Exception(message);
