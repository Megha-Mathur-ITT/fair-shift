import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { EventJoinRequest, SubmitEventJoinRequest } from '../core/models/onboarding.models';
import { ReviewDecisionRequest } from '../core/models/review.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class JoinRequestService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiBaseUrl;
  private readonly joinRequestsUrl = `${environment.apiBaseUrl}/join-requests`;

  submitJoinRequest(eventId: number, request: SubmitEventJoinRequest): Observable<EventJoinRequest> {
    return this.http.post<EventJoinRequest>(this.eventJoinRequestsUrl(eventId), request);
  }

  listMyJoinRequests(): Observable<EventJoinRequest[]> {
    return this.http.get<EventJoinRequest[]>(`${this.joinRequestsUrl}/mine`);
  }

  listPendingJoinRequests(eventId: number): Observable<EventJoinRequest[]> {
    return this.http.get<EventJoinRequest[]>(this.eventJoinRequestsUrl(eventId));
  }

  approve(requestId: number, review: ReviewDecisionRequest): Observable<EventJoinRequest> {
    return this.http.post<EventJoinRequest>(`${this.joinRequestsUrl}/${requestId}/approve`, review);
  }

  reject(requestId: number, review: ReviewDecisionRequest): Observable<EventJoinRequest> {
    return this.http.post<EventJoinRequest>(`${this.joinRequestsUrl}/${requestId}/reject`, review);
  }

  private eventJoinRequestsUrl(eventId: number): string {
    return `${this.apiUrl}/events/${eventId}/join-requests`;
  }
}
