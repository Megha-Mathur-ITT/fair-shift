import { AppRole } from '../models/auth.models';
import { NavLink } from '../models/nav-link.model';

export const SESSION_STORAGE_KEY = 'fairshift.session';

export const ROUTE_SEGMENTS = {
  login: 'login',
  register: 'register',
  reactivationRequest: 'reactivation-request',
  welcome: 'welcome',
  admin: 'admin',
  coordinator: 'coordinator',
  volunteer: 'volunteer',
  users: 'users',
  skills: 'skills',
  ruleSettings: 'rule-settings',
  reactivationRequests: 'reactivation-requests'
} as const;

export const ROUTE_PATHS = {
  login: `/${ROUTE_SEGMENTS.login}`,
  register: `/${ROUTE_SEGMENTS.register}`,
  reactivationRequest: `/${ROUTE_SEGMENTS.reactivationRequest}`,
  welcome: `/${ROUTE_SEGMENTS.welcome}`,
  admin: `/${ROUTE_SEGMENTS.admin}`,
  adminUsers: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.users}`,
  adminSkills: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.skills}`,
  adminRuleSettings: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.ruleSettings}`,
  adminReactivationRequests: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.reactivationRequests}`,
  coordinator: `/${ROUTE_SEGMENTS.coordinator}`,
  volunteer: `/${ROUTE_SEGMENTS.volunteer}`
} as const;

export const HOME_PATH_BY_ROLE: Record<AppRole, string> = {
  admin: ROUTE_PATHS.admin,
  coordinator: ROUTE_PATHS.coordinator,
  volunteer: ROUTE_PATHS.volunteer
};

export const NO_ROLE_HOME_PATH = ROUTE_PATHS.welcome;

export const ADMIN_SECTION_LINKS: readonly NavLink[] = [
  { label: 'Users', icon: 'group', path: ROUTE_PATHS.adminUsers },
  { label: 'Skills', icon: 'workspace_premium', path: ROUTE_PATHS.adminSkills },
  { label: 'Rule settings', icon: 'tune', path: ROUTE_PATHS.adminRuleSettings },
  { label: 'Reactivations', icon: 'how_to_reg', path: ROUTE_PATHS.adminReactivationRequests }
];

export const NAV_LINKS_BY_ROLE: Record<AppRole, readonly NavLink[]> = {
  admin: [
    { label: 'Admin', icon: 'admin_panel_settings', path: HOME_PATH_BY_ROLE.admin, exact: true },
    ...ADMIN_SECTION_LINKS
  ],
  coordinator: [{ label: 'Coordinator', icon: 'event_note', path: HOME_PATH_BY_ROLE.coordinator }],
  volunteer: [{ label: 'Volunteer', icon: 'volunteer_activism', path: HOME_PATH_BY_ROLE.volunteer }]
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

export const API_ERROR_CODES = {
  accountInactive: 'ACCOUNT_INACTIVE'
} as const;

export const ERROR_MESSAGES = {
  serverUnreachable: 'Cannot reach the FairShift server. Please check that the API is running.',
  unexpected: 'Something went wrong. Please try again.'
} as const;
