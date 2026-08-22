import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';
import { IconComponent } from '../shared/icon/icon.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, IconComponent],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  private auth = inject(AuthService);
  private router = inject(Router);

  email = '';
  password = '';
  error = signal<string | null>(null);
  isLoading = signal(false);

  async login() {
    this.error.set(null);
    this.isLoading.set(true);
    try {
      await this.auth.login(this.email, this.password);
      this.router.navigate(['/start']);
    } catch (err: any) {
      const serverMessage =
        err?.error?.detail ||
        err?.error?.Detail ||
        err?.error?.message ||
        (typeof err?.error === 'string' ? err.error : null);

      if (serverMessage) {
        this.error.set(serverMessage);
      } else if (err?.status === 401) {
        this.error.set('Invalid email or password. Please verify your credentials or create a new account.');
      } else if (err?.status === 0 || (err?.status && err.status >= 500)) {
        this.error.set('Server is waking up or temporarily unavailable. Please wait a moment and try again.');
      } else {
        this.error.set('Login failed. Please check your details and try again.');
      }
    } finally {
      this.isLoading.set(false);
    }
  }
}
