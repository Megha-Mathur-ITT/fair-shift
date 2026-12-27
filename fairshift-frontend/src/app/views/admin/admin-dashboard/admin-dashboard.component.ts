import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink } from '@angular/router';
import { catchError, map, of } from 'rxjs';

import { ADMIN_SECTION_LINKS, ROUTE_PATHS } from '../../../core/constants/app.constants';
import { ReactivationRequestService } from '../../../services/reactivation-request.service';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

const SECTION_DESCRIPTION_BY_PATH: Record<string, string> = {
  [ROUTE_PATHS.adminUsers]: 'Activate or deactivate accounts and grant Admin access. Event roles stay read-only.',
  [ROUTE_PATHS.adminSkills]: 'Add, rename and retire the skills used by shifts and volunteers.',
  [ROUTE_PATHS.adminRuleSettings]: 'Set max hours, rest gap, reminder lead time and accept-within hours.',
  [ROUTE_PATHS.adminReactivationRequests]: 'Approve or reject inactive users who ask to come back.',
  [ROUTE_PATHS.adminEventProposals]: 'Approve or reject event ideas from members.',
  [ROUTE_PATHS.adminCrossEvent]: 'See coverage and hours across every event.',
  [ROUTE_PATHS.adminAudit]: 'Read the history of assignment actions. Filter by actor, action or date.'
};

@Component({
  selector: 'app-admin-dashboard',
  imports: [RouterLink, MatCardModule, MatIconModule, PageHeaderComponent],
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.scss'
})
export class AdminDashboardComponent {
  readonly sections = ADMIN_SECTION_LINKS.map(link => ({
    ...link,
    description: SECTION_DESCRIPTION_BY_PATH[link.path]
  }));
  readonly reactivationRequestsPath = ROUTE_PATHS.adminReactivationRequests;

  readonly pendingRequestCount = toSignal(
    inject(ReactivationRequestService).listPendingRequests().pipe(
      map(requests => requests.length),
      catchError(() => of(0))
    ),
    { initialValue: 0 }
  );
}
