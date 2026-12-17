import { ApplicationConfig, inject, provideAppInitializer, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { apiKeyInterceptor } from './interceptors/api-key-interceptor';
import { credentialsInterceptorInterceptor } from './interceptors/credentials-interceptor-interceptor';
import { authInterceptor } from './interceptors/auth-interceptor';
import { AuthService } from './services/auth-service';
import { catchError, firstValueFrom, of } from 'rxjs';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(
      withInterceptors(
        [apiKeyInterceptor, credentialsInterceptorInterceptor, authInterceptor]
      )
    ),
    provideRouter(routes),
    provideAppInitializer(() => {
      const authService = inject(AuthService);
      
      return firstValueFrom(authService.me().pipe(
        catchError(() => of(null))
      ));
    })
  ]
};
