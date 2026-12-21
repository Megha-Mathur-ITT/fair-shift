import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { finalize, Observable } from 'rxjs';

import { apiErrorMessage } from '../../../../core/http/api-error-message';
import { Skill } from '../../../../core/models/skill.models';
import { SkillService } from '../../../../services/skill.service';

const NAME_MIN_LENGTH = 2;
const NAME_MAX_LENGTH = 80;
const CODE_MIN_LENGTH = 2;
const CODE_MAX_LENGTH = 40;
const SKILL_CODE_PATTERN = /^[A-Za-z0-9_]+$/;

export interface SkillDialogData {
  skillToEdit: Skill | null;
}

@Component({
  selector: 'app-skill-dialog',
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule],
  templateUrl: './skill-dialog.component.html'
})
export class SkillDialogComponent {
  private readonly skillService = inject(SkillService);
  private readonly dialogRef = inject<MatDialogRef<SkillDialogComponent, Skill>>(MatDialogRef);

  readonly skillToEdit = inject<SkillDialogData>(MAT_DIALOG_DATA).skillToEdit;
  readonly isSaving = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly skillForm = inject(FormBuilder).nonNullable.group({
    name: [this.skillToEdit?.name ?? '', [
      Validators.required,
      Validators.minLength(NAME_MIN_LENGTH),
      Validators.maxLength(NAME_MAX_LENGTH)
    ]],
    code: [
      { value: this.skillToEdit?.code ?? '', disabled: this.skillToEdit !== null },
      [
        Validators.required,
        Validators.minLength(CODE_MIN_LENGTH),
        Validators.maxLength(CODE_MAX_LENGTH),
        Validators.pattern(SKILL_CODE_PATTERN)
      ]
    ]
  });

  save(): void {
    if (this.skillForm.invalid) {
      this.skillForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set(null);
    this.saveSkill()
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: skill => this.dialogRef.close(skill),
        error: error => this.errorMessage.set(apiErrorMessage(error))
      });
  }

  private saveSkill(): Observable<Skill> {
    const name = this.skillForm.controls.name.value.trim();
    if (!this.skillToEdit) {
      return this.skillService.createSkill({ name, code: this.skillForm.controls.code.value.trim() });
    }
    return this.skillService.updateSkill(this.skillToEdit.skillId, { name, isActive: this.skillToEdit.isActive });
  }
}
