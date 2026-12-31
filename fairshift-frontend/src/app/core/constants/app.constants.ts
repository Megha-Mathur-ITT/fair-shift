import { AppRole } from '../models/auth.models';
import { NavLink } from '../models/nav-link.model';

export const SESSION_STORAGE_KEY = 'fairshift.session';

export const ROUTE_SEGMENTS = {
  login: 'login',
  register: 'register',
  reactivationRequest: 'reactivation-request',
  welcome: 'welcome',
  joinEvent: 'join-event',
  proposeEvent: 'propose-event',
  myRequests: 'my-requests',
  mySkills: 'my-skills',
  admin: 'admin',
  coordinator: 'coordinator',
  volunteer: 'volunteer',
  users: 'users',
  skills: 'skills',
  ruleSettings: 'rule-settings',
  reactivationRequests: 'reactivation-requests',
  eventProposals: 'event-proposals',
  audit: 'audit',
  events: 'events',
  shifts: 'shifts',
  coverage: 'coverage',
  hours: 'hours',
  crossEvent: 'cross-event',
  openShifts: 'open-shifts',
  myShifts: 'my-shifts',
  profile: 'profile'
} as const;

export const EVENT_ID_ROUTE_PARAM = 'eventId';
export const SHIFT_ID_ROUTE_PARAM = 'shiftId';

export const ROUTE_PATHS = {
  login: `/${ROUTE_SEGMENTS.login}`,
  register: `/${ROUTE_SEGMENTS.register}`,
  reactivationRequest: `/${ROUTE_SEGMENTS.reactivationRequest}`,
  welcome: `/${ROUTE_SEGMENTS.welcome}`,
  welcomeJoinEvent: `/${ROUTE_SEGMENTS.welcome}/${ROUTE_SEGMENTS.joinEvent}`,
  welcomeProposeEvent: `/${ROUTE_SEGMENTS.welcome}/${ROUTE_SEGMENTS.proposeEvent}`,
  welcomeMyRequests: `/${ROUTE_SEGMENTS.welcome}/${ROUTE_SEGMENTS.myRequests}`,
  welcomeMySkills: `/${ROUTE_SEGMENTS.welcome}/${ROUTE_SEGMENTS.mySkills}`,
  admin: `/${ROUTE_SEGMENTS.admin}`,
  adminUsers: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.users}`,
  adminSkills: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.skills}`,
  adminRuleSettings: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.ruleSettings}`,
  adminReactivationRequests: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.reactivationRequests}`,
  adminEventProposals: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.eventProposals}`,
  adminCrossEvent: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.crossEvent}`,
  adminAudit: `/${ROUTE_SEGMENTS.admin}/${ROUTE_SEGMENTS.audit}`,
  coordinator: `/${ROUTE_SEGMENTS.coordinator}`,
  coordinatorEvents: `/${ROUTE_SEGMENTS.coordinator}/${ROUTE_SEGMENTS.events}`,
  volunteer: `/${ROUTE_SEGMENTS.volunteer}`,
  volunteerOpenShifts: `/${ROUTE_SEGMENTS.volunteer}/${ROUTE_SEGMENTS.openShifts}`,
  volunteerMyShifts: `/${ROUTE_SEGMENTS.volunteer}/${ROUTE_SEGMENTS.myShifts}`,
  volunteerProfile: `/${ROUTE_SEGMENTS.volunteer}/${ROUTE_SEGMENTS.profile}`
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
  { label: 'Reactivations', icon: 'how_to_reg', path: ROUTE_PATHS.adminReactivationRequests },
  { label: 'Event proposals', icon: 'post_add', path: ROUTE_PATHS.adminEventProposals },
  { label: 'Cross-event report', icon: 'insights', path: ROUTE_PATHS.adminCrossEvent },
  { label: 'Audit log', icon: 'history', path: ROUTE_PATHS.adminAudit }
];

export const GET_INVOLVED_LINKS: readonly NavLink[] = [
  { label: 'Get involved', icon: 'waving_hand', path: ROUTE_PATHS.welcome, exact: true },
  { label: 'Join an event', icon: 'volunteer_activism', path: ROUTE_PATHS.welcomeJoinEvent },
  { label: 'Propose an event', icon: 'post_add', path: ROUTE_PATHS.welcomeProposeEvent },
  { label: 'My requests', icon: 'outbox', path: ROUTE_PATHS.welcomeMyRequests },
  { label: 'My skills', icon: 'workspace_premium', path: ROUTE_PATHS.welcomeMySkills }
];

export const NAV_LINKS_BY_ROLE: Record<AppRole, readonly NavLink[]> = {
  admin: [
    { label: 'Admin', icon: 'admin_panel_settings', path: HOME_PATH_BY_ROLE.admin, exact: true },
    ...ADMIN_SECTION_LINKS
  ],
  coordinator: [
    { label: 'Coordinator', icon: 'dashboard', path: HOME_PATH_BY_ROLE.coordinator, exact: true },
    { label: 'Events', icon: 'event_note', path: ROUTE_PATHS.coordinatorEvents }
  ],
  volunteer: [
    { label: 'Volunteer', icon: 'volunteer_activism', path: HOME_PATH_BY_ROLE.volunteer, exact: true },
    { label: 'My shifts', icon: 'event_available', path: ROUTE_PATHS.volunteerMyShifts },
    { label: 'Open shifts', icon: 'event', path: ROUTE_PATHS.volunteerOpenShifts },
    { label: 'My profile', icon: 'person', path: ROUTE_PATHS.volunteerProfile }
  ]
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

export function eventDetailPath(eventId: number): string {
  return `${ROUTE_PATHS.coordinatorEvents}/${eventId}`;
}

export function eventCoveragePath(eventId: number): string {
  return `${eventDetailPath(eventId)}/${ROUTE_SEGMENTS.coverage}`;
}

export function eventHoursPath(eventId: number): string {
  return `${eventDetailPath(eventId)}/${ROUTE_SEGMENTS.hours}`;
}

export function shiftDetailPath(shiftId: number): string {
  return `${ROUTE_PATHS.coordinator}/${ROUTE_SEGMENTS.shifts}/${shiftId}`;
}

export const ERROR_MESSAGES = {
  serverUnreachable: 'Cannot reach the FairShift server. Please check that the API is running.',
  unexpected: 'Something went wrong. Please try again.'
} as const;
