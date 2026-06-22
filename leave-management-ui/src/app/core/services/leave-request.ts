import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment }
from '../../environments/environment';

import { LeaveRequest }
from '../models/leave-request';

@Injectable({
  providedIn: 'root'
})
export class LeaveRequestService {

  private apiUrl =
    `${environment.apiUrl}/LeaveRequests`;

  constructor(
    private http: HttpClient
  ) { }

  getMyLeaves(): Observable<LeaveRequest[]> {
    return this.http.get<LeaveRequest[]>(
      `${this.apiUrl}/my`
    );
  }

  getPending(): Observable<LeaveRequest[]> {
    return this.http.get<LeaveRequest[]>(
      `${this.apiUrl}/pending`
    );
  }

  getPendingHr(): Observable<LeaveRequest[]> {
    return this.http.get<LeaveRequest[]>(
      `${this.apiUrl}/pending/hr`
    );
  }

  getTeamLeaves(): Observable<LeaveRequest[]> {
    return this.http.get<LeaveRequest[]>(
      `${this.apiUrl}/team`
    );
  }

  getAllLeaves(): Observable<LeaveRequest[]> {
    return this.http.get<LeaveRequest[]>(
      `${this.apiUrl}/all`
    );
  }

  applyLeave(data: {
    leaveTypeId: number;
    startDate: string;
    endDate: string;
    reason: string;
  }): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(
      this.apiUrl,
      data
    );
  }

  approve(id: number): Observable<string> {
    return this.http.put<string>(
      `${this.apiUrl}/${id}/approve`,
      {}
    );
  }

  reject(id: number): Observable<string> {
    return this.http.put<string>(
      `${this.apiUrl}/${id}/reject`,
      {}
    );
  }

  cancel(id: number): Observable<string> {
    return this.http.put<string>(
      `${this.apiUrl}/${id}/cancel`,
      {}
    );
  }
}
