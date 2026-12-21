import { DatePipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';

import { EVENT_STATUS_LABELS } from '../../../core/constants/event-labels';
import { EventDetails } from '../../../core/models/event.models';

@Component({
  selector: 'app-joinable-events-card',
  imports: [DatePipe, MatButtonModule, MatCardModule, MatTableModule],
  templateUrl: './joinable-events-card.component.html'
})
export class JoinableEventsCardComponent {
  readonly events = input.required<EventDetails[]>();
  readonly requestedEventIds = input.required<ReadonlySet<number>>();
  readonly askToJoin = output<EventDetails>();

  readonly columns = ['title', 'venue', 'dates', 'status', 'actions'];

  statusLabel(event: EventDetails): string {
    return EVENT_STATUS_LABELS[event.status];
  }
}
