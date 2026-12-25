import { Component } from '@angular/core';

import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { MySkillsCardComponent } from '../../welcome/my-skills-card/my-skills-card.component';
import { AvailabilityCardComponent } from './availability-card/availability-card.component';
import { ProfileDetailsCardComponent } from './profile-details-card/profile-details-card.component';

@Component({
  selector: 'app-volunteer-profile',
  imports: [PageHeaderComponent, ProfileDetailsCardComponent, MySkillsCardComponent, AvailabilityCardComponent],
  templateUrl: './volunteer-profile.component.html',
  styleUrl: './volunteer-profile.component.scss'
})
export class VolunteerProfileComponent {}
