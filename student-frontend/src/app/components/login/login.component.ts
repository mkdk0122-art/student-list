import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule,  FormsModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  private authService = inject(AuthService);
  private router = inject(Router);

  credentials = {
    email: '',
    password: ''
  };

  loading = false;
  error = '';

  ngOnInit(): void {
    // If already logged in, redirect to appropriate page
    if (this.authService.isLoggedIn()) {
      this.redirectAfterLogin();
    }
  }

  onSubmit(): void {
    if (!this.credentials.email || !this.credentials.password) {
      this.error = 'Please enter both email and password';
      return;
    }

    this.loading = true;
    this.error = '';

    this.authService.login(this.credentials).subscribe({
      next: () => {
        this.redirectAfterLogin();
      },
      error: (error) => {
        this.error = error.error?.message || 'Login failed. Please check your credentials.';
        this.loading = false;
      }
    });
  }

  private redirectAfterLogin(): void {
    const redirectUrl = this.authService.redirectUrl || '/dashboard';
    this.authService.redirectUrl = null; // Clear redirect URL
    this.router.navigate([redirectUrl]);
  }
}