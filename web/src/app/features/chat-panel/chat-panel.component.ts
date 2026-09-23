import { NgClass } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ChatTurn } from '../../core/models/audience.models';

@Component({
  selector: 'app-chat-panel',
  standalone: true,
  imports: [FormsModule, NgClass],
  templateUrl: './chat-panel.component.html',
  styleUrl: './chat-panel.component.scss'
})
export class ChatPanelComponent {
  @Input() open = false;
  @Input() turns: ChatTurn[] = [];
  @Input() busy = false;
  @Output() closePanel = new EventEmitter<void>();
  @Output() ask = new EventEmitter<string>();

  draft = '';

  submit(): void {
    const question = this.draft.trim();
    if (!question || this.busy) {
      return;
    }
    this.ask.emit(question);
    this.draft = '';
  }
}
