import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: '../auth.component.scss'
})
export class RegisterComponent {
  fullName = '';
  email = '';
  password = '';
  phone = '';
  address = '';
  role: 'Customer' | 'Officer' = 'Customer';

  error = '';
  success = '';
  loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  submit(): void {
    this.error = '';
    this.success = '';
    this.loading = true;

    this.auth.register({
      fullName: this.fullName,
      email: this.email,
      password: this.password,
      phone: this.phone || undefined,
      address: this.address || undefined,
      role: this.role
    }).subscribe({
      next: () => {
        this.loading = false;
        this.success = 'Registration successful! Your account is pending Admin approval. You will be able to log in once approved.';
      },
      error: (err) => {
        this.loading = false;
        this.error = err?.error?.message || 'Registration failed. Please try again.';
      }
    });
  }
}
