import { Component, effect, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../auth/auth.service';
import { InterviewApi } from '../interview/interview-api.service';
import { FOCUS_LABELS, InterviewPreferences } from '../interview/interview.models';
import { toErrorMessage } from '../shared/http-error';
import { IconComponent } from '../shared/icon/icon.component';
import { RetentionNoticeComponent } from '../shared/retention-notice/retention-notice.component';
import { DocumentInputComponent } from './document-input.component';

@Component({
  selector: 'app-setup-interview',
  imports: [RouterLink, FormField, IconComponent, RetentionNoticeComponent, DocumentInputComponent],
  templateUrl: './setup-interview.component.html',
  styleUrl: './setup-interview.component.css',
})
export class SetupInterviewComponent {
  private readonly router = inject(Router);
  private readonly api = inject(InterviewApi);
  private idempotencyKey = crypto.randomUUID();

  protected readonly auth = inject(AuthService);
  protected readonly focusOptions = Object.entries(FOCUS_LABELS);
  protected readonly resume = signal<File | null>(null);
  protected readonly jobDescription = signal<File | null>(null);
  protected readonly preferences = form(
    signal<InterviewPreferences>({ focus: 'Mixed', level: 'Mid', style: 'Friendly', length: 'Full', mode: 'Practice' }),
  );
  protected readonly isLoading = signal(false);
  protected readonly error = signal<string | null>(null);

  constructor() {
    // The key belongs to one set of inputs: a retry has to find the same interview, a changed request must not.
    effect(() => {
      this.resume();
      this.jobDescription();
      this.preferences().value();
      this.idempotencyKey = crypto.randomUUID();
    });
  }

  protected async start(): Promise<void> {
    const resume = this.resume();
    const jobDescription = this.jobDescription();
    if (!resume || !jobDescription) {
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);
    try {
      const preferences = this.preferences().value();
      const sessionId = await this.api.start(resume, jobDescription, preferences, this.idempotencyKey);
      void this.auth.refresh();
      await this.router.navigate(['/interview', sessionId]);
    } catch (error) {
      this.error.set(toErrorMessage(error, 'The interview could not be started.'));
    } finally {
      this.isLoading.set(false);
    }
  }
}
