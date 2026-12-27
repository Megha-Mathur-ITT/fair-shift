import { inject } from '@angular/core';
import { Routes } from '@angular/router';

import { AuthSessionStore } from '../core/auth/auth-session.store';
import {
  EVENT_ID_ROUTE_PARAM,
  REQUIRED_ROLE_KEY,
  ROUTE_SEGMENTS,
  SHIFT_ID_ROUTE_PARAM
} from '../core/constants/app.constants';
import { authGuard } from '../core/guards/auth.guard';
import { guestGuard } from '../core/guards/guest.guard';
import { roleGuard } from '../core/guards/role.guard';
import { AppRole } from '../core/models/auth.models';
import { AppShellComponent } from '../shared/layout/app-shell/app-shell.component';

const adminRoutes: Routes = [
  {
    path: '',
    title: 'Admin | FairShift',
    loadComponent: () => import('../views/admin/admin-dashboard/admin-dashboard.component')
      .then(m => m.AdminDashboardComponent)
  },
  {
    path: ROUTE_SEGMENTS.users,
    title: 'Users | FairShift',
    loadComponent: () => import('../views/admin/users/users.component').then(m => m.UsersComponent)
  },
  {
    path: ROUTE_SEGMENTS.skills,
    title: 'Skills | FairShift',
    loadComponent: () => import('../views/admin/skills/skills.component').then(m => m.SkillsComponent)
  },
  {
    path: ROUTE_SEGMENTS.ruleSettings,
    title: 'Rule settings | FairShift',
    loadComponent: () => import('../views/admin/rule-settings/rule-settings.component')
      .then(m => m.RuleSettingsComponent)
  },
  {
    path: ROUTE_SEGMENTS.reactivationRequests,
    title: 'Reactivation requests | FairShift',
    loadComponent: () => import('../views/admin/reactivation-requests/reactivation-requests.component')
      .then(m => m.ReactivationRequestsComponent)
  },
  {
    path: ROUTE_SEGMENTS.eventProposals,
    title: 'Event proposals | FairShift',
    loadComponent: () => import('../views/admin/event-proposals/event-proposals.component')
      .then(m => m.EventProposalsComponent)
  },
  {
    path: ROUTE_SEGMENTS.crossEvent,
    title: 'Cross-event report | FairShift',
    loadComponent: () => import('../views/admin/cross-event-report/cross-event-report.component')
      .then(m => m.CrossEventReportComponent)
  },
  {
    path: ROUTE_SEGMENTS.audit,
    title: 'Audit log | FairShift',
    loadComponent: () => import('../views/admin/audit-log/audit-log.component')
      .then(m => m.AuditLogComponent)
  }
];

const coordinatorRoutes: Routes = [
  {
    path: '',
    title: 'Coordinator | FairShift',
    loadComponent: () => import('../views/coordinator/coordinator-dashboard/coordinator-dashboard.component')
      .then(m => m.CoordinatorDashboardComponent)
  },
  {
    path: ROUTE_SEGMENTS.events,
    title: 'Events | FairShift',
    loadComponent: () => import('../views/coordinator/events-list/events-list.component')
      .then(m => m.EventsListComponent)
  },
  {
    path: `${ROUTE_SEGMENTS.events}/:${EVENT_ID_ROUTE_PARAM}`,
    title: 'Event | FairShift',
    loadComponent: () => import('../views/coordinator/event-detail/event-detail.component')
      .then(m => m.EventDetailComponent)
  },
  {
    path: `${ROUTE_SEGMENTS.events}/:${EVENT_ID_ROUTE_PARAM}/${ROUTE_SEGMENTS.coverage}`,
    title: 'Coverage | FairShift',
    loadComponent: () => import('../views/coordinator/coverage/coverage.component')
      .then(m => m.CoverageComponent)
  },
  {
    path: `${ROUTE_SEGMENTS.events}/:${EVENT_ID_ROUTE_PARAM}/${ROUTE_SEGMENTS.hours}`,
    title: 'Hours report | FairShift',
    loadComponent: () => import('../views/coordinator/hours-report/hours-report.component')
      .then(m => m.HoursReportComponent)
  },
  {
    path: `${ROUTE_SEGMENTS.shifts}/:${SHIFT_ID_ROUTE_PARAM}`,
    title: 'Shift | FairShift',
    loadComponent: () => import('../views/coordinator/shift-detail/shift-detail.component')
      .then(m => m.ShiftDetailComponent)
  }
];

