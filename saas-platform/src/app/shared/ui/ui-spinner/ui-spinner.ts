import { Component, input } from '@angular/core';

@Component({
  selector: 'ui-spinner',
  imports: [],
  templateUrl: './ui-spinner.html',
  styleUrl: './ui-spinner.scss',
})
export class UiSpinner {
  size = input<number>(40);
  centered = input<boolean>(false);
}
