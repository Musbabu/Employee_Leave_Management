import { createReducer, on } from '@ngrx/store';
import * as AuthActions from './auth.actions';
import { CurrentUser } from '../../core/auth.service';

export interface AuthState {
  user: CurrentUser | null;
  token: string | null;
  loading: boolean;
  error: string | null;
}

export const initialState: AuthState = { user: null, token: null, loading: false, error: null };

export const authReducer = createReducer(
  initialState,
  on(AuthActions.login, (state) => ({ ...state, loading: true, error: null })),
  on(AuthActions.loginSuccess, (state, { token, user }) => ({ ...state, loading: false, token, user, error: null })),
  on(AuthActions.loginFailure, (state, { error }) => ({ ...state, loading: false, error })),
  on(AuthActions.restoreSession, (state, { token, user }) => ({ ...state, token, user })),
  on(AuthActions.logout, () => initialState)
);
