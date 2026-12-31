import { AbstractControl, ValidationErrors } from '@angular/forms';

export const END_NOT_AFTER_START_ERROR = 'endNotAfterStart';

export function endAfterStart(group: AbstractControl): ValidationErrors | null {
  const { startTime, endTime } = group.value as { startTime: string; endTime: string };
  return startTime && endTime && endTime <= startTime ? { [END_NOT_AFTER_START_ERROR]: true } : null;
}
