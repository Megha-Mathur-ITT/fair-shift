import { Component, computed, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { RouterLink, RouterOutlet } from '@angular/router';

import { AuthSessionStore } from '../../../core/auth/auth-session.store';
import { ToastService } from '../../../core/feedback/toast.service';
import { AuthService } from '../../../services/auth.service';

/** Refreshes the session once so roles granted by an approved request show up without logging out. */
@Component({
  selector: 'app-get-involved-layout',
  imports: [MatButtonModule, MatCardModule, RouterLink, RouterOutlet],
  templateUrl: './get-involved-layout.component.html',
  styles: `
    :host { display: flex; flex-direction: column; gap: 16px; }
    .role-banner mat-card-content { display: flex; align-items: center; justify-content: space-between; gap: 12px; }
  `
})
export class GetInvolvedLayoutComponent {
  private readonly sessionStore = inject(AuthSessionStore);
  private readonly toast = inject(ToastService);

  readonly dashboardPath = computed(() =>
    this.sessionStore.roles().length > 0 ? this.sessionStore.homePath() : null
  );

  constructor() {
    inject(AuthService).refreshSession().subscribe({ error: error => this.toast.error(error) });
  }
}
