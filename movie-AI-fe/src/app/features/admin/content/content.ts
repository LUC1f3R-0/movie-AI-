import { Component, inject } from '@angular/core';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';

import { ContentService } from '../services/content-service';

import {
  ContentFormDialogComponent,
  ContentFormDialogResult
} from './dialogs/content-form-dialog/content-form-dialog';

@Component({
  selector: 'app-content',
  standalone: true,
  imports: [MatDialogModule],
  templateUrl: './content.html',
  styleUrl: './content.css',
})
export class Content {

  private readonly dialog = inject(MatDialog);
  private readonly contentService = inject(ContentService);

  openContentDialog(): void {

    const dialogRef = this.dialog.open<ContentFormDialogComponent, undefined, ContentFormDialogResult>(ContentFormDialogComponent, {
      width: '750px',
      maxWidth: '95vw',
      maxHeight: '90vh',
      autoFocus: false
    });

    dialogRef.afterClosed().subscribe(result => {

      if (!result) {
        return;
      }

      // Send content and poster to backend
      this.contentService.createContent(result.content, result.poster).subscribe({
        
        next: (response) => {
          console.log('Content created successfully:', response);
        },

        error: (error) => {
          console.error('Content creation failed:', error);
        }
        
      });
    });
  }
}