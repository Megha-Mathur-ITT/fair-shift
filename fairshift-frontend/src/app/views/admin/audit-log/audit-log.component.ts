import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { finalize } from 'rxjs';

import { apiErrorMessage } from '../../../core/http/api-error-message';
import {
  AUDIT_ACTION_LABELS,
  AUDIT_ACTIONS,
  AuditAction,
  AuditLog,
  AuditLogFilters
} from '../../../core/models/audit.models';
import { UserSummary } from '../../../core/models/user.models';
import { AuditService } from '../../../services/audit.service';
import { UserService } from '../../../services/user.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { LoadErrorStateComponent } from '../../../shared/load-error-state/load-error-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-audit-log',
  imports: [
    DatePipe,
    FormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressBarModule,
    MatSelectModule,
    MatTableModule,
    EmptyStateComponent,
    LoadErrorStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './audit-log.component.html',
  styleUrl: './audit-log.component.scss'
})
export class AuditLogComponent {
  private readonly auditService = inject(AuditService);
  private readonly userService = inject(UserService);

  readonly actions = AUDIT_ACTIONS;
  readonly displayedColumns = ['when', 'actor', 'action', 'entity', 'details'];
  readonly users = signal<UserSummary[]>([]);
  readonly logs = signal<AuditLog[]>([]);
  readonly isLoading = signal(true);
  readonly loadError = signal<string | null>(null);

  action = '';
  actorUserId: number | '' = '';
  from = '';
  to = '';

  constructor() {
    this.loadUsers();
    this.loadLogs();
  }

  actionLabel(action: string): string {
    return AUDIT_ACTION_LABELS[action as AuditAction] ?? action;
  }

  applyFilters(): void {
    this.loadLogs();
  }

  clearFilters(): void {
    this.action = '';
    this.actorUserId = '';
    this.from = '';
    this.to = '';
    this.loadLogs();
  }

  loadLogs(): void {
    this.isLoading.set(true);
    this.loadError.set(null);
    this.auditService
      .listLogs(this.currentFilters())
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: logs => this.logs.set(logs),
        error: error => this.loadError.set(apiErrorMessage(error))
      });
  }

  private loadUsers(): void {
    this.userService.listUsers().subscribe({
      next: users => this.users.set(users),
      error: () => this.users.set([])
    });
  }

  private currentFilters(): AuditLogFilters {
    return {
      action: this.action || undefined,
      actorUserId: this.actorUserId === '' ? undefined : this.actorUserId,
      from: this.from || undefined,
      to: this.to || undefined
    };
  }
}
