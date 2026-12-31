import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthSessionStore } from '../auth/auth-session.store';
import { REQUIRED_ROLE_KEY } from '../constants/app.constants';
import { AppRole } from '../models/auth.models';

export const roleGuard: CanActivateFn = route => {
  const sessionStore = inject(AuthSessionStore);
  const requiredRole = route.data[REQUIRED_ROLE_KEY] as AppRole;

  if (sessionStore.hasRole(requiredRole)) {
    return true;
  }
  return inject(Router).parseUrl(sessionStore.homePath());
};
