export interface CreateUserRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  roleId: number;
  departmentId: number;
  managerId?: number | null;
}
