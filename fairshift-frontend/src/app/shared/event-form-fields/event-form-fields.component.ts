import { Component, input } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';

import { MATCHING_STRATEGIES, MATCHING_STRATEGY_LABELS } from '../../core/constants/event-labels';
import { EventForm } from './event-form';

@Component({
  selector: 'app-event-form-fields',
  imports: [ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './event-form-fields.component.html',
  styles: ':host { display: contents; }'
})
export class EventFormFieldsComponent {
  readonly form = input.required<EventForm>();
  readonly showsStrategy = input(true);

  readonly strategies = MATCHING_STRATEGIES;
  readonly strategyLabels = MATCHING_STRATEGY_LABELS;
}
