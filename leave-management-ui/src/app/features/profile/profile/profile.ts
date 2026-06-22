import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import { AuthService }
from '../../../core/services/auth.service';

import { LeaveBalanceService }
from '../../../core/services/leave-balance';

import { LeaveBalance }
from '../../../core/models/dashboard-summary';

@Component({
  selector: 'app-profile',
  imports: [CommonModule],
  templateUrl: './profile.html',
})
export class Profile implements OnInit {

  auth = inject(AuthService);
  private balanceService = inject(LeaveBalanceService);

  balances: LeaveBalance[] = [];

  ngOnInit(): void {
    this.balanceService.getMyBalances().subscribe({
      next: data => {
        this.balances = data ?? [];
      }
    });
  }

  roleLabel(): string {
    switch (this.auth.getRole()) {
      case 'HRAdmin':
        return 'HR / Admin';
      case 'Manager':
        return 'Manager';
      default:
        return 'Employee';
    }
  }
}
