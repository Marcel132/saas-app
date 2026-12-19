import { ChangeDetectionStrategy, Component, input, model, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'ui-search',
  imports: [
    FormsModule
  ],
  templateUrl: './ui-search.html',
  styleUrl: './ui-search.scss',
  changeDetection:
    ChangeDetectionStrategy.OnPush,
})
export class UiSearch {
  readonly placeholder = input<string>();
  readonly value = model('');

  readonly search= output<void>();

  protected onSearch(): void {
    this.search.emit();
  }
}
