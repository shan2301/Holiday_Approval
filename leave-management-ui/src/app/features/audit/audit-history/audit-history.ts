import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import { finalize } from 'rxjs';

import { AuditHistoryService }
from '../../../core/services/audit-history';

import { AuditHistoryEntry }
from '../../../core/models/audit-history';

@Component({
  selector: 'app-audit-history',
  imports: [CommonModule],
  templateUrl: './audit-history.html',
})
export class AuditHistory implements OnInit {

  entries: AuditHistoryEntry[] = [];
  loading = false;
  error = '';

  private auditService = inject(AuditHistoryService);

  ngOnInit(): void {
    this.loadEntries();
  }

  loadEntries(): void {
    this.loading = true;
    this.error = '';

    this.auditService
      .getAll()
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: data => {
          this.entries = data ?? [];
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load audit history';
        }
      });
  }

  displayUser(name: string): string {
    if (!name || name === 'System')
      return name;

    return name.split(' ')[0];
  }

  displayAction(entry: AuditHistoryEntry): string {
    return entry.actionLabel || entry.action;
  }

  displayDate(value: string): string {
    const date = new Date(value);
    const today = new Date();
    const yesterday = new Date();
    yesterday.setDate(today.getDate() - 1);

    if (this.isSameDay(date, today))
      return 'Today';

    if (this.isSameDay(date, yesterday))
      return 'Yesterday';

    return date.toLocaleDateString();
  }

  private isSameDay(a: Date, b: Date): boolean {
    return a.getFullYear() === b.getFullYear()
      && a.getMonth() === b.getMonth()
      && a.getDate() === b.getDate();
  }
}
