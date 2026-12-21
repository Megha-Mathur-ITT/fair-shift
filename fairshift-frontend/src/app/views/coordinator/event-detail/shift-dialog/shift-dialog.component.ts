import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { finalize, map, Observable } from 'rxjs';

import { apiErrorMessage } from '../../../../core/http/api-error-message';
import { EventDetails } from '../../../../core/models/event.models';
import { SaveShiftRequest, Shift, ShiftUpdateResponse } from '../../../../core/models/shift.models';
import { Skill } from '../../../../core/models/skill.models';
import { ShiftService } from '../../../../services/shift.service';

const TITLE_MIN_LENGTH = 2;
const TITLE_MAX_LENGTH = 160;
const MIN_HEADCOUNT = 1;
const DATE_LENGTH = 'YYYY-MM-DD'.length;
const TIME_START_INDEX = 'YYYY-MM-DDT'.length;
const TIME_LENGTH = 'HH:mm'.length;

export interface ShiftDialogData {
  event: EventDetails;
  shiftToEdit: Shift | null;
  skills: Skill[];
}

type SkillOption = Pick<Skill, 'skillId' | 'name'>;

@Component({
  selector: 'app-shift-dialog',
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './shift-dialog.component.html',
  styleUrl: './shift-dialog.component.scss'
})
export class ShiftDialogComponent {
  private readonly shiftService = inject(ShiftService);
  private readonly dialogRef = inject<MatDialogRef<ShiftDialogComponent, ShiftUpdateResponse>>(MatDialogRef);

  readonly data = inject<ShiftDialogData>(MAT_DIALOG_DATA);
  readonly shiftToEdit = this.data.shiftToEdit;
  readonly skillOptions = skillOptionsFor(this.data);
  readonly minHeadcount = MIN_HEADCOUNT;
  readonly isSaving = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly shiftForm = inject(FormBuilder).nonNullable.group(
    {
      title: [this.shiftToEdit?.title ?? '', [
        Validators.required,
        Validators.minLength(TITLE_MIN_LENGTH),
        Validators.maxLength(TITLE_MAX_LENGTH)
      ]],
      date: [this.shiftToEdit ? datePart(this.shiftToEdit.startTime) : this.data.event.startDate, Validators.required],
      startTime: [this.shiftToEdit ? timePart(this.shiftToEdit.startTime) : '09:00', Validators.required],
      endTime: [this.shiftToEdit ? timePart(this.shiftToEdit.endTime) : '13:00', Validators.required],
      requiredSkillId: [this.shiftToEdit?.requiredSkillId ?? (null as number | null)],
      headcount: [this.shiftToEdit?.headcount ?? MIN_HEADCOUNT, [Validators.required, Validators.min(MIN_HEADCOUNT)]]
    },
    { validators: endAfterStart }
  );

  save(): void {
    if (this.shiftForm.invalid) {
      this.shiftForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set(null);
    this.saveShift(this.toRequest())
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: result => this.dialogRef.close(result),
        error: error => this.errorMessage.set(apiErrorMessage(error))
      });
  }

  private saveShift(request: SaveShiftRequest): Observable<ShiftUpdateResponse> {
    if (!this.shiftToEdit) {
      return this.shiftService
        .createShift(this.data.event.eventId, request)
        .pipe(map(shift => ({ shift, assignmentConflicts: [] })));
    }
    return this.shiftService.updateShift(this.shiftToEdit.shiftId, request);
  }

  private toRequest(): SaveShiftRequest {
    const { title, date, startTime, endTime, requiredSkillId, headcount } = this.shiftForm.getRawValue();
    return {
      title: title.trim(),
      startTime: wallClock(date, startTime),
      endTime: wallClock(date, endTime),
      requiredSkillId,
      headcount
    };
  }
}

/** Keeps a retired skill selectable on a shift that already uses it. */
function skillOptionsFor({ skills, shiftToEdit }: ShiftDialogData): SkillOption[] {
  const options: SkillOption[] = [...skills];
  const currentSkillId = shiftToEdit?.requiredSkillId;
  if (currentSkillId && !skills.some(skill => skill.skillId === currentSkillId)) {
    options.push({ skillId: currentSkillId, name: `${shiftToEdit!.requiredSkillName} (retired)` });
  }
  return options;
}

function datePart(dateTime: string): string {
  return dateTime.slice(0, DATE_LENGTH);
}

function timePart(dateTime: string): string {
  return dateTime.slice(TIME_START_INDEX, TIME_START_INDEX + TIME_LENGTH);
}

function wallClock(date: string, time: string): string {
  return `${date}T${time}:00`;
}

/** "HH:mm" strings compare correctly as text. */
function endAfterStart(form: AbstractControl): ValidationErrors | null {
  const { startTime, endTime } = form.value as { startTime: string; endTime: string };
  return startTime && endTime && endTime <= startTime ? { endNotAfterStart: true } : null;
}
