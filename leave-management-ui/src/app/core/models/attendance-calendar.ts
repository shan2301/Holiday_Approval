export interface CalendarDay {
  date: string;
  status: string;
  leaveTypeName?: string;
  holidayName?: string;
  notes?: string;
}

export interface TeamCalendarDay extends CalendarDay {
  userId: number;
  employeeName: string;
}
