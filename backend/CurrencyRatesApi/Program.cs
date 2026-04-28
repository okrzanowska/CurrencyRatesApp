using CurrencyRatesApi.Data;
using CurrencyRatesApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- Rejestracja serwisów ---

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Currency Rates API", Version = "v1" });
});

// Połączenie z PostgreSQL (connection string z appsettings.json / zmiennych środowiskowych)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Klient HTTP do API NBP - wstrzykiwany przez interfejs (możliwy do zamockowania w testach)
builder.Services.AddHttpClient<INbpApiService, NbpApiService>();

// Serwis biznesowy
builder.Services.AddScoped<ICurrencyService, CurrencyService>();

// CORS - zezwól Angular dev server i kontener frontendu
builder.Services.AddCors(opt => opt.AddPolicy("AllowFrontend",
    policy => policy
        .WithOrigins("http://localhost:4200", "http://frontend")
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

// --- Automatyczne tworzenie/migracja bazy danych przy starcie ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();

// Potrzebne, żeby projekt był widoczny dla Microsoft.AspNetCore.Mvc.Testing
public partial class Program { }
