import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { BadgeVariant } from '@shared/models/badge-variant';

@Component({
  selector: 'ui-badge',
  imports: [],
  templateUrl: './ui-badge.html',
  styleUrl: './ui-badge.scss',
  changeDetection:
    ChangeDetectionStrategy.OnPush,
})
export class UiBadge {
  variant = input.required<BadgeVariant>();
  text = input.required<string>();
  isClickable = input<boolean>(false);

  readonly badgeClasses = computed(() => {
    return `${this.isClickable() ? 'badge-click' : 'badge'} ${this.variant()}`
  })
}
