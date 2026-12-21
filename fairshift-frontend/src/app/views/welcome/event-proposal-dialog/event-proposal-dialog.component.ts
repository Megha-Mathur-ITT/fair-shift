import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize } from 'rxjs';

import { apiErrorMessage } from '../../../core/http/api-error-message';
import { EventProposal } from '../../../core/models/onboarding.models';
import { EventProposalService } from '../../../services/event-proposal.service';
import { createEventForm } from '../../../shared/event-form-fields/event-form';
import { EventFormFieldsComponent } from '../../../shared/event-form-fields/event-form-fields.component';

const MESSAGE_MAX_LENGTH = 500;

@Component({
  selector: 'app-event-proposal-dialog',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    EventFormFieldsComponent
  ],
  templateUrl: './event-proposal-dialog.component.html'
})
export class EventProposalDialogComponent {
  private readonly proposalService = inject(EventProposalService);
  private readonly dialogRef = inject<MatDialogRef<EventProposalDialogComponent, EventProposal>>(MatDialogRef);

  readonly isSaving = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly eventForm = createEventForm(inject(FormBuilder), null);
  readonly message = new FormControl('', { nonNullable: true, validators: Validators.maxLength(MESSAGE_MAX_LENGTH) });

  submit(): void {
    if (this.eventForm.invalid || this.message.invalid) {
      this.eventForm.markAllAsTouched();
      return;
    }

    const { title, venue, startDate, endDate, matchingStrategy } = this.eventForm.getRawValue();
    this.isSaving.set(true);
    this.errorMessage.set(null);
    this.proposalService
      .submitProposal({
        title: title.trim(),
        venue: venue.trim(),
        startDate,
        endDate,
        matchingStrategy,
        message: this.message.value.trim()
      })
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: proposal => this.dialogRef.close(proposal),
        error: error => this.errorMessage.set(apiErrorMessage(error))
      });
  }
}
