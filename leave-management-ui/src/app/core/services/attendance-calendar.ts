import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment }
from '../../environments/environment';

import {
  CalendarDay,
  TeamCalendarDay
} from '../models/attendance-calendar';

@Injectable({
  providedIn: 'root'
})
export class AttendanceCalendarService {

  private apiUrl =
    `${environment.apiUrl}/AttendanceCalendar`;

  constructor(
    private http: HttpClient
  ) { }

  getMyCalendar(
    startDate: string,
    endDate: string
  ): Observable<CalendarDay[]> {
    return this.http.get<CalendarDay[]>(
      `${this.apiUrl}/my`,
      { params: { startDate, endDate } }
    );
  }

  getTeamCalendar(
    startDate: string,
    endDate: string
  ): Observable<TeamCalendarDay[]> {
    return this.http.get<TeamCalendarDay[]>(
      `${this.apiUrl}/team`,
      { params: { startDate, endDate } }
    );
  }
}
