import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

export const apiInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);

  const modifiedReq = req.clone({
    withCredentials: true
  });

  if (req.url.includes('refresh-token') || req.url.includes('validate-token')) {
    return next(req);
  }

  return next(modifiedReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if(error.status === 401){
        router.navigate(['/login']);
      }
      return throwError(() => error);
    })
  );
};
