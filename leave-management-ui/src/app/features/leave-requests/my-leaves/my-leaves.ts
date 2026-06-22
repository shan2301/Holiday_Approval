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
  selector: 'app-my-leaves',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './my-leaves.html'
})
export class MyLeavesComponent implements OnInit {

  leaves: LeaveRequest[] = [];
  loading = false;
  error = '';
  actionMessage = '';

  private leaveService = inject(LeaveRequestService);

  ngOnInit(): void {
    this.loadLeaves();
  }

  loadLeaves(): void {
    this.loading = true;
    this.error = '';
    this.actionMessage = '';

    this.leaveService
      .getMyLeaves()
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: data => {
          this.leaves = data ?? [];
        },
        error: err => {
          this.leaves = [];
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load leave requests';
        }
      });
  }

  cancelLeave(id: number): void {
    if (!confirm('Cancel this leave request?'))
      return;

    this.leaveService.cancel(id).subscribe({
      next: () => {
        this.actionMessage =
          'Leave request cancelled.';
        this.loadLeaves();
      },
      error: err => {
        alert(
          err.error?.message
          ?? err.error?.Message
          ?? 'Unable to cancel leave request'
        );
      }
    });
  }
}
