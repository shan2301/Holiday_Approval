import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import {
  FormBuilder,
  FormsModule,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { finalize } from 'rxjs';

import { UserService }
from '../../../core/services/user';

import { DepartmentService }
from '../../../core/services/department';

import { User }
from '../../../core/models/user';

import { Department }
from '../../../core/models/department';

@Component({
  selector: 'app-user-list',
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './user-list.html',
})
export class UserList implements OnInit {

  users: User[] = [];
  departments: Department[] = [];
  loading = false;
  saving = false;
  showForm = false;
  error = '';
  success = '';
  newDepartmentName = '';

  private fb = inject(FormBuilder);
  private userService = inject(UserService);
  private departmentService = inject(DepartmentService);

  form = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    roleId: [1, Validators.required],
    departmentId: [null as number | null, Validators.required],
    managerId: [null as number | null]
  });

  ngOnInit(): void {
    this.loadUsers();
    this.loadDepartments();
  }

  get managers(): User[] {
    return this.users.filter(
      user => user.roleId === 2
    );
  }

  get showManagerField(): boolean {
    return Number(this.form.value.roleId) === 1;
  }

  loadUsers(): void {
    this.loading = true;
    this.error = '';

    this.userService
      .getAll()
      .pipe(
        finalize(() => {
          this.loading = false;
        })
      )
      .subscribe({
        next: data => {
          this.users = data ?? [];
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load users';
        }
      });
  }

  loadDepartments(): void {
    this.departmentService.getAll().subscribe({
      next: data => {
        this.departments = data ?? [];

        if (this.departments.length === 1) {
          this.form.patchValue({
            departmentId: this.departments[0].id
          });
        }
      }
    });
  }

  toggleForm(): void {
    this.showForm = !this.showForm;
    this.success = '';
    this.error = '';
  }

  addDepartment(): void {
    const name = this.newDepartmentName.trim();

    if (!name)
      return;

    this.departmentService.create(name).subscribe({
      next: department => {
        this.departments = [
          ...this.departments,
          department
        ].sort((a, b) =>
          a.name.localeCompare(b.name)
        );

        this.form.patchValue({
          departmentId: department.id
        });

        this.newDepartmentName = '';
        this.success = `Department "${department.name}" added`;
      },
      error: err => {
        this.error =
          err.error?.message
          ?? err.error?.Message
          ?? 'Unable to add department';
      }
    });
  }

  createUser(): void {
    if (this.form.invalid)
      return;

    this.saving = true;
    this.error = '';
    this.success = '';

    const value = this.form.getRawValue();

    this.userService
      .create({
        firstName: value.firstName!,
        lastName: value.lastName!,
        email: value.email!,
        password: value.password!,
        roleId: Number(value.roleId),
        departmentId: Number(value.departmentId),
        managerId: value.managerId
          ? Number(value.managerId)
          : null
      })
      .pipe(
        finalize(() => {
          this.saving = false;
        })
      )
      .subscribe({
        next: () => {
          this.success = 'User created successfully';
          this.form.reset({
            roleId: 1,
            departmentId: this.departments[0]?.id ?? null,
            managerId: null
          });
          this.showForm = false;
          this.loadUsers();
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to create user';
        }
      });
  }

  roleName(roleId: number): string {
    switch (roleId) {
      case 1:
        return 'Employee';
      case 2:
        return 'Manager';
      case 3:
        return 'HRAdmin';
      default:
        return 'Unknown';
    }
  }

  departmentName(user: User): string {
    return user.departmentName
      || 'Unknown';
  }
}