const volunteerRoutes: Routes = [
  {
    path: '',
    title: 'Volunteer | FairShift',
    loadComponent: () => import('../views/volunteer/volunteer-dashboard/volunteer-dashboard.component')
      .then(m => m.VolunteerDashboardComponent)
  },
  {
    path: ROUTE_SEGMENTS.myShifts,
    title: 'My shifts | FairShift',
    loadComponent: () => import('../views/volunteer/my-shifts/my-shifts.component')
      .then(m => m.MyShiftsComponent)
  },
  {
    path: ROUTE_SEGMENTS.openShifts,
    title: 'Open shifts | FairShift',
    loadComponent: () => import('../views/volunteer/open-shifts/open-shifts.component')
      .then(m => m.OpenShiftsComponent)
  },
  {
    path: ROUTE_SEGMENTS.profile,
    title: 'My profile | FairShift',
    loadComponent: () => import('../views/volunteer/volunteer-profile/volunteer-profile.component')
      .then(m => m.VolunteerProfileComponent)
  }
];

const getInvolvedRoutes: Routes = [
  {
    path: '',
    title: 'Get involved | FairShift',
    loadComponent: () => import('../views/welcome/welcome.component').then(m => m.WelcomeComponent)
  },
  {
    path: ROUTE_SEGMENTS.joinEvent,
    title: 'Join an event | FairShift',
    loadComponent: () => import('../views/welcome/join-event/join-event.component').then(m => m.JoinEventComponent)
  },
  {
    path: ROUTE_SEGMENTS.proposeEvent,
    title: 'Propose an event | FairShift',
    loadComponent: () => import('../views/welcome/propose-event/propose-event.component')
      .then(m => m.ProposeEventComponent)
  },
  {
    path: ROUTE_SEGMENTS.myRequests,
    title: 'My requests | FairShift',
    loadComponent: () => import('../views/welcome/my-requests/my-requests.component')
      .then(m => m.MyRequestsComponent)
  },
  {
    path: ROUTE_SEGMENTS.mySkills,
    title: 'My skills | FairShift',
    loadComponent: () => import('../views/welcome/my-skills/my-skills.component').then(m => m.MySkillsComponent)
  }
];

export const routes: Routes = [
  {
    path: ROUTE_SEGMENTS.login,
    canActivate: [guestGuard],
    title: 'Log in | FairShift',
    loadComponent: () => import('../views/auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: ROUTE_SEGMENTS.register,
    canActivate: [guestGuard],
    title: 'Register | FairShift',
    loadComponent: () => import('../views/auth/register/register.component').then(m => m.RegisterComponent)
  },
  {
    path: ROUTE_SEGMENTS.reactivationRequest,
    canActivate: [guestGuard],
    title: 'Request reactivation | FairShift',
    loadComponent: () => import('../views/auth/reactivation-request/reactivation-request.component')
      .then(m => m.ReactivationRequestComponent)
  },
  {
    path: '',
    component: AppShellComponent,
    canActivate: [authGuard],
    children: [
      {
        path: ROUTE_SEGMENTS.admin,
        canActivate: [roleGuard],
        data: requiredRole('admin'),
        children: adminRoutes
      },
      {
        path: ROUTE_SEGMENTS.coordinator,
        canActivate: [roleGuard],
        data: requiredRole('coordinator'),
        children: coordinatorRoutes
      },
      {
        path: ROUTE_SEGMENTS.volunteer,
        canActivate: [roleGuard],
        data: requiredRole('volunteer'),
        children: volunteerRoutes
      },
      {
        path: ROUTE_SEGMENTS.welcome,
        loadComponent: () => import('../views/welcome/get-involved-layout/get-involved-layout.component')
          .then(m => m.GetInvolvedLayoutComponent),
        children: getInvolvedRoutes
      },
      {
        path: '',
        pathMatch: 'full',
        redirectTo: () => inject(AuthSessionStore).homePath()
      }
    ]
  },
  { path: '**', redirectTo: '' }
];

function requiredRole(role: AppRole): Record<string, AppRole> {
  return { [REQUIRED_ROLE_KEY]: role };
}
