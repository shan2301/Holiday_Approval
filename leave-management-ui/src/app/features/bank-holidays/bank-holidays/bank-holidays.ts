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

import { BankHolidayService }
from '../../../core/services/bank-holiday';

import {
  BankHoliday,
  CreateBankHolidayRequest
} from '../../../core/models/bank-holiday';

@Component({
  selector: 'app-bank-holidays',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './bank-holidays.html',
})
export class BankHolidays implements OnInit {

  holidays: BankHoliday[] = [];
  loading = false;
  saving = false;
  showForm = false;
  editingId: number | null = null;
  error = '';
  success = '';

  private fb = inject(FormBuilder);
  private holidayService = inject(BankHolidayService);

  form = this.fb.group({
    holidayName: ['', Validators.required],
    holidayDate: ['', Validators.required]
  });

  ngOnInit(): void {
    this.loadHolidays();
  }

  loadHolidays(): void {
    this.loading = true;
    this.error = '';

    this.holidayService
      .getAll()
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: data => {
          this.holidays = data ?? [];
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load bank holidays';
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
        holidayName: '',
        holidayDate: ''
      });
    }
  }

  startEdit(holiday: BankHoliday): void {
    this.showForm = true;
    this.editingId = holiday.id;
    this.error = '';
    this.success = '';

    this.form.patchValue({
      holidayName: holiday.holidayName,
      holidayDate: holiday.holidayDate.slice(0, 10)
    });
  }

  saveHoliday(): void {
    if (this.form.invalid)
      return;

    const value = this.form.getRawValue();
    const date = value.holidayDate!;

    const request: CreateBankHolidayRequest = {
      holidayName: value.holidayName!.trim(),
      holidayDate: date,
      year: new Date(date).getFullYear()
    };

    this.saving = true;
    this.error = '';
    this.success = '';

    const action = this.editingId
      ? this.holidayService.update(
          this.editingId,
          request
        )
      : this.holidayService.create(request);

    action
      .pipe(
        finalize(() => {
          this.saving = false;
        })
      )
      .subscribe({
        next: () => {
          this.success = this.editingId
            ? 'Bank holiday updated successfully'
            : 'Bank holiday created successfully';

          this.showForm = false;
          this.editingId = null;
          this.loadHolidays();
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to save bank holiday';
        }
      });
  }

  removeHoliday(holiday: BankHoliday): void {
    if (!confirm(
      `Delete "${holiday.holidayName}" on ${holiday.holidayDate.slice(0, 10)}?`
    )) {
      return;
    }

    this.holidayService
      .delete(holiday.id)
      .subscribe({
        next: () => {
          this.success =
            `"${holiday.holidayName}" deleted`;

          this.loadHolidays();
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to delete bank holiday';
        }
      });
  }
}
