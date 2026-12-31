import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { Assignment, AssignmentCandidate, AutoAssignResult } from '../core/models/assignment.models';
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

  acceptAssignment(assignmentId: number): Observable<Assignment> {
    return this.http.post<Assignment>(`${this.assignmentUrl(assignmentId)}/accept`, {});
  }

  declineAssignment(assignmentId: number): Observable<void> {
    return this.http.post<void>(`${this.assignmentUrl(assignmentId)}/decline`, {});
  }

  autoAssign(eventId: number): Observable<AutoAssignResult> {
    return this.http.post<AutoAssignResult>(`${this.apiBaseUrl}/events/${eventId}/assignments/auto`, {});
  }

  private shiftUrl(shiftId: number): string {
    return `${this.apiBaseUrl}/shifts/${shiftId}`;
  }

  private assignmentUrl(assignmentId: number): string {
    return `${this.apiBaseUrl}/assignments/${assignmentId}`;
  }
}
