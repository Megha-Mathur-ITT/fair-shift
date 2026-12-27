import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { filter, finalize, switchMap } from 'rxjs';

import {
  EVENT_ID_ROUTE_PARAM,
  eventCoveragePath,
  eventHoursPath,
  ROUTE_PATHS,
  shiftDetailPath
} from '../../../core/constants/app.constants';
import {
  EVENT_STATUS_LABELS,
  MATCHING_STRATEGIES,
  MATCHING_STRATEGY_LABELS
} from '../../../core/constants/event-labels';
import { ToastService } from '../../../core/feedback/toast.service';
import { AutoAssignResult } from '../../../core/models/assignment.models';
import { EventDetails, MatchingStrategy } from '../../../core/models/event.models';
import { Shift, ShiftUpdateResponse } from '../../../core/models/shift.models';
import { Skill } from '../../../core/models/skill.models';
import { AssignmentService } from '../../../services/assignment.service';
import { EventService } from '../../../services/event.service';
import { ShiftService } from '../../../services/shift.service';
import { SkillService } from '../../../services/skill.service';
import { openConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { EventDialogComponent, EventDialogData } from '../event-dialog/event-dialog.component';
import { JoinRequestsCardComponent } from './join-requests-card/join-requests-card.component';
import { ShiftDialogComponent, ShiftDialogData } from './shift-dialog/shift-dialog.component';

interface ShiftConflictNotice {
  shiftTitle: string;
  messages: string[];
}

@Component({
  selector: 'app-event-detail',
  imports: [
    DatePipe,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatIconModule,
    MatProgressBarModule,
    MatSelectModule,
    MatTableModule,
    MatTooltipModule,
    EmptyStateComponent,
    JoinRequestsCardComponent
  ],
  templateUrl: './event-detail.component.html',
  styleUrl: './event-detail.component.scss'
})
export class EventDetailComponent {
  private readonly eventService = inject(EventService);
  private readonly shiftService = inject(ShiftService);
  private readonly assignmentService = inject(AssignmentService);
  private readonly skillService = inject(SkillService);
  private readonly dialog = inject(MatDialog);
  private readonly toast = inject(ToastService);
  private readonly eventId = Number(inject(ActivatedRoute).snapshot.paramMap.get(EVENT_ID_ROUTE_PARAM));

  readonly eventsPath = ROUTE_PATHS.coordinatorEvents;
  readonly coveragePath = eventCoveragePath(this.eventId);
  readonly hoursPath = eventHoursPath(this.eventId);
  readonly strategies = MATCHING_STRATEGIES;
  readonly strategyLabels = MATCHING_STRATEGY_LABELS;
  readonly statusLabels = EVENT_STATUS_LABELS;
  readonly displayedColumns = ['title', 'when', 'skill', 'staffing', 'actions'];

  readonly event = signal<EventDetails | null>(null);
  readonly shifts = signal<Shift[]>([]);
  readonly conflictNotice = signal<ShiftConflictNotice | null>(null);
  readonly autoAssignResult = signal<AutoAssignResult | null>(null);
  readonly isLoadingShifts = signal(false);
  readonly isAutoAssigning = signal(false);
  private readonly activeSkills = signal<Skill[]>([]);

  constructor() {
    this.loadEvent();
    this.loadShifts();
    this.skillService.listActiveSkills().subscribe({
      next: skills => this.activeSkills.set(skills),
      error: error => this.toast.error(error)
    });
  }

  editEvent(event: EventDetails): void {
    this.dialog
      .open<EventDialogComponent, EventDialogData, EventDetails>(EventDialogComponent, { data: { eventToEdit: event } })
      .afterClosed()
      .pipe(filter((updated): updated is EventDetails => !!updated))
      .subscribe(updated => {
        this.event.set(updated);
        this.toast.success(`${updated.title} saved.`);
      });
  }

  changeStrategy(strategy: MatchingStrategy): void {
    this.eventService.changeMatchingStrategy(this.eventId, strategy).subscribe({
      next: updated => {
        this.event.set(updated);
        this.toast.success(`Strategy set to ${this.strategyLabels[strategy]}.`);
      },
      error: error => {
        this.toast.error(error);
        this.loadEvent();
      }
    });
  }

  closeEvent(event: EventDetails): void {
    openConfirmDialog(this.dialog, {
      title: `Close ${event.title}?`,
      message: 'A closed event becomes read-only: no new or changed shifts or assignments. Reports stay viewable.',
      confirmLabel: 'Close event'
    })
      .pipe(
        filter(confirmed => !!confirmed),
        switchMap(() => this.eventService.closeEvent(this.eventId))
      )
      .subscribe({
        next: closed => {
          this.event.set(closed);
          this.toast.success(`${closed.title} is now closed.`);
        },
        error: error => this.toast.error(error)
      });
  }

  addShift(event: EventDetails): void {
    this.openShiftDialog(event, null);
  }

  editShift(event: EventDetails, shift: Shift): void {
    this.openShiftDialog(event, shift);
  }

  cancelShift(shift: Shift): void {
    openConfirmDialog(this.dialog, {
      title: `Cancel ${shift.title}?`,
      message: 'Volunteers on this shift are released. The shift stays listed as cancelled.',
      confirmLabel: 'Cancel shift'
    })
      .pipe(
        filter(confirmed => !!confirmed),
        switchMap(() => this.shiftService.cancelShift(shift.shiftId))
      )
      .subscribe({
        next: () => {
          this.loadShifts();
          this.toast.success(`${shift.title} cancelled.`);
        },
        error: error => this.toast.error(error)
      });
  }

  dismissConflicts(): void {
    this.conflictNotice.set(null);
  }

  autoAssign(event: EventDetails): void {
    openConfirmDialog(this.dialog, {
      title: `Auto-assign ${event.title}?`,
      message:
        'Open places are filled with the event matching strategy. Each assignment stays pending until the volunteer accepts.',
      confirmLabel: 'Auto-assign'
    })
      .pipe(
        filter(confirmed => !!confirmed),
        switchMap(() => {
          this.isAutoAssigning.set(true);
          return this.assignmentService.autoAssign(this.eventId);
        }),
        finalize(() => this.isAutoAssigning.set(false))
      )
      .subscribe({
        next: result => {
          this.autoAssignResult.set(result);
          this.loadShifts();
          this.toast.success(`Auto-assign saved ${result.assigned} pending assignment(s).`);
        },
        error: error => this.toast.error(error)
      });
  }

  dismissAutoAssignResult(): void {
    this.autoAssignResult.set(null);
  }

  assignedCount(shift: Shift): number {
    return shift.confirmedCount + shift.pendingCount;
  }

  shiftPath(shiftId: number): string {
    return shiftDetailPath(shiftId);
  }

  private openShiftDialog(event: EventDetails, shiftToEdit: Shift | null): void {
    const data: ShiftDialogData = { event, shiftToEdit, skills: this.activeSkills() };
    this.dialog
      .open<ShiftDialogComponent, ShiftDialogData, ShiftUpdateResponse>(ShiftDialogComponent, { data })
      .afterClosed()
      .pipe(filter((result): result is ShiftUpdateResponse => !!result))
      .subscribe(({ shift, assignmentConflicts }) => {
        this.loadShifts();
        this.toast.success(`${shift.title} saved.`);
        this.conflictNotice.set(
          assignmentConflicts.length > 0 ? { shiftTitle: shift.title, messages: assignmentConflicts } : null
        );
      });
  }

  private loadEvent(): void {
    this.eventService.getEvent(this.eventId).subscribe({
      next: event => this.event.set(event),
      error: error => this.toast.error(error)
    });
  }

  private loadShifts(): void {
    this.isLoadingShifts.set(true);
    this.shiftService
      .listShifts(this.eventId)
      .pipe(finalize(() => this.isLoadingShifts.set(false)))
      .subscribe({
        next: shifts => this.shifts.set(shifts),
        error: error => this.toast.error(error)
      });
  }
}
