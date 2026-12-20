import { Component, inject } from '@angular/core';

import { AuthSessionStore } from '../../../core/auth/auth-session.store';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-volunteer-dashboard',
  imports: [EmptyStateComponent, PageHeaderComponent],
  templateUrl: './volunteer-dashboard.component.html'
})
export class VolunteerDashboardComponent {
  readonly volunteeredEvents = inject(AuthSessionStore).eventTitlesAs('Volunteer').join(', ');
}
