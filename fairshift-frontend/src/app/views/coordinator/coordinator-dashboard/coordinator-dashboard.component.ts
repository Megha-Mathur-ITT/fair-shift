import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { eventDetailPath, ROUTE_PATHS } from '../../../core/constants/app.constants';
import { EVENT_STATUS_LABELS } from '../../../core/constants/event-labels';
import { ToastService } from '../../../core/feedback/toast.service';
import { EventDetails } from '../../../core/models/event.models';
import { EventService } from '../../../services/event.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-coordinator-dashboard',
  imports: [
    DatePipe,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatProgressBarModule,
    EmptyStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './coordinator-dashboard.component.html',
  styleUrl: './coordinator-dashboard.component.scss'
})
export class CoordinatorDashboardComponent {
  private readonly toast = inject(ToastService);

  readonly eventsPath = ROUTE_PATHS.coordinatorEvents;
  readonly detailPath = eventDetailPath;
  readonly statusLabels = EVENT_STATUS_LABELS;
  readonly events = signal<EventDetails[]>([]);
  readonly isLoading = signal(true);

  constructor() {
    inject(EventService)
      .listEvents()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: events => this.events.set(events),
        error: error => this.toast.error(error)
      });
  }
}
