import { HttpErrorResponse } from '@angular/common/http';

import { ERROR_MESSAGES } from '../constants/app.constants';

interface ProblemDetails {
  title?: string;
  errorCode?: string;
  errors?: Record<string, string[]>;
  reasons?: string[];
}

export function apiErrorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return ERROR_MESSAGES.unexpected;
  }
  if (error.status === 0) {
    return ERROR_MESSAGES.serverUnreachable;
  }

  const problem = (error.error ?? {}) as ProblemDetails;
  return firstValidationError(problem) ?? problem.title ?? ERROR_MESSAGES.unexpected;
}

export function apiErrorCode(error: unknown): string | null {
  if (!(error instanceof HttpErrorResponse)) {
    return null;
  }
  return (error.error as ProblemDetails | null)?.errorCode ?? null;
}

/** Failing assignment rules sent with a 422 response; empty for any other error. */
export function apiErrorReasons(error: unknown): string[] {
  if (!(error instanceof HttpErrorResponse)) {
    return [];
  }
  return (error.error as ProblemDetails | null)?.reasons ?? [];
}

function firstValidationError(problem: ProblemDetails): string | undefined {
  const fieldErrors = Object.values(problem.errors ?? {});
  return fieldErrors.flat()[0];
}
