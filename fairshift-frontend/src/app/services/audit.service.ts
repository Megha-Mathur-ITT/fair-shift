import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { AuditLog, AuditLogFilters } from '../core/models/audit.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuditService {
  private readonly http = inject(HttpClient);
  private readonly auditLogsUrl = `${environment.apiBaseUrl}/audit-logs`;

  listLogs(filters: AuditLogFilters = {}): Observable<AuditLog[]> {
    return this.http.get<AuditLog[]>(this.auditLogsUrl, { params: toParams(filters) });
  }
}

function toParams(filters: AuditLogFilters): HttpParams {
  let params = new HttpParams();
  if (filters.action) {
    params = params.set('action', filters.action);
  }
  if (filters.entityType) {
    params = params.set('entityType', filters.entityType);
  }
  if (filters.actorUserId) {
    params = params.set('actorUserId', filters.actorUserId);
  }
  if (filters.from) {
    params = params.set('from', filters.from);
  }
  if (filters.to) {
    params = params.set('to', filters.to);
  }
  return params;
}
