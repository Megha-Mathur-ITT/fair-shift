import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';

import { AuthSessionStore } from '../core/auth/auth-session.store';
import {
  CurrentUser,
  LoginRequest,
  LoginResponse,
  RegisterRequest,
  RegisterResponse
} from '../core/models/auth.models';
import { ReactivationSubmittedResponse, SubmitReactivationRequest } from '../core/models/reactivation.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly sessionStore = inject(AuthSessionStore);
  private readonly authUrl = `${environment.apiBaseUrl}/auth`;

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.authUrl}/login`, request)
      .pipe(tap(session => this.sessionStore.start(session)));
  }

  register(request: RegisterRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(`${this.authUrl}/register`, request);
  }

  submitReactivationRequest(request: SubmitReactivationRequest): Observable<ReactivationSubmittedResponse> {
    return this.http.post<ReactivationSubmittedResponse>(`${this.authUrl}/reactivation-requests`, request);
  }

  getCurrentUser(): Observable<CurrentUser> {
    return this.http.get<CurrentUser>(`${this.authUrl}/me`);
  }

  refreshSession(): Observable<CurrentUser> {
    return this.getCurrentUser().pipe(tap(currentUser => this.sessionStore.refreshFrom(currentUser)));
  }

  logout(): void {
    this.sessionStore.end();
  }
}
