import { HttpErrorResponse, HttpInterceptorFn, HttpRequest, HttpStatusCode } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

import { environment } from '../../../environments/environment';
import { AuthSessionStore } from '../auth/auth-session.store';
import { LOGIN_REASON_QUERY_PARAM, LOGIN_REASONS, ROUTE_PATHS } from '../constants/app.constants';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const sessionStore = inject(AuthSessionStore);
  const router = inject(Router);
  const accessToken = isFairShiftApiCall(request) ? sessionStore.accessToken() : null;

  const authorizedRequest = accessToken
    ? request.clone({ setHeaders: { Authorization: `Bearer ${accessToken}` } })
    : request;

  return next(authorizedRequest).pipe(
    catchError((error: unknown) => {
      if (accessToken && isUnauthorized(error)) {
        sessionStore.end();
        router.navigate([ROUTE_PATHS.login], {
          queryParams: { [LOGIN_REASON_QUERY_PARAM]: LOGIN_REASONS.sessionExpired }
        });
      }
      return throwError(() => error);
    })
  );
};

function isFairShiftApiCall(request: HttpRequest<unknown>): boolean {
  return request.url.startsWith(environment.apiBaseUrl);
}

function isUnauthorized(error: unknown): boolean {
  return error instanceof HttpErrorResponse && error.status === HttpStatusCode.Unauthorized;
}
