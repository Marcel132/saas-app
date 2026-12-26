import { Component, EventEmitter, inject, input, Output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AsYouType } from 'libphonenumber-js';
import { MatIcon } from "@angular/material/icon";


import { RegisterCompanyRequest } from '@core/models/auth/register-company-request';
import { UiFormContainer } from '@shared/ui';
import { RequestState } from '@core/utils/request-state';

@Component({
  selector: 'app-company-form',
  imports: [
    ReactiveFormsModule,
    MatIcon,
    UiFormContainer
],
  templateUrl: './company-form.html',
  styleUrl: './company-form.scss',
})
export class CompanyForm {
  private readonly router = inject(Router);
  private formatter = new AsYouType();

  @Output()
  register = new EventEmitter<RegisterCompanyRequest>();
  readonly requestState = input.required<RequestState>();

  showPassword: boolean = false;

  form = new FormGroup({
    email: new FormControl('', {
      validators: [
        Validators.required,
        Validators.email,
        Validators.maxLength(254)
      ],
      nonNullable: true
    }),
    password: new FormControl('', {
      validators: [
        Validators.required,
        Validators.minLength(8),
        Validators.maxLength(64),
        Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d]).+$/)
      ],
      nonNullable: true
    }),
    publicName: new FormControl('', {
      validators: [
        Validators.required,
        Validators.maxLength(256)
      ],
      nonNullable: true
    }),
    phone: new FormControl<string | null>(null, {
      validators: [
        Validators.maxLength(30)
      ],
      nonNullable: true
    }),
    bio: new FormControl<string | null>(null, {
      validators: [
        Validators.maxLength(1000)
      ]
    }),
    websiteUrl: new FormControl<string | null>(null, {
      validators: [
        Validators.maxLength(256),
        Validators.pattern(/^(https?:\/\/)?([\w-]+(\.[\w-]+)+)(\/[\w-]*)*\/?$/)
      ]
    })
  });

  onPhoneInput(event: Event) {
    const input = event.target as HTMLInputElement;

    this.formatter.reset();

    input.value = this.formatter.input(input.value);
  }

  onSubmit(): void {
    if(this.form.invalid){
      this.form.markAllAsTouched();
      return;
    }
    const raw = this.form.getRawValue();

    this.register.emit({
      ...raw,
      bio: raw.bio?.trim() || null,
      websiteUrl: raw.websiteUrl?.trim() || null
    });
  }

    returnToHome(){
    return this.router.navigate([''])
  }
}
