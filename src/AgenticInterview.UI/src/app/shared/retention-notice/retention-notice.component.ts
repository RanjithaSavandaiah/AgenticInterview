import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

/** Promised here, in the privacy policy, and kept by InterviewSession.RetentionDays on the server. */
export const RETENTION_DAYS = 30;

/** Tells people that this free service does not keep their results for long. */
@Component({
  selector: 'app-retention-notice',
  imports: [RouterLink],
  template: `
    <p role="note">
      <strong>Results are not kept for long.</strong> This is a free service with a small free database. Interviews are
      deleted after {{ days }} days, and everything, including your account, can be lost earlier when the database is
      renewed. Please download your report after each interview.
      <a routerLink="/privacy-policy" fragment="section-6">Details</a>
    </p>
  `,
  styles: `
    p {
      margin: 1rem 0;
      padding: 0.8rem 1rem;
      border: 1px solid rgba(251, 191, 36, 0.35);
      border-radius: 10px;
      background: rgba(251, 191, 36, 0.08);
      color: #e2e8f0;
      font-size: 0.88rem;
      line-height: 1.55;
      text-align: left;
    }

    a {
      color: #fbbf24;
    }
  `,
})
export class RetentionNoticeComponent {
  protected readonly days = RETENTION_DAYS;
}
