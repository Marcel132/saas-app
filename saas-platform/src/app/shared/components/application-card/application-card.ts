import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { FormatCurrencyPipe } from '@shared/pipes/format-currency-pipe';
import { DatePipe } from '@angular/common';
import { RouterLink } from "@angular/router";
import { UiBadge } from "@shared/ui";

@Component({
  selector: 'app-application-card',
  imports: [
    FormatCurrencyPipe,
    DatePipe,
    RouterLink,
    UiBadge
],
  templateUrl: './application-card.html',
  styleUrl: './application-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ApplicationCard {
  title = input.required<string>()
  maxBudget = input.required<number>()
  status = input.required<string>()
  appliedAt = input.required<Date>()
  route = input<string>()
}
