Feature: Przeglądanie kursów walut według zakresu dat
  Jako użytkownik aplikacji
  Chcę filtrować kursy walut według różnych kryteriów czasowych
  Aby analizować zmiany kursów w czasie

  Background:
    Given w bazie danych istnieją kursy dla dat "2026-01-15", "2026-05-22" i "2026-05-26"

  Scenario: Pobieranie kursów dla konkretnej daty
    When użytkownik pobiera kursy dla daty "2026-05-26"
    Then wyniki zawierają wyłącznie rekordy z datą "2026-05-26"
    And wyniki nie są puste

  Scenario: Pobieranie kursów dla wybranego roku
    When użytkownik pobiera kursy dla roku 2026
    Then wszystkie wyniki mają rok 2026
    And wyniki nie są puste

  Scenario: Pobieranie kursów dla wybranego kwartału
    When użytkownik pobiera kursy dla kwartału 2 roku 2026
    Then wszystkie wyniki mają miesiąc z zakresu 4 do 6
    And wyniki nie są puste

  Scenario: Pobieranie kursów dla wybranego miesiąca
    When użytkownik pobiera kursy dla miesiąca 5 roku 2026
    Then wszystkie wyniki mają miesiąc 5 i rok 2026
    And wyniki nie są puste

  Scenario: Nieprawidłowy kwartał zwraca pusty wynik
    When użytkownik pobiera kursy dla kwartału 3 roku 2026
    Then wyniki są puste
