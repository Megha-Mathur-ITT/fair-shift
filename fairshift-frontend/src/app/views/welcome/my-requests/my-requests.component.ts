import { Component, inject, signal } from '@angular/core';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { finalize, forkJoin } from 'rxjs';

import { ToastService } from '../../../core/feedback/toast.service';
import { EventJoinRequest, EventProposal } from '../../../core/models/onboarding.models';
import { EventProposalService } from '../../../services/event-proposal.service';
import { JoinRequestService } from '../../../services/join-request.service';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { MyRequestsCardComponent } from '../my-requests-card/my-requests-card.component';

@Component({
  selector: 'app-my-requests',
  imports: [MatProgressBarModule, PageHeaderComponent, MyRequestsCardComponent],
  template: `
    <app-page-header title="My requests" subtitle="Event proposals and join requests you have sent." />
    @if (isLoading()) {
      <mat-progress-bar mode="indeterminate" />
    }
    <app-my-requests-card [proposals]="proposals()" [joinRequests]="joinRequests()" />
  `
})
export class MyRequestsComponent {
  private readonly toast = inject(ToastService);

  readonly isLoading = signal(true);
  readonly proposals = signal<EventProposal[]>([]);
  readonly joinRequests = signal<EventJoinRequest[]>([]);

  constructor() {
    forkJoin({
      proposals: inject(EventProposalService).listMyProposals(),
      joinRequests: inject(JoinRequestService).listMyJoinRequests()
    })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: ({ proposals, joinRequests }) => {
          this.proposals.set(proposals);
          this.joinRequests.set(joinRequests);
        },
        error: error => this.toast.error(error)
      });
  }
}
