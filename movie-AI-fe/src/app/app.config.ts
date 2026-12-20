import { ApplicationConfig } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { apiKeyInterceptor } from './core/interceptors/api-key-interceptor';
import { credentialsInterceptorInterceptor } from './core/interceptors/credentials-interceptor-interceptor';
import { authInterceptor } from './core/interceptors/auth-interceptor';

import { provideAppInitializer } from '@angular/core';
import { initializeAuth } from './core/initializers/auth-initializer';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideHttpClient(
      withInterceptors(
        [apiKeyInterceptor, credentialsInterceptorInterceptor, authInterceptor]
      )
    ),
    provideAppInitializer(initializeAuth)
  ]
};