import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { EventProposal, SubmitEventProposalRequest } from '../core/models/onboarding.models';
import { ReviewDecisionRequest } from '../core/models/review.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class EventProposalService {
  private readonly http = inject(HttpClient);
  private readonly proposalsUrl = `${environment.apiBaseUrl}/event-proposals`;

  submitProposal(request: SubmitEventProposalRequest): Observable<EventProposal> {
    return this.http.post<EventProposal>(this.proposalsUrl, request);
  }

  listMyProposals(): Observable<EventProposal[]> {
    return this.http.get<EventProposal[]>(`${this.proposalsUrl}/mine`);
  }

  listPendingProposals(): Observable<EventProposal[]> {
    return this.http.get<EventProposal[]>(this.proposalsUrl);
  }

  approve(proposalId: number, review: ReviewDecisionRequest): Observable<EventProposal> {
    return this.http.post<EventProposal>(`${this.proposalsUrl}/${proposalId}/approve`, review);
  }

  reject(proposalId: number, review: ReviewDecisionRequest): Observable<EventProposal> {
    return this.http.post<EventProposal>(`${this.proposalsUrl}/${proposalId}/reject`, review);
  }
}
