import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Router } from '@angular/router';

import { AuthService }
from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,

  imports: [
    CommonModule,
    ReactiveFormsModule
  ],

  templateUrl: './login.html'
})
export class LoginComponent {

  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);

  form = this.fb.group({

    email: [
      '',
      [
        Validators.required,
        Validators.email
      ]
    ],

    password: [
      '',
      Validators.required
    ]
  });

  login() {

    if(this.form.invalid)
      return;

    this.authService.login(
      this.form.value as any
    )
    .subscribe({

      next: response => {

        this.authService.saveSession(
          response.token,
          response.refreshToken
        );

        this.router
          .navigate(['/dashboard']);
      },

      error: (err) => {

        alert(
          this.authService.getLoginErrorMessage(err)
        );
      }
    });
  }
}