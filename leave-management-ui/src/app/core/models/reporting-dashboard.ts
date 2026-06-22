export interface ChartCount {
  label: string;
  count: number;
}

export interface ReportingDashboard {
  totalEmployees: number;
  pendingRequests: number;
  approvedRequests: number;
  rejectedRequests: number;
  approvalRate: number;
  leavesByMonth: ChartCount[];
  leavesByDepartment: ChartCount[];
  leavesByType: ChartCount[];
}
