import { Component, input, output } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { RequestState } from '../../../core/utils/request-state';
import { Message } from '../message/message';

@Component({
  selector: 'app-form-container',
  imports: [
    ReactiveFormsModule,
    Message
  ],
  templateUrl: './form-container.html',
  styleUrl: './form-container.scss',
})
export class FormContainer {
  readonly title = input.required<string>();
  readonly subtitle = input<string>();
  readonly form = input.required<FormGroup>();
  readonly requestState = input<RequestState>({ state: 'idle', message: '' });

  readonly submitLabel = input<string>("Zapisz");
  readonly showCancelLabel = input<boolean>(true);
  readonly cancelLabel = input<string>("Anuluj");

  readonly submitted = output<void>();
  readonly cancelled = output<void>();

  protected onSubmit(): void {
    if(this.form().invalid){
      this.form().markAllAsTouched()
      return;
    }

    this.submitted.emit();
  }
}
