import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { catchError, map, of, switchMap, tap } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import * as AuthActions from './auth.actions';

@Injectable()
export class AuthEffects {
  private actions$ = inject(Actions);
  private http = inject(HttpClient);

  login$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AuthActions.login),
      switchMap(({ email, password }) =>
        this.http.post<any>('/api/auth/login', { email, password }).pipe(
          map((res) => AuthActions.loginSuccess({ token: res.token, user: res.user })),
          catchError((err) => of(AuthActions.loginFailure({ error: err.error?.error || 'Login failed' })))
        )
      )
    )
  );

  persistSession$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AuthActions.loginSuccess),
      tap(({ token, user }) => {
        localStorage.setItem('nbop_elt_token', token);
        localStorage.setItem('nbop_elt_user', JSON.stringify(user));
      })
    ),
    { dispatch: false }
  );

  clearSession$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AuthActions.logout),
      tap(() => {
        localStorage.removeItem('nbop_elt_token');
        localStorage.removeItem('nbop_elt_user');
      })
    ),
    { dispatch: false }
  );
}