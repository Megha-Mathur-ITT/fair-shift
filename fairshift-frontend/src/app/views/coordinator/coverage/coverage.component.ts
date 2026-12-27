import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import {
  EVENT_ID_ROUTE_PARAM,
  eventDetailPath,
  eventHoursPath,
  shiftDetailPath
} from '../../../core/constants/app.constants';
import { ToastService } from '../../../core/feedback/toast.service';
import { EventCoverage } from '../../../core/models/coverage.models';
import { CoverageService } from '../../../services/coverage.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-coverage',
  imports: [
    DatePipe,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatProgressBarModule,
    MatTableModule,
    EmptyStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './coverage.component.html',
  styleUrl: './coverage.component.scss'
})
export class CoverageComponent {
  private readonly coverageService = inject(CoverageService);
  private readonly toast = inject(ToastService);
  private readonly eventId = Number(inject(ActivatedRoute).snapshot.paramMap.get(EVENT_ID_ROUTE_PARAM));

  readonly eventPath = eventDetailPath(this.eventId);
  readonly hoursPath = eventHoursPath(this.eventId);
  readonly columns = ['title', 'when', 'skill', 'filled', 'status'];
  readonly isLoading = signal(true);
  readonly coverage = signal<EventCoverage | null>(null);

  constructor() {
    this.coverageService
      .getCoverage(this.eventId)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: coverage => this.coverage.set(coverage),
        error: error => this.toast.error(error)
      });
  }

  shiftPath(shiftId: number): string {
    return shiftDetailPath(shiftId);
  }

  title(): string {
    const eventTitle = this.coverage()?.eventTitle;
    return eventTitle ? `${eventTitle} coverage` : 'Coverage';
  }

  subtitle(): string {
    const coverage = this.coverage();
    if (!coverage) {
      return 'Filled versus required places for each shift.';
    }
    return `${coverage.filledPlaces} of ${coverage.requiredPlaces} places filled. Pending assignments still hold a place.`;
  }
}
