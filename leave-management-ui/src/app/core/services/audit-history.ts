import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment }
from '../../environments/environment';

import { AuditHistoryEntry }
from '../models/audit-history';

@Injectable({
  providedIn: 'root'
})
export class AuditHistoryService {

  private apiUrl =
    `${environment.apiUrl}/auditlogs`;

  constructor(
    private http: HttpClient
  ) { }

  getAll(): Observable<AuditHistoryEntry[]> {
    return this.http.get<AuditHistoryEntry[]>(
      this.apiUrl
    );
  }
}
