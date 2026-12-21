import { DatePipe } from '@angular/common';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatTableModule } from '@angular/material/table';
import { filter, Observable, switchMap } from 'rxjs';

import { ToastService } from '../../../../core/feedback/toast.service';
import { EventJoinRequest } from '../../../../core/models/onboarding.models';
import { ReviewDecisionRequest } from '../../../../core/models/review.models';
import { JoinRequestService } from '../../../../services/join-request.service';
import { NoteDialogData, openNoteDialog } from '../../../../shared/note-dialog/note-dialog.component';

interface ReviewDecision {
  dialog: NoteDialogData;
  send: (review: ReviewDecisionRequest) => Observable<EventJoinRequest>;
  successMessage: string;
}

@Component({
  selector: 'app-join-requests-card',
  imports: [DatePipe, MatButtonModule, MatCardModule, MatTableModule],
  templateUrl: './join-requests-card.component.html'
})
export class JoinRequestsCardComponent implements OnInit {
  private readonly joinRequestService = inject(JoinRequestService);
  private readonly dialog = inject(MatDialog);
  private readonly toast = inject(ToastService);

  readonly eventId = input.required<number>();
  readonly acceptsChanges = input.required<boolean>();

  readonly columns = ['requester', 'message', 'requestedAt', 'actions'];
  readonly joinRequests = signal<EventJoinRequest[]>([]);

  ngOnInit(): void {
    this.joinRequestService.listPendingJoinRequests(this.eventId()).subscribe({
      next: joinRequests => this.joinRequests.set(joinRequests),
      error: error => this.toast.error(error)
    });
  }

  approve(joinRequest: EventJoinRequest): void {
    const name = joinRequest.requester.name;
    this.review(joinRequest, {
      dialog: {
        title: `Add ${name} as a volunteer?`,
        message: "They can then be assigned to this event's shifts.",
        noteLabel: 'Note for the volunteer (optional)',
        confirmLabel: 'Approve'
      },
      send: review => this.joinRequestService.approve(joinRequest.requestId, review),
      successMessage: `${name} is now a volunteer on this event.`
    });
  }

  reject(joinRequest: EventJoinRequest): void {
    const name = joinRequest.requester.name;
    this.review(joinRequest, {
      dialog: {
        title: `Reject ${name}?`,
        message: 'They can ask to join again later.',
        noteLabel: 'Reason (optional)',
        confirmLabel: 'Reject'
      },
      send: review => this.joinRequestService.reject(joinRequest.requestId, review),
      successMessage: `Request from ${name} rejected.`
    });
  }

  private review(joinRequest: EventJoinRequest, decision: ReviewDecision): void {
    openNoteDialog(this.dialog, decision.dialog)
      .pipe(
        filter(reviewNote => reviewNote !== undefined),
        switchMap(reviewNote => decision.send({ reviewNote }))
      )
      .subscribe({
        next: () => {
          this.joinRequests.update(pending => pending.filter(other => other.requestId !== joinRequest.requestId));
          this.toast.success(decision.successMessage);
        },
        error: error => this.toast.error(error)
      });
  }
}
