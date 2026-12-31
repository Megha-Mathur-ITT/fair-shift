import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { CreateSkillRequest, Skill, UpdateSkillRequest } from '../core/models/skill.models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class SkillService {
  private readonly http = inject(HttpClient);
  private readonly skillsUrl = `${environment.apiBaseUrl}/skills`;
  private readonly mySkillsUrl = `${environment.apiBaseUrl}/users/me/skills`;

  listActiveSkills(): Observable<Skill[]> {
    return this.http.get<Skill[]>(this.skillsUrl);
  }

  listAllSkills(): Observable<Skill[]> {
    return this.http.get<Skill[]>(this.skillsUrl, { params: new HttpParams().set('includeInactive', true) });
  }

  createSkill(request: CreateSkillRequest): Observable<Skill> {
    return this.http.post<Skill>(this.skillsUrl, request);
  }

  updateSkill(skillId: number, request: UpdateSkillRequest): Observable<Skill> {
    return this.http.put<Skill>(`${this.skillsUrl}/${skillId}`, request);
  }

  listMySkills(): Observable<Skill[]> {
    return this.http.get<Skill[]>(this.mySkillsUrl);
  }

  replaceMySkills(skillIds: number[]): Observable<Skill[]> {
    return this.http.put<Skill[]>(this.mySkillsUrl, { skillIds });
  }
}
