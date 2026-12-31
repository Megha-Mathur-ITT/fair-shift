import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { ReactivationRequest } from '../core/models/reactivation.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ReactivationRequestService {
  private readonly http = inject(HttpClient);
  private readonly requestsUrl = `${environment.apiBaseUrl}/reactivation-requests`;

  listPendingRequests(): Observable<ReactivationRequest[]> {
    return this.http.get<ReactivationRequest[]>(this.requestsUrl);
  }

  approve(requestId: number): Observable<ReactivationRequest> {
    return this.http.post<ReactivationRequest>(`${this.requestsUrl}/${requestId}/approve`, {});
  }

  reject(requestId: number): Observable<ReactivationRequest> {
    return this.http.post<ReactivationRequest>(`${this.requestsUrl}/${requestId}/reject`, {});
  }
}
