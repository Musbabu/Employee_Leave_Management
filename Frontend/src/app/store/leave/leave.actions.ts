import { createAction, props } from '@ngrx/store';

export const loadLeaveTypes = createAction('[Leave] Load Leave Types');
export const loadLeaveTypesSuccess = createAction('[Leave] Load Leave Types Success', props<{ types: any[] }>());

export const loadMyRequests = createAction('[Leave] Load My Requests');
export const loadMyRequestsSuccess = createAction('[Leave] Load My Requests Success', props<{ requests: any[] }>());

export const loadBalance = createAction('[Leave] Load Balance');
export const loadBalanceSuccess = createAction('[Leave] Load Balance Success', props<{ balance: any[] }>());

export const createRequest = createAction('[Leave] Create Request', props<{ payload: any }>());
export const createRequestSuccess = createAction('[Leave] Create Request Success', props<{ request: any }>());
export const createRequestFailure = createAction('[Leave] Create Request Failure', props<{ error: string }>());

export const loadAllRequests = createAction('[Leave] Load All Requests', props<{ status?: string }>());
export const loadAllRequestsSuccess = createAction('[Leave] Load All Requests Success', props<{ requests: any[] }>());

export const decide = createAction('[Leave] Decide', props<{ id: number; decision: string; remarks: string }>());
export const decideSuccess = createAction('[Leave] Decide Success', props<{ request: any }>());
export const decideFailure = createAction('[Leave] Decide Failure', props<{ error: string }>());

export const loadStats = createAction('[Leave] Load Stats');
export const loadStatsSuccess = createAction('[Leave] Load Stats Success', props<{ stats: any }>());

export const loadLogs = createAction('[Leave] Load Logs', props<{ requestId: number }>());
export const loadLogsSuccess = createAction('[Leave] Load Logs Success', props<{ logs: any[] }>());

export const setFilter = createAction('[Leave] Set Filter', props<{ status: string }>());
