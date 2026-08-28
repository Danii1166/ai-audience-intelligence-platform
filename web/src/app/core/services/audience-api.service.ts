import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AudienceSummary,
  ChatTurn,
  Lead,
  Persona
} from '../models/audience.models';

@Injectable({ providedIn: 'root' })
export class AudienceApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/api/audiences`;

  listAudiences(): Observable<AudienceSummary[]> {
    return this.http.get<AudienceSummary[]>(this.base);
  }

  getLeads(audienceId: string): Observable<Lead[]> {
    return this.http.get<Lead[]>(`${this.base}/${audienceId}/leads`);
  }

  scoreLeads(audienceId: string): Observable<{ audienceId: string; scoredCount: number; leads: Lead[] }> {
    return this.http.post<{ audienceId: string; scoredCount: number; leads: Lead[] }>(
      `${this.base}/${audienceId}/score`,
      {}
    );
  }

  getPersona(audienceId: string): Observable<Persona> {
    return this.http.get<Persona>(`${this.base}/${audienceId}/persona`);
  }

  generatePersona(audienceId: string): Observable<Persona> {
    return this.http.post<Persona>(`${this.base}/${audienceId}/persona`, {});
  }

  getChatHistory(audienceId: string): Observable<ChatTurn[]> {
    return this.http.get<ChatTurn[]>(`${this.base}/${audienceId}/chat`);
  }

  ask(audienceId: string, question: string): Observable<ChatTurn> {
    return this.http.post<ChatTurn>(`${this.base}/${audienceId}/chat`, { question });
  }
}
