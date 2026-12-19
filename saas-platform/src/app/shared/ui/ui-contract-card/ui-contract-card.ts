import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { BaseContractDto } from '@features/models/base-contract-dto';
import { DatePipe } from '@angular/common';
import { FormatCurrencyPipe } from '@shared/pipes/format-currency-pipe';

@Component({
  selector: 'ui-contract-card',
  imports: [
    FormatCurrencyPipe,
    DatePipe,
],
  templateUrl: './ui-contract-card.html',
  styleUrl: './ui-contract-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UiContractCard {
  readonly contract = input.required<BaseContractDto>();
  readonly author = input<string | null>();
}
