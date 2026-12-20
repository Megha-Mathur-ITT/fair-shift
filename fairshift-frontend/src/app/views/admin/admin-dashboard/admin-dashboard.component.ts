import { Component } from '@angular/core';

import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';

@Component({
  selector: 'app-admin-dashboard',
  imports: [EmptyStateComponent, PageHeaderComponent],
  templateUrl: './admin-dashboard.component.html'
})
export class AdminDashboardComponent {}
