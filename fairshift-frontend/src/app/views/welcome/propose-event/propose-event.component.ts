import { Component, computed, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { RouterLink } from '@angular/router';
import { filter, finalize } from 'rxjs';

import { ROUTE_PATHS } from '../../../core/constants/app.constants';
import { ToastService } from '../../../core/feedback/toast.service';
import { EventProposal } from '../../../core/models/onboarding.models';
import { EventProposalService } from '../../../services/event-proposal.service';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { EventProposalDialogComponent } from '../event-proposal-dialog/event-proposal-dialog.component';

@Component({
  selector: 'app-propose-event',
  imports: [MatButtonModule, MatCardModule, RouterLink, PageHeaderComponent],
  templateUrl: './propose-event.component.html'
})
export class ProposeEventComponent {
  private readonly proposalService = inject(EventProposalService);
  private readonly dialog = inject(MatDialog);
  private readonly toast = inject(ToastService);

  readonly myRequestsPath = ROUTE_PATHS.welcomeMyRequests;
  readonly isLoading = signal(true);
  private readonly myProposals = signal<EventProposal[]>([]);
  readonly pendingProposal = computed(() => this.myProposals().find(proposal => proposal.status === 'Pending'));

  constructor() {
    this.proposalService
      .listMyProposals()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: proposals => this.myProposals.set(proposals),
        error: error => this.toast.error(error)
      });
  }

  proposeEvent(): void {
    this.dialog
      .open<EventProposalDialogComponent, void, EventProposal>(EventProposalDialogComponent)
      .afterClosed()
      .pipe(filter(Boolean))
      .subscribe(proposal => {
        this.myProposals.update(proposals => [proposal, ...proposals]);
        this.toast.success('Proposal sent. An Admin will review it.');
      });
  }
}
