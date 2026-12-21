import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { filter, finalize, Observable, switchMap } from 'rxjs';

import { ToastService } from '../../../core/feedback/toast.service';
import { ReactivationRequest } from '../../../core/models/reactivation.models';
import { ReactivationRequestService } from '../../../services/reactivation-request.service';
import { openConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-reactivation-requests',
  imports: [
    DatePipe,
    MatButtonModule,
    MatCardModule,
    MatProgressBarModule,
    MatTableModule,
    EmptyStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './reactivation-requests.component.html'
})
export class ReactivationRequestsComponent {
  private readonly reactivationRequestService = inject(ReactivationRequestService);
  private readonly dialog = inject(MatDialog);
  private readonly toast = inject(ToastService);

  readonly displayedColumns = ['user', 'message', 'requestedAt', 'actions'];
  readonly requests = signal<ReactivationRequest[]>([]);
  readonly isLoading = signal(true);

  constructor() {
    this.reactivationRequestService
      .listPendingRequests()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: requests => this.requests.set(requests),
        error: error => this.toast.error(error)
      });
  }

  approve(request: ReactivationRequest): void {
    this.review(
      request,
      this.reactivationRequestService.approve(request.requestId),
      `${request.userName} is active again and can log in.`
    );
  }

  reject(request: ReactivationRequest): void {
    openConfirmDialog(this.dialog, {
      title: `Reject request from ${request.userName}?`,
      message: 'The account stays inactive. They can send a new request later.',
      confirmLabel: 'Reject'
    })
      .pipe(filter(Boolean))
      .subscribe(() => this.review(
        request,
        this.reactivationRequestService.reject(request.requestId),
        `Request from ${request.userName} rejected.`
      ));
  }

  private review(
    request: ReactivationRequest,
    review$: Observable<ReactivationRequest>,
    successMessage: string
  ): void {
    review$.subscribe({
      next: () => {
        this.requests.update(requests => requests.filter(pending => pending.requestId !== request.requestId));
        this.toast.success(successMessage);
      },
      error: error => this.toast.error(error)
    });
  }
}
