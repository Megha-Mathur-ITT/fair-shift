import { Component, computed, inject, signal } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { filter, finalize, forkJoin, switchMap } from 'rxjs';

import { ToastService } from '../../../core/feedback/toast.service';
import { EventDetails } from '../../../core/models/event.models';
import { EventJoinRequest } from '../../../core/models/onboarding.models';
import { EventService } from '../../../services/event.service';
import { JoinRequestService } from '../../../services/join-request.service';
import { openNoteDialog } from '../../../shared/note-dialog/note-dialog.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { JoinableEventsCardComponent } from '../joinable-events-card/joinable-events-card.component';

@Component({
  selector: 'app-join-event',
  imports: [MatProgressBarModule, PageHeaderComponent, JoinableEventsCardComponent],
  template: `
    <app-page-header title="Join an event" subtitle="The event's coordinator reviews your request." />
    @if (isLoading()) {
      <mat-progress-bar mode="indeterminate" />
    }
    <app-joinable-events-card
      [events]="joinableEvents()"
      [requestedEventIds]="requestedEventIds()"
      (askToJoin)="askToJoin($event)"
    />
  `
})
export class JoinEventComponent {
  private readonly eventService = inject(EventService);
  private readonly joinRequestService = inject(JoinRequestService);
  private readonly dialog = inject(MatDialog);
  private readonly toast = inject(ToastService);

  readonly isLoading = signal(true);
  readonly joinableEvents = signal<EventDetails[]>([]);
  private readonly myJoinRequests = signal<EventJoinRequest[]>([]);

  readonly requestedEventIds = computed<ReadonlySet<number>>(
    () =>
      new Set(
        this.myJoinRequests()
          .filter(joinRequest => joinRequest.status === 'Pending')
          .map(joinRequest => joinRequest.eventId)
      )
  );

  constructor() {
    forkJoin({
      joinableEvents: this.eventService.listJoinableEvents(),
      joinRequests: this.joinRequestService.listMyJoinRequests()
    })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: ({ joinableEvents, joinRequests }) => {
          this.joinableEvents.set(joinableEvents);
          this.myJoinRequests.set(joinRequests);
        },
        error: error => this.toast.error(error)
      });
  }

  askToJoin(event: EventDetails): void {
    openNoteDialog(this.dialog, {
      title: `Volunteer on ${event.title}?`,
      message: "The event's coordinator sees your skills and this message.",
      noteLabel: 'Message (optional)',
      confirmLabel: 'Send request'
    })
      .pipe(
        filter(message => message !== undefined),
        switchMap(message => this.joinRequestService.submitJoinRequest(event.eventId, { message }))
      )
      .subscribe({
        next: joinRequest => {
          this.myJoinRequests.update(joinRequests => [joinRequest, ...joinRequests]);
          this.toast.success(`Request to join ${event.title} sent.`);
        },
        error: error => this.toast.error(error)
      });
  }
}
