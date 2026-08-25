import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Actions, ofType } from '@ngrx/effects';
import * as LeaveActions from '../../store/leave/leave.actions';
import * as AuthActions from '../../store/auth/auth.actions';
import { selectStats, selectAllRequests, selectFilter, selectLogs } from '../../store/leave/leave.selectors';
import { selectCurrentUser } from '../../store/auth/auth.selectors';

@Component({
  selector: 'app-manager',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './manager.component.html',
  styleUrl: '../shared.css'
})
export class ManagerComponent implements OnInit {
  private store = inject(Store);
  private actions$ = inject(Actions);
  private router = inject(Router);

  user$ = this.store.select(selectCurrentUser);
  stats$ = this.store.select(selectStats);
  requests$ = this.store.select(selectAllRequests);
  filter$ = this.store.select(selectFilter);
  logs$ = this.store.select(selectLogs);

  activeRequest = signal<any>(null);
  remarks = '';
  showDecision = signal(false);
  showHistory = signal(false);
  toasts = signal<{msg: string, type: string, id: number}[]>([]);

  constructor() {
    this.actions$.pipe(ofType(LeaveActions.decideSuccess)).subscribe(({ request }) => {
      this.showDecision.set(false);
      this.toast(`Request ${request.status.toLowerCase()}`, request.status === 'Approved' ? 'success' : 'error');
    });
    this.actions$.pipe(ofType(LeaveActions.decideFailure)).subscribe(({ error }) => {
      this.toast(error, 'error');
    });
  }

  ngOnInit() {
    this.store.dispatch(LeaveActions.loadStats());
    this.store.dispatch(LeaveActions.loadAllRequests({ status: undefined }));
  }

  setFilter(f: string) {
    this.store.dispatch(LeaveActions.setFilter({ status: f }));
    this.store.dispatch(LeaveActions.loadAllRequests({ status: f || undefined }));
  }

  openDecision(r: any) { this.activeRequest.set(r); this.remarks = ''; this.showDecision.set(true); }
  closeDecision() { this.showDecision.set(false); }

  decide(decision: string) {
    const r = this.activeRequest();
    this.store.dispatch(LeaveActions.decide({ id: r.id, decision, remarks: this.remarks }));
  }

  openHistory(id: number) {
    this.store.dispatch(LeaveActions.loadLogs({ requestId: id }));
    this.showHistory.set(true);
  }
  closeHistory() { this.showHistory.set(false); }

  toast(msg: string, type: string) {
    const id = Date.now();
    this.toasts.update(t => [...t, { msg, type, id }]);
    setTimeout(() => this.toasts.update(t => t.filter(x => x.id !== id)), 3000);
  }

  logout() { this.store.dispatch(AuthActions.logout()); this.router.navigate(['/login']); }
  initials(name: string) { return name.split(' ').map((p: string) => p[0]).join('').slice(0,2).toUpperCase(); }
}