/** Model kursu waluty - odpowiada polu JSON z backendu. */
export interface CurrencyRate {
  id:            number;
  currencyCode:  string;
  currencyName:  string;
  mid:           number;
  effectiveDate: string;  // "yyyy-MM-dd"
  year:          number;
  quarter:       number;
  month:         number;
}
