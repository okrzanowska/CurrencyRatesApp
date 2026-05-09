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
import { CurrencyService }         from './services/currency.service';
import { CurrencyRate }            from './models/currency-rate.model';
import { AggregatedRate }          from './models/aggregated-rate.model';
import { CurrencyTableComponent }  from './components/currency-table/currency-table.component';

export type FilterMode = 'all' | 'date' | 'year' | 'quarter' | 'month';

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
  statusMsg  = '';
  errorMsg   = '';

  readonly years    = Array.from({ length: 10 }, (_, i) => new Date().getFullYear() - i);
  readonly quarters = [1, 2, 3, 4];
  readonly months   = Array.from({ length: 12 }, (_, i) => i + 1);

  /** Tryb wyświetlania tabeli - dzienny dla all/date, zagregowany dla rok/kwartał/miesiąc. */
  get tableMode(): 'daily' | 'aggregated' {
    return (this.filterMode === 'all' || this.filterMode === 'date') ? 'daily' : 'aggregated';
  }

  constructor(
    private currencyService: CurrencyService,
    private snackBar: MatSnackBar,
  ) {}

  fetchFromNbp(): void {
    this.statusMsg = '';
    this.errorMsg  = '';
    this.loading   = true;

    this.currencyService.fetchFromNbp(this.selectedDate).subscribe({
      next: res => {
        this.statusMsg = res.message;
        this.loading   = false;
        this.snackBar.open(res.message, 'OK', { duration: 4000, panelClass: 'snack-success' });
      },
      error: err => {
        this.errorMsg = err.error?.message ?? err.message;
        this.loading  = false;
        this.snackBar.open(this.errorMsg, 'Zamknij', { duration: 5000, panelClass: 'snack-error' });
      },
    });
  }

  loadRates(): void {
    this.statusMsg       = '';
    this.errorMsg        = '';
    this.loading         = true;
    this.rates           = [];
    this.aggregatedRates = [];

    if (this.tableMode === 'daily') {
      this.buildDailyQuery().subscribe({
        next:  data => { this.rates   = data; this.loading = false; },
        error: err  => this.handleError(err),
      });
    } else {
      this.buildAggQuery().subscribe({
        next:  data => { this.aggregatedRates = data; this.loading = false; },
        error: err  => this.handleError(err),
      });
    }
  }

  private buildDailyQuery() {
    switch (this.filterMode) {
      case 'all':  return this.currencyService.getAll();
      default:     return this.currencyService.getByDate(this.selectedDate);
    }
  }

  private buildAggQuery() {
    switch (this.filterMode) {
      case 'year':    return this.currencyService.getAvgByYear(this.selectedYear);
      case 'quarter': return this.currencyService.getAvgByQuarter(this.selectedYear, this.selectedQuarter);
      default:        return this.currencyService.getAvgByMonth(this.selectedYear, this.selectedMonth);
    }
  }

  private handleError(err: any): void {
    this.errorMsg = err.error?.message ?? err.message;
    this.loading  = false;
    this.snackBar.open(this.errorMsg, 'Zamknij', { duration: 5000, panelClass: 'snack-error' });
  }

  monthName(m: number): string {
    return new Date(2000, m - 1).toLocaleString('pl-PL', { month: 'long' });
  }
}
