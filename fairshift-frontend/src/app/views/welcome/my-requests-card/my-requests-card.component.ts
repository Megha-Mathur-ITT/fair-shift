import { DatePipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';

import { EventJoinRequest, EventProposal } from '../../../core/models/onboarding.models';
import { ReviewStatus } from '../../../core/models/review.models';

interface MyRequestRow {
  key: string;
  kind: string;
  eventTitle: string;
  status: ReviewStatus;
  createdAt: string;
  reviewNote: string | null;
}

@Component({
  selector: 'app-my-requests-card',
  imports: [DatePipe, MatCardModule, MatTableModule],
  templateUrl: './my-requests-card.component.html'
})
export class MyRequestsCardComponent {
  readonly proposals = input.required<EventProposal[]>();
  readonly joinRequests = input.required<EventJoinRequest[]>();

  readonly columns = ['kind', 'eventTitle', 'createdAt', 'status', 'reviewNote'];
  readonly rows = computed(() =>
    [...this.proposals().map(toProposalRow), ...this.joinRequests().map(toJoinRequestRow)].sort((first, second) =>
      second.createdAt.localeCompare(first.createdAt)
    )
  );
}

function toProposalRow(proposal: EventProposal): MyRequestRow {
  return {
    key: `proposal-${proposal.proposalId}`,
    kind: 'Run my event',
    eventTitle: proposal.title,
    status: proposal.status,
    createdAt: proposal.createdAt,
    reviewNote: proposal.reviewNote
  };
}

function toJoinRequestRow(joinRequest: EventJoinRequest): MyRequestRow {
  return {
    key: `join-${joinRequest.requestId}`,
    kind: 'Volunteer',
    eventTitle: joinRequest.eventTitle,
    status: joinRequest.status,
    createdAt: joinRequest.createdAt,
    reviewNote: joinRequest.reviewNote
  };
}
