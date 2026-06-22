import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import { FullCalendarModule }
from '@fullcalendar/angular';

import dayGridPlugin from '@fullcalendar/daygrid';

import {
  CalendarOptions,
  EventInput
} from '@fullcalendar/core';

import { forkJoin, of, finalize } from 'rxjs';

import { BankHolidayService }
from '../../../core/services/bank-holiday';

import { LeaveRequestService }
from '../../../core/services/leave-request';

import { AuthService }
from '../../../core/services/auth.service';

import { BankHoliday }
from '../../../core/models/bank-holiday';

import { LeaveRequest }
from '../../../core/models/leave-request';

const COLORS = {
  holiday: '#dc3545',
  approved: '#0d6efd',
  pending: '#fd7e14',
  rejected: '#6c757d'
};

@Component({
  selector: 'app-attendance-calendar',
  imports: [
    CommonModule,
    FullCalendarModule
  ],
  templateUrl: './attendance-calendar.html',
})
export class AttendanceCalendar implements OnInit {

  calendarOptions: CalendarOptions = {
    plugins: [dayGridPlugin],
    initialView: 'dayGridMonth',
    headerToolbar: {
      left: 'prev,next today',
      center: 'title',
      right: ''
    },
    height: 'auto',
    eventDisplay: 'block',
    displayEventTime: false
  };

  calendarEvents: EventInput[] = [];
  viewMode: 'my' | 'team' = 'my';
  loading = false;
  error = '';

  private holidayService = inject(BankHolidayService);
  private leaveService = inject(LeaveRequestService);
  auth = inject(AuthService);

  ngOnInit(): void {
    this.loadCalendarEvents();
  }

  setView(mode: 'my' | 'team'): void {
    this.viewMode = mode;
    this.loadCalendarEvents();
  }

  loadCalendarEvents(): void {
    this.loading = true;
    this.error = '';

    const includeTeam =
      this.auth.isManager()
      && this.viewMode === 'team';

    forkJoin({
      holidays: this.holidayService.getAll(),
      myLeaves: this.leaveService.getMyLeaves(),
      teamLeaves: includeTeam
        ? this.leaveService.getTeamLeaves()
        : of([] as LeaveRequest[])
    })
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: ({ holidays, myLeaves, teamLeaves }) => {
          const events: EventInput[] = [];

          events.push(
            ...this.mapHolidays(holidays ?? [])
          );

          if (includeTeam) {
            events.push(
              ...this.mapLeaves(
                teamLeaves ?? [],
                true
              )
            );
          } else {
            events.push(
              ...this.mapLeaves(
                myLeaves ?? [],
                false
              )
            );
          }

          this.calendarEvents = events;
        },
        error: err => {
          this.calendarEvents = [];
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load calendar';
        }
      });
  }

  private mapHolidays(
    holidays: BankHoliday[]
  ): EventInput[] {
    return holidays.map(holiday => ({
      title: holiday.holidayName,
      start: this.toDateOnly(holiday.holidayDate),
      allDay: true,
      backgroundColor: COLORS.holiday,
      borderColor: COLORS.holiday,
      extendedProps: {
        type: 'holiday'
      }
    }));
  }

  private mapLeaves(
    leaves: LeaveRequest[],
    showEmployee: boolean
  ): EventInput[] {
    return leaves
      .filter(leave =>
        leave.status === 'Approved'
        || leave.status === 'Pending'
        || leave.status === 'Rejected')
      .map(leave => {
        const colors = this.colorsForStatus(
          leave.status
        );

        const title = showEmployee
          ? `${leave.employeeName} – ${leave.leaveType}`
          : `${leave.leaveType} (${leave.status})`;

        return {
          title,
          start: this.toDateOnly(leave.startDate),
          end: this.toExclusiveEnd(leave.endDate),
          allDay: true,
          backgroundColor: colors.bg,
          borderColor: colors.border,
          extendedProps: {
            type: 'leave',
            status: leave.status
          }
        };
      });
  }

  private colorsForStatus(status: string): {
    bg: string;
    border: string;
  } {
    switch (status) {
      case 'Approved':
        return {
          bg: COLORS.approved,
          border: COLORS.approved
        };
      case 'Pending':
        return {
          bg: COLORS.pending,
          border: COLORS.pending
        };
      case 'Rejected':
        return {
          bg: COLORS.rejected,
          border: COLORS.rejected
        };
      default:
        return {
          bg: COLORS.rejected,
          border: COLORS.rejected
        };
    }
  }

  private toDateOnly(value: string): string {
    return value.slice(0, 10);
  }

  private toExclusiveEnd(endDate: string): string {
    const date = new Date(endDate);
    date.setDate(date.getDate() + 1);

    return date.toISOString().slice(0, 10);
  }
}
