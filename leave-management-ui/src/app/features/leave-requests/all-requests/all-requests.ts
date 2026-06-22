import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import {
  ReactiveFormsModule,
  FormBuilder
} from '@angular/forms';

import { finalize } from 'rxjs';

import { LeaveRequestService }
from '../../../core/services/leave-request';

import {
  FilterOption,
  LeaveRequest
} from '../../../core/models/leave-request';

@Component({
  selector: 'app-all-requests',
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './all-requests.html',
})
export class AllRequests implements OnInit {

  requests: LeaveRequest[] = [];
  filteredRequests: LeaveRequest[] = [];
  loading = false;
  error = '';
  message = '';

  statusOptions = [
    'Pending',
    'Approved',
    'Rejected',
    'Cancelled'
  ];

  employeeOptions: FilterOption[] = [];
  managerOptions: FilterOption[] = [];
  leaveTypeOptions: FilterOption[] = [];
  departmentOptions: FilterOption[] = [];

  private fb = inject(FormBuilder);
  private leaveService = inject(LeaveRequestService);

  filters = this.fb.group({
    status: [''],
    employeeId: [''],
    managerId: [''],
    leaveTypeId: [''],
    departmentId: [''],
    startDate: [''],
    endDate: ['']
  });

  ngOnInit(): void {
    this.loadRequests();

    this.filters.valueChanges.subscribe(() => {
      this.applyFilters();
    });
  }

  loadRequests(): void {
    this.loading = true;
    this.error = '';
    this.message = '';

    this.leaveService
      .getAllLeaves()
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: data => {
          this.requests = data ?? [];
          this.buildFilterOptions();
          this.applyFilters();
        },
        error: err => {
          this.requests = [];
          this.filteredRequests = [];
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load leave requests';
        }
      });
  }

  buildFilterOptions(): void {
    this.employeeOptions = this.uniqueOptions(
      this.requests
        .filter(x => x.userId)
        .map(x => ({
          id: x.userId!,
          label: x.employeeName ?? ''
        }))
    );

    this.managerOptions = this.uniqueOptions(
      this.requests
        .filter(x => x.managerId)
        .map(x => ({
          id: x.managerId!,
          label: x.managerName ?? ''
        }))
    );

    this.leaveTypeOptions = this.uniqueOptions(
      this.requests
        .filter(x => x.leaveTypeId)
        .map(x => ({
          id: x.leaveTypeId!,
          label: x.leaveType ?? ''
        }))
    );

    this.departmentOptions = this.uniqueOptions(
      this.requests
        .filter(x => x.departmentId)
        .map(x => ({
          id: x.departmentId!,
          label: x.departmentName ?? ''
        }))
    );
  }

  applyFilters(): void {
    const value = this.filters.getRawValue();

    this.filteredRequests = this.requests.filter(
      request => {
        if (value.status
          && request.status !== value.status) {
          return false;
        }

        if (value.employeeId
          && request.userId !== Number(value.employeeId)) {
          return false;
        }

        if (value.managerId
          && request.managerId !== Number(value.managerId)) {
          return false;
        }

        if (value.leaveTypeId
          && request.leaveTypeId !== Number(value.leaveTypeId)) {
          return false;
        }

        if (value.departmentId
          && request.departmentId !== Number(value.departmentId)) {
          return false;
        }

        if (value.startDate || value.endDate) {
          const filterStart = value.startDate
            ? new Date(value.startDate)
            : null;

          const filterEnd = value.endDate
            ? new Date(value.endDate)
            : null;

          const requestStart = new Date(request.startDate);
          const requestEnd = new Date(request.endDate);

          if (filterStart
            && requestEnd < filterStart) {
            return false;
          }

          if (filterEnd
            && requestStart > filterEnd) {
            return false;
          }
        }

        return true;
      }
    );
  }

  clearFilters(): void {
    this.filters.reset({
      status: '',
      employeeId: '',
      managerId: '',
      leaveTypeId: '',
      departmentId: '',
      startDate: '',
      endDate: ''
    });
  }

  formatDates(request: LeaveRequest): string {
    const start = new Date(request.startDate)
      .toLocaleDateString();

    const end = new Date(request.endDate)
      .toLocaleDateString();

    return `${start} – ${end}`;
  }

  canAct(request: LeaveRequest): boolean {
    return request.status === 'Pending';
  }

  approve(id: number): void {
    this.leaveService.approve(id).subscribe({
      next: () => {
        this.message = 'Leave approved.';
        this.loadRequests();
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
        this.loadRequests();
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

  private uniqueOptions(
    items: FilterOption[]
  ): FilterOption[] {
    const seen = new Set<string>();

    return items
      .filter(item => {
        const key = String(item.id);

        if (seen.has(key))
          return false;

        seen.add(key);
        return true;
      })
      .sort((a, b) =>
        a.label.localeCompare(b.label));
  }
}
