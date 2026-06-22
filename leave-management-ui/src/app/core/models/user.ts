export interface User {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  roleId: number;
  departmentId: number;
  departmentName?: string;
}
