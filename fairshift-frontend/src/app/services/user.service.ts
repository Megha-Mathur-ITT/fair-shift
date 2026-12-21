import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { AccountStatus } from '../core/models/auth.models';
import { UserSummary } from '../core/models/user.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly http = inject(HttpClient);
  private readonly usersUrl = `${environment.apiBaseUrl}/users`;

  listUsers(accountStatus?: AccountStatus): Observable<UserSummary[]> {
    const params = accountStatus ? new HttpParams().set('accountStatus', accountStatus) : undefined;
    return this.http.get<UserSummary[]>(this.usersUrl, { params });
  }

  setPlatformAdmin(userId: number, isPlatformAdmin: boolean): Observable<UserSummary> {
    return this.http.put<UserSummary>(`${this.usersUrl}/${userId}/platform-admin`, { isPlatformAdmin });
  }

  setAccountStatus(userId: number, accountStatus: AccountStatus): Observable<UserSummary> {
    return this.http.put<UserSummary>(`${this.usersUrl}/${userId}/status`, { accountStatus });
  }
}
