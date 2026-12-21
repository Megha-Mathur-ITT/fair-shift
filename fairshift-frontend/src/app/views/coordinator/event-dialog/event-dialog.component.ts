import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { finalize, Observable } from 'rxjs';

import { apiErrorMessage } from '../../../core/http/api-error-message';
import { EventDetails, UpdateEventRequest } from '../../../core/models/event.models';
import { EventService } from '../../../services/event.service';
import { createEventForm } from '../../../shared/event-form-fields/event-form';
import { EventFormFieldsComponent } from '../../../shared/event-form-fields/event-form-fields.component';

export interface EventDialogData {
  eventToEdit: EventDetails | null;
}

@Component({
  selector: 'app-event-dialog',
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, EventFormFieldsComponent],
  templateUrl: './event-dialog.component.html'
})
export class EventDialogComponent {
  private readonly eventService = inject(EventService);
  private readonly dialogRef = inject<MatDialogRef<EventDialogComponent, EventDetails>>(MatDialogRef);

  readonly eventToEdit = inject<EventDialogData>(MAT_DIALOG_DATA).eventToEdit;
  readonly isSaving = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly eventForm = createEventForm(inject(FormBuilder), this.eventToEdit);

  save(): void {
    if (this.eventForm.invalid) {
      this.eventForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set(null);
    this.saveEvent()
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: savedEvent => this.dialogRef.close(savedEvent),
        error: error => this.errorMessage.set(apiErrorMessage(error))
      });
  }

  private saveEvent(): Observable<EventDetails> {
    const { title, venue, startDate, endDate, matchingStrategy } = this.eventForm.getRawValue();
    const details: UpdateEventRequest = { title: title.trim(), venue: venue.trim(), startDate, endDate };
    if (!this.eventToEdit) {
      return this.eventService.createEvent({ ...details, matchingStrategy });
    }
    return this.eventService.updateEvent(this.eventToEdit.eventId, details);
  }
}
