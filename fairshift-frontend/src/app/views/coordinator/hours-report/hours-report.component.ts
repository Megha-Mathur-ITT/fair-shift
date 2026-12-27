import { DecimalPipe } from '@angular/common';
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
  eventCoveragePath,
  eventDetailPath
} from '../../../core/constants/app.constants';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { HoursReport } from '../../../core/models/coverage.models';
import { CoverageService } from '../../../services/coverage.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { LoadErrorStateComponent } from '../../../shared/load-error-state/load-error-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-hours-report',
  imports: [
    DecimalPipe,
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
  templateUrl: './hours-report.component.html',
  styleUrl: './hours-report.component.scss'
})
export class HoursReportComponent {
  private readonly coverageService = inject(CoverageService);
  private readonly eventId = Number(inject(ActivatedRoute).snapshot.paramMap.get(EVENT_ID_ROUTE_PARAM));

  readonly eventPath = eventDetailPath(this.eventId);
  readonly coveragePath = eventCoveragePath(this.eventId);
  readonly columns = ['volunteer', 'confirmed', 'pending', 'total'];
  readonly isLoading = signal(true);
  readonly loadError = signal<string | null>(null);
  readonly report = signal<HoursReport | null>(null);

  constructor() {
    this.loadReport();
  }

  loadReport(): void {
    this.isLoading.set(true);
    this.loadError.set(null);
    this.coverageService
      .getHours(this.eventId)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: report => this.report.set(report),
        error: error => this.loadError.set(apiErrorMessage(error))
      });
  }

  title(): string {
    const eventTitle = this.report()?.eventTitle;
    return eventTitle ? `${eventTitle} hours` : 'Hours per volunteer';
  }

  subtitle(): string {
    const report = this.report();
    if (!report) {
      return 'Hours held by each volunteer on this event.';
    }
    return `${report.totalHours} hours across ${report.volunteers.length} volunteer(s). Average ${report.averageHours.toFixed(1)} hours.`;
  }
}
