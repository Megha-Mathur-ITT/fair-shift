import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';

import { AppNotification, UnreadCount } from '../core/models/notification.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly http = inject(HttpClient);
  private readonly notificationsUrl = `${environment.apiBaseUrl}/notifications`;

  listMyNotifications(): Observable<AppNotification[]> {
    return this.http.get<AppNotification[]>(`${this.notificationsUrl}/me`);
  }

  countMyUnread(): Observable<number> {
    return this.http
      .get<UnreadCount>(`${this.notificationsUrl}/me/unread-count`)
      .pipe(map(response => response.unreadCount));
  }

  markAsRead(notificationId: number): Observable<void> {
    return this.http.put<void>(`${this.notificationsUrl}/${notificationId}/read`, {});
  }
}
