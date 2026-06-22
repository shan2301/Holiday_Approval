import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import { finalize } from 'rxjs';

import { LeaveRequestService }
from '../../../core/services/leave-request';

import { AuthService }
from '../../../core/services/auth.service';

import { LeaveRequest }
from '../../../core/models/leave-request';

@Component({
  selector: 'app-pending-leaves',
  imports: [CommonModule],
  templateUrl: './pending-leaves.html',
})
export class PendingLeaves implements OnInit {

  teamPending: LeaveRequest[] = [];
  hrPending: LeaveRequest[] = [];
  activeTab: 'team' | 'hr' = 'team';
  loading = false;
  error = '';
  message = '';

  private leaveService = inject(LeaveRequestService);
  auth = inject(AuthService);

  ngOnInit(): void {
    if (this.auth.isHRAdmin())
      this.activeTab = 'team';

    this.loadPending();
  }

  loadPending(): void {
    this.loading = true;
    this.error = '';
    this.message = '';

    if (this.auth.canApproveLeaves()) {
      this.leaveService
        .getPending()
        .pipe(
          finalize(() => {
            this.loading = false;
          })
        )
        .subscribe({
          next: data => {
            this.teamPending = data ?? [];
          },
          error: err => {
            this.error =
              err.error?.message
              ?? err.error?.Message
              ?? 'Unable to load pending leaves';
          }
        });
    } else {
      this.loading = false;
    }

    if (this.auth.isHRAdmin()) {
      this.leaveService.getPendingHr().subscribe({
        next: data => {
          this.hrPending = data ?? [];
        }
      });
    }
  }

  setTab(tab: 'team' | 'hr'): void {
    this.activeTab = tab;
  }

  approve(id: number): void {
    this.leaveService.approve(id).subscribe({
      next: () => {
        this.message = 'Leave approved.';
        this.loadPending();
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
        this.loadPending();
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
