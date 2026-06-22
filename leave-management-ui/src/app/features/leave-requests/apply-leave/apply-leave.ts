import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import {
  ReactiveFormsModule,
  FormBuilder,
  Validators
} from '@angular/forms';

import { Router }
from '@angular/router';

import { LeaveRequestService }
from '../../../core/services/leave-request';

import { LeaveTypeService }
from '../../../core/services/leave-type';

import { LeaveBalanceService }
from '../../../core/services/leave-balance';

import { LeaveType }
from '../../../core/models/leave-type';

import { LeaveBalance }
from '../../../core/models/dashboard-summary';

@Component({
  selector: 'app-apply-leave',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './apply-leave.html'
})
export class ApplyLeaveComponent implements OnInit {

  private fb = inject(FormBuilder);
  private leaveService = inject(LeaveRequestService);
  private leaveTypeService = inject(LeaveTypeService);
  private leaveBalanceService = inject(LeaveBalanceService);
  private router = inject(Router);

  leaveTypes: LeaveType[] = [];
  balances: LeaveBalance[] = [];
  loading = true;
  error = '';

  form = this.fb.group({
    leaveTypeId: [
      null as number | null,
      Validators.required
    ],
    startDate: [
      '',
      Validators.required
    ],
    endDate: [
      '',
      Validators.required
    ],
    reason: [
      '',
      Validators.required
    ]
  });

  ngOnInit(): void {
    this.leaveTypeService.getAll().subscribe({
      next: types => {
        this.leaveTypes = (types ?? [])
          .filter(x => x.isActive);

        if (this.leaveTypes.length > 0) {
          this.form.patchValue({
            leaveTypeId: this.leaveTypes[0].id
          });
        }

        this.loading = false;
      },
      error: () => {
        this.error = 'Unable to load leave types';
        this.loading = false;
      }
    });

    this.leaveBalanceService.getMyBalances().subscribe({
      next: data => {
        this.balances = data ?? [];
      }
    });
  }

  getRemainingDays(typeId: number | null): number | null {
    if (!typeId)
      return null;

    const balance = this.balances.find(
      x => x.leaveTypeId === typeId
    );

    return balance?.remainingDays ?? null;
  }

  applyLeave(): void {
    if (this.form.invalid)
      return;

    const value = this.form.getRawValue();

    this.leaveService
      .applyLeave({
        leaveTypeId: Number(value.leaveTypeId),
        startDate: value.startDate!,
        endDate: value.endDate!,
        reason: value.reason!
      })
      .subscribe({
        next: () => {
          alert('Leave applied successfully');
          this.router.navigate(['/my-leaves']);
        },
        error: err => {
          alert(
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to apply leave'
          );
        }
      });
  }
}
