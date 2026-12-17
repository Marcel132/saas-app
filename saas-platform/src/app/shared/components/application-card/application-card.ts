import { Component, input } from '@angular/core';
import { CurrencyPipe } from '../../pipes/currency-pipe';
import { DatePipe } from '@angular/common';
import { RouterLink } from "@angular/router";
import { UiBadge } from "../../ui/ui-badge/ui-badge";

@Component({
  selector: 'app-application-card',
  imports: [
    CurrencyPipe,
    DatePipe,
    RouterLink,
    UiBadge
],
  templateUrl: './application-card.html',
  styleUrl: './application-card.scss',
})
export class ApplicationCard {
  title = input.required<string>()
  maxBudget = input.required<number>()
  status = input.required<string>()
  appliedAt = input.required<Date>()
  route = input<string>()
}
