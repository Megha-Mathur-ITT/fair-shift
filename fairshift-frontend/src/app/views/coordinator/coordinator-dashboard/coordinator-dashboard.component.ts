import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { RouterLink } from '@angular/router';
import { catchError, finalize, forkJoin, map, of, switchMap } from 'rxjs';

import { eventCoveragePath, eventDetailPath, ROUTE_PATHS } from '../../../core/constants/app.constants';
import { EVENT_STATUS_LABELS } from '../../../core/constants/event-labels';
import { ToastService } from '../../../core/feedback/toast.service';
import { EventCoverage } from '../../../core/models/coverage.models';
import { EventDetails } from '../../../core/models/event.models';
import { CoverageService } from '../../../services/coverage.service';
import { EventService } from '../../../services/event.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

interface EventDashboardTile {
  event: EventDetails;
  coverage: EventCoverage | null;
}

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
  private readonly eventService = inject(EventService);
  private readonly coverageService = inject(CoverageService);
  private readonly toast = inject(ToastService);

  readonly eventsPath = ROUTE_PATHS.coordinatorEvents;
  readonly detailPath = eventDetailPath;
  readonly coveragePath = eventCoveragePath;
  readonly statusLabels = EVENT_STATUS_LABELS;
  readonly tiles = signal<EventDashboardTile[]>([]);
  readonly isLoading = signal(true);

  constructor() {
    this.eventService
      .listEvents()
      .pipe(
        switchMap(events => this.loadTiles(events)),
        finalize(() => this.isLoading.set(false))
      )
      .subscribe({
        next: tiles => this.tiles.set(tiles),
        error: error => this.toast.error(error)
      });
  }

  private loadTiles(events: EventDetails[]) {
    if (events.length === 0) {
      return of([]);
    }

    return forkJoin(events.map(event => this.loadTile(event)));
  }

  private loadTile(event: EventDetails) {
    return this.coverageService.getCoverage(event.eventId).pipe(
      map(coverage => ({ event, coverage })),
      catchError(() => of({ event, coverage: null }))
    );
  }
}
