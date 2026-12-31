import { Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';

import { apiErrorMessage, apiErrorReasons } from '../../core/http/api-error-message';

export interface RuleRejection {
  heading: string;
  reasons: string[];
}

/** Null when the error is not an assignment-rule rejection; show it as a toast instead. */
export function ruleRejectionFrom(error: unknown): RuleRejection | null {
  const reasons = apiErrorReasons(error);
  return reasons.length > 0 ? { heading: apiErrorMessage(error), reasons } : null;
}

@Component({
  selector: 'app-rule-reasons-card',
  imports: [MatButtonModule, MatCardModule, MatIconModule, MatTooltipModule],
  templateUrl: './rule-reasons-card.component.html',
  styleUrl: './rule-reasons-card.component.scss'
})
export class RuleReasonsCardComponent {
  readonly rejection = input.required<RuleRejection>();
  readonly dismissed = output<void>();
}
