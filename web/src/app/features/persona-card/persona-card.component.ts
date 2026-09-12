import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Persona } from '../../core/models/audience.models';

@Component({
  selector: 'app-persona-card',
  standalone: true,
  templateUrl: './persona-card.component.html',
  styleUrl: './persona-card.component.scss'
})
export class PersonaCardComponent {
  @Input() persona: Persona | null = null;
  @Input() loading = false;
  @Output() generate = new EventEmitter<void>();
}
