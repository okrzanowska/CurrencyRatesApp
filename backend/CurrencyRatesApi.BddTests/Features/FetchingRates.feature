Feature: Pobieranie kursów walut z API NBP
  Jako użytkownik aplikacji
  Chcę pobierać kursy walut z API NBP
  Aby zapisać je w bazie danych i przeglądać historię kursów

  Scenario: Pomyślne pobranie kursów dla dnia roboczego
    Given API NBP zwraca kursy dla daty "2026-05-26"
    When użytkownik wysyła żądanie pobrania kursów dla daty "2026-05-26"
    Then w bazie danych istnieją kursy dla daty "2026-05-26"
    And liczba zapisanych kursów jest większa od zera

  Scenario: Błąd przy próbie pobrania kursów dla soboty
    Given API NBP zwraca błąd 404 dla daty "2026-05-24"
    When użytkownik wysyła żądanie pobrania kursów dla daty "2026-05-24"
    Then aplikacja zgłasza wyjątek NbpNoDataException
    And komunikat błędu zawiera słowo "weekend"

  Scenario: Zduplikowane kursy nie są zapisywane ponownie
    Given w bazie istnieją kursy dla daty "2026-05-26"
    And API NBP zwraca kursy dla daty "2026-05-26"
    When użytkownik wysyła żądanie pobrania kursów dla daty "2026-05-26"
    Then liczba nowo zapisanych kursów wynosi 0
