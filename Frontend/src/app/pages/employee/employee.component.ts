import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Store } from '@ngrx/store';
import { Actions, ofType } from '@ngrx/effects';
import * as LeaveActions from '../../store/leave/leave.actions';
import * as AuthActions from '../../store/auth/auth.actions';
import { selectBalance, selectMyRequests, selectLeaveTypes, selectFormError, selectLogs } from '../../store/leave/leave.selectors';
import { selectCurrentUser } from '../../store/auth/auth.selectors';

@Component({
  selector: 'app-employee',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './employee.component.html',
  styleUrl: '../shared.css'
})
export class EmployeeComponent implements OnInit {
  private store = inject(Store);
  private actions$ = inject(Actions);
  private router = inject(Router);

  user$ = this.store.select(selectCurrentUser);
  balance$ = this.store.select(selectBalance);
  requests$ = this.store.select(selectMyRequests);
  leaveTypes$ = this.store.select(selectLeaveTypes);
  formError$ = this.store.select(selectFormError);
  logs$ = this.store.select(selectLogs);

  showModal = signal(false);
  showHistory = signal(false);
  toasts = signal<{msg: string, type: string, id: number}[]>([]);

  form = { leaveTypeId: null as number | null, fromDate: '', toDate: '', reason: '' };
  todayStr = new Date().toISOString().split('T')[0];

  constructor() {
    this.actions$.pipe(ofType(LeaveActions.createRequestSuccess)).subscribe(() => {
      this.showModal.set(false);
      this.toast('Request submitted', 'success');
    });
  }

  ngOnInit() {
    this.store.dispatch(LeaveActions.loadBalance());
    this.store.dispatch(LeaveActions.loadMyRequests());
    this.store.dispatch(LeaveActions.loadLeaveTypes());
  }

  ringOffset(used: number, limit: number): number {
    const circ = 2 * Math.PI * 24;
    return circ - (used / limit) * circ;
  }

  openModal() {
    this.form = { leaveTypeId: null, fromDate: '', toDate: '', reason: '' };
    this.showModal.set(true);
  }
  closeModal() { this.showModal.set(false); }

  submitRequest() {
    this.store.dispatch(LeaveActions.createRequest({
      payload: {
        leaveTypeId: Number(this.form.leaveTypeId),
        fromDate: this.form.fromDate,
        toDate: this.form.toDate,
        reason: this.form.reason
      }
    }));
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