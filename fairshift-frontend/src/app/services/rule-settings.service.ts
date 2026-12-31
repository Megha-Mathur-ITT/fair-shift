import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { RuleSettings } from '../core/models/rule-settings.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class RuleSettingsService {
  private readonly http = inject(HttpClient);
  private readonly ruleSettingsUrl = `${environment.apiBaseUrl}/rule-settings`;

  getRuleSettings(): Observable<RuleSettings> {
    return this.http.get<RuleSettings>(this.ruleSettingsUrl);
  }

  updateRuleSettings(settings: RuleSettings): Observable<RuleSettings> {
    return this.http.put<RuleSettings>(this.ruleSettingsUrl, settings);
  }
}
