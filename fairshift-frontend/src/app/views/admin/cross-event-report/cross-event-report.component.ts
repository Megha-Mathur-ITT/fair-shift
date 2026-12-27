import { DecimalPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { finalize } from 'rxjs';

import { EVENT_STATUS_LABELS } from '../../../core/constants/event-labels';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { CrossEventReport } from '../../../core/models/coverage.models';
import { CoverageService } from '../../../services/coverage.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { LoadErrorStateComponent } from '../../../shared/load-error-state/load-error-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-cross-event-report',
  imports: [
    DecimalPipe,
    MatExpansionModule,
    MatProgressBarModule,
    MatTableModule,
    EmptyStateComponent,
    LoadErrorStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './cross-event-report.component.html',
  styleUrl: './cross-event-report.component.scss'
})
export class CrossEventReportComponent {
  private readonly coverageService = inject(CoverageService);

  readonly statusLabels = EVENT_STATUS_LABELS;
  readonly hourColumns = ['volunteer', 'confirmed', 'pending', 'total'];
  readonly isLoading = signal(true);
  readonly loadError = signal<string | null>(null);
  readonly report = signal<CrossEventReport | null>(null);

  constructor() {
    this.loadReport();
  }

  loadReport(): void {
    this.isLoading.set(true);
    this.loadError.set(null);
    this.coverageService
      .getCrossEventReport()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: report => this.report.set(report),
        error: error => this.loadError.set(apiErrorMessage(error))
      });
  }
}
