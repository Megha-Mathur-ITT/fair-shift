import { inject } from '@angular/core';
import { Routes } from '@angular/router';

import { AuthSessionStore } from '../core/auth/auth-session.store';
import { REQUIRED_ROLE_KEY, ROUTE_SEGMENTS } from '../core/constants/app.constants';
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
        title: 'Coordinator | FairShift',
        loadComponent: () => import('../views/coordinator/coordinator-dashboard/coordinator-dashboard.component')
          .then(m => m.CoordinatorDashboardComponent)
      },
      {
        path: ROUTE_SEGMENTS.volunteer,
        canActivate: [roleGuard],
        data: requiredRole('volunteer'),
        title: 'Volunteer | FairShift',
        loadComponent: () => import('../views/volunteer/volunteer-dashboard/volunteer-dashboard.component')
          .then(m => m.VolunteerDashboardComponent)
      },
      {
        path: ROUTE_SEGMENTS.welcome,
        title: 'Welcome | FairShift',
        loadComponent: () => import('../views/welcome/welcome.component').then(m => m.WelcomeComponent)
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
