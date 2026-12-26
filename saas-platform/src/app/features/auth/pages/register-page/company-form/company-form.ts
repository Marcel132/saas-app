import { Component, EventEmitter, inject, input, Output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AsYouType } from 'libphonenumber-js';
import { MatIcon } from "@angular/material/icon";


import { RegisterCompanyRequest } from '@core/models/auth/register-company-request';
import { UiFormContainer, UiInfoTooltip } from '@shared/ui';
import { RequestState } from '@core/utils/request-state';
import { MAX_LENGTHS } from '@core/constants/max-lengths.const';

@Component({
  selector: 'app-company-form',
  imports: [
    ReactiveFormsModule,
    MatIcon,
    UiFormContainer,
    UiInfoTooltip
],
  templateUrl: './company-form.html',
  styleUrl: './company-form.scss',
})
export class CompanyForm {
  private readonly router = inject(Router);
  private formatter = new AsYouType('PL');
  protected readonly maxLengths = MAX_LENGTHS;

  @Output()
  register = new EventEmitter<RegisterCompanyRequest>();
  readonly requestState = input.required<RequestState>();

  showPassword: boolean = false;

  form = new FormGroup({
    email: new FormControl('', {
      validators: [
        Validators.required,
        Validators.email,
        Validators.maxLength(MAX_LENGTHS.email)
      ],
      nonNullable: true
    }),
    password: new FormControl('', {
      validators: [
        Validators.required,
        Validators.minLength(8),
        Validators.maxLength(MAX_LENGTHS.password),
        Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d]).+$/)
      ],
      nonNullable: true
    }),
    publicName: new FormControl('', {
      validators: [
        Validators.required,
        Validators.maxLength(MAX_LENGTHS.profile.company.publicName)
      ],
      nonNullable: true
    }),
    phone: new FormControl<string | null>(null, {
      validators: [
        Validators.maxLength(MAX_LENGTHS.profile.phone)
      ],
    }),
    bio: new FormControl<string | null>(null, {
      validators: [
        Validators.maxLength(MAX_LENGTHS.profile.bio)
      ]
    }),
    websiteUrl: new FormControl<string | null>(null, {
      validators: [
        Validators.maxLength(MAX_LENGTHS.profile.url),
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
      phone: raw.phone?.trim() || null,
      websiteUrl: raw.websiteUrl?.trim() || null
    });
  }

    returnToHome(){
    return this.router.navigate([''])
  }
}
