import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideNoopAnimations }      from '@angular/platform-browser/animations';
import { CurrencyTableComponent }     from './currency-table.component';
import { CurrencyRate }               from '../../models/currency-rate.model';

/**
 * Testy jednostkowe CurrencyTableComponent (Angular Material mat-table).
 * provideNoopAnimations() wyłącza animacje, aby testy były stabilne.
 */
describe('CurrencyTableComponent', () => {
  let component: CurrencyTableComponent;
  let fixture:   ComponentFixture<CurrencyTableComponent>;

  const mockRates: CurrencyRate[] = [
    { id: 1, currencyCode: 'USD', currencyName: 'dolar amerykański',
      mid: 4.10, effectiveDate: '2024-01-15', year: 2024, quarter: 1, month: 1 },
    { id: 2, currencyCode: 'EUR', currencyName: 'euro',
      mid: 4.30, effectiveDate: '2024-01-15', year: 2024, quarter: 1, month: 1 },
    { id: 3, currencyCode: 'GBP', currencyName: 'funt szterling',
      mid: 5.10, effectiveDate: '2024-01-16', year: 2024, quarter: 1, month: 1 },
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports:   [CurrencyTableComponent],
      providers: [provideNoopAnimations()],
    }).compileComponents();

    fixture   = TestBed.createComponent(CurrencyTableComponent);
    component = fixture.componentInstance;
  });

  // --- Tworzenie komponentu ---

  it('powinien zostać utworzony', () => {
    expect(component).toBeTruthy();
  });

  // --- Stan pusty ---

  it('powinien wyświetlić komunikat pusty gdy rates = []', () => {
    component.rates = [];
    fixture.detectChanges();

    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('.empty-msg')).toBeTruthy();
  });

  it('nie powinien wyświetlać tabeli gdy rates = []', () => {
    component.rates = [];
    fixture.detectChanges();

    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('mat-table')).toBeNull();
  });

  it('powinien wyświetlić własny komunikat pustej listy przez @Input emptyMessage', () => {
    component.rates        = [];
    component.emptyMessage = 'Niestandardowy komunikat testowy';
    fixture.detectChanges();

    const el = fixture.nativeElement.querySelector('.empty-msg') as HTMLElement;
    expect(el.textContent).toContain('Niestandardowy komunikat testowy');
  });

  // --- Stan z danymi (dataSource) ---

  it('dataSource.data powinno być puste przed przekazaniem rates', () => {
    expect(component.dataSource.data).toEqual([]);
  });

  it('ngOnChanges() powinno zaktualizować dataSource.data po zmianie rates', () => {
    component.rates = mockRates;
    component.ngOnChanges();

    expect(component.dataSource.data.length).toBe(3);
    expect(component.dataSource.data).toEqual(mockRates);
  });

  it('ngOnChanges() powinno wyczyścić dataSource.data gdy rates stają się pustą tablicą', () => {
    component.rates = mockRates;
    component.ngOnChanges();

    component.rates = [];
    component.ngOnChanges();

    expect(component.dataSource.data.length).toBe(0);
  });

  it('powinien wyświetlić mat-table gdy rates są przekazane', () => {
    component.rates = mockRates;
    fixture.detectChanges();

    const el = fixture.nativeElement as HTMLElement;
    expect(el.querySelector('mat-table')).toBeTruthy();
  });

  it('powinien wyświetlić tyle wierszy co przekazanych kursów', () => {
    component.rates = mockRates;
    fixture.detectChanges();

    const rows = fixture.nativeElement.querySelectorAll('.data-row');
    expect(rows.length).toBe(3);
  });

  it('powinien wyświetlić odznaki kursów walut w wierszach', () => {
    component.rates = mockRates;
    fixture.detectChanges();

    const badges = fixture.nativeElement.querySelectorAll('.currency-badge') as NodeListOf<HTMLElement>;
    const codes  = Array.from(badges).map(b => b.textContent!.trim());
    expect(codes).toContain('USD');
    expect(codes).toContain('EUR');
    expect(codes).toContain('GBP');
  });

  // --- currencyColor() ---

  it('currencyColor("USD") powinno zwrócić niebieski', () => {
    expect(component.currencyColor('USD')).toBe('#1565c0');
  });

  it('currencyColor("EUR") powinno zwrócić zielony', () => {
    expect(component.currencyColor('EUR')).toBe('#2e7d32');
  });

  it('currencyColor("GBP") powinno zwrócić fioletowy', () => {
    expect(component.currencyColor('GBP')).toBe('#6a1b9a');
  });

  it('currencyColor() powinno zwrócić szary dla nieznanego kodu', () => {
    expect(component.currencyColor('XYZ')).toBe('#546e7a');
  });

  it('currencyColor() powinno obsługiwać pusty string jako nieznany kod', () => {
    expect(component.currencyColor('')).toBe('#546e7a');
  });

  // --- displayedColumns ---

  it('displayedColumns powinno zawierać wszystkie wymagane kolumny', () => {
    expect(component.displayedColumns).toContain('effectiveDate');
    expect(component.displayedColumns).toContain('currencyCode');
    expect(component.displayedColumns).toContain('currencyName');
    expect(component.displayedColumns).toContain('mid');
    expect(component.displayedColumns).toContain('year');
    expect(component.displayedColumns).toContain('quarter');
    expect(component.displayedColumns).toContain('month');
  });

  it('displayedColumns powinno mieć 7 kolumn', () => {
    expect(component.displayedColumns.length).toBe(7);
  });
});
