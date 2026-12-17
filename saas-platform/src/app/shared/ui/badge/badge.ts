import { Component, computed, input } from '@angular/core';
import { BadgeVariant } from '../../models/badge-variant';

@Component({
  selector: 'ui-badge',
  imports: [],
  templateUrl: './badge.html',
  styleUrl: './badge.scss',
})
export class Badge {
  variant = input.required<BadgeVariant>();
  isClickable = input<boolean>(false);
  text = input.required<string>();

  readonly badgeClasses = computed(() => {
    return `${this.isClickable() ? 'badge-click' : 'badge'} ${this.variant()}`
  })
}
