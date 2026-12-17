import { Component, input } from '@angular/core';

@Component({
  selector: 'ui-spinner',
  imports: [],
  templateUrl: './spinner.html',
  styleUrl: './spinner.scss',
})
export class Spinner {
  size = input<number>(40);
  centered = input<boolean>(false);
}
