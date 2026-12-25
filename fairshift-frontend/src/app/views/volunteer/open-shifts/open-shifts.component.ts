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
import { AssignmentService } from '../../../services/assignment.service';
import { VolunteerService } from '../../../services/volunteer.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import {
  RuleRejection,
  ruleRejectionFrom,
  RuleReasonsCardComponent
} from '../../../shared/rule-reasons-card/rule-reasons-card.component';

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
    PageHeaderComponent,
    RuleReasonsCardComponent
  ],
  templateUrl: './open-shifts.component.html'
})
export class OpenShiftsComponent {
  private readonly volunteerService = inject(VolunteerService);
  private readonly assignmentService = inject(AssignmentService);
  private readonly toast = inject(ToastService);

  readonly profilePath = ROUTE_PATHS.volunteerProfile;
  readonly columns = ['event', 'title', 'when', 'skill', 'openPlaces', 'actions'];
  readonly isLoading = signal(true);
  readonly openShifts = signal<OpenShift[]>([]);
  readonly applyingShiftId = signal<number | null>(null);
  readonly rejection = signal<RuleRejection | null>(null);

  constructor() {
    this.loadOpenShifts();
  }

  apply(shift: OpenShift): void {
    this.rejection.set(null);
    this.applyingShiftId.set(shift.shiftId);
    this.assignmentService
      .applyForShift(shift.shiftId)
      .pipe(finalize(() => this.applyingShiftId.set(null)))
      .subscribe({
        next: () => {
          this.toast.success(`You're confirmed for ${shift.title}.`);
          this.loadOpenShifts();
        },
        error: error => {
          const rejection = ruleRejectionFrom(error);
          if (rejection) {
            this.rejection.set(rejection);
          } else {
            this.toast.error(error);
          }
          this.loadOpenShifts();
        }
      });
  }

  dismissRejection(): void {
    this.rejection.set(null);
  }

  private loadOpenShifts(): void {
    this.isLoading.set(true);
    this.volunteerService
      .listMyOpenShifts()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: openShifts => this.openShifts.set(openShifts),
        error: error => this.toast.error(error)
      });
  }
}
