import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';
import { IconComponent } from '../shared/icon/icon.component';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, IconComponent],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  private auth = inject(AuthService);
  private router = inject(Router);

  displayName = '';
  email = '';
  password = '';
  error = signal<string | null>(null);
  isLoading = signal(false);

  async register() {
    this.error.set(null);
    this.isLoading.set(true);
    try {
      await this.auth.register(this.email, this.password, this.displayName || undefined);
      this.router.navigate(['/start']);
    } catch (err: any) {
      this.error.set(err?.error?.Detail || 'Registration failed. Please try again.');
    } finally {
      this.isLoading.set(false);
    }
  }
}
