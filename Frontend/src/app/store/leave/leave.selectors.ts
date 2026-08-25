import { createFeatureSelector, createSelector } from '@ngrx/store';
import { LeaveState } from './leave.reducer';

export const selectLeaveState = createFeatureSelector<LeaveState>('leave');
export const selectLeaveTypes = createSelector(selectLeaveState, (s) => s.leaveTypes);
export const selectMyRequests = createSelector(selectLeaveState, (s) => s.myRequests);
export const selectBalance = createSelector(selectLeaveState, (s) => s.balance);
export const selectAllRequests = createSelector(selectLeaveState, (s) => s.allRequests);
export const selectStats = createSelector(selectLeaveState, (s) => s.stats);
export const selectLogs = createSelector(selectLeaveState, (s) => s.logs);
export const selectFilter = createSelector(selectLeaveState, (s) => s.filter);
export const selectFormError = createSelector(selectLeaveState, (s) => s.formError);
export const selectDecisionError = createSelector(selectLeaveState, (s) => s.decisionError);
