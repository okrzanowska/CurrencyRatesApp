import { Injectable }  from '@angular/core';
import { HttpClient }  from '@angular/common/http';
import { Observable }  from 'rxjs';
import { CurrencyRate }    from '../models/currency-rate.model';
import { AggregatedRate }  from '../models/aggregated-rate.model';
import { environment }     from '../../environments/environment';

/**
 * Serwis komunikacji z backendem (ASP.NET Core API).
 * Wszystkie metody zwracają Observable - komponenty subskrybują wyniki asynchronicznie.
 */
@Injectable({ providedIn: 'root' })
export class CurrencyService {
  private readonly api = `${environment.apiUrl}/api/currencies`;

  constructor(private http: HttpClient) {}

  /** Pobiera wszystkie kursy zapisane w bazie. */
  getAll(): Observable<CurrencyRate[]> {
    return this.http.get<CurrencyRate[]>(this.api);
  }

  /** Pobiera kursy dla konkretnej daty (format: yyyy-MM-dd). */
  getByDate(date: string): Observable<CurrencyRate[]> {
    return this.http.get<CurrencyRate[]>(`${this.api}/${date}`);
  }

  /** Pobiera kursy dla wybranego roku. */
  getByYear(year: number): Observable<CurrencyRate[]> {
    return this.http.get<CurrencyRate[]>(`${this.api}/year/${year}`);
  }

  /** Pobiera kursy dla wybranego kwartału (quarter: 1-4). */
  getByQuarter(year: number, quarter: number): Observable<CurrencyRate[]> {
    return this.http.get<CurrencyRate[]>(`${this.api}/quarter/${year}/${quarter}`);
  }

  /** Pobiera kursy dla wybranego miesiąca (month: 1-12). */
  getByMonth(year: number, month: number): Observable<CurrencyRate[]> {
    return this.http.get<CurrencyRate[]>(`${this.api}/month/${year}/${month}`);
  }

  /** Średni/min/max kurs walut dla roku. */
  getAvgByYear(year: number): Observable<AggregatedRate[]> {
    return this.http.get<AggregatedRate[]>(`${this.api}/avg/year/${year}`);
  }

  /** Średni/min/max kurs walut dla kwartału (quarter: 1-4). */
  getAvgByQuarter(year: number, quarter: number): Observable<AggregatedRate[]> {
    return this.http.get<AggregatedRate[]>(`${this.api}/avg/quarter/${year}/${quarter}`);
  }

  /** Średni/min/max kurs walut dla miesiąca (month: 1-12). */
  getAvgByMonth(year: number, month: number): Observable<AggregatedRate[]> {
    return this.http.get<AggregatedRate[]>(`${this.api}/avg/month/${year}/${month}`);
  }

  /**
   * Wywołuje endpoint POST /fetch/range - backend pobiera dane z API NBP
   * dla każdego dnia roboczego z podanego przedziału i zapisuje do bazy.
   */
  fetchRange(startDate: string, endDate: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.api}/fetch/range`, { startDate, endDate });
  }
}
