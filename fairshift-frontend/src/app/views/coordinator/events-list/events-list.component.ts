import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { Router, RouterLink } from '@angular/router';
import { filter, finalize } from 'rxjs';

import { eventDetailPath } from '../../../core/constants/app.constants';
import { EVENT_STATUS_LABELS, MATCHING_STRATEGY_LABELS } from '../../../core/constants/event-labels';
import { ToastService } from '../../../core/feedback/toast.service';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { EventDetails } from '../../../core/models/event.models';
import { EventService } from '../../../services/event.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { LoadErrorStateComponent } from '../../../shared/load-error-state/load-error-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { EventDialogComponent, EventDialogData } from '../event-dialog/event-dialog.component';

@Component({
  selector: 'app-events-list',
  imports: [
    DatePipe,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatProgressBarModule,
    MatTableModule,
    EmptyStateComponent,
    LoadErrorStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './events-list.component.html'
})
export class EventsListComponent {
  private readonly eventService = inject(EventService);
  private readonly dialog = inject(MatDialog);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);

  readonly displayedColumns = ['title', 'venue', 'dates', 'strategy', 'status'];
  readonly detailPath = eventDetailPath;
  readonly events = signal<EventDetails[]>([]);
  readonly isLoading = signal(false);
  readonly loadError = signal<string | null>(null);

  constructor() {
    this.loadEvents();
  }

  strategyLabel(event: EventDetails): string {
    return MATCHING_STRATEGY_LABELS[event.matchingStrategy];
  }

  statusLabel(event: EventDetails): string {
    return EVENT_STATUS_LABELS[event.status];
  }

  createEvent(): void {
    this.dialog
      .open<EventDialogComponent, EventDialogData, EventDetails>(EventDialogComponent, { data: { eventToEdit: null } })
      .afterClosed()
      .pipe(filter((created): created is EventDetails => !!created))
      .subscribe(created => {
        this.toast.success(`${created.title} created.`);
        this.router.navigateByUrl(eventDetailPath(created.eventId));
      });
  }

  loadEvents(): void {
    this.isLoading.set(true);
    this.loadError.set(null);
    this.eventService
      .listEvents()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: events => this.events.set(events),
        error: error => this.loadError.set(apiErrorMessage(error))
      });
  }
}
