import { Component, computed, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

import { AuthSessionStore } from '../../../core/auth/auth-session.store';
import { GET_INVOLVED_LINKS, NAV_LINKS_BY_ROLE, ROUTE_PATHS } from '../../../core/constants/app.constants';
import { AuthService } from '../../../services/auth.service';
import { NotificationBellComponent } from '../notification-bell/notification-bell.component';

@Component({
  selector: 'app-shell',
  imports: [
    RouterLink,
    RouterLinkActive,
    RouterOutlet,
    MatButtonModule,
    MatIconModule,
    MatListModule,
    MatSidenavModule,
    MatToolbarModule,
    NotificationBellComponent
  ],
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.scss'
})
export class AppShellComponent {
  private readonly sessionStore = inject(AuthSessionStore);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly userName = computed(() => this.sessionStore.session()?.name ?? '');
  readonly navLinks = computed(() => {
    const roles = this.sessionStore.roles();
    const roleLinks = roles.flatMap(role => NAV_LINKS_BY_ROLE[role]);
    return roles.includes('admin') ? roleLinks : [...roleLinks, ...GET_INVOLVED_LINKS];
  });

  logout(): void {
    this.authService.logout();
    this.router.navigateByUrl(ROUTE_PATHS.login);
  }
}
