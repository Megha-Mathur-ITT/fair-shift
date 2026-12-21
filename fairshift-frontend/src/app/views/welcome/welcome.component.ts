import { Component, computed, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink } from '@angular/router';

import { AuthSessionStore } from '../../core/auth/auth-session.store';
import { ROUTE_PATHS } from '../../core/constants/app.constants';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';

@Component({
  selector: 'app-welcome',
  imports: [MatButtonModule, MatCardModule, MatIconModule, RouterLink, PageHeaderComponent],
  templateUrl: './welcome.component.html',
  styleUrl: './welcome.component.scss'
})
export class WelcomeComponent {
  private readonly sessionStore = inject(AuthSessionStore);

  readonly userName = computed(() => this.sessionStore.session()?.name ?? '');
  readonly paths = ROUTE_PATHS;
}
