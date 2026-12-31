import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { ROUTE_PATHS } from '../../../core/constants/app.constants';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { ReactivationRequestNavigationState } from '../../../core/models/reactivation.models';
import { EMAIL_WITH_DOTTED_DOMAIN } from '../../../core/validation/form-patterns';
import { AuthService } from '../../../services/auth.service';

const MESSAGE_MAX_LENGTH = 500;

@Component({
  selector: 'app-reactivation-request',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressBarModule
  ],
  templateUrl: './reactivation-request.component.html',
  styleUrl: '../auth-card.scss'
})
export class ReactivationRequestComponent {
  private readonly authService = inject(AuthService);

  readonly loginPath = ROUTE_PATHS.login;
  readonly messageMaxLength = MESSAGE_MAX_LENGTH;
  readonly isSubmitting = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  readonly requestForm = inject(FormBuilder).nonNullable.group({
    email: [emailFromNavigation(inject(Router)), [Validators.required, Validators.pattern(EMAIL_WITH_DOTTED_DOMAIN)]],
    password: ['', Validators.required],
    message: ['', Validators.maxLength(MESSAGE_MAX_LENGTH)]
  });

  submit(): void {
    if (this.requestForm.invalid) {
      this.requestForm.markAllAsTouched();
      return;
    }

    const { email, password, message } = this.requestForm.getRawValue();
    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.authService
      .submitReactivationRequest({ email: email.trim(), password, message: message.trim() || undefined })
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: response => this.successMessage.set(response.message),
        error: error => this.errorMessage.set(apiErrorMessage(error))
      });
  }
}

function emailFromNavigation(router: Router): string {
  const state = (router.getCurrentNavigation()?.extras.state ?? history.state) as
    ReactivationRequestNavigationState | null;
  return state?.email ?? '';
}
