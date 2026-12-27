import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { ContentModel } from '../../../shared/Models/content-model';
import { Observable } from 'rxjs';

@Service()
export class ContentService {

  private readonly http = inject(HttpClient);

  createContent(content: ContentModel, poster: File | null): Observable<unknown> {
    const formData = new FormData();
    // Content JSON
    formData.append('Content', JSON.stringify(content));
    // Actual image file
    if (poster) {
      formData.append('Poster', poster, poster.name);
    }
    
    return this.http.post(`${environment.baseUrl}/contents`, formData);
  }
}