import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import { finalize } from 'rxjs';

import { LeaveRequestService }
from '../../../core/services/leave-request';

import { LeaveRequest }
from '../../../core/models/leave-request';

@Component({
  selector: 'app-team-requests',
  imports: [CommonModule],
  templateUrl: './team-requests.html',
})
export class TeamRequests implements OnInit {

  requests: LeaveRequest[] = [];
  loading = false;
  error = '';
  message = '';

  private leaveService = inject(LeaveRequestService);

  ngOnInit(): void {
    this.loadTeamRequests();
  }

  loadTeamRequests(): void {
    this.loading = true;
    this.error = '';
    this.message = '';

    this.leaveService
      .getTeamLeaves()
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: data => {
          this.requests = data ?? [];
        },
        error: err => {
          this.requests = [];
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load team requests';
        }
      });
  }

  canAct(leave: LeaveRequest): boolean {
    return leave.status === 'Pending'
      && !leave.requiresHrApproval;
  }

  formatDates(leave: LeaveRequest): string {
    const start = new Date(leave.startDate)
      .toLocaleDateString();

    const end = new Date(leave.endDate)
      .toLocaleDateString();

    return `${start} – ${end}`;
  }

  approve(id: number): void {
    this.leaveService.approve(id).subscribe({
      next: () => {
        this.message = 'Leave approved.';
        this.loadTeamRequests();
      },
      error: err => {
        alert(
          err.error?.message
          ?? err.error?.Message
          ?? 'Unable to approve leave'
        );
      }
    });
  }

  reject(id: number): void {
    if (!confirm('Reject this leave request?'))
      return;

    this.leaveService.reject(id).subscribe({
      next: () => {
        this.message = 'Leave rejected.';
        this.loadTeamRequests();
      },
      error: err => {
        alert(
          err.error?.message
          ?? err.error?.Message
          ?? 'Unable to reject leave'
        );
      }
    });
  }
}
