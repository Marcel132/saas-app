import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { MatIcon } from '@angular/material/icon';
import { MatTooltip } from '@angular/material/tooltip';

@Component({
  selector: 'ui-info-tooltip',
  imports: [
    MatIcon,
    MatTooltip
  ],
  templateUrl: './ui-info-tooltip.html',
  styleUrl: './ui-info-tooltip.scss',
  changeDetection:
    ChangeDetectionStrategy.OnPush,
})
export class UiInfoTooltip {
  text = input.required<string>()
}
