import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { LoginDetails, RegisterDetails } from '../Models/auth-model';
import { Observable } from 'rxjs';
import { APIResponse } from '../Models/response-model';
import { User } from '../Models/user-model';
import { environment } from '../../environments/environment.development';

@Service()
export class AuthService {

  private http = inject(HttpClient)

  login(request: LoginDetails): Observable<APIResponse<User>> {
    return this.http.post<APIResponse<User>>(`${environment.baseUrl}/auth/login`, request);
  }

  register(request: RegisterDetails): Observable<APIResponse<User>> {
    return this.http.post<APIResponse<User>>(`${environment.baseUrl}/auth/register`, request);
  }
} 