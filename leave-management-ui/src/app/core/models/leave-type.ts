export interface LeaveType {
  id: number;
  name: string;
  allowedDays: number;
  isActive: boolean;
  totalRequests?: number;
  approvedRequests?: number;
  usedDays?: number;
  totalAllocatedDays?: number;
  totalRemainingDays?: number;
}

export interface CreateLeaveTypeRequest {
  name: string;
  allowedDays: number;
  isActive: boolean;
}
