import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

export interface CurrentUser { id: number; name: string; role: string; }

@Injectable({ providedIn: 'root' })
export class AuthService {
  user = signal<CurrentUser | null>(null);

  constructor(private http: HttpClient) {
    const raw = localStorage.getItem('meridian_user');
    if (raw) this.user.set(JSON.parse(raw));
  }

  get token(): string | null { return localStorage.getItem('meridian_token'); }

  login(email: string, password: string): Observable<any> {
    return this.http.post<any>('/api/auth/login', { email, password }).pipe(
      tap(res => {
        localStorage.setItem('nbop_elt_token', res.token);
        localStorage.setItem('nbop_elt_user', JSON.stringify(res.user));
        this.user.set(res.user);
      })
    );
  }

  logout() {
    localStorage.removeItem('nbop_elt_token');
    localStorage.removeItem('nbop_elt_user');
    this.user.set(null);
  }

  get isLoggedIn(): boolean { return !!this.token; }
}
