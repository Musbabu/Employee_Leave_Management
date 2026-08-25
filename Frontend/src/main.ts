import { bootstrapApplication } from '@angular/platform-browser';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideStore } from '@ngrx/store';
import { provideEffects } from '@ngrx/effects';
import { provideStoreDevtools } from '@ngrx/store-devtools';
import { AppComponent } from './app/app.component';
import { routes } from './app/app.routes';
import { authInterceptor } from './app/core/auth.interceptor';
import { authReducer } from './app/store/auth/auth.reducer';
import { leaveReducer } from './app/store/leave/leave.reducer';
import { AuthEffects } from './app/store/auth/auth.effects';
import { LeaveEffects } from './app/store/leave/leave.effects';

bootstrapApplication(AppComponent, {
  providers: [
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor])),
    provideAnimations(),
    provideStore({ auth: authReducer, leave: leaveReducer }),
    provideEffects([AuthEffects, LeaveEffects]),
    provideStoreDevtools({ maxAge: 25, logOnly: false })
  ]
});
