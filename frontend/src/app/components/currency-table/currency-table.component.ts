import { Component, Input } from '@angular/core';
import { CommonModule }     from '@angular/common';
import { MatTableModule }   from '@angular/material/table';
import { CurrencyRate }     from '../../models/currency-rate.model';
import { AggregatedRate }   from '../../models/aggregated-rate.model';

@Component({
  selector:    'app-currency-table',
  standalone:  true,
  imports:     [CommonModule, MatTableModule],
  templateUrl: './currency-table.component.html',
  styleUrls:   ['./currency-table.component.css'],
})
export class CurrencyTableComponent {
  @Input() rates:           CurrencyRate[]   = [];
  @Input() aggregatedRates: AggregatedRate[] = [];
  @Input() mode:            'daily' | 'aggregated' = 'daily';
  @Input() emptyMessage     = 'Brak danych. Wybierz filtr i pobierz kursy.';

  readonly dailyColumns = ['effectiveDate', 'currencyCode', 'currencyName', 'mid'];
  readonly aggColumns   = ['dateRange', 'currencyCode', 'currencyName', 'avgMid', 'minMid', 'maxMid'];

  get isEmpty(): boolean {
    return this.mode === 'daily'
      ? this.rates.length === 0
      : this.aggregatedRates.length === 0;
  }

  /** Zwraca zakres dat dla wiersza agregacji w formacie DD.MM.YYYY - DD.MM.YYYY */
  dateRange(r: AggregatedRate): string {
    const fmt = (d: Date) => d.toLocaleDateString('pl-PL', {
      day: '2-digit', month: '2-digit', year: 'numeric',
    });

    if (r.month != null) {
      const start = new Date(r.year, r.month - 1, 1);
      const end   = new Date(r.year, r.month, 0);
      return `${fmt(start)} - ${fmt(end)}`;
    }

    if (r.quarter != null) {
      const startMonth = (r.quarter - 1) * 3;
      const start = new Date(r.year, startMonth, 1);
      const end   = new Date(r.year, startMonth + 3, 0);
      return `${fmt(start)} - ${fmt(end)}`;
    }

    // Rok
    const start = new Date(r.year, 0, 1);
    const end   = new Date(r.year, 11, 31);
    return `${fmt(start)} - ${fmt(end)}`;
  }
}
