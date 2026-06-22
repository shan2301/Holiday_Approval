import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import { RouterLink }
from '@angular/router';

import { finalize } from 'rxjs';

import { DashboardService }
from '../../../core/services/dashboard';

import { AuthService }
from '../../../core/services/auth.service';

import {
  DashboardSummary,
  UpcomingLeave
} from '../../../core/models/dashboard-summary';

import { LeaveBalanceWidget }
from '../leave-balance-widget/leave-balance-widget';

@Component({
  selector: 'app-dashboard',
  imports: [
    CommonModule,
    RouterLink,
    LeaveBalanceWidget
  ],
  templateUrl: './dashboard.html',
})
export class Dashboard implements OnInit {

  summary: DashboardSummary | null = null;
  upcomingLeaves: UpcomingLeave[] = [];
  loading = false;
  error = '';

  private dashboardService = inject(DashboardService);
  auth = inject(AuthService);

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.error = '';

    this.dashboardService
      .getSummary()
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: data => {
          this.summary = data;
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load dashboard';
        }
      });

    this.dashboardService
      .getUpcomingLeaves(14)
      .subscribe({
        next: data => {
          this.upcomingLeaves = data ?? [];
        }
      });
  }
}
