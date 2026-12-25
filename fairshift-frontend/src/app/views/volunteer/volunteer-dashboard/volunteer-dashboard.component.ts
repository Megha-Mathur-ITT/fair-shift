import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink } from '@angular/router';

import { AuthSessionStore } from '../../../core/auth/auth-session.store';
import { ROUTE_PATHS } from '../../../core/constants/app.constants';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-volunteer-dashboard',
  imports: [RouterLink, MatButtonModule, EmptyStateComponent, PageHeaderComponent],
  templateUrl: './volunteer-dashboard.component.html'
})
export class VolunteerDashboardComponent {
  readonly paths = ROUTE_PATHS;
  readonly volunteeredEvents = inject(AuthSessionStore).eventTitlesAs('Volunteer').join(', ');
}
