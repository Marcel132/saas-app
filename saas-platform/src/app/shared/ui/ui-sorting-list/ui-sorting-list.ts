import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'ui-sorting-list',
  imports: [
    TranslocoDirective,
    FormsModule
  ],
  templateUrl: './ui-sorting-list.html',
  styleUrl: './ui-sorting-list.scss',
  changeDetection:
    ChangeDetectionStrategy.OnPush,
})
export class UiSortingList<T> {
  readonly options = input.required<T[]>();
  readonly langPrefix = input.required<string>()
  readonly setId = input.required<string>()
  readonly value = input<T | null>(null);

  readonly valueChange = output<T>()

  protected onChange(value: T): void {
    this.valueChange.emit(value)
  }
}
