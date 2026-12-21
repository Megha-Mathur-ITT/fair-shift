import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import {
  CreateEventRequest,
  EventDetails,
  MatchingStrategy,
  UpdateEventRequest
} from '../core/models/event.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class EventService {
  private readonly http = inject(HttpClient);
  private readonly eventsUrl = `${environment.apiBaseUrl}/events`;

  listEvents(): Observable<EventDetails[]> {
    return this.http.get<EventDetails[]>(this.eventsUrl);
  }

  listJoinableEvents(): Observable<EventDetails[]> {
    return this.http.get<EventDetails[]>(`${this.eventsUrl}/joinable`);
  }

  getEvent(eventId: number): Observable<EventDetails> {
    return this.http.get<EventDetails>(this.eventUrl(eventId));
  }

  createEvent(request: CreateEventRequest): Observable<EventDetails> {
    return this.http.post<EventDetails>(this.eventsUrl, request);
  }

  updateEvent(eventId: number, request: UpdateEventRequest): Observable<EventDetails> {
    return this.http.put<EventDetails>(this.eventUrl(eventId), request);
  }

  changeMatchingStrategy(eventId: number, matchingStrategy: MatchingStrategy): Observable<EventDetails> {
    return this.http.put<EventDetails>(`${this.eventUrl(eventId)}/strategy`, { matchingStrategy });
  }

  closeEvent(eventId: number): Observable<EventDetails> {
    return this.http.post<EventDetails>(`${this.eventUrl(eventId)}/close`, null);
  }

  private eventUrl(eventId: number): string {
    return `${this.eventsUrl}/${eventId}`;
  }
}
