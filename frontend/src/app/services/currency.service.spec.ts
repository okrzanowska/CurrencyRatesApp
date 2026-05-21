import { TestBed }                               from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { CurrencyService }                       from './currency.service';
import { CurrencyRate }                          from '../models/currency-rate.model';
import { environment }                           from '../../environments/environment';

/**
 * Testy jednostkowe serwisu CurrencyService.
 * HttpClient jest mockowany przez HttpClientTestingModule - brak realnych zapytań HTTP.
 */
describe('CurrencyService', () => {
  let service: CurrencyService;
  let httpMock: HttpTestingController;
  const api = `${environment.apiUrl}/api/currencies`;

  const mockRates: CurrencyRate[] = [
    { id: 1, currencyCode: 'USD', currencyName: 'dolar amerykański',
      mid: 4.10, effectiveDate: '2024-01-15', year: 2024, quarter: 1, month: 1 },
    { id: 2, currencyCode: 'EUR', currencyName: 'euro',
      mid: 4.30, effectiveDate: '2024-01-15', year: 2024, quarter: 1, month: 1 },
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [CurrencyService],
    });
    service  = TestBed.inject(CurrencyService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify()); // weryfikuje brak niezrealizowanych żądań

  // --- getAll ---

  it('getAll() powinno wysłać GET /api/currencies i zwrócić listę kursów', () => {
    service.getAll().subscribe(rates => {
      expect(rates.length).toBe(2);
      expect(rates[0].currencyCode).toBe('USD');
    });

    const req = httpMock.expectOne(api);
    expect(req.request.method).toBe('GET');
    req.flush(mockRates);
  });

  // --- getByDate ---

  it('getByDate() powinno wysłać GET /api/currencies/{date}', () => {
    service.getByDate('2024-01-15').subscribe(rates => {
      expect(rates).toEqual(mockRates);
    });

    const req = httpMock.expectOne(`${api}/2024-01-15`);
    expect(req.request.method).toBe('GET');
    req.flush(mockRates);
  });

  // --- getByYear ---

  it('getByYear() powinno wysłać GET /api/currencies/year/{year}', () => {
    service.getByYear(2024).subscribe(rates => {
      expect(rates.length).toBe(2);
    });

    const req = httpMock.expectOne(`${api}/year/2024`);
    expect(req.request.method).toBe('GET');
    req.flush(mockRates);
  });

  // --- getByQuarter ---

  it('getByQuarter() powinno wysłać GET /api/currencies/quarter/{year}/{quarter}', () => {
    service.getByQuarter(2024, 1).subscribe();

    const req = httpMock.expectOne(`${api}/quarter/2024/1`);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  // --- getByMonth ---

  it('getByMonth() powinno wysłać GET /api/currencies/month/{year}/{month}', () => {
    service.getByMonth(2024, 3).subscribe();

    const req = httpMock.expectOne(`${api}/month/2024/3`);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  // --- fetchFromNbp ---

  it('fetchFromNbp() powinno wysłać POST /api/currencies/fetch z datą w body', () => {
    service.fetchFromNbp('2024-01-15').subscribe(res => {
      expect(res.message).toContain('35');
    });

    const req = httpMock.expectOne(`${api}/fetch`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ date: '2024-01-15' });
    req.flush({ message: 'Pobrano i zapisano 35 kursów dla daty 2024-01-15.' });
  });
});
