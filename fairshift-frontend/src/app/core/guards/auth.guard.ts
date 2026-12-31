import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthSessionStore } from '../auth/auth-session.store';
import { ROUTE_PATHS } from '../constants/app.constants';

export const authGuard: CanActivateFn = () => {
  const sessionStore = inject(AuthSessionStore);
  if (sessionStore.isActive()) {
    return true;
  }

  sessionStore.end();
  return inject(Router).parseUrl(ROUTE_PATHS.login);
};
