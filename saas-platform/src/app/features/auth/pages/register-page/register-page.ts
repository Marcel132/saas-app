import { Component, effect, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from "@angular/forms";
import { AuthStore } from '../../store/auth.store';
import { Router, RouterLink } from '@angular/router';
import { CompanyForm } from './company-form/company-form';
import { PentesterForm } from './pentester-form/pentester-form';
import { RegisterCompanyRequest } from '../../models/register-company-request';
import { RegisterPentesterRequest } from '../../models/register-pentester-request';
import { RoleType } from '../../models/constants/role-type.const';

@Component({
  selector: 'app-register-page',
  imports: [
    ReactiveFormsModule,
    PentesterForm,
    CompanyForm,
    RouterLink
],
  templateUrl: './register-page.html',
  styleUrl: './register-page.scss',
})
export class RegisterPage {

  private readonly authStore = inject(AuthStore);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  protected readonly request = this.authStore.requestState;
  readonly accountType = signal<RoleType>('Pentester')

  constructor() {
    effect(() => {
      if (this.request().state == 'success')
        setTimeout(() => {
          this.router.navigate([`/app/${this.authStore.currentUser()?.role.toLowerCase()}`])
        }, 1000)
    })
  }

  ngOnInit() {
    this.authStore.clearRequestState();
  }

  onRegisterPentester(dto: RegisterPentesterRequest): void {
    this.authStore.registerPentester(dto)
      .subscribe();
  }
  onRegisterCompany(dto: RegisterCompanyRequest): void {
    this.authStore.registerCompany(dto)
      .subscribe();
  }

}

