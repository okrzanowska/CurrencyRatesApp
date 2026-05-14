/** Model zagregowanych statystyk kursu waluty za okres (rok / kwartał / miesiąc). */
export interface AggregatedRate {
  currencyCode: string;
  currencyName: string;
  avgMid:       number;
  minMid:       number;
  maxMid:       number;
  sampleCount:  number;
  year:         number;
  quarter:      number | null;
  month:        number | null;
}
