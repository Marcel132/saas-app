import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RequestState } from '../../../core/utils/request-state';

@Component({
  selector: 'ui-message',
  imports: [],
  templateUrl: './ui-message.html',
  styleUrl: './ui-message.scss',
  changeDetection:
    ChangeDetectionStrategy.OnPush,
})
export class UiMessage {
  request = input.required<RequestState>();

  readonly messageClasses = computed(() => {
    return `message ${this.request().state}`
  })
}
