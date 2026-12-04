import { HttpInterceptorFn } from '@angular/common/http';
import { environment } from '../../environments/environment.development';

export const apiKeyInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.startsWith(`${environment.baseUrl}/`)) {
    return next(req);
  }

  const modifiedRequest = req.clone({
    setHeaders: {
      'X-API-Key': environment.xApiKey
    }
  });
  
  return next(modifiedRequest);
  
};
