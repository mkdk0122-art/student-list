import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule,RouterLink,FormsModule,],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent {
  
credentials = {
    email: '',
    password: '',
    confirmPassword: '',
    role: 'Staff'
  };
  
  loading = false;
  error = '';
  success = false;

  get passwordMismatch(): boolean {
    return this.credentials.password !== this.credentials.confirmPassword && 
           this.credentials.confirmPassword.length > 0;
  }

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  onSubmit(): void {
    if (this.passwordMismatch) {
      return;
    }

    this.loading = true;
    this.error = '';
    this.success = false;

    this.authService.register(this.credentials.email, this.credentials.password, this.credentials.role)
      .subscribe({
        next: () => {
          this.success = true;
          this.loading = false;
          // Optionally auto-login after registration
          // this.router.navigate(['/login']);
        },
        error: (error) => {
          this.error = error.error?.message || 'Registration failed';
          this.loading = false;
        }
      });
  }

}
