using CurrencyRatesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRatesApi.Data;

/// <summary>
/// Kontekst EF Core - zarządza tabelą kursów walut w PostgreSQL.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<CurrencyRate> CurrencyRates => Set<CurrencyRate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CurrencyRate>(entity =>
        {
            entity.HasKey(e => e.Id);

            // Unikalny indeks: ten sam kurs nie może być zapisany dwa razy dla tej samej daty
            entity.HasIndex(e => new { e.CurrencyCode, e.EffectiveDate }).IsUnique();

            entity.Property(e => e.Mid).HasPrecision(18, 6);

            // Właściwości obliczane nie są mapowane do kolumn
            entity.Ignore(e => e.Year);
            entity.Ignore(e => e.Quarter);
            entity.Ignore(e => e.Month);
        });
    }
}
