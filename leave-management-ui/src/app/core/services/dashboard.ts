import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment }
from '../../environments/environment';

import {
  DashboardSummary,
  LeaveUtilization,
  UpcomingLeave
} from '../models/dashboard-summary';

import { ReportingDashboard }
from '../models/reporting-dashboard';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  private apiUrl =
    `${environment.apiUrl}/Dashboard`;

  constructor(
    private http: HttpClient
  ) { }

  getSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(
      `${this.apiUrl}/summary`
    );
  }

  getUpcomingLeaves(
    days = 30
  ): Observable<UpcomingLeave[]> {
    return this.http.get<UpcomingLeave[]>(
      `${this.apiUrl}/upcoming-leaves`,
      { params: { days } }
    );
  }

  getUtilization(): Observable<LeaveUtilization[]> {
    return this.http.get<LeaveUtilization[]>(
      `${this.apiUrl}/utilization`
    );
  }

  getReports(): Observable<ReportingDashboard> {
    return this.http.get<ReportingDashboard>(
      `${this.apiUrl}/reports`
    );
  }
}
