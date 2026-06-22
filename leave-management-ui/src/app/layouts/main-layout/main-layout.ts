import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';

import { AuthService }
from '../../core/services/auth.service';

@Component({
  selector: 'app-main-layout',
  imports: [
    CommonModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive
  ],
  templateUrl: './main-layout.html',
})
export class MainLayout {

  private authService = inject(AuthService);
  private router = inject(Router);

  get role(): string {
    return this.authService.getRole();
  }

  isHr(): boolean {
    return this.authService.isHr();
  }

  isManager(): boolean {
    return this.authService.isManager();
  }

  isEmployee(): boolean {
    return this.authService.isEmployee();
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
