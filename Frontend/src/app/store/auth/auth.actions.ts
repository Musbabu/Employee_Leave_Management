import { createAction, props } from '@ngrx/store';
import { CurrentUser } from '../../core/auth.service';

export const login = createAction('[Auth] Login', props<{ email: string; password: string }>());
export const loginSuccess = createAction('[Auth] Login Success', props<{ token: string; user: CurrentUser }>());
export const loginFailure = createAction('[Auth] Login Failure', props<{ error: string }>());
export const logout = createAction('[Auth] Logout');
export const restoreSession = createAction('[Auth] Restore Session', props<{ token: string; user: CurrentUser }>());
