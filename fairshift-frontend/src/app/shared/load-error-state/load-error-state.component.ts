import { Component, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';

import { EmptyStateComponent } from '../empty-state/empty-state.component';

@Component({
  selector: 'app-load-error-state',
  imports: [MatButtonModule, EmptyStateComponent],
  templateUrl: './load-error-state.component.html'
})
export class LoadErrorStateComponent {
  readonly message = input.required<string>();
  readonly retry = output<void>();
}
