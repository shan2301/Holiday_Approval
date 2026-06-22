export interface LeaveRequest {
  id: number;
  userId?: number;
  employeeName?: string;
  managerId?: number;
  managerName?: string;
  departmentId?: number;
  departmentName?: string;
  leaveTypeId?: number;
  leaveType?: string;
  startDate: string;
  endDate: string;
  reason: string;
  status: string;
  requiresHrApproval?: boolean;
}

export interface FilterOption {
  id: number | string;
  label: string;
}
