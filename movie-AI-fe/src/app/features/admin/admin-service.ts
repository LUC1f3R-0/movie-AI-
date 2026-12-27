import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observer } from 'rxjs';

@Service()
export class AdminService {
  private readonly http = inject(HttpClient);

  getAllContent(){
    return this.http.get(`${environment.baseUrl}/contents`, {})
  }

  createContent() {
    return this.http.post(`${environment.baseUrl}/contents`, {});
  }
}
