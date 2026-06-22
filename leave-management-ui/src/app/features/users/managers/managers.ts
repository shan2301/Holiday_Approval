import { Component, OnInit, inject }
from '@angular/core';

import { CommonModule }
from '@angular/common';

import { finalize } from 'rxjs';

import { UserService }
from '../../../core/services/user';

import { User }
from '../../../core/models/user';

@Component({
  selector: 'app-managers',
  imports: [CommonModule],
  templateUrl: './managers.html',
})
export class Managers implements OnInit {

  managers: User[] = [];
  loading = false;
  error = '';

  private userService = inject(UserService);

  ngOnInit(): void {
    this.loadManagers();
  }

  loadManagers(): void {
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
          this.managers = (data ?? [])
            .filter(x => x.roleId === 2);
        },
        error: err => {
          this.error =
            err.error?.message
            ?? err.error?.Message
            ?? 'Unable to load managers';
        }
      });
  }

  departmentName(id: number): string {
    return id === 1 ? 'IT' : id === 2 ? 'HR' : 'Unknown';
  }
}
