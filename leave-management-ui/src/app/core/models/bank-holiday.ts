export interface BankHoliday {
  id: number;
  holidayDate: string;
  holidayName: string;
  year: number;
}

export interface CreateBankHolidayRequest {
  holidayDate: string;
  holidayName: string;
  year: number;
}
