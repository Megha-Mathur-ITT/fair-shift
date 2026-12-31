import { Location } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { AuthSessionStore } from '../../../core/auth/auth-session.store';
import {
  API_ERROR_CODES,
  LOGIN_NOTICE_BY_REASON,
  LOGIN_REASON_QUERY_PARAM,
  ROUTE_PATHS
} from '../../../core/constants/app.constants';
import { apiErrorCode, apiErrorMessage } from '../../../core/http/api-error-message';
import { ReactivationRequestNavigationState } from '../../../core/models/reactivation.models';
import { EMAIL_WITH_DOTTED_DOMAIN } from '../../../core/validation/form-patterns';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-login',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressBarModule
  ],
  templateUrl: './login.component.html',
  styleUrl: '../auth-card.scss'
})
export class LoginComponent {
  private readonly authService = inject(AuthService);
  private readonly sessionStore = inject(AuthSessionStore);
  private readonly router = inject(Router);

  readonly registerPath = ROUTE_PATHS.register;
  readonly notice = noticeFor(inject(ActivatedRoute).snapshot.queryParamMap.get(LOGIN_REASON_QUERY_PARAM));
  readonly isSubmitting = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly isAccountInactive = signal(false);
  readonly isPasswordVisible = signal(false);

  readonly loginForm = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.pattern(EMAIL_WITH_DOTTED_DOMAIN)]],
    password: ['', Validators.required]
  });

  constructor() {
    if (this.notice) {
      inject(Location).replaceState(ROUTE_PATHS.login);
    }
  }

  togglePasswordVisibility(): void {
    this.isPasswordVisible.update(isVisible => !isVisible);
  }

  submit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.isAccountInactive.set(false);
    this.authService
      .login(this.loginForm.getRawValue())
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => this.router.navigateByUrl(this.sessionStore.homePath()),
        error: error => {
          this.errorMessage.set(apiErrorMessage(error));
          this.isAccountInactive.set(apiErrorCode(error) === API_ERROR_CODES.accountInactive);
        }
      });
  }

  requestReactivation(): void {
    const state: ReactivationRequestNavigationState = { email: this.loginForm.controls.email.value };
    this.router.navigateByUrl(ROUTE_PATHS.reactivationRequest, { state });
  }
}

function noticeFor(reason: string | null): string | null {
  return reason ? LOGIN_NOTICE_BY_REASON[reason] ?? null : null;
}
