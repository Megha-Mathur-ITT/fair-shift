import { Component, inject } from '@angular/core';

import { AuthSessionStore } from '../../../core/auth/auth-session.store';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-coordinator-dashboard',
  imports: [EmptyStateComponent, PageHeaderComponent],
  templateUrl: './coordinator-dashboard.component.html'
})
export class CoordinatorDashboardComponent {
  readonly coordinatedEvents = inject(AuthSessionStore).eventTitlesAs('Coordinator').join(', ');
}
