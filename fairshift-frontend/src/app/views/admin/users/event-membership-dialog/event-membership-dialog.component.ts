import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { finalize } from 'rxjs';

import { apiErrorMessage } from '../../../../core/http/api-error-message';
import { EventMembership, EventRole } from '../../../../core/models/auth.models';
import { EventSummary } from '../../../../core/models/event.models';
import { UserSummary } from '../../../../core/models/user.models';
import { EventService } from '../../../../services/event.service';

export interface EventMembershipDialogData {
  user: UserSummary;
  events: EventSummary[];
}

@Component({
  selector: 'app-event-membership-dialog',
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, MatFormFieldModule, MatSelectModule],
  templateUrl: './event-membership-dialog.component.html'
})
export class EventMembershipDialogComponent {
  private readonly eventService = inject(EventService);
  private readonly dialogRef = inject<MatDialogRef<EventMembershipDialogComponent, EventMembership>>(MatDialogRef);

  readonly data = inject<EventMembershipDialogData>(MAT_DIALOG_DATA);
  readonly roles: EventRole[] = ['Volunteer', 'Coordinator'];
  readonly openEvents = this.data.events.filter(event => event.status !== 'Closed');
  readonly isSaving = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly membershipForm = inject(FormBuilder).nonNullable.group({
    eventId: [0, Validators.min(1)],
    role: ['Volunteer' as EventRole, Validators.required]
  });

  private readonly selectedEventId = toSignal(this.membershipForm.controls.eventId.valueChanges, { initialValue: 0 });

  readonly currentRoleOnSelectedEvent = computed(() =>
    this.data.user.eventMemberships.find(membership => membership.eventId === this.selectedEventId())?.role ?? null
  );

  save(): void {
    if (this.membershipForm.invalid) {
      this.membershipForm.markAllAsTouched();
      return;
    }

    const { eventId, role } = this.membershipForm.getRawValue();
    this.isSaving.set(true);
    this.errorMessage.set(null);
    this.eventService
      .grantMembership(eventId, this.data.user.userId, role)
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: membership => this.dialogRef.close(membership),
        error: error => this.errorMessage.set(apiErrorMessage(error))
      });
  }
}
