import { Component, computed, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipListboxChange, MatChipsModule } from '@angular/material/chips';
import { finalize, forkJoin } from 'rxjs';

import { ToastService } from '../../../core/feedback/toast.service';
import { Skill } from '../../../core/models/skill.models';
import { SkillService } from '../../../services/skill.service';

@Component({
  selector: 'app-my-skills-card',
  imports: [MatButtonModule, MatCardModule, MatChipsModule],
  templateUrl: './my-skills-card.component.html',
  styles: '.skills-content { padding-top: 16px; }'
})
export class MySkillsCardComponent {
  private readonly skillService = inject(SkillService);
  private readonly toast = inject(ToastService);

  private readonly activeSkills = signal<Skill[]>([]);
  private readonly heldSkills = signal<Skill[]>([]);
  private readonly savedSkillIds = signal<number[]>([]);
  readonly selectedSkillIds = signal<number[]>([]);
  readonly isSaving = signal(false);

  /** Retired skills the user already holds stay visible so saving does not drop them. */
  readonly skillOptions = computed(() => {
    const activeIds = new Set(this.activeSkills().map(skill => skill.skillId));
    const heldRetired = this.heldSkills().filter(skill => !activeIds.has(skill.skillId));
    return [...this.activeSkills(), ...heldRetired];
  });
  readonly hasChanges = computed(() => !sameIds(this.selectedSkillIds(), this.savedSkillIds()));

  constructor() {
    forkJoin({ active: this.skillService.listActiveSkills(), mine: this.skillService.listMySkills() }).subscribe({
      next: ({ active, mine }) => {
        this.activeSkills.set(active);
        this.showSaved(mine);
      },
      error: error => this.toast.error(error)
    });
  }

  select(change: MatChipListboxChange): void {
    this.selectedSkillIds.set(change.value as number[]);
  }

  save(): void {
    this.isSaving.set(true);
    this.skillService
      .replaceMySkills(this.selectedSkillIds())
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: skills => {
          this.showSaved(skills);
          this.toast.success('Your skills are saved.');
        },
        error: error => this.toast.error(error)
      });
  }

  private showSaved(skills: Skill[]): void {
    const skillIds = skills.map(skill => skill.skillId);
    this.heldSkills.set(skills);
    this.savedSkillIds.set(skillIds);
    this.selectedSkillIds.set(skillIds);
  }
}

function sameIds(left: number[], right: number[]): boolean {
  return left.length === right.length && left.every(id => right.includes(id));
}
