import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { finalize } from 'rxjs';

import { ToastService } from '../../../core/feedback/toast.service';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { RuleSettings } from '../../../core/models/rule-settings.models';
import { RuleSettingsService } from '../../../services/rule-settings.service';
import { LoadErrorStateComponent } from '../../../shared/load-error-state/load-error-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

const WHOLE_NUMBER = /^\d+$/;

interface RuleSettingField {
  key: keyof RuleSettings;
  label: string;
  unit: string;
  hint: string;
  min: number;
  max: number;
}

const RULE_SETTING_FIELDS: readonly RuleSettingField[] = [
  {
    key: 'maxHoursPerDay',
    label: 'Maximum hours per day',
    unit: 'hours',
    hint: 'A volunteer cannot be assigned more than this in one day (BR-02).',
    min: 1,
    max: 24
  },
  {
    key: 'minRestGapMinutes',
    label: 'Minimum rest gap',
    unit: 'minutes',
    hint: 'Required break between two shifts of the same volunteer (BR-03).',
    min: 0,
    max: 720
  },
  {
    key: 'acceptWithinHours',
    label: 'Accept within',
    unit: 'hours',
    hint: 'Time a volunteer has to accept a pending assignment before it expires (BR-13).',
    min: 1,
    max: 168
  },
  {
    key: 'reminderLeadHours',
    label: 'Reminder lead time',
    unit: 'hours',
    hint: 'How long before a shift starts the reminder is sent (BR-10).',
    min: 1,
    max: 168
  }
];

@Component({
  selector: 'app-rule-settings',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressBarModule,
    LoadErrorStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './rule-settings.component.html',
  styleUrl: './rule-settings.component.scss'
})
export class RuleSettingsComponent {
  private readonly ruleSettingsService = inject(RuleSettingsService);
  private readonly toast = inject(ToastService);
  private readonly formBuilder = inject(FormBuilder).nonNullable;

  readonly fields = RULE_SETTING_FIELDS;
  readonly isLoading = signal(true);
  readonly isSaving = signal(false);
  readonly loadError = signal<string | null>(null);

  readonly settingsForm = this.formBuilder.group({
    maxHoursPerDay: this.controlFor('maxHoursPerDay'),
    minRestGapMinutes: this.controlFor('minRestGapMinutes'),
    acceptWithinHours: this.controlFor('acceptWithinHours'),
    reminderLeadHours: this.controlFor('reminderLeadHours')
  });

  constructor() {
    this.loadSettings();
  }

  loadSettings(): void {
    this.settingsForm.disable();
    this.isLoading.set(true);
    this.loadError.set(null);
    this.ruleSettingsService
      .getRuleSettings()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: settings => this.showSaved(settings),
        error: error => this.loadError.set(apiErrorMessage(error))
      });
  }

  save(): void {
    if (this.settingsForm.invalid) {
      this.settingsForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.ruleSettingsService
      .updateRuleSettings(this.settingsForm.getRawValue())
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: settings => {
          this.showSaved(settings);
          this.toast.success('Rule settings saved. They apply to new assignments.');
        },
        error: error => this.toast.error(error)
      });
  }

  private showSaved(settings: RuleSettings): void {
    this.settingsForm.reset(settings);
    this.settingsForm.enable();
  }

  private controlFor(key: keyof RuleSettings): FormControl<number> {
    const field = RULE_SETTING_FIELDS.find(candidate => candidate.key === key)!;
    return this.formBuilder.control(0, [
      Validators.required,
      Validators.pattern(WHOLE_NUMBER),
      Validators.min(field.min),
      Validators.max(field.max)
    ]);
  }
}
