import { AppRole } from '../models/auth.models';
import { NavLink } from '../models/nav-link.model';

export const SESSION_STORAGE_KEY = 'fairshift.session';

export const ROUTE_SEGMENTS = {
  login: 'login',
  register: 'register',
  welcome: 'welcome',
  admin: 'admin',
  coordinator: 'coordinator',
  volunteer: 'volunteer'
} as const;

export const ROUTE_PATHS = {
  login: `/${ROUTE_SEGMENTS.login}`,
  register: `/${ROUTE_SEGMENTS.register}`,
  welcome: `/${ROUTE_SEGMENTS.welcome}`,
  admin: `/${ROUTE_SEGMENTS.admin}`,
  coordinator: `/${ROUTE_SEGMENTS.coordinator}`,
  volunteer: `/${ROUTE_SEGMENTS.volunteer}`
} as const;

export const HOME_PATH_BY_ROLE: Record<AppRole, string> = {
  admin: ROUTE_PATHS.admin,
  coordinator: ROUTE_PATHS.coordinator,
  volunteer: ROUTE_PATHS.volunteer
};

export const NO_ROLE_HOME_PATH = ROUTE_PATHS.welcome;

export const NAV_LINK_BY_ROLE: Record<AppRole, NavLink> = {
  admin: { label: 'Admin', icon: 'admin_panel_settings', path: HOME_PATH_BY_ROLE.admin },
  coordinator: { label: 'Coordinator', icon: 'event_note', path: HOME_PATH_BY_ROLE.coordinator },
  volunteer: { label: 'Volunteer', icon: 'volunteer_activism', path: HOME_PATH_BY_ROLE.volunteer }
};

export const ROLE_PRIORITY: readonly AppRole[] = ['admin', 'coordinator', 'volunteer'];

export const REQUIRED_ROLE_KEY = 'requiredRole';

export const LOGIN_REASON_QUERY_PARAM = 'reason';

export const LOGIN_REASONS = {
  sessionExpired: 'session-expired',
  registered: 'registered'
} as const;

export const LOGIN_NOTICE_BY_REASON: Record<string, string> = {
  [LOGIN_REASONS.sessionExpired]: 'Your session has expired. Please log in again.',
  [LOGIN_REASONS.registered]: 'Registration successful. You can now log in.'
};

export const ERROR_MESSAGES = {
  serverUnreachable: 'Cannot reach the FairShift server. Please check that the API is running.',
  unexpected: 'Something went wrong. Please try again.'
} as const;
