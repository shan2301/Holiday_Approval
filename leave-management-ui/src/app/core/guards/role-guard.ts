import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService }
from '../services/auth.service';

function createRoleGuard(
  allowedRoles: string[]
): CanActivateFn {

  return () => {
    const auth = inject(AuthService);
    const router = inject(Router);
    const role = auth.getRole();

    if (allowedRoles.includes(role))
      return true;

    router.navigate(['/dashboard']);
    return false;
  };
}

export const hrGuard = createRoleGuard(['HRAdmin']);

export const managerGuard = createRoleGuard([
  'Manager',
  'HRAdmin'
]);

export const employeeGuard = createRoleGuard([
  'Employee',
  'Manager',
  'HRAdmin'
]);
