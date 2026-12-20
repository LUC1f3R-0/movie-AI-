import { inject } from '@angular/core';
import { AuthService } from '../services/auth-service';
import { catchError, firstValueFrom, of } from 'rxjs';

export function initializeAuth(): Promise<unknown> {
  console.log("running");
  const authService = inject(AuthService);

  return firstValueFrom(
    authService.me().pipe(
      catchError(() => of(null))
    )
  );
}