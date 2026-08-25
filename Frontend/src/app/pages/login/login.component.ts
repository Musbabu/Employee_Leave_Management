import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Actions, ofType } from '@ngrx/effects';
import * as AuthActions from '../../store/auth/auth.actions';
import { selectAuthLoading, selectAuthError } from '../../store/auth/auth.selectors';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  private store = inject(Store);
  private actions$ = inject(Actions);
  private router = inject(Router);

  email = ''; password = '';
  loading$ = this.store.select(selectAuthLoading);
  error$ = this.store.select(selectAuthError);

  constructor() {
    // Navigate once login succeeds (effect only updates state, component owns navigation)
    this.actions$.pipe(ofType(AuthActions.loginSuccess)).subscribe(({ user }) => {
      this.router.navigate([user.role === 'Manager' ? '/manager' : '/employee']);
    });
  }

  fillDemo(email: string) { this.email = email; this.password = 'password123'; }

  submit() {
    this.store.dispatch(AuthActions.login({ email: this.email, password: this.password }));
  }
}