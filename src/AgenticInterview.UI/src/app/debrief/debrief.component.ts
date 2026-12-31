import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { InterviewApi } from '../interview/interview-api.service';
import { Debrief, FOCUS_LABELS } from '../interview/interview.models';
import { toErrorMessage } from '../shared/http-error';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';
import { RetentionNoticeComponent } from '../shared/retention-notice/retention-notice.component';

/** A range that is comfortable to listen to. */
const PACE = { slow: 110, fast: 170 };

/** Detailed feedback after an interview. */
@Component({
  selector: 'app-debrief',
  imports: [DatePipe, RouterLink, SiteHeaderComponent, SiteFooterComponent, RetentionNoticeComponent],
  templateUrl: './debrief.component.html',
  styleUrl: './debrief.component.css',
})
export class DebriefComponent {
  private readonly api = inject(InterviewApi);
  private readonly router = inject(Router);

  readonly sessionId = input.required<string>();

  protected readonly debrief = httpResource<Debrief>(() => `/api/interviews/${this.sessionId()}/debrief`);
  protected readonly focusLabels = FOCUS_LABELS;
  protected readonly reportUrl = computed(() => this.api.reportUrl(this.sessionId()));
  protected readonly error = signal<string | null>(null);

  protected readonly learningPoints = computed(() => {
    const points = this.debrief.hasValue() ? this.debrief.value().learningPoints : [];
    return [
      { title: 'What went well', kind: 'Strength' },
      { title: 'What to improve', kind: 'Improvement' },
      { title: 'What to practice next', kind: 'PracticeTopic' },
    ]
      .map(({ title, kind }) => ({
        title,
        texts: points.filter((point) => point.kind === kind).map(({ text }) => text),
      }))
      .filter(({ texts }) => texts.length > 0);
  });

  protected describePace(wordsPerMinute: number): string {
    if (wordsPerMinute < PACE.slow) {
      return 'rather slow; shorter pauses would keep attention';
    }
    return wordsPerMinute > PACE.fast ? 'fast; pause after important points' : 'easy to follow';
  }

  protected async remove(): Promise<void> {
    if (!confirm('Delete this interview with its transcript and feedback? This cannot be undone.')) {
      return;
    }
    try {
      await this.api.delete(this.sessionId());
      await this.router.navigateByUrl('/progress');
    } catch (error) {
      this.error.set(toErrorMessage(error, 'The interview could not be deleted.'));
    }
  }
}
