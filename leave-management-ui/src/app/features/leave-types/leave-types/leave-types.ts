import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { finalize } from 'rxjs';

import { LeaveTypeService }
from '../../../core/services/leave-type';

import {
  CreateLeaveTypeRequest,
  LeaveType
} from '../../../core/models/leave-type';

@Component({
  selector: 'app-leave-types',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './leave-types.html',
})
export class LeaveTypes implements OnInit {

  leaveTypes: LeaveType[] = [];
  loading = false;
  saving = false;
  showForm = false;
  editingId: number | null = null;
  error = '';
  success = '';

  private fb = inject(FormBuilder);
  private leaveTypeService = inject(LeaveTypeService);

  form = this.fb.group({
    name: ['', Validators.required],
    allowedDays: [
      0,
      [Validators.required, Validators.min(0)]
    ],
    isActive: [true]
  });

  ngOnInit(): void {
    this.loadLeaveTypes();
  }

  loadLeaveTypes(): void {
    this.loading = true;
    this.error = '';

    this.leaveTypeService
      .getAll()
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: data => {
          this.leaveTypes = data ?? [];
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load leave types';
        }
      });
  }

  toggleForm(): void {
    this.showForm = !this.showForm;
    this.editingId = null;
    this.error = '';
    this.success = '';

    if (this.showForm) {
      this.form.reset({
        name: '',
        allowedDays: 0,
        isActive: true
      });
    }
  }

  startEdit(type: LeaveType): void {
    this.showForm = true;
    this.editingId = type.id;
    this.error = '';
    this.success = '';

    this.form.patchValue({
      name: type.name,
      allowedDays: type.allowedDays,
      isActive: type.isActive
    });
  }

  saveLeaveType(): void {
    if (this.form.invalid)
      return;

    this.saving = true;
    this.error = '';
    this.success = '';

    const request = this.form.getRawValue() as CreateLeaveTypeRequest;

    const action = this.editingId
      ? this.leaveTypeService.update(
          this.editingId,
          request
        )
      : this.leaveTypeService.create(request);

    action
      .pipe(
        finalize(() => {
          this.saving = false;
        })
      )
      .subscribe({
        next: () => {
          this.success = this.editingId
            ? 'Leave type updated successfully'
            : 'Leave type created successfully';

          this.showForm = false;
          this.editingId = null;
          this.loadLeaveTypes();
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to save leave type';
        }
      });
  }

  deactivate(type: LeaveType): void {
    if (!confirm(
      `Deactivate "${type.name}"? Employees will no longer be able to apply for this leave type.`
    )) {
      return;
    }

    this.leaveTypeService
      .deactivate(type.id)
      .subscribe({
        next: () => {
          this.success =
            `"${type.name}" deactivated`;

          this.loadLeaveTypes();
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to deactivate leave type';
        }
      });
  }

  usedDays(type: LeaveType): number {
    return type.usedDays ?? 0;
  }

  remainingDays(type: LeaveType): number {
    return type.totalRemainingDays ?? 0;
  }
}
