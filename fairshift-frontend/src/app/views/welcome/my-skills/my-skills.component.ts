import { Component } from '@angular/core';

import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { MySkillsCardComponent } from '../my-skills-card/my-skills-card.component';

@Component({
  selector: 'app-my-skills',
  imports: [PageHeaderComponent, MySkillsCardComponent],
  template: `
    <app-page-header title="My skills" subtitle="Shared with reviewers when you send a request." />
    <app-my-skills-card />
  `
})
export class MySkillsComponent {}
