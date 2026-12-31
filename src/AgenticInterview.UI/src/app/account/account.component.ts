import { Component, inject, signal } from '@angular/core';
import { FormField, FormRoot, form, required } from '@angular/forms/signals';
import { Router } from '@angular/router';
import { AuthService } from '../auth/auth.service';
import { FieldErrorComponent } from '../auth/field-error.component';
import { toErrorMessage } from '../shared/http-error';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';
import { RetentionNoticeComponent } from '../shared/retention-notice/retention-notice.component';

@Component({
  selector: 'app-account',
  imports: [
    FormRoot,
    FormField,
    FieldErrorComponent,
    SiteHeaderComponent,
    SiteFooterComponent,
    RetentionNoticeComponent,
  ],
  templateUrl: './account.component.html',
  styleUrl: '../auth/auth.css',
})
export class AccountComponent {
  private readonly router = inject(Router);

  protected readonly auth = inject(AuthService);
  protected readonly deletion = form(
    signal({ password: '' }),
    (path) => required(path.password, { message: 'Please enter your password.' }),
    { submission: { action: () => this.deleteAccount() } },
  );

  private async deleteAccount() {
    try {
      await this.auth.deleteAccount(this.deletion().value().password);
      await this.router.navigateByUrl('/');
      return null;
    } catch (error) {
      return { kind: 'server', message: toErrorMessage(error, 'The account could not be deleted.') };
    }
  }
}
