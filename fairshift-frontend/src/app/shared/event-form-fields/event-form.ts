import { AbstractControl, FormBuilder, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';

import { EventDetails, MatchingStrategy } from '../../core/models/event.models';

const TEXT_MIN_LENGTH = 2;
const TEXT_MAX_LENGTH = 160;

export type EventForm = FormGroup<{
  title: FormControl<string>;
  venue: FormControl<string>;
  startDate: FormControl<string>;
  endDate: FormControl<string>;
  matchingStrategy: FormControl<MatchingStrategy>;
}>;

export function createEventForm(formBuilder: FormBuilder, eventToEdit: EventDetails | null): EventForm {
  return formBuilder.nonNullable.group(
    {
      title: [eventToEdit?.title ?? '', textValidators()],
      venue: [eventToEdit?.venue ?? '', textValidators()],
      startDate: [eventToEdit?.startDate ?? '', Validators.required],
      endDate: [eventToEdit?.endDate ?? '', Validators.required],
      matchingStrategy: [eventToEdit?.matchingStrategy ?? ('LeastLoaded' as MatchingStrategy), Validators.required]
    },
    { validators: endNotBeforeStart }
  );
}

function textValidators() {
  return [Validators.required, Validators.minLength(TEXT_MIN_LENGTH), Validators.maxLength(TEXT_MAX_LENGTH)];
}

/** ISO "YYYY-MM-DD" strings compare correctly as text. */
function endNotBeforeStart(form: AbstractControl): ValidationErrors | null {
  const { startDate, endDate } = form.value as { startDate: string; endDate: string };
  return startDate && endDate && endDate < startDate ? { endBeforeStart: true } : null;
}
