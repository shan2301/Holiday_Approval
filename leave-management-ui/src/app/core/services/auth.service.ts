import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, finalize, shareReplay, tap } from 'rxjs/operators';

import { environment } from '../../environments/environment';

import { LoginRequest }
from '../models/login-request';

import { LoginResponse }
from '../models/login-response';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl =
    `${environment.apiUrl}/Auth`;

  private http = inject(HttpClient);

  private refreshRequest$:
    Observable<LoginResponse> | null = null;

  login(
    request: LoginRequest
  ): Observable<LoginResponse> {

    return this.http.post<LoginResponse>(
      `${this.apiUrl}/login`,
      request
    );
  }

  refreshSession(): Observable<LoginResponse> {
    const refreshToken = this.getRefreshToken();

    if (!refreshToken) {
      return throwError(() =>
        new Error('No refresh token available'));
    }

    if (!this.refreshRequest$) {
      this.refreshRequest$ = this.http.post<LoginResponse>(
        `${this.apiUrl}/refresh`,
        { refreshToken }
      ).pipe(
        tap(response => {
          this.saveSession(
            response.token,
            response.refreshToken
          );
        }),
        finalize(() => {
          this.refreshRequest$ = null;
        }),
        shareReplay(1)
      );
    }

    return this.refreshRequest$;
  }

  saveToken(token: string): void {
    localStorage.setItem(
      'token',
      token
    );
  }

  saveRefreshToken(refreshToken: string): void {
    localStorage.setItem(
      'refreshToken',
      refreshToken
    );
  }

  saveSession(
    token: string,
    refreshToken?: string
  ): void {
    this.saveToken(token);

    if (refreshToken) {
      this.saveRefreshToken(refreshToken);
    }

    const role = this.extractPrimaryRole(token);

    localStorage.setItem('role', role);
  }

  restoreRoleFromToken(): void {
    const token = this.getToken();

    if (!token)
      return;

    if (!this.getRole()) {
      localStorage.setItem(
        'role',
        this.extractPrimaryRole(token)
      );
    }
  }

  getRole(): string {
    return localStorage.getItem('role') ?? '';
  }

  getToken(): string | null {
    return localStorage.getItem(
      'token'
    );
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(
      'refreshToken'
    );
  }

  logout(): void {
    localStorage.clear();
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  isManager(): boolean {
    return this.getRole() === 'Manager';
  }

  isHr(): boolean {
    return this.getRole() === 'HRAdmin';
  }

  isHRAdmin(): boolean {
    return this.isHr();
  }

  isEmployee(): boolean {
    return this.getRole() === 'Employee';
  }

  canApproveLeaves(): boolean {
    return this.isManager() || this.isHr();
  }

  hasRole(role: string): boolean {
    return this.getRole().toLowerCase()
      === role.toLowerCase();
  }

  getRoles(): string[] {
    const role = this.getRole();

    if (role)
      return [role];

    const token = this.getToken();

    if (!token)
      return [];

    return [this.extractPrimaryRole(token)];
  }

  getEmail(): string {
    const token = this.getToken();

    if (!token)
      return '';

    try {
      const payload = JSON.parse(
        atob(token.split('.')[1])
      );

      return payload.email
        ?? payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress']
        ?? '';
    } catch {
      return '';
    }
  }

  getLoginErrorMessage(
    error: HttpErrorResponse
  ): string {
    if (error.status === 423) {
      return error.error?.message
        ?? error.error?.Message
        ?? 'Account is locked. Please try again later.';
    }

    return error.error?.message
      ?? error.error?.Message
      ?? 'Invalid credentials';
  }

  private extractPrimaryRole(token: string): string {
    try {
      const payload = JSON.parse(
        atob(token.split('.')[1])
      );

      const role =
        payload.role
        ?? payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

      if (!role)
        return 'Employee';

      return Array.isArray(role)
        ? role[0]
        : role;
    } catch {
      return 'Employee';
    }
  }
}
