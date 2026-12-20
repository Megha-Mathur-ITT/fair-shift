import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthSessionStore } from '../auth/auth-session.store';

export const guestGuard: CanActivateFn = () => {
  const sessionStore = inject(AuthSessionStore);
  if (!sessionStore.isActive()) {
    return true;
  }
  return inject(Router).parseUrl(sessionStore.homePath());
};
