import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot, UrlTree } from '@angular/router';

import { AuthSessionStore } from '../auth/auth-session.store';
import { REQUIRED_ROLE_KEY } from '../constants/app.constants';
import { AuthSession } from '../models/auth.models';
import { authGuard } from './auth.guard';
import { guestGuard } from './guest.guard';
import { roleGuard } from './role.guard';

describe('route guards', () => {
  let sessionStore: AuthSessionStore;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({});
    sessionStore = TestBed.inject(AuthSessionStore);
  });

  afterEach(() => localStorage.clear());

  it('authGuard redirects a signed-out user to login', () => {
    expect(redirectPath(runGuard(authGuard))).toBe('/login');
  });

  it('authGuard ends an expired session and redirects to login', () => {
    sessionStore.start(volunteerSession({ expiresInMs: -1_000 }));

    expect(redirectPath(runGuard(authGuard))).toBe('/login');
    expect(sessionStore.session()).toBeNull();
  });

  it('roleGuard lets a volunteer open the volunteer area', () => {
    sessionStore.start(volunteerSession());

    expect(runGuard(roleGuard, 'volunteer')).toBeTrue();
  });

  it('roleGuard sends a volunteer away from the admin area to their own home', () => {
    sessionStore.start(volunteerSession());

    expect(redirectPath(runGuard(roleGuard, 'admin'))).toBe('/volunteer');
  });

  it('guestGuard sends a signed-in user from login to their home', () => {
    sessionStore.start(volunteerSession());

    expect(redirectPath(runGuard(guestGuard))).toBe('/volunteer');
  });

  it('guestGuard lets a signed-out user open login', () => {
    expect(runGuard(guestGuard)).toBeTrue();
  });
});

function runGuard(guard: typeof authGuard, requiredRole?: string): ReturnType<typeof authGuard> {
  const route = { data: { [REQUIRED_ROLE_KEY]: requiredRole } } as unknown as ActivatedRouteSnapshot;
  return TestBed.runInInjectionContext(() => guard(route, {} as RouterStateSnapshot));
}

function redirectPath(guardResult: unknown): string {
  expect(guardResult).toBeInstanceOf(UrlTree);
  return TestBed.inject(Router).serializeUrl(guardResult as UrlTree);
}

function volunteerSession({ expiresInMs = 60_000 } = {}): AuthSession {
  return {
    token: 'token',
    expiresAt: new Date(Date.now() + expiresInMs).toISOString(),
    userId: 3,
    name: 'Rahul Sharma',
    isPlatformAdmin: false,
    eventMemberships: [{ eventId: 1, eventTitle: 'Tech Fest 2027', role: 'Volunteer' }]
  };
}
