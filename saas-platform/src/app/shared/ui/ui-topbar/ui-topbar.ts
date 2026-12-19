import { ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'ui-topbar',
  imports: [
    RouterLink
  ],
  templateUrl: './ui-topbar.html',
  styleUrl: './ui-topbar.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UiTopbar {
  protected readonly isMenuOpen = signal(false);

  protected toggleMenu(): void {
    this.isMenuOpen.update(open => !open);
  }

  protected closeMenu(): void {
    this.isMenuOpen.set(false);
  }
}
