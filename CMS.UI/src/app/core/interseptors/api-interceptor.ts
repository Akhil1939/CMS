import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, finalize, throwError } from 'rxjs';
import { LoaderService } from '../../shared/services/loader-service';
import { ROUTE_CONSTANT } from '../../shared/constants';

export const apiInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const loader = inject(LoaderService);

  const modifiedReq = req.clone({
    withCredentials: true
  });

  if (req.url.includes('refresh-token') || req.url.includes('validate-token') || req.url.includes('menuList')) {
    return next(req);
  }

  loader.show();
  return next(modifiedReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if(error.status === 401){
        router.navigate([`/${ROUTE_CONSTANT.LOGIN}`]);
      }
      return throwError(() => error);
    }),
    finalize(() => loader.hide())
  );
};
