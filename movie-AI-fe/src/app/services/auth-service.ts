import { HttpClient } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { LoginDetails, RegisterDetails } from '../Models/auth-model';
import { catchError, Observable, tap, throwError } from 'rxjs';
import { APIResponse } from '../Models/response-model';
import { User } from '../Models/user-model';
import { environment } from '../../environments/environment';

@Service()
export class AuthService {

  private http = inject(HttpClient)

  readonly currentUser = signal<User | null>(null);

  me(): Observable<User> {
    return this.http.get<User>(`${environment.baseUrl}/auth/me`).pipe(
      tap(user => {
        this.currentUser.set(user);
        console.log(this.currentUser);
      }),
      catchError(error => {
        this.currentUser.set(null);
        return throwError(() => error);
      })
    );
  }

  refresh(): Observable<unknown> {
    console.log("runs the refresh");
    return this.http.post(`${environment.baseUrl}/auth/refresh`, {});
  }

  
  login(request: LoginDetails): Observable<APIResponse<User>> {
    return this.http.post<APIResponse<User>>(`${environment.baseUrl}/auth/login`, request);
  }

  register(request: RegisterDetails): Observable<APIResponse<User>> {
    return this.http.post<APIResponse<User>>(`${environment.baseUrl}/auth/register`, request);
  }
} 