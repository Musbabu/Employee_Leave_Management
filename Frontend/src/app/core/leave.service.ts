import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class LeaveService {
  constructor(private http: HttpClient) {}

  leaveTypes() { return this.http.get<any[]>('/api/leave-types'); }
  myRequests() { return this.http.get<any[]>('/api/leave-requests/mine'); }
  myBalance() { return this.http.get<any[]>('/api/leave-requests/balance'); }
  createRequest(payload: any) { return this.http.post<any>('/api/leave-requests', payload); }
  allRequests(status?: string) {
    return this.http.get<any[]>('/api/leave-requests' + (status ? `?status=${status}` : ''));
  }
  decide(id: number, decision: string, remarks: string) {
    return this.http.patch<any>(`/api/leave-requests/${id}/decision`, { decision, remarks });
  }
  logs(id: number) { return this.http.get<any[]>(`/api/leave-requests/${id}/logs`); }
  stats() { return this.http.get<any>('/api/dashboard/stats'); }
}
