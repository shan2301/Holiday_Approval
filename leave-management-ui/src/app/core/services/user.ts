import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment }
from '../../environments/environment';

import { User }
from '../models/user';

import { CreateUserRequest }
from '../models/create-user-request';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  private apiUrl =
    `${environment.apiUrl}/Users`;

  constructor(
    private http: HttpClient
  ) { }

  getAll(): Observable<User[]> {
    return this.http.get<User[]>(
      this.apiUrl
    );
  }

  create(
    request: CreateUserRequest
  ): Observable<User> {
    return this.http.post<User>(
      this.apiUrl,
      request
    );
  }
}
