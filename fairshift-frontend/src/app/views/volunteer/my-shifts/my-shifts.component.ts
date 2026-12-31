import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { filter, finalize, switchMap } from 'rxjs';

import { ROUTE_PATHS } from '../../../core/constants/app.constants';
import { ToastService } from '../../../core/feedback/toast.service';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { MyShift, MyShifts } from '../../../core/models/assignment.models';
import { AssignmentService } from '../../../services/assignment.service';
import { VolunteerService } from '../../../services/volunteer.service';
import { openConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { LoadErrorStateComponent } from '../../../shared/load-error-state/load-error-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-my-shifts',
  imports: [
    DatePipe,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatProgressBarModule,
    MatTableModule,
    EmptyStateComponent,
    LoadErrorStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './my-shifts.component.html'
})
export class MyShiftsComponent {
  private readonly volunteerService = inject(VolunteerService);
  private readonly assignmentService = inject(AssignmentService);
  private readonly dialog = inject(MatDialog);
  private readonly toast = inject(ToastService);

  readonly openShiftsPath = ROUTE_PATHS.volunteerOpenShifts;
  readonly columns = ['event', 'title', 'when', 'skill', 'status', 'respondBy', 'actions'];
  readonly isLoading = signal(true);
  readonly loadError = signal<string | null>(null);
  readonly mine = signal<MyShifts | null>(null);
  readonly respondingId = signal<number | null>(null);

  constructor() {
    this.loadMyShifts();
  }

  hoursSubtitle(): string {
    const hours = this.mine()?.hoursThisWeek ?? 0;
    return `${hours} confirmed hours this week. Pending shifts still need your response.`;
  }

  accept(shift: MyShift): void {
    this.respondingId.set(shift.assignmentId);
    this.assignmentService
      .acceptAssignment(shift.assignmentId)
      .pipe(finalize(() => this.respondingId.set(null)))
      .subscribe({
        next: () => {
          this.toast.success(`You're confirmed for ${shift.title}.`);
          this.loadMyShifts();
        },
        error: error => {
          this.toast.error(error);
          this.loadMyShifts();
        }
      });
  }

  decline(shift: MyShift): void {
    openConfirmDialog(this.dialog, {
      title: `Decline ${shift.title}?`,
      message: 'The place reopens for someone else. You can apply again later if it is still open.',
      confirmLabel: 'Decline'
    })
      .pipe(
        filter(confirmed => !!confirmed),
        switchMap(() => {
          this.respondingId.set(shift.assignmentId);
          return this.assignmentService.declineAssignment(shift.assignmentId);
        }),
        finalize(() => this.respondingId.set(null))
      )
      .subscribe({
        next: () => {
          this.toast.success(`You declined ${shift.title}.`);
          this.loadMyShifts();
        },
        error: error => {
          this.toast.error(error);
          this.loadMyShifts();
        }
      });
  }

  loadMyShifts(): void {
    this.isLoading.set(true);
    this.loadError.set(null);
    this.volunteerService
      .listMyShifts()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: mine => this.mine.set(mine),
        error: error => this.loadError.set(apiErrorMessage(error))
      });
  }
}
