import { Component, inject } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Observable } from 'rxjs';

const NOTE_MAX_LENGTH = 500;

export interface NoteDialogData {
  title: string;
  message: string;
  noteLabel: string;
  confirmLabel: string;
}

/** Closes with the typed note ('' when left empty), or undefined when cancelled. */
@Component({
  selector: 'app-note-dialog',
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule],
  template: `
    <h2 mat-dialog-title>{{ data.title }}</h2>
    <mat-dialog-content>
      <p class="dialog-note">{{ data.message }}</p>
      <mat-form-field appearance="outline" class="note-field">
        <mat-label>{{ data.noteLabel }}</mat-label>
        <textarea matInput rows="3" [formControl]="note"></textarea>
        <mat-hint align="end">{{ note.value.length }} / ${NOTE_MAX_LENGTH}</mat-hint>
        <mat-error>Keep it under ${NOTE_MAX_LENGTH} characters.</mat-error>
      </mat-form-field>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button type="button" mat-dialog-close>Cancel</button>
      <button mat-flat-button type="button" [disabled]="note.invalid" [mat-dialog-close]="note.value.trim()">
        {{ data.confirmLabel }}
      </button>
    </mat-dialog-actions>
  `,
  styles: '.note-field { width: 100%; min-width: 320px; }'
})
export class NoteDialogComponent {
  readonly data = inject<NoteDialogData>(MAT_DIALOG_DATA);
  readonly note = new FormControl('', { nonNullable: true, validators: Validators.maxLength(NOTE_MAX_LENGTH) });
}

export function openNoteDialog(dialog: MatDialog, data: NoteDialogData): Observable<string | undefined> {
  return dialog.open<NoteDialogComponent, NoteDialogData, string>(NoteDialogComponent, { data }).afterClosed();
}
