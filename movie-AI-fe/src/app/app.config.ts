import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { apiKeyInterceptor } from './interceptors/api-key-interceptor';
import { credentialsInterceptorInterceptor } from './interceptors/credentials-interceptor-interceptor';
import { authInterceptor } from './interceptors/auth-interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(
      withInterceptors(
        [apiKeyInterceptor, credentialsInterceptorInterceptor, authInterceptor]
      )
    ),
    provideRouter(routes)
  ]
};
