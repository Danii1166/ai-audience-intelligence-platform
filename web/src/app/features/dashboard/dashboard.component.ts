import { DecimalPipe } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import {
  AudienceSummary,
  ChatTurn,
  Lead,
  Persona
} from '../../core/models/audience.models';
import { AudienceApiService } from '../../core/services/audience-api.service';
import { ChatPanelComponent } from '../chat-panel/chat-panel.component';
import { LeadTableComponent } from '../lead-table/lead-table.component';
import { PersonaCardComponent } from '../persona-card/persona-card.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [DecimalPipe, LeadTableComponent, PersonaCardComponent, ChatPanelComponent],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private readonly api = inject(AudienceApiService);

  audiences: AudienceSummary[] = [];
  selected: AudienceSummary | null = null;
  leads: Lead[] = [];
  persona: Persona | null = null;
  turns: ChatTurn[] = [];
  chatOpen = false;
  loading = true;
  scoring = false;
  personaLoading = false;
  chatBusy = false;
  error: string | null = null;

  ngOnInit(): void {
    this.api.listAudiences().subscribe({
      next: (audiences) => {
        this.audiences = audiences;
        this.loading = false;
        if (audiences.length > 0) {
          this.selectAudience(audiences[0]);
        }
      },
      error: () => {
        this.loading = false;
        this.error = 'Unable to reach the API at http://localhost:5091. Start AudienceIntel.Api first.';
      }
    });
  }

  selectAudience(audience: AudienceSummary): void {
    this.selected = audience;
    this.error = null;
    this.leads = [];
    this.persona = null;
    this.turns = [];

    forkJoin({
      leads: this.api.getLeads(audience.id),
      persona: this.api.getPersona(audience.id).pipe(catchError(() => of(null))),
      chat: this.api.getChatHistory(audience.id).pipe(catchError(() => of([] as ChatTurn[])))
    }).subscribe({
      next: ({ leads, persona, chat }) => {
        this.leads = leads;
        this.persona = persona;
        this.turns = chat;
      },
      error: () => {
        this.error = 'Failed to load audience details.';
      }
    });
  }

  rescore(): void {
    if (!this.selected || this.scoring) {
      return;
    }
    this.scoring = true;
    this.api.scoreLeads(this.selected.id).subscribe({
      next: (result) => {
        this.leads = result.leads;
        this.scoring = false;
      },
      error: () => {
        this.scoring = false;
        this.error = 'Scoring failed.';
      }
    });
  }

  generatePersona(): void {
    if (!this.selected || this.personaLoading) {
      return;
    }
    this.personaLoading = true;
    this.api.generatePersona(this.selected.id).subscribe({
      next: (persona) => {
        this.persona = persona;
        this.personaLoading = false;
      },
      error: () => {
        this.personaLoading = false;
        this.error = 'Persona generation failed.';
      }
    });
  }

  openChat(): void {
    this.chatOpen = true;
  }

  closeChat(): void {
    this.chatOpen = false;
  }

  ask(question: string): void {
    if (!this.selected || this.chatBusy) {
      return;
    }
    this.chatBusy = true;
    const optimistic: ChatTurn = {
      id: crypto.randomUUID(),
      audienceId: this.selected.id,
      role: 'User',
      content: question,
      refused: false,
      createdAt: new Date().toISOString()
    };
    this.turns = [...this.turns, optimistic];

    this.api.ask(this.selected.id, question).subscribe({
      next: (reply) => {
        this.turns = [...this.turns, reply];
        this.chatBusy = false;
      },
      error: () => {
        this.chatBusy = false;
        this.error = 'Chat request failed.';
      }
    });
  }

  get hotCount(): number {
    return this.leads.filter((l) => (l.score?.tier ?? '').toLowerCase() === 'hot').length;
  }

  get avgComposite(): number {
    if (this.leads.length === 0) {
      return 0;
    }
    const sum = this.leads.reduce((acc, l) => acc + (l.score?.composite ?? 0), 0);
    return sum / this.leads.length;
  }
}
