export interface LeaveBalance {
  id: number;
  leaveTypeId: number;
  leaveTypeName: string;
  allowedDays: number;
  remainingDays: number;
}

export interface EmployeeDashboard {
  pendingLeaves: number;
  approvedLeaves: number;
  rejectedLeaves: number;
  cancelledLeaves: number;
  leaveBalances: LeaveBalance[];
}

export interface ManagerDashboard {
  teamSize: number;
  pendingApprovals: number;
  teamOnLeaveToday: number;
}

export interface StatusCount {
  status: string;
  count: number;
}

export interface DepartmentLeaveCount {
  departmentName: string;
  approvedLeaveCount: number;
}

export interface LeaveTypeCount {
  leaveTypeName: string;
  count: number;
}

export interface AdminDashboard {
  totalEmployees: number;
  totalPendingLeaves: number;
  leavesByStatus: StatusCount[];
  leavesByDepartment: DepartmentLeaveCount[];
  approvedLeavesByType: LeaveTypeCount[];
}

export interface DashboardSummary {
  employee: EmployeeDashboard;
  manager?: ManagerDashboard;
  admin?: AdminDashboard;
}

export interface LeaveUtilization {
  leaveTypeName: string;
  totalAllocatedDays: number;
  totalUsedDays: number;
  totalRemainingDays: number;
}

export interface UpcomingLeave {
  id: number;
  employeeName: string;
  leaveTypeName: string;
  startDate: string;
  endDate: string;
  status: string;
}
