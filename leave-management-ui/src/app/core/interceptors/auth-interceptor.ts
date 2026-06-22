import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';

import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn =
(req, next) => {

  const authService = inject(AuthService);
  const router = inject(Router);

  const token = authService.getToken();
  const isAuthRequest =
    req.url.includes('/Auth/login')
    || req.url.includes('/Auth/refresh');

  const authReq = token && !isAuthRequest
    ? req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`
        }
      })
    : req;

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status !== 401
          || isAuthRequest
          || !authService.getRefreshToken()) {
        return throwError(() => error);
      }

      return authService.refreshSession().pipe(
        switchMap(response => {
          const retry = req.clone({
            setHeaders: {
              Authorization: `Bearer ${response.token}`
            }
          });

          return next(retry);
        }),
        catchError(refreshError => {
          authService.logout();
          router.navigate(['/login']);

          return throwError(() => refreshError);
        })
      );
    })
  );
};
