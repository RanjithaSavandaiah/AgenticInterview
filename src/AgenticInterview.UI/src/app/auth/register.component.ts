import { Component, inject, signal } from '@angular/core';
import { FormField, FormRoot, email, form, maxLength, minLength, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { toErrorMessage } from '../shared/http-error';
import { IconComponent } from '../shared/icon/icon.component';
import { RetentionNoticeComponent } from '../shared/retention-notice/retention-notice.component';
import { AuthService } from './auth.service';
import { FieldErrorComponent } from './field-error.component';

@Component({
  selector: 'app-register',
  imports: [FormRoot, FormField, FieldErrorComponent, RetentionNoticeComponent, RouterLink, IconComponent],
  templateUrl: './register.component.html',
  styleUrl: './auth.css',
})
export class RegisterComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly registerForm = form(
    signal({ displayName: '', email: '', password: '' }),
    (path) => {
      maxLength(path.displayName, 100, { message: 'Please use at most 100 characters.' });
      required(path.email, { message: 'Please enter your email.' });
      email(path.email, { message: 'This does not look like an email address.' });
      required(path.password, { message: 'Please choose a password.' });
      minLength(path.password, 8, { message: 'Please use at least 8 characters.' });
    },
    { submission: { action: () => this.register() } },
  );

  private async register() {
    const account = this.registerForm().value();
    try {
      await this.auth.register(account.email, account.password, account.displayName);
      await this.router.navigateByUrl('/start');
      return null;
    } catch (error) {
      return {
        kind: 'server',
        message: toErrorMessage(error, 'Registration failed. Please check your details and try again.'),
      };
    }
  }
}
