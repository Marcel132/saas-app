import { Component, computed, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from "@angular/router";
import { BreakpointObserver } from '@angular/cdk/layout';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';

import { RoleTypeValues } from '@features/auth/models/constants/role-type.const';
import { AuthStore } from '@features/auth/store/auth.store';
import { LayoutStore } from '@core/stores/layout.store';
import { UiTopbar } from '@shared/ui';

@Component({
  selector: 'app-main-layout',
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    UiTopbar
],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.scss',
})
export class MainLayout {
  private readonly authStore = inject(AuthStore);
  private readonly layoutStore = inject(LayoutStore);
  private readonly breakpointObserver = inject(BreakpointObserver);
  private readonly router = inject(Router);

  readonly currentUser = this.authStore.currentUser;

  readonly isSidebarCollapsed = this.layoutStore.isSidebarCollapsed.asReadonly();

  readonly roleType = RoleTypeValues;
  readonly isMobile = toSignal(
    this.breakpointObserver
      .observe('(max-width: 740px)')
      .pipe(map(res => res.matches)),
      {initialValue: window.innerWidth <= 740}
  );

  readonly displayName = computed(() => {
    const user = this.currentUser();
    if(!user)
      return "Użytkownik";

    return user.role === this.roleType.Company
      ? user.publicName
      : user.nickname
  })

  protected readonly baseRoute = computed(() => {
    return this.authStore.currentUser()?.role === this.roleType.Company
    ? 'company'
    : 'pentester';
  });

  private readonly companyLabelList = [
    { label: 'Dashboard', route: 'dashboard'},
    { label: 'Kontrakty', route: 'contracts'},
    { label: 'Raporty', route: 'reports'},
    { label: 'Profil', route: 'profile'},
    { label: 'Ustawienia', route: 'settings'}
  ];
  private readonly pentesterLabelList = [
    { label: 'Zlecenia', route: 'offers'},
    { label: 'Aplikacje', route: 'applications'},
    { label: 'Kontrakty', route: 'contracts'},
    { label: 'Raporty', route: 'reports'},
    { label: 'Profil', route: 'profile'},
    { label: 'Ustawienia', route: 'settings'}
  ];

  protected readonly navItems = computed(() => {
    const role = this.authStore.currentUser()?.role;

    return role === this.roleType.Company
      ? this.companyLabelList
      : role === this.roleType.Pentester
        ? this.pentesterLabelList
        : [ { label: 'error', route: ''}]
  })

  toggleSidebar() {
    this.layoutStore.toggleSidebar();
  }
  onNavClickOnMobile() {
    if(this.isMobile()){
      this.toggleSidebar();
    }
  }
  logout() {
    this.authStore.logout().subscribe(() => {
      this.router.navigate(['/'])
    });
  }
}
