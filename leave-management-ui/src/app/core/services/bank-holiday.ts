import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment }
from '../../environments/environment';

import {
  BankHoliday,
  CreateBankHolidayRequest
} from '../models/bank-holiday';

@Injectable({
  providedIn: 'root'
})
export class BankHolidayService {

  private apiUrl =
    `${environment.apiUrl}/BankHolidays`;

  constructor(
    private http: HttpClient
  ) { }

  getAll(): Observable<BankHoliday[]> {
    return this.http.get<BankHoliday[]>(
      this.apiUrl
    );
  }

  create(
    request: CreateBankHolidayRequest
  ): Observable<BankHoliday> {
    return this.http.post<BankHoliday>(
      this.apiUrl,
      request
    );
  }

  update(
    id: number,
    request: CreateBankHolidayRequest
  ): Observable<BankHoliday> {
    return this.http.put<BankHoliday>(
      `${this.apiUrl}/${id}`,
      request
    );
  }

  delete(id: number): Observable<string> {
    return this.http.delete<string>(
      `${this.apiUrl}/${id}`
    );
  }
}
