# Currency Rates App - NBP

Aplikacja webowa do pobierania i wyświetlania kursów walut z API NBP z podziałem na dni, miesiące, kwartały i lata.

## Technologie

| Warstwa       | Technologia                              |
|---------------|------------------------------------------|
| Frontend      | Angular 17 + Angular Material            |
| Backend       | ASP.NET Core 8 Web API (C#)              |
| Baza danych   | PostgreSQL 16                            |
| Konteneryzacja| Docker + docker-compose                  |
| Źródło danych | [NBP API](https://api.nbp.pl) - tabela A |

## Architektura

```
┌─────────────────┐     HTTP      ┌──────────────────┐     SQL      ┌──────────────┐
│  Angular 17     │ ──────────── │  ASP.NET Core 8  │ ──────────── │  PostgreSQL  │
│  :4200          │              │  :5000            │              │  :5432       │
└─────────────────┘              └──────────────────┘              └──────────────┘
                                          │
                                    NBP API (HTTPS)
                                  https://api.nbp.pl
```

## Uruchomienie z Dockerem

```bash
docker-compose up --build
```

Aplikacja będzie dostępna pod adresem: **http://localhost:4200**

## Uruchomienie lokalne

### Wymagania

- .NET 8 SDK
- Node.js 20+
- PostgreSQL 16 (lokalny lub Docker)

### Backend

```bash
cd backend/CurrencyRatesApi
dotnet run
# API dostępne pod: http://localhost:5000
```

### Frontend

```bash
cd frontend
npm install
npx ng serve
# Aplikacja dostępna pod: http://localhost:4200
```

## Endpointy API

| Metoda | Endpoint                                    | Opis                                      |
|--------|---------------------------------------------|-------------------------------------------|
| GET    | `/api/currencies`                           | Wszystkie zapisane kursy                  |
| GET    | `/api/currencies/{date}`                    | Kursy dla konkretnej daty (yyyy-MM-dd)    |
| GET    | `/api/currencies/year/{year}`               | Kursy dla wybranego roku                  |
| GET    | `/api/currencies/quarter/{year}/{quarter}`  | Kursy dla wybranego kwartału (1-4)        |
| GET    | `/api/currencies/month/{year}/{month}`      | Kursy dla wybranego miesiąca (1-12)       |
| GET    | `/api/currencies/avg/year/{year}`           | Średni/min/max kurs za rok                |
| GET    | `/api/currencies/avg/quarter/{year}/{q}`    | Średni/min/max kurs za kwartał            |
| GET    | `/api/currencies/avg/month/{year}/{month}`  | Średni/min/max kurs za miesiąc            |
| POST   | `/api/currencies/fetch`                     | Pobiera kursy z NBP i zapisuje do bazy    |

Przykład żądania POST `/api/currencies/fetch`:
```json
{ "date": "2026-05-26" }
```

## Testy

### Backend - testy jednostkowe (NUnit + Moq)

```bash
cd backend/CurrencyRatesApi.Tests
dotnet test
```

Zakres: 23 testy - kontroler, serwis, walidacja, obsługa błędów NBP.

### Backend - testy BDD (Reqnroll)

```bash
cd backend/CurrencyRatesApi.BddTests
dotnet test
```

Zakres: 8 scenariuszy BDD w języku Gherkin - pobieranie kursów, duplikaty, weekendy, filtrowanie.

### Frontend - testy jednostkowe (Jasmine / Karma)

```bash
cd frontend
npx ng test --watch=false
```

Zakres: testy komponentów `AppComponent`, `CurrencyTableComponent` oraz serwisu `CurrencyService`.

## Raport z testów

| Projekt                   | Testy | Wynik         |
|---------------------------|-------|---------------|
| CurrencyRatesApi.Tests    | 23    | ✅ Wszystkie OK |
| CurrencyRatesApi.BddTests | 8     | ✅ Wszystkie OK |
| Frontend (Karma)          | 12+   | ✅ Wszystkie OK |

## Struktura projektu

```
CurrencyRatesApp/
├── backend/
│   ├── CurrencyRatesApi/           # ASP.NET Core Web API
│   │   ├── Controllers/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── Data/
│   ├── CurrencyRatesApi.Tests/     # Testy jednostkowe (NUnit + Moq)
│   └── CurrencyRatesApi.BddTests/  # Testy BDD (Reqnroll / Gherkin)
│       ├── Features/
│       └── StepDefinitions/
├── frontend/                       # Angular 17
│   └── src/app/
│       ├── components/
│       ├── models/
│       └── services/
├── docker-compose.yml
└── README.md
```
