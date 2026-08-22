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
      this.error.set(err?.error?.Detail || 'Login failed. Please try again.');
    } finally {
      this.isLoading.set(false);
    }
  }
}
