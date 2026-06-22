import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment }
from '../../environments/environment';

import {
  CreateLeaveTypeRequest,
  LeaveType
} from '../models/leave-type';

@Injectable({
  providedIn: 'root'
})
export class LeaveTypeService {

  private apiUrl =
    `${environment.apiUrl}/LeaveTypes`;

  constructor(
    private http: HttpClient
  ) { }

  getAll(): Observable<LeaveType[]> {
    return this.http.get<LeaveType[]>(
      this.apiUrl
    );
  }

  create(
    request: CreateLeaveTypeRequest
  ): Observable<LeaveType> {
    return this.http.post<LeaveType>(
      this.apiUrl,
      request
    );
  }

  update(
    id: number,
    request: CreateLeaveTypeRequest
  ): Observable<LeaveType> {
    return this.http.put<LeaveType>(
      `${this.apiUrl}/${id}`,
      request
    );
  }

  deactivate(id: number): Observable<string> {
    return this.http.delete<string>(
      `${this.apiUrl}/${id}`
    );
  }
}
