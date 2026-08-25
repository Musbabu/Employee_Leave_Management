import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { HttpClient } from '@angular/common/http';
import { catchError, map, of, switchMap } from 'rxjs';
import * as LeaveActions from './leave.actions';

@Injectable()
export class LeaveEffects {
  private actions$ = inject(Actions);
  private http = inject(HttpClient);

  loadLeaveTypes$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LeaveActions.loadLeaveTypes),
      switchMap(() => this.http.get<any[]>('/api/leave-types').pipe(
        map((types) => LeaveActions.loadLeaveTypesSuccess({ types }))
      ))
    )
  );

  loadMyRequests$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LeaveActions.loadMyRequests),
      switchMap(() => this.http.get<any[]>('/api/leave-requests/mine').pipe(
        map((requests) => LeaveActions.loadMyRequestsSuccess({ requests }))
      ))
    )
  );

  loadBalance$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LeaveActions.loadBalance),
      switchMap(() => this.http.get<any[]>('/api/leave-requests/balance').pipe(
        map((balance) => LeaveActions.loadBalanceSuccess({ balance }))
      ))
    )
  );

  createRequest$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LeaveActions.createRequest),
      switchMap(({ payload }) => this.http.post<any>('/api/leave-requests', payload).pipe(
        map((request) => LeaveActions.createRequestSuccess({ request })),
        catchError((err) => of(LeaveActions.createRequestFailure({ error: err.error?.error || 'Something went wrong' })))
      ))
    )
  );

  refreshAfterCreate$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LeaveActions.createRequestSuccess),
      switchMap(() => of(LeaveActions.loadMyRequests(), LeaveActions.loadBalance()))
    )
  );

  loadAllRequests$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LeaveActions.loadAllRequests),
      switchMap(({ status }) => this.http.get<any[]>('/api/leave-requests' + (status ? `?status=${status}` : '')).pipe(
        map((requests) => LeaveActions.loadAllRequestsSuccess({ requests }))
      ))
    )
  );

  decide$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LeaveActions.decide),
      switchMap(({ id, decision, remarks }) =>
        this.http.patch<any>(`/api/leave-requests/${id}/decision`, { decision, remarks }).pipe(
          map((request) => LeaveActions.decideSuccess({ request })),
          catchError((err) => of(LeaveActions.decideFailure({ error: err.error?.error || 'Failed' })))
        )
      )
    )
  );

  refreshAfterDecide$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LeaveActions.decideSuccess),
      switchMap(() => of(LeaveActions.loadStats(), LeaveActions.loadAllRequests({ status: undefined })))
    )
  );

  loadStats$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LeaveActions.loadStats),
      switchMap(() => this.http.get<any>('/api/dashboard/stats').pipe(
        map((stats) => LeaveActions.loadStatsSuccess({ stats }))
      ))
    )
  );

  loadLogs$ = createEffect(() =>
    this.actions$.pipe(
      ofType(LeaveActions.loadLogs),
      switchMap(({ requestId }) => this.http.get<any[]>(`/api/leave-requests/${requestId}/logs`).pipe(
        map((logs) => LeaveActions.loadLogsSuccess({ logs }))
      ))
    )
  );
}