
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { ContentModel, ContentType } from '../../../../../shared/Models/content-model';

export interface ContentFormDialogResult {
  content: ContentModel;
  poster: File | null;
}

@Component({
  selector: 'app-content-form-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatCheckboxModule,
    MatButtonModule
  ],
  templateUrl: './content-form-dialog.html'
})

export class ContentFormDialogComponent {

  readonly ContentType = ContentType;

  private readonly fb = inject(FormBuilder).nonNullable;

  private readonly dialogRef = inject<MatDialogRef<ContentFormDialogComponent, ContentFormDialogResult>>(MatDialogRef);
  
  // Selected poster
  selectedPoster: File | null = null;
  posterPreview: string | null = null;
  posterError = '';

  // Content form
  contentForm = this.fb.group({
    Title: ['', Validators.required],
    Description: ['', Validators.required],

    Year: [new Date().getFullYear(),
      [Validators.required, Validators.min(1888)]
    ],

    ContentType: [ContentType.movies],
    Status: [true],
    IsMembersOnly: [false],
    YoutubeLink: [''],
    ExistingGenreIdsText: [''],
    NewGenresText: ['']
  });

  onPosterSelected(event: Event): void {

    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    // Validate image type
    if (!file.type.startsWith('image/')) {
      this.posterError = 'Please select a valid image file.';
      this.selectedPoster = null;
      this.posterPreview = null;
      input.value = '';
      return;
    }

    this.posterError = '';
    this.selectedPoster = file;

    // Generate image preview
    const reader = new FileReader();

    reader.onload = () => {
      if (typeof reader.result === 'string') {
        this.posterPreview = reader.result;
      }
    };

    reader.onerror = () => {
      this.posterError = 'Unable to preview this image.';
      this.selectedPoster = null;
      this.posterPreview = null;
    };

    reader.readAsDataURL(file);

    // Allow selecting the same file again
    input.value = '';
  }

  // Remove selected poster
  removePoster(): void {
    this.selectedPoster = null;
    this.posterPreview = null;
    this.posterError = '';
  }

  // Close dialog
  closeDialog(): void {
    this.dialogRef.close();
  }

  // Submit content form
  submitContent(): void {
  
    if (this.contentForm.invalid) {
      this.contentForm.markAllAsTouched();
      return;
    }
  
    if (this.posterError) {
      return;
    }
  
    const formValue = this.contentForm.getRawValue();
  
    const request: ContentModel = {
      Title: formValue.Title.trim(),
      Description: formValue.Description.trim(),
      Year: formValue.Year,
      ContentType: formValue.ContentType,
      Status: formValue.Status,
      IsMembersOnly: formValue.IsMembersOnly,
  
      YoutubeLink: formValue.YoutubeLink.trim() || null,
  
      ExistingGenreIds: formValue.ExistingGenreIdsText
        .split(',')
        .map(id => Number(id.trim()))
        .filter(id => Number.isInteger(id) && id > 0),
  
      NewGenres: formValue.NewGenresText
        .split(',')
        .map(genre => genre.trim())
        .filter(genre => genre.length > 0)
    };
  
    this.dialogRef.close({
      content: request,
      poster: this.selectedPoster
    });
  }
}
