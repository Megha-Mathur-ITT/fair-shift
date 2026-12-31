import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { filter, finalize, switchMap } from 'rxjs';

import { eventDetailPath, SHIFT_ID_ROUTE_PARAM } from '../../../core/constants/app.constants';
import { ToastService } from '../../../core/feedback/toast.service';
import { Assignment, AssignmentCandidate, ShiftDetail } from '../../../core/models/assignment.models';
import { AssignmentService } from '../../../services/assignment.service';
import { ShiftService } from '../../../services/shift.service';
import { openConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import {
  RuleRejection,
  ruleRejectionFrom,
  RuleReasonsCardComponent
} from '../../../shared/rule-reasons-card/rule-reasons-card.component';

@Component({
  selector: 'app-shift-detail',
  imports: [
    DatePipe,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatProgressBarModule,
    MatTableModule,
    MatTooltipModule,
    EmptyStateComponent,
    RuleReasonsCardComponent
  ],
  templateUrl: './shift-detail.component.html',
  styleUrl: './shift-detail.component.scss'
})
export class ShiftDetailComponent {
  private readonly shiftService = inject(ShiftService);
  private readonly assignmentService = inject(AssignmentService);
  private readonly dialog = inject(MatDialog);
  private readonly toast = inject(ToastService);
  private readonly shiftId = Number(inject(ActivatedRoute).snapshot.paramMap.get(SHIFT_ID_ROUTE_PARAM));

  readonly assignmentColumns = ['volunteer', 'status', 'respondBy', 'actions'];
  readonly candidateColumns = ['volunteer', 'rules', 'actions'];

  readonly detail = signal<ShiftDetail | null>(null);
  readonly candidates = signal<AssignmentCandidate[]>([]);
  readonly isLoadingCandidates = signal(false);
  readonly rejection = signal<RuleRejection | null>(null);

  constructor() {
    this.loadShift();
  }

  eventPath(detail: ShiftDetail): string {
    return eventDetailPath(detail.shift.eventId);
  }

  placesTaken(detail: ShiftDetail): number {
    return detail.shift.confirmedCount + detail.shift.pendingCount;
  }

  assign(candidate: AssignmentCandidate): void {
    this.rejection.set(null);
    this.assignmentService.assignVolunteer(this.shiftId, candidate.volunteerId).subscribe({
      next: () => {
        this.toast.success(`${candidate.name} assigned. They have been notified and need to accept.`);
        this.loadShift();
      },
      error: error => {
        this.showRejectionOrToast(error);
        this.loadCandidates();
      }
    });
  }

  remove(assignment: Assignment): void {
    openConfirmDialog(this.dialog, {
      title: `Remove ${assignment.volunteerName}?`,
      message: 'Their place on this shift opens up again and they are notified.',
      confirmLabel: 'Remove'
    })
      .pipe(
        filter(confirmed => !!confirmed),
        switchMap(() => this.assignmentService.removeVolunteer(this.shiftId, assignment.volunteerId))
      )
      .subscribe({
        next: () => {
          this.toast.success(`${assignment.volunteerName} removed from the shift.`);
          this.loadShift();
        },
        error: error => this.toast.error(error)
      });
  }

  dismissRejection(): void {
    this.rejection.set(null);
  }

  private showRejectionOrToast(error: unknown): void {
    const rejection = ruleRejectionFrom(error);
    if (rejection) {
      this.rejection.set(rejection);
    } else {
      this.toast.error(error);
    }
  }

  private loadShift(): void {
    this.shiftService.getShift(this.shiftId).subscribe({
      next: detail => {
        this.detail.set(detail);
        if (detail.acceptsVolunteerChanges) {
          this.loadCandidates();
        }
      },
      error: error => this.toast.error(error)
    });
  }

  private loadCandidates(): void {
    this.isLoadingCandidates.set(true);
    this.assignmentService
      .listCandidates(this.shiftId)
      .pipe(finalize(() => this.isLoadingCandidates.set(false)))
      .subscribe({
        next: candidates => this.candidates.set(candidates),
        error: error => this.toast.error(error)
      });
  }
}
