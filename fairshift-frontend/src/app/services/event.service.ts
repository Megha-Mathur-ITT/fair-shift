import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { EventMembership, EventRole } from '../core/models/auth.models';
import { EventSummary } from '../core/models/event.models';
import { GrantEventMembershipRequest } from '../core/models/user.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class EventService {
  private readonly http = inject(HttpClient);
  private readonly eventsUrl = `${environment.apiBaseUrl}/events`;

  listEvents(): Observable<EventSummary[]> {
    return this.http.get<EventSummary[]>(this.eventsUrl);
  }

  grantMembership(eventId: number, userId: number, role: EventRole): Observable<EventMembership> {
    const request: GrantEventMembershipRequest = { role };
    return this.http.put<EventMembership>(this.memberUrl(eventId, userId), request);
  }

  revokeMembership(eventId: number, userId: number): Observable<void> {
    return this.http.delete<void>(this.memberUrl(eventId, userId));
  }

  private memberUrl(eventId: number, userId: number): string {
    return `${this.eventsUrl}/${eventId}/members/${userId}`;
  }
}
