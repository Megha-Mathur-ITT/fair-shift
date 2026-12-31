import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import {
  CrossEventReport,
  EventCoverage,
  HoursReport
} from '../core/models/coverage.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class CoverageService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = environment.apiBaseUrl;

  getCoverage(eventId: number): Observable<EventCoverage> {
    return this.http.get<EventCoverage>(`${this.eventUrl(eventId)}/coverage`);
  }

  getHours(eventId: number): Observable<HoursReport> {
    return this.http.get<HoursReport>(`${this.eventUrl(eventId)}/reports/hours`);
  }

  getCrossEventReport(): Observable<CrossEventReport> {
    return this.http.get<CrossEventReport>(`${this.apiBaseUrl}/reports/cross-event`);
  }

  private eventUrl(eventId: number): string {
    return `${this.apiBaseUrl}/events/${eventId}`;
  }
}
