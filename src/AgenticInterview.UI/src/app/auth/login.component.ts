import { Component, inject, input, signal } from '@angular/core';
import { FormField, FormRoot, form, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { toErrorMessage } from '../shared/http-error';
import { IconComponent } from '../shared/icon/icon.component';
import { AuthService } from './auth.service';
import { FieldErrorComponent } from './field-error.component';

@Component({
  selector: 'app-login',
  imports: [FormRoot, FormField, FieldErrorComponent, RouterLink, IconComponent],
  templateUrl: './login.component.html',
  styleUrl: './auth.css',
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  /** Where the visitor wanted to go before being asked to sign in. */
  readonly returnUrl = input<string>();

  protected readonly loginForm = form(
    signal({ email: '', password: '' }),
    (path) => {
      required(path.email, { message: 'Please enter your email.' });
      required(path.password, { message: 'Please enter your password.' });
    },
    { submission: { action: () => this.login() } },
  );

  private async login() {
    const { email, password } = this.loginForm().value();
    try {
      await this.auth.login(email, password);
      await this.router.navigateByUrl(this.returnUrl() ?? '/start');
      return null;
    } catch (error) {
      return {
        kind: 'server',
        message: toErrorMessage(error, 'Sign-in failed. Please check your details and try again.'),
      };
    }
  }
}
