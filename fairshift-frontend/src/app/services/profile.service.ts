import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';

import { AuthSessionStore } from '../core/auth/auth-session.store';
import { CurrentUser } from '../core/models/auth.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ProfileService {
  private readonly http = inject(HttpClient);
  private readonly sessionStore = inject(AuthSessionStore);
  private readonly myProfileUrl = `${environment.apiBaseUrl}/users/me/profile`;

  updateMyName(name: string): Observable<CurrentUser> {
    return this.http
      .put<CurrentUser>(this.myProfileUrl, { name })
      .pipe(tap(currentUser => this.sessionStore.refreshFrom(currentUser)));
  }
}
