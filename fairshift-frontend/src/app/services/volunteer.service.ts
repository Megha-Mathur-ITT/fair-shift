import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { MyShifts } from '../core/models/assignment.models';
import { AvailabilityWindow, OpenShift } from '../core/models/volunteer.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class VolunteerService {
  private readonly http = inject(HttpClient);
  private readonly myVolunteerUrl = `${environment.apiBaseUrl}/volunteers/me`;

  getMyAvailability(): Observable<AvailabilityWindow[]> {
    return this.http.get<AvailabilityWindow[]>(`${this.myVolunteerUrl}/availability`);
  }

  replaceMyAvailability(windows: AvailabilityWindow[]): Observable<AvailabilityWindow[]> {
    return this.http.put<AvailabilityWindow[]>(`${this.myVolunteerUrl}/availability`, { windows });
  }

  listMyOpenShifts(): Observable<OpenShift[]> {
    return this.http.get<OpenShift[]>(`${this.myVolunteerUrl}/open-shifts`);
  }

  listMyShifts(): Observable<MyShifts> {
    return this.http.get<MyShifts>(`${this.myVolunteerUrl}/shifts`);
  }
}
