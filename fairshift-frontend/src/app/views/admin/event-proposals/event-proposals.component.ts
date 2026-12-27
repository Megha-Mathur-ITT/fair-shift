import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { filter, finalize, switchMap } from 'rxjs';

import { MATCHING_STRATEGY_LABELS } from '../../../core/constants/event-labels';
import { ToastService } from '../../../core/feedback/toast.service';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { EventProposal } from '../../../core/models/onboarding.models';
import { EventProposalService } from '../../../services/event-proposal.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { LoadErrorStateComponent } from '../../../shared/load-error-state/load-error-state.component';
import { openNoteDialog } from '../../../shared/note-dialog/note-dialog.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-event-proposals',
  imports: [
    DatePipe,
    MatButtonModule,
    MatCardModule,
    MatProgressBarModule,
    MatTableModule,
    EmptyStateComponent,
    LoadErrorStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './event-proposals.component.html'
})
export class EventProposalsComponent {
  private readonly proposalService = inject(EventProposalService);
  private readonly dialog = inject(MatDialog);
  private readonly toast = inject(ToastService);

  readonly displayedColumns = ['requester', 'event', 'message', 'requestedAt', 'actions'];
  readonly proposals = signal<EventProposal[]>([]);
  readonly isLoading = signal(true);
  readonly loadError = signal<string | null>(null);

  constructor() {
    this.loadProposals();
  }

  loadProposals(): void {
    this.isLoading.set(true);
    this.loadError.set(null);
    this.proposalService
      .listPendingProposals()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: proposals => this.proposals.set(proposals),
        error: error => this.loadError.set(apiErrorMessage(error))
      });
  }

  strategyLabel(proposal: EventProposal): string {
    return MATCHING_STRATEGY_LABELS[proposal.matchingStrategy];
  }

  approve(proposal: EventProposal): void {
    openNoteDialog(this.dialog, {
      title: `Approve "${proposal.title}"?`,
      message: `The event is created and ${proposal.requester.name} becomes its coordinator.`,
      noteLabel: 'Note for the requester (optional)',
      confirmLabel: 'Approve'
    })
      .pipe(
        filter(reviewNote => reviewNote !== undefined),
        switchMap(reviewNote => this.proposalService.approve(proposal.proposalId, { reviewNote }))
      )
      .subscribe({
        next: () => this.removeReviewed(proposal, `"${proposal.title}" created. ${proposal.requester.name} coordinates it.`),
        error: error => this.toast.error(error)
      });
  }

  reject(proposal: EventProposal): void {
    openNoteDialog(this.dialog, {
      title: `Reject "${proposal.title}"?`,
      message: `${proposal.requester.name} can send a new proposal later.`,
      noteLabel: 'Reason (optional)',
      confirmLabel: 'Reject'
    })
      .pipe(
        filter(reviewNote => reviewNote !== undefined),
        switchMap(reviewNote => this.proposalService.reject(proposal.proposalId, { reviewNote }))
      )
      .subscribe({
        next: () => this.removeReviewed(proposal, `Proposal "${proposal.title}" rejected.`),
        error: error => this.toast.error(error)
      });
  }

  private removeReviewed(proposal: EventProposal, successMessage: string): void {
    this.proposals.update(proposals => proposals.filter(pending => pending.proposalId !== proposal.proposalId));
    this.toast.success(successMessage);
  }
}
