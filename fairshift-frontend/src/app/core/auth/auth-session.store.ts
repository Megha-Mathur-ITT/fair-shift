import { computed, Injectable, signal } from '@angular/core';

import { ROUTE_PATHS, SESSION_STORAGE_KEY } from '../constants/app.constants';
import { AppRole, AuthSession, CurrentUser, EventRole } from '../models/auth.models';
import { homePathFor, rolesOf } from './app-role';

@Injectable({ providedIn: 'root' })
export class AuthSessionStore {
  private readonly currentSession = signal<AuthSession | null>(readStoredSession());

  readonly session = this.currentSession.asReadonly();
  readonly roles = computed<AppRole[]>(() => {
    const session = this.currentSession();
    return session ? rolesOf(session) : [];
  });

  start(session: AuthSession): void {
    localStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(session));
    this.currentSession.set(session);
  }

  /** Picks up roles granted after login (approved requests) without logging out. */
  refreshFrom(currentUser: CurrentUser): void {
    const session = this.currentSession();
    if (session) {
      this.start({
        ...session,
        name: currentUser.name,
        isPlatformAdmin: currentUser.isPlatformAdmin,
        eventMemberships: currentUser.eventMemberships
      });
    }
  }

  end(): void {
    localStorage.removeItem(SESSION_STORAGE_KEY);
    this.currentSession.set(null);
  }

  isActive(): boolean {
    return this.unexpiredSession() !== null;
  }

  accessToken(): string | null {
    return this.unexpiredSession()?.token ?? null;
  }

  eventTitlesAs(eventRole: EventRole): string[] {
    const memberships = this.currentSession()?.eventMemberships ?? [];
    return memberships
      .filter(membership => membership.role === eventRole)
      .map(membership => membership.eventTitle);
  }

  hasRole(role: AppRole): boolean {
    return this.isActive() && this.roles().includes(role);
  }

  homePath(): string {
    const session = this.unexpiredSession();
    return session ? homePathFor(session) : ROUTE_PATHS.login;
  }

  private unexpiredSession(): AuthSession | null {
    const session = this.currentSession();
    return session && !isExpired(session) ? session : null;
  }
}

function readStoredSession(): AuthSession | null {
  const storedSession = localStorage.getItem(SESSION_STORAGE_KEY);
  if (!storedSession) {
    return null;
  }

  try {
    return JSON.parse(storedSession) as AuthSession;
  } catch {
    localStorage.removeItem(SESSION_STORAGE_KEY);
    return null;
  }
}

function isExpired(session: AuthSession): boolean {
  return new Date(session.expiresAt).getTime() <= Date.now();
}
