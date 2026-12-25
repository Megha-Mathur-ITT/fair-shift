import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { ShiftDetail } from '../core/models/assignment.models';
import { SaveShiftRequest, Shift, ShiftUpdateResponse } from '../core/models/shift.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ShiftService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = environment.apiBaseUrl;

  listShifts(eventId: number): Observable<Shift[]> {
    return this.http.get<Shift[]>(this.eventShiftsUrl(eventId));
  }

  getShift(shiftId: number): Observable<ShiftDetail> {
    return this.http.get<ShiftDetail>(this.shiftUrl(shiftId));
  }

  createShift(eventId: number, request: SaveShiftRequest): Observable<Shift> {
    return this.http.post<Shift>(this.eventShiftsUrl(eventId), request);
  }

  updateShift(shiftId: number, request: SaveShiftRequest): Observable<ShiftUpdateResponse> {
    return this.http.put<ShiftUpdateResponse>(this.shiftUrl(shiftId), request);
  }

  cancelShift(shiftId: number): Observable<void> {
    return this.http.delete<void>(this.shiftUrl(shiftId));
  }

  private eventShiftsUrl(eventId: number): string {
    return `${this.apiBaseUrl}/events/${eventId}/shifts`;
  }

  private shiftUrl(shiftId: number): string {
    return `${this.apiBaseUrl}/shifts/${shiftId}`;
  }
}
