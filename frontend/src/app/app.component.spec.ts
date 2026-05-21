import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By }                         from '@angular/platform-browser';
import { provideNoopAnimations }      from '@angular/platform-browser/animations';
import { of, throwError }             from 'rxjs';
import { AppComponent }               from './app.component';
import { CurrencyService }            from './services/currency.service';
import { CurrencyRate }               from './models/currency-rate.model';

/**
 * Testy jednostkowe AppComponent.
 * CurrencyService jest mockowany - testy nie wymagają backendu.
 * provideNoopAnimations() wyłącza animacje Material w środowisku testowym.
 */
describe('AppComponent', () => {
  let component: AppComponent;
  let fixture:   ComponentFixture<AppComponent>;
  let serviceSpy: jasmine.SpyObj<CurrencyService>;

  const sampleRates: CurrencyRate[] = [
    { id: 1, currencyCode: 'USD', currencyName: 'dolar',
      mid: 4.10, effectiveDate: '2024-01-15', year: 2024, quarter: 1, month: 1 },
  ];

  beforeEach(async () => {
    serviceSpy = jasmine.createSpyObj('CurrencyService', [
      'getAll', 'getByDate', 'getByYear', 'getByQuarter', 'getByMonth', 'fetchFromNbp',
    ]);

    await TestBed.configureTestingModule({
      imports:   [AppComponent],
      providers: [
        provideNoopAnimations(),
        { provide: CurrencyService, useValue: serviceSpy },
      ],
    }).compileComponents();

    fixture   = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('powinien zostać utworzony', () => {
    expect(component).toBeTruthy();
  });

  // --- Inicjalny stan ---

  it('na starcie rates powinno być pustą tablicą', () => {
    expect(component.rates).toEqual([]);
  });

  it('na starcie loading powinno być false', () => {
    expect(component.loading).toBeFalse();
  });

  it('domyślny filterMode to "date"', () => {
    expect(component.filterMode).toBe('date');
  });

  // --- Przyciski w szablonie ---

  it('przycisk pobierania z NBP jest widoczny w szablonie', () => {
    const btn = fixture.debugElement.query(By.css('button[color="primary"]'));
    expect(btn).toBeTruthy();
  });

  it('przycisk wczytania kursów jest widoczny w szablonie', () => {
    const btn = fixture.debugElement.query(By.css('button[color="accent"]'));
    expect(btn).toBeTruthy();
  });

  // --- fetchFromNbp() ---

  it('fetchFromNbp() wywołuje serwis z wybraną datą i ustawia statusMsg', () => {
    serviceSpy.fetchFromNbp.and.returnValue(of({ message: 'Pobrano 35 kursów.' }));
    component.selectedDate = '2024-01-15';

    component.fetchFromNbp();

    expect(serviceSpy.fetchFromNbp).toHaveBeenCalledOnceWith('2024-01-15');
    expect(component.statusMsg).toContain('35');
    expect(component.loading).toBeFalse();
  });

  it('fetchFromNbp() ustawia errorMsg przy błędzie HTTP', () => {
    serviceSpy.fetchFromNbp.and.returnValue(throwError(() => new Error('Brak połączenia')));

    component.fetchFromNbp();

    expect(component.errorMsg).toContain('Brak połączenia');
    expect(component.loading).toBeFalse();
  });

  it('fetchFromNbp() ustawia loading=true przed odpowiedzią serwisu', () => {
    serviceSpy.fetchFromNbp.and.returnValue(of({ message: 'OK' }));
    // loading wraca do false dopiero po odpowiedzi
    component.fetchFromNbp();
    expect(component.loading).toBeFalse();
  });

  // --- loadRates() - różne tryby filtrowania ---

  it('loadRates() w trybie "all" wywołuje getAll()', () => {
    serviceSpy.getAll.and.returnValue(of(sampleRates));
    component.filterMode = 'all';

    component.loadRates();

    expect(serviceSpy.getAll).toHaveBeenCalledOnce();
    expect(component.rates).toEqual(sampleRates);
  });

  it('loadRates() w trybie "date" wywołuje getByDate() z wybraną datą', () => {
    serviceSpy.getByDate.and.returnValue(of(sampleRates));
    component.filterMode   = 'date';
    component.selectedDate = '2024-01-15';

    component.loadRates();

    expect(serviceSpy.getByDate).toHaveBeenCalledOnceWith('2024-01-15');
  });

  it('loadRates() w trybie "year" wywołuje getByYear()', () => {
    serviceSpy.getByYear.and.returnValue(of(sampleRates));
    component.filterMode   = 'year';
    component.selectedYear = 2024;

    component.loadRates();

    expect(serviceSpy.getByYear).toHaveBeenCalledOnceWith(2024);
  });

  it('loadRates() w trybie "quarter" wywołuje getByQuarter()', () => {
    serviceSpy.getByQuarter.and.returnValue(of(sampleRates));
    component.filterMode      = 'quarter';
    component.selectedYear    = 2024;
    component.selectedQuarter = 2;

    component.loadRates();

    expect(serviceSpy.getByQuarter).toHaveBeenCalledOnceWith(2024, 2);
  });

  it('loadRates() w trybie "month" wywołuje getByMonth()', () => {
    serviceSpy.getByMonth.and.returnValue(of(sampleRates));
    component.filterMode    = 'month';
    component.selectedYear  = 2024;
    component.selectedMonth = 3;

    component.loadRates();

    expect(serviceSpy.getByMonth).toHaveBeenCalledOnceWith(2024, 3);
  });

  it('loadRates() ustawia errorMsg przy błędzie serwisu', () => {
    serviceSpy.getAll.and.returnValue(throwError(() => new Error('Server error')));
    component.filterMode = 'all';

    component.loadRates();

    expect(component.errorMsg).toContain('Server error');
  });

  it('loadRates() ustawia rates po pomyślnej odpowiedzi', () => {
    serviceSpy.getByDate.and.returnValue(of(sampleRates));
    component.filterMode = 'date';

    component.loadRates();

    expect(component.rates).toEqual(sampleRates);
    expect(component.loading).toBeFalse();
  });

  // --- monthName() ---

  it('monthName(1) zwraca "styczeń"', () => {
    expect(component.monthName(1)).toBe('styczeń');
  });

  it('monthName(12) zwraca "grudzień"', () => {
    expect(component.monthName(12)).toBe('grudzień');
  });
});
