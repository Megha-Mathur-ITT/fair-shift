import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { filter, finalize } from 'rxjs';

import { ToastService } from '../../../core/feedback/toast.service';
import { apiErrorMessage } from '../../../core/http/api-error-message';
import { Skill } from '../../../core/models/skill.models';
import { SkillService } from '../../../services/skill.service';
import { EmptyStateComponent } from '../../../shared/empty-state/empty-state.component';
import { LoadErrorStateComponent } from '../../../shared/load-error-state/load-error-state.component';
import { PageHeaderComponent } from '../../../shared/page-header/page-header.component';
import { SkillDialogComponent, SkillDialogData } from './skill-dialog/skill-dialog.component';

@Component({
  selector: 'app-skills',
  imports: [
    MatButtonModule,
    MatCardModule,
    MatIconModule,
    MatProgressBarModule,
    MatSlideToggleModule,
    MatTableModule,
    MatTooltipModule,
    EmptyStateComponent,
    LoadErrorStateComponent,
    PageHeaderComponent
  ],
  templateUrl: './skills.component.html'
})
export class SkillsComponent {
  private readonly skillService = inject(SkillService);
  private readonly dialog = inject(MatDialog);
  private readonly toast = inject(ToastService);

  readonly displayedColumns = ['name', 'code', 'status', 'actions'];
  readonly skills = signal<Skill[]>([]);
  readonly showRetired = signal(false);
  readonly isLoading = signal(false);
  readonly loadError = signal<string | null>(null);

  constructor() {
    this.loadSkills();
  }

  changeShowRetired(showRetired: boolean): void {
    this.showRetired.set(showRetired);
    this.loadSkills();
  }

  addSkill(): void {
    this.openSkillDialog(null);
  }

  renameSkill(skill: Skill): void {
    this.openSkillDialog(skill);
  }

  toggleRetired(skill: Skill): void {
    this.skillService
      .updateSkill(skill.skillId, { name: skill.name, isActive: !skill.isActive })
      .subscribe({
        next: updated => {
          this.loadSkills();
          this.toast.success(updated.isActive ? `${updated.name} restored.` : `${updated.name} retired.`);
        },
        error: error => this.toast.error(error)
      });
  }

  private openSkillDialog(skillToEdit: Skill | null): void {
    this.dialog
      .open<SkillDialogComponent, SkillDialogData, Skill>(SkillDialogComponent, { data: { skillToEdit } })
      .afterClosed()
      .pipe(filter((skill): skill is Skill => !!skill))
      .subscribe(skill => {
        this.loadSkills();
        this.toast.success(`${skill.name} saved.`);
      });
  }

  loadSkills(): void {
    const skills$ = this.showRetired() ? this.skillService.listAllSkills() : this.skillService.listActiveSkills();
    this.isLoading.set(true);
    this.loadError.set(null);
    skills$.pipe(finalize(() => this.isLoading.set(false))).subscribe({
      next: skills => this.skills.set(skills),
      error: error => this.loadError.set(apiErrorMessage(error))
    });
  }
}
