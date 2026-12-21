import { inject, Injectable } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';

import { apiErrorMessage } from '../http/api-error-message';

const TOAST_DURATION_MS = 4000;
const DISMISS_LABEL = 'Dismiss';

@Injectable({ providedIn: 'root' })
export class ToastService {
  private readonly snackBar = inject(MatSnackBar);

  success(message: string): void {
    this.snackBar.open(message, DISMISS_LABEL, { duration: TOAST_DURATION_MS });
  }

  error(error: unknown): void {
    this.snackBar.open(apiErrorMessage(error), DISMISS_LABEL, {
      duration: TOAST_DURATION_MS,
      panelClass: 'toast--error'
    });
  }
}
