import { Component, Input, OnChanges, ViewChild, AfterViewInit } from '@angular/core';
import { CommonModule }          from '@angular/common';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatSortModule, MatSort } from '@angular/material/sort';
import { MatChipsModule }        from '@angular/material/chips';
import { MatTooltipModule }      from '@angular/material/tooltip';
import { CurrencyRate }          from '../../models/currency-rate.model';
import { AggregatedRate }        from '../../models/aggregated-rate.model';

@Component({
  selector:    'app-currency-table',
  standalone:  true,
  imports:     [CommonModule, MatTableModule, MatSortModule,
                MatChipsModule, MatTooltipModule],
  templateUrl: './currency-table.component.html',
  styleUrls:   ['./currency-table.component.css'],
})
export class CurrencyTableComponent implements OnChanges, AfterViewInit {
  @Input() rates:           CurrencyRate[]   = [];
  @Input() aggregatedRates: AggregatedRate[] = [];
  @Input() mode:            'daily' | 'aggregated' = 'daily';
  @Input() emptyMessage     = 'Brak danych. Wybierz filtr i pobierz kursy.';

  @ViewChild(MatSort) sort!: MatSort;

  readonly dailyColumns = ['effectiveDate', 'currencyCode', 'currencyName', 'mid'];
  readonly aggColumns   = ['currencyCode', 'currencyName', 'avgMid', 'minMid', 'maxMid', 'sampleCount'];

  dailyDataSource = new MatTableDataSource<CurrencyRate>([]);

  get isEmpty(): boolean {
    return this.mode === 'daily'
      ? this.rates.length === 0
      : this.aggregatedRates.length === 0;
  }

  ngOnChanges(): void {
    this.dailyDataSource.data = this.rates;
    if (this.sort) this.dailyDataSource.sort = this.sort;
  }

  ngAfterViewInit(): void {
    this.dailyDataSource.sort = this.sort;
  }
}
