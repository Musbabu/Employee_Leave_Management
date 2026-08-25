import { createReducer, on } from '@ngrx/store';
import * as LeaveActions from './leave.actions';

export interface LeaveState {
  leaveTypes: any[];
  myRequests: any[];
  balance: any[];
  allRequests: any[];
  stats: any;
  logs: any[];
  filter: string;
  formError: string | null;
  decisionError: string | null;
}

export const initialState: LeaveState = {
  leaveTypes: [],
  myRequests: [],
  balance: [],
  allRequests: [],
  stats: {},
  logs: [],
  filter: '',
  formError: null,
  decisionError: null
};

export const leaveReducer = createReducer(
  initialState,
  on(LeaveActions.loadLeaveTypesSuccess, (state, { types }) => ({ ...state, leaveTypes: types })),
  on(LeaveActions.loadMyRequestsSuccess, (state, { requests }) => ({ ...state, myRequests: requests })),
  on(LeaveActions.loadBalanceSuccess, (state, { balance }) => ({ ...state, balance })),
  on(LeaveActions.createRequest, (state) => ({ ...state, formError: null })),
  on(LeaveActions.createRequestFailure, (state, { error }) => ({ ...state, formError: error })),
  on(LeaveActions.loadAllRequestsSuccess, (state, { requests }) => ({ ...state, allRequests: requests })),
  on(LeaveActions.decideFailure, (state, { error }) => ({ ...state, decisionError: error })),
  on(LeaveActions.loadStatsSuccess, (state, { stats }) => ({ ...state, stats })),
  on(LeaveActions.loadLogsSuccess, (state, { logs }) => ({ ...state, logs })),
  on(LeaveActions.setFilter, (state, { status }) => ({ ...state, filter: status }))
);
