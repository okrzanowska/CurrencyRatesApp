import { Component }               from '@angular/core';
import { CommonModule }            from '@angular/common';
import { FormsModule }             from '@angular/forms';
import { MatCardModule }           from '@angular/material/card';
import { MatButtonModule }         from '@angular/material/button';
import { MatFormFieldModule }      from '@angular/material/form-field';
import { MatInputModule }          from '@angular/material/input';
import { MatSelectModule }         from '@angular/material/select';
import { MatButtonToggleModule }   from '@angular/material/button-toggle';
import { MatProgressBarModule }    from '@angular/material/progress-bar';
import { MatDividerModule }        from '@angular/material/divider';
import { MatSnackBar }             from '@angular/material/snack-bar';
import { switchMap }               from 'rxjs';
import { CurrencyService }         from './services/currency.service';
import { CurrencyRate }            from './models/currency-rate.model';
import { AggregatedRate }          from './models/aggregated-rate.model';
import { CurrencyTableComponent }  from './components/currency-table/currency-table.component';

export type FilterMode = 'date' | 'year' | 'quarter' | 'month';

@Component({
  selector:    'app-root',
  standalone:  true,
  imports: [
    CommonModule, FormsModule,
    MatCardModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSelectModule,
    MatButtonToggleModule, MatProgressBarModule, MatDividerModule,
    CurrencyTableComponent,
  ],
  templateUrl: './app.component.html',
  styleUrls:   ['./app.component.css'],
})
export class AppComponent {
  filterMode:      FilterMode = 'date';
  selectedDate     = new Date().toISOString().substring(0, 10);
  selectedYear     = new Date().getFullYear();
  selectedQuarter  = 1;
  selectedMonth    = new Date().getMonth() + 1;

  rates:           CurrencyRate[]   = [];
  aggregatedRates: AggregatedRate[] = [];
  loading    = false;
  loadingMsg = '';
  statusMsg  = '';
  errorMsg   = '';

  readonly years    = Array.from({ length: 10 }, (_, i) => new Date().getFullYear() - i);
  readonly quarters = [1, 2, 3, 4];
  readonly months   = Array.from({ length: 12 }, (_, i) => i + 1);

  /** Tryb wyświetlania tabeli - dzienny dla daty, zagregowany dla rok/kwartał/miesiąc. */
  get tableMode(): 'daily' | 'aggregated' {
    return this.filterMode === 'date' ? 'daily' : 'aggregated';
  }

  constructor(
    private currencyService: CurrencyService,
    private snackBar: MatSnackBar,
  ) {}

  /** Pobiera dane z NBP dla wybranego przedziału i wyświetla wyniki w jednym kroku. */
  fetchAndLoad(): void {
    this.statusMsg = '';
    this.errorMsg  = '';
    this.loading   = true;
    this.rates           = [];
    this.aggregatedRates = [];

    const [startDate, endDate] = this.getDateRange();
    const mode = this.tableMode;

    this.loadingMsg = 'Pobieranie danych z NBP...';

    this.currencyService.fetchRange(startDate, endDate).pipe(
      switchMap(res => {
        this.statusMsg  = res.message;
        this.loadingMsg = 'Wczytywanie wyników...';
        return mode === 'daily' ? this.buildDailyQuery() : this.buildAggQuery();
      })
    ).subscribe({
      next: (data: any) => {
        if (mode === 'daily') {
          this.rates = data as CurrencyRate[];
        } else {
          this.aggregatedRates = data as AggregatedRate[];
        }
        this.loading    = false;
        this.loadingMsg = '';
        this.snackBar.open(this.statusMsg, 'OK', { duration: 4000, panelClass: 'snack-success' });
      },
      error: err => this.handleError(err),
    });
  }

  /** Zwraca [startDate, endDate] w formacie yyyy-MM-dd dla aktualnie wybranego trybu. */
  private getDateRange(): [string, string] {
    const pad = (n: number) => String(n).padStart(2, '0');

    switch (this.filterMode) {
      case 'date':
        return [this.selectedDate, this.selectedDate];

      case 'year':
        return [`${this.selectedYear}-01-01`, `${this.selectedYear}-12-31`];

      case 'quarter': {
        const startMonth = (this.selectedQuarter - 1) * 3 + 1;
        const endMonth   = startMonth + 2;
        const lastDay    = new Date(this.selectedYear, endMonth, 0).getDate();
        return [
          `${this.selectedYear}-${pad(startMonth)}-01`,
          `${this.selectedYear}-${pad(endMonth)}-${lastDay}`,
        ];
      }

      case 'month': {
        const lastDay = new Date(this.selectedYear, this.selectedMonth, 0).getDate();
        return [
          `${this.selectedYear}-${pad(this.selectedMonth)}-01`,
          `${this.selectedYear}-${pad(this.selectedMonth)}-${lastDay}`,
        ];
      }
    }
  }

  private buildDailyQuery() {
    return this.currencyService.getByDate(this.selectedDate);
  }

  private buildAggQuery() {
    switch (this.filterMode) {
      case 'year':    return this.currencyService.getAvgByYear(this.selectedYear);
      case 'quarter': return this.currencyService.getAvgByQuarter(this.selectedYear, this.selectedQuarter);
      default:        return this.currencyService.getAvgByMonth(this.selectedYear, this.selectedMonth);
    }
  }

  private handleError(err: any): void {
    this.errorMsg   = err.error?.message ?? err.message;
    this.loading    = false;
    this.loadingMsg = '';
    this.snackBar.open(this.errorMsg, 'Zamknij', { duration: 5000, panelClass: 'snack-error' });
  }

  monthName(m: number): string {
    return new Date(2000, m - 1).toLocaleString('pl-PL', { month: 'long' });
  }
}
