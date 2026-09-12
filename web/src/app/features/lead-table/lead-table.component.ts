import { DecimalPipe, NgClass } from '@angular/common';
import { Component, Input } from '@angular/core';
import { Lead } from '../../core/models/audience.models';

@Component({
  selector: 'app-lead-table',
  standalone: true,
  imports: [DecimalPipe, NgClass],
  templateUrl: './lead-table.component.html',
  styleUrl: './lead-table.component.scss'
})
export class LeadTableComponent {
  @Input({ required: true }) leads: Lead[] = [];
}
