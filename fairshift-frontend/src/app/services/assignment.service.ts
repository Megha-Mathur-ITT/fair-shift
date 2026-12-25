import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { Assignment, AssignmentCandidate } from '../core/models/assignment.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AssignmentService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = environment.apiBaseUrl;

  listCandidates(shiftId: number): Observable<AssignmentCandidate[]> {
    return this.http.get<AssignmentCandidate[]>(`${this.shiftUrl(shiftId)}/candidates`);
  }

  assignVolunteer(shiftId: number, volunteerId: number): Observable<Assignment> {
    return this.http.post<Assignment>(`${this.shiftUrl(shiftId)}/assignments`, { volunteerId });
  }

  removeVolunteer(shiftId: number, volunteerId: number): Observable<void> {
    return this.http.delete<void>(`${this.shiftUrl(shiftId)}/assignments/${volunteerId}`);
  }

  applyForShift(shiftId: number): Observable<Assignment> {
    return this.http.post<Assignment>(`${this.shiftUrl(shiftId)}/apply`, {});
  }

  private shiftUrl(shiftId: number): string {
    return `${this.apiBaseUrl}/shifts/${shiftId}`;
  }
}
