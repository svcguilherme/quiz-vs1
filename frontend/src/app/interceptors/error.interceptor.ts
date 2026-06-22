import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const message =
        error.error?.title ?? 'Ocorreu um erro inesperado.';
      console.error(`[HTTP Error] ${error.status}: ${message}`);
      return throwError(() => error);
    })
  );
};
