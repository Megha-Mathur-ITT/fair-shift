import { HOME_PATH_BY_ROLE, NO_ROLE_HOME_PATH, ROLE_PRIORITY } from '../constants/app.constants';
import { AppRole, AuthSession, EventRole } from '../models/auth.models';

export function rolesOf(session: AuthSession): AppRole[] {
  return ROLE_PRIORITY.filter(role => holdsRole(session, role));
}

export function homePathFor(session: AuthSession): string {
  const [primaryRole] = rolesOf(session);
  return primaryRole ? HOME_PATH_BY_ROLE[primaryRole] : NO_ROLE_HOME_PATH;
}

function holdsRole(session: AuthSession, role: AppRole): boolean {
  switch (role) {
    case 'admin':
      return session.isPlatformAdmin;
    case 'coordinator':
      return isMemberAs(session, 'Coordinator');
    case 'volunteer':
      return isMemberAs(session, 'Volunteer');
  }
}

function isMemberAs(session: AuthSession, eventRole: EventRole): boolean {
  return session.eventMemberships.some(membership => membership.role === eventRole);
}
