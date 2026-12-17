import { Component, input } from '@angular/core';
import { BaseContractDto } from '../../../features/main/models/response/base-contract-dto';
import { DatePipe } from '@angular/common';
import { CurrencyPipe } from '../../pipes/currency-pipe';

@Component({
  selector: 'ui-contract-card',
  imports: [
    CurrencyPipe,
    DatePipe,
],
  templateUrl:
    './ui-contract-card.html',
  styleUrl: './ui-contract-card.scss',
})
export class UiContractCard {
  readonly contract = input.required<BaseContractDto>();
  readonly author = input<string | null>();
}
