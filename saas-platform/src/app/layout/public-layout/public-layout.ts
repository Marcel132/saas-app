import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

import { LayoutStore } from '../../core/stores/layout.store';
import { toSignal } from '@angular/core/rxjs-interop';
import { BreakpointObserver } from '@angular/cdk/layout';
import { map } from 'rxjs';
import { UiTopbar } from '../../shared/ui/ui-topbar/ui-topbar';

@Component({
  selector: 'app-public-layout',
  imports: [
    RouterOutlet,
    RouterLink,
    UiTopbar
],
  templateUrl: './public-layout.html',
  styleUrl: './public-layout.scss',
})
export class PublicLayout {
  private readonly layoutStore = inject(LayoutStore);
  private readonly breakpointObserver = inject(BreakpointObserver);

  readonly isSidebarCollapsed = this.layoutStore.isSidebarCollapsed;

  readonly isMobile = toSignal(
    this.breakpointObserver
      .observe('(max-width: 740px)')
      .pipe(map(res => res.matches)),
      {initialValue: window.innerWidth <= 740}
  );

  readonly navList = [
    { label: 'Home', route: 'home'},
    { label: 'O nas', route: 'about-us'},
    { label: 'Zlecenia', route: 'contracts'},
    { label: 'Kontakt', route: 'contact'},
  ]

  toggleSidebar() {
    this.layoutStore.toggleSidebar();
  }
  onNavClickOnMobile() {
    if(this.isMobile()){
      this.toggleSidebar();
    }
  }
}
