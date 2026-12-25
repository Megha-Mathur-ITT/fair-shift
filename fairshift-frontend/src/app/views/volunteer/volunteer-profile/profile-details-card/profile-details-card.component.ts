import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from 'rxjs';

import { ToastService } from '../../../../core/feedback/toast.service';
import { CurrentUser } from '../../../../core/models/auth.models';
import { AuthService } from '../../../../services/auth.service';
import { ProfileService } from '../../../../services/profile.service';

const NAME_MIN_LENGTH = 2;
const NAME_MAX_LENGTH = 120;

@Component({
  selector: 'app-profile-details-card',
  imports: [ReactiveFormsModule, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule],
  templateUrl: './profile-details-card.component.html',
  styles: 'form { display: flex; flex-wrap: wrap; gap: 16px; padding-top: 16px; } mat-form-field { flex: 1 1 260px; }'
})
export class ProfileDetailsCardComponent {
  private readonly profileService = inject(ProfileService);
  private readonly toast = inject(ToastService);

  readonly email = signal('');
  readonly isSaving = signal(false);
  readonly detailsForm = inject(FormBuilder).nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(NAME_MIN_LENGTH), Validators.maxLength(NAME_MAX_LENGTH)]]
  });

  constructor() {
    inject(AuthService).getCurrentUser().subscribe({
      next: currentUser => this.showSaved(currentUser),
      error: error => this.toast.error(error)
    });
  }

  save(): void {
    if (this.detailsForm.invalid) {
      this.detailsForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.profileService
      .updateMyName(this.detailsForm.getRawValue().name.trim())
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: currentUser => {
          this.showSaved(currentUser);
          this.toast.success('Your name is saved.');
        },
        error: error => this.toast.error(error)
      });
  }

  private showSaved(currentUser: CurrentUser): void {
    this.email.set(currentUser.email);
    this.detailsForm.reset({ name: currentUser.name });
  }
}
