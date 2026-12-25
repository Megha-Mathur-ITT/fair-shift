import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';
import { finalize } from 'rxjs';

import { DAYS_OF_WEEK } from '../../../../core/constants/days-of-week';
import { ToastService } from '../../../../core/feedback/toast.service';
import { AvailabilityWindow, DayOfWeek } from '../../../../core/models/volunteer.models';
import { END_NOT_AFTER_START_ERROR, endAfterStart } from '../../../../core/validation/time-range.validators';
import { VolunteerService } from '../../../../services/volunteer.service';

const TIME_LENGTH = 'HH:mm'.length;
const NEW_WINDOW: AvailabilityWindow = { dayOfWeek: 'Monday', startTime: '09:00', endTime: '17:00' };

type WindowRow = FormGroup<{
  dayOfWeek: FormControl<DayOfWeek>;
  startTime: FormControl<string>;
  endTime: FormControl<string>;
}>;

@Component({
  selector: 'app-availability-card',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressBarModule,
    MatSelectModule,
    MatTooltipModule
  ],
  templateUrl: './availability-card.component.html',
  styleUrl: './availability-card.component.scss'
})
export class AvailabilityCardComponent {
  private readonly volunteerService = inject(VolunteerService);
  private readonly toast = inject(ToastService);
  private readonly formBuilder = inject(FormBuilder).nonNullable;

  readonly days = DAYS_OF_WEEK;
  readonly endNotAfterStartError = END_NOT_AFTER_START_ERROR;
  readonly isLoading = signal(true);
  readonly isSaving = signal(false);
  readonly windowsForm = this.formBuilder.array<WindowRow>([]);

  constructor() {
    this.volunteerService
      .getMyAvailability()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: windows => this.showSaved(windows),
        error: error => this.toast.error(error)
      });
  }

  addWindow(): void {
    this.windowsForm.push(this.createRow(NEW_WINDOW));
    this.windowsForm.markAsDirty();
  }

  removeWindow(index: number): void {
    this.windowsForm.removeAt(index);
    this.windowsForm.markAsDirty();
  }

  save(): void {
    if (this.windowsForm.invalid) {
      this.windowsForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.volunteerService
      .replaceMyAvailability(this.toRequest())
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: windows => {
          this.showSaved(windows);
          this.toast.success('Your availability is saved.');
        },
        error: error => this.toast.error(error)
      });
  }

  private showSaved(windows: AvailabilityWindow[]): void {
    this.windowsForm.clear();
    mondayFirst(windows).forEach(window => this.windowsForm.push(this.createRow(window)));
    this.windowsForm.markAsPristine();
  }

  private createRow(window: AvailabilityWindow): WindowRow {
    return this.formBuilder.group(
      {
        dayOfWeek: [window.dayOfWeek, Validators.required],
        startTime: [hoursAndMinutes(window.startTime), Validators.required],
        endTime: [hoursAndMinutes(window.endTime), Validators.required]
      },
      { validators: endAfterStart }
    );
  }

  private toRequest(): AvailabilityWindow[] {
    return this.windowsForm.getRawValue().map(window => ({
      dayOfWeek: window.dayOfWeek,
      startTime: `${window.startTime}:00`,
      endTime: `${window.endTime}:00`
    }));
  }
}

function mondayFirst(windows: AvailabilityWindow[]): AvailabilityWindow[] {
  return [...windows].sort((left, right) =>
    DAYS_OF_WEEK.indexOf(left.dayOfWeek) - DAYS_OF_WEEK.indexOf(right.dayOfWeek)
    || left.startTime.localeCompare(right.startTime));
}

function hoursAndMinutes(time: string): string {
  return time.slice(0, TIME_LENGTH);
}
