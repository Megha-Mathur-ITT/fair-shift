import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatBadgeModule } from '@angular/material/badge';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { catchError, EMPTY, switchMap, timer } from 'rxjs';

import { ToastService } from '../../../core/feedback/toast.service';
import { AppNotification } from '../../../core/models/notification.models';
import { NotificationService } from '../../../services/notification.service';

const UNREAD_POLL_INTERVAL_MS = 30_000;

@Component({
  selector: 'app-notification-bell',
  imports: [DatePipe, MatBadgeModule, MatButtonModule, MatIconModule, MatMenuModule, MatTooltipModule],
  templateUrl: './notification-bell.component.html'
})
export class NotificationBellComponent {
  private readonly notificationService = inject(NotificationService);
  private readonly toast = inject(ToastService);

  readonly unreadCount = signal(0);
  readonly notifications = signal<AppNotification[]>([]);

  constructor() {
    timer(0, UNREAD_POLL_INTERVAL_MS)
      .pipe(
        switchMap(() => this.notificationService.countMyUnread().pipe(catchError(() => EMPTY))),
        takeUntilDestroyed()
      )
      .subscribe(unreadCount => this.unreadCount.set(unreadCount));
  }

  loadNotifications(): void {
    this.notificationService.listMyNotifications().subscribe({
      next: notifications => {
        this.notifications.set(notifications);
        this.unreadCount.set(notifications.filter(notification => !notification.isRead).length);
      },
      error: error => this.toast.error(error)
    });
  }

  markAsRead(notification: AppNotification): void {
    if (notification.isRead) {
      return;
    }
    this.notificationService.markAsRead(notification.notificationId).subscribe({
      next: () => {
        this.notifications.update(notifications => notifications.map(other =>
          other.notificationId === notification.notificationId ? { ...other, isRead: true } : other));
        this.unreadCount.update(unreadCount => Math.max(unreadCount - 1, 0));
      },
      error: error => this.toast.error(error)
    });
  }
}
