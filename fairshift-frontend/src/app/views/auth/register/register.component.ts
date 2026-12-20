import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { LOGIN_REASON_QUERY_PARAM, LOGIN_REASONS, ROUTE_PATHS } from '../../../core/constants/app.constants';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { EMAIL_WITH_DOTTED_DOMAIN, LETTER_AND_NUMBER } from '../../../core/validation/form-patterns';
import { AuthService } from '../../../services/auth.service';

const NAME_MIN_LENGTH = 2;
const NAME_MAX_LENGTH = 120;
const PASSWORD_MIN_LENGTH = 8;
const PASSWORD_MAX_LENGTH = 100;
@Component({
  selector: 'app-register',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressBarModule
  ],
  templateUrl: './register.component.html',
  styleUrl: '../auth-card.scss'
})
export class RegisterComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly loginPath = ROUTE_PATHS.login;
  readonly nameMinLength = NAME_MIN_LENGTH;
  readonly passwordMinLength = PASSWORD_MIN_LENGTH;
  readonly isSubmitting = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly registerForm = inject(FormBuilder).nonNullable.group(
    {
      name: ['', [
        Validators.required,
        Validators.minLength(NAME_MIN_LENGTH),
        Validators.maxLength(NAME_MAX_LENGTH)
      ]],
      email: ['', [Validators.required, Validators.pattern(EMAIL_WITH_DOTTED_DOMAIN)]],
      password: ['', [
        Validators.required,
        Validators.minLength(PASSWORD_MIN_LENGTH),
        Validators.maxLength(PASSWORD_MAX_LENGTH),
        Validators.pattern(LETTER_AND_NUMBER)
      ]],
      confirmPassword: ['', Validators.required]
    },
    { validators: passwordsMatch }
  );

  submit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    const { name, email, password } = this.registerForm.getRawValue();
    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.authService
      .register({ name: name.trim(), email: email.trim(), password })
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => this.router.navigate([ROUTE_PATHS.login], {
          queryParams: { [LOGIN_REASON_QUERY_PARAM]: LOGIN_REASONS.registered }
        }),
        error: error => this.errorMessage.set(apiErrorMessage(error))
      });
  }
}

const passwordsMatch: ValidatorFn = (form: AbstractControl): ValidationErrors | null => {
  const password = form.get('password')?.value;
  const confirmPassword = form.get('confirmPassword')?.value;
  return password === confirmPassword ? null : { passwordMismatch: true };
};
