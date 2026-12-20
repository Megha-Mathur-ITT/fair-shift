import { Component, computed, inject } from '@angular/core';

import { AuthSessionStore } from '../../core/auth/auth-session.store';
import { EmptyStateComponent } from '../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';

@Component({
  selector: 'app-welcome',
  imports: [EmptyStateComponent, PageHeaderComponent],
  templateUrl: './welcome.component.html'
})
export class WelcomeComponent {
  private readonly sessionStore = inject(AuthSessionStore);

  readonly userName = computed(() => this.sessionStore.session()?.name ?? '');
}
