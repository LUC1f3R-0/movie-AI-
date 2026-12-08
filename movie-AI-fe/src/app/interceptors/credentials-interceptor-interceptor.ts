import { HttpInterceptorFn } from '@angular/common/http';
import { environment } from '../../environments/environment.development';

export const credentialsInterceptorInterceptor: HttpInterceptorFn = (req, next) => {

  if (!req.url.startsWith(environment.baseUrl + '/')) {
    return next(req);
  }

  const modifiedRequest = req.clone({
    withCredentials: true
  });
  
  return next(modifiedRequest);
};
