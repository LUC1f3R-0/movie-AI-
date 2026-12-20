import { Router } from '@angular/router';
import { RolesType, User } from '../../shared/Models/user-model';


export function redirectByRole(router: Router, user: User) {

  switch (user.role) {

    case RolesType.Admin:
      return router.createUrlTree(['/admin/dashboard']);

    case RolesType.Member:
      return router.createUrlTree(['/member/dashboard']);

    default:
      return router.createUrlTree(['/']);
  }
} 