import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import { finalize } from 'rxjs';

import { LeaveBalanceService }
from '../../../core/services/leave-balance';

import { LeaveBalance }
from '../../../core/models/dashboard-summary';

@Component({
  selector: 'app-leave-balance-widget',
  imports: [CommonModule],
  templateUrl: './leave-balance-widget.html',
})
export class LeaveBalanceWidget implements OnInit {

  balances: LeaveBalance[] = [];
  loading = false;
  error = '';

  private balanceService = inject(LeaveBalanceService);

  ngOnInit(): void {
    this.loadBalances();
  }

  loadBalances(): void {
    this.loading = true;
    this.error = '';

    this.balanceService
      .getMyBalances()
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: data => {
          this.balances = data ?? [];
        },
        error: err => {
          this.balances = [];
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load leave balances';
        }
      });
  }

  usedDays(balance: LeaveBalance): number {
    return balance.allowedDays - balance.remainingDays;
  }

  usagePercent(balance: LeaveBalance): number {
    if (!balance.allowedDays)
      return 0;

    return Math.min(
      100,
      (this.usedDays(balance) / balance.allowedDays) * 100
    );
  }

  barClass(balance: LeaveBalance): string {
    const remainingRatio =
      balance.remainingDays / balance.allowedDays;

    if (remainingRatio <= 0.25)
      return 'bg-danger';

    if (remainingRatio <= 0.5)
      return 'bg-warning';

    return 'bg-success';
  }
}
