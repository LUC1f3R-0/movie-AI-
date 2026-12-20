import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { LoginDetails, RegisterDetails } from '../../shared/Models/auth-model';
import { catchError, Observable, tap, throwError } from 'rxjs';
import { APIResponse } from '../../shared/Models/response-model';
import { User } from '../../shared/Models/user-model';
import { environment } from '../../../environments/environment';

@Service()
export class AuthService {

  private http = inject(HttpClient)

  readonly currentUser = signal<User | null>(null);


  clearCurrentUser(): void {
    this.currentUser.set(null);
  }
  
  me(): Observable<User> {
    return this.http.get<User>(`${environment.baseUrl}/auth/me`).pipe(
  
        tap(user => {
          this.currentUser.set(user);
        }),
  
        catchError((error: HttpErrorResponse) => {
  
          if (error.status === 401) {
            this.currentUser.set(null);
          }
  
          return throwError(() => error);
        })
      );
    }

  
  refresh(): Observable<APIResponse<User>> {
    return this.http.post<APIResponse<User>>(`${environment.baseUrl}/auth/refresh`, {}).pipe(
      tap(response => {
        if (response.success && response.data) {
          this.currentUser.set(response.data);
        }
      })
    );
  }
  
  login(request: LoginDetails): Observable<APIResponse<User>> {
    return this.http.post<APIResponse<User>>(`${environment.baseUrl}/auth/login`, request);
  }

  register(request: RegisterDetails): Observable<APIResponse<User>> {
    return this.http.post<APIResponse<User>>(`${environment.baseUrl}/auth/register`, request);
  }
}