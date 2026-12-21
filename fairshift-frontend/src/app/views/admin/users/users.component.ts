import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSlideToggle, MatSlideToggleChange, MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { filter, finalize, Observable, of, switchMap } from 'rxjs';

import { ToastService } from '../../../core/feedback/toast.service';
import { AccountStatus, EventMembership } from '../../../core/models/auth.models';
import { EventSummary } from '../../../core/models/event.models';
import { UserSummary } from '../../../core/models/user.models';
import { EventService } from '../../../services/event.service';
import { UserService } from '../../../services/user.service';
import { openConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog.component';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import {
  EventMembershipDialogComponent,
  EventMembershipDialogData
} from './event-membership-dialog/event-membership-dialog.component';

type StatusFilter = 'All' | AccountStatus;

@Component({
  selector: 'app-users',
  imports: [
    DatePipe,
    MatButtonModule,
    MatButtonToggleModule,
    MatCardModule,
    MatChipsModule,
    MatIconModule,
    MatProgressBarModule,
    MatSlideToggleModule,
    MatTableModule,
    MatTooltipModule,
    EmptyStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './users.component.html',
  styleUrl: './users.component.scss'
})
export class UsersComponent {
  private readonly userService = inject(UserService);
  private readonly eventService = inject(EventService);
  private readonly dialog = inject(MatDialog);
  private readonly toast = inject(ToastService);

  readonly statusFilters: StatusFilter[] = ['All', 'Active', 'Inactive'];
  readonly displayedColumns = ['user', 'status', 'platformAdmin', 'memberships', 'lastLogin', 'actions'];
  readonly statusFilter = signal<StatusFilter>('All');
  readonly users = signal<UserSummary[]>([]);
  readonly isLoading = signal(false);
  private readonly events = signal<EventSummary[]>([]);

  constructor() {
    this.loadUsers();
    this.eventService.listEvents().subscribe({
      next: events => this.events.set(events),
      error: error => this.toast.error(error)
    });
  }

  changeStatusFilter(statusFilter: StatusFilter): void {
    this.statusFilter.set(statusFilter);
    this.loadUsers();
  }

  toggleAccountStatus(user: UserSummary): void {
    const nextStatus: AccountStatus = user.accountStatus === 'Active' ? 'Inactive' : 'Active';
    const confirmed$ = nextStatus === 'Inactive' ? this.confirmDeactivation(user) : of(true);

    confirmed$
      .pipe(
        filter(Boolean),
        switchMap(() => this.userService.setAccountStatus(user.userId, nextStatus))
      )
      .subscribe({
        next: updated => this.showUpdated(updated, `${updated.name} is now ${updated.accountStatus}.`),
        error: error => this.toast.error(error)
      });
  }

  togglePlatformAdmin(user: UserSummary, change: MatSlideToggleChange): void {
    const confirmed$ = change.checked ? of(true) : this.confirmDemotion(user);

    confirmed$
      .pipe(
        switchMap(confirmed => confirmed
          ? this.userService.setPlatformAdmin(user.userId, change.checked)
          : this.revertToggle(change.source, user)),
        filter((updated): updated is UserSummary => updated !== null)
      )
      .subscribe({
        next: updated => this.showUpdated(updated, adminChangeMessage(updated)),
        error: error => {
          change.source.checked = user.isPlatformAdmin;
          this.toast.error(error);
        }
      });
  }

  addToEvent(user: UserSummary): void {
    this.dialog
      .open<EventMembershipDialogComponent, EventMembershipDialogData, EventMembership>(
        EventMembershipDialogComponent,
        { data: { user, events: this.events() } }
      )
      .afterClosed()
      .pipe(filter((membership): membership is EventMembership => !!membership))
      .subscribe(membership => {
        this.replaceUser(withMembership(user, membership));
        this.toast.success(`${user.name} is now ${membership.role} on ${membership.eventTitle}.`);
      });
  }

  removeFromEvent(user: UserSummary, membership: EventMembership): void {
    openConfirmDialog(this.dialog, {
      title: 'Remove event role?',
      message: `${user.name} will no longer be ${membership.role} on ${membership.eventTitle}.`,
      confirmLabel: 'Remove'
    })
      .pipe(
        filter(Boolean),
        switchMap(() => this.eventService.revokeMembership(membership.eventId, user.userId))
      )
      .subscribe({
        next: () => {
          this.replaceUser(withoutMembership(user, membership.eventId));
          this.toast.success(`${user.name} was removed from ${membership.eventTitle}.`);
        },
        error: error => this.toast.error(error)
      });
  }

  private loadUsers(): void {
    const statusFilter = this.statusFilter();
    this.isLoading.set(true);
    this.userService
      .listUsers(statusFilter === 'All' ? undefined : statusFilter)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: users => this.users.set(users),
        error: error => this.toast.error(error)
      });
  }

  private confirmDeactivation(user: UserSummary): Observable<boolean | undefined> {
    return openConfirmDialog(this.dialog, {
      title: `Deactivate ${user.name}?`,
      message: 'They will not be able to log in or be assigned to shifts until an Admin reactivates them.',
      confirmLabel: 'Deactivate'
    });
  }

  private confirmDemotion(user: UserSummary): Observable<boolean | undefined> {
    return openConfirmDialog(this.dialog, {
      title: `Remove Admin access from ${user.name}?`,
      message: 'They will immediately lose access to user, skill and rule-setting administration.',
      confirmLabel: 'Remove Admin'
    });
  }

  private revertToggle(toggle: MatSlideToggle, user: UserSummary): Observable<null> {
    toggle.checked = user.isPlatformAdmin;
    return of(null);
  }

  private showUpdated(updated: UserSummary, message: string): void {
    this.replaceUser(updated);
    this.toast.success(message);
  }

  private replaceUser(updated: UserSummary): void {
    const statusFilter = this.statusFilter();
    this.users.update(users => users
      .map(user => (user.userId === updated.userId ? updated : user))
      .filter(user => statusFilter === 'All' || user.accountStatus === statusFilter));
  }
}

function adminChangeMessage(user: UserSummary): string {
  return user.isPlatformAdmin ? `${user.name} is now an Admin.` : `${user.name} is no longer an Admin.`;
}

function withMembership(user: UserSummary, membership: EventMembership): UserSummary {
  return {
    ...user,
    eventMemberships: [...withoutMembership(user, membership.eventId).eventMemberships, membership]
      .sort((left, right) => left.eventTitle.localeCompare(right.eventTitle))
  };
}

function withoutMembership(user: UserSummary, eventId: number): UserSummary {
  return { ...user, eventMemberships: user.eventMemberships.filter(membership => membership.eventId !== eventId) };
}
