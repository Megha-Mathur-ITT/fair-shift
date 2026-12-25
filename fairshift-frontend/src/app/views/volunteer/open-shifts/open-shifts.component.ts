import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { ROUTE_PATHS } from '../../../core/constants/app.constants';
import { ToastService } from '../../../core/feedback/toast.service';
import { OpenShift } from '../../../core/models/volunteer.models';
import { VolunteerService } from '../../../services/volunteer.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-open-shifts',
  imports: [
    DatePipe,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatProgressBarModule,
    MatTableModule,
    EmptyStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './open-shifts.component.html'
})
export class OpenShiftsComponent {
  private readonly toast = inject(ToastService);

  readonly profilePath = ROUTE_PATHS.volunteerProfile;
  readonly columns = ['event', 'title', 'when', 'skill', 'openPlaces'];
  readonly isLoading = signal(true);
  readonly openShifts = signal<OpenShift[]>([]);

  constructor() {
    inject(VolunteerService)
      .listMyOpenShifts()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: openShifts => this.openShifts.set(openShifts),
        error: error => this.toast.error(error)
      });
  }
}
