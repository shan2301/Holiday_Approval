import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment }
from '../../environments/environment';

import { LeaveBalance }
from '../models/dashboard-summary';

@Injectable({
  providedIn: 'root'
})
export class LeaveBalanceService {

  private apiUrl =
    `${environment.apiUrl}/LeaveBalances`;

  constructor(
    private http: HttpClient
  ) { }

  getMyBalances(): Observable<LeaveBalance[]> {
    return this.http.get<LeaveBalance[]>(
      `${this.apiUrl}/my`
    );
  }
}
