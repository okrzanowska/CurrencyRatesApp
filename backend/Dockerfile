# --- Etap 1: build ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Kopiujemy pliki projektów i przywracamy paczki (warstwy cache)
COPY CurrencyRatesApi/CurrencyRatesApi.csproj CurrencyRatesApi/
RUN dotnet restore CurrencyRatesApi/CurrencyRatesApi.csproj

# Kopiujemy cały kod źródłowy i publikujemy
COPY CurrencyRatesApi/ CurrencyRatesApi/
RUN dotnet publish CurrencyRatesApi/CurrencyRatesApi.csproj \
    -c Release -o /app/publish --no-restore

# --- Etap 2: runtime ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "CurrencyRatesApi.dll"]
