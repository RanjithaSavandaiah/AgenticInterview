import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FOCUS_LABELS, InterviewSummary } from '../interview/interview.models';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';
import { RetentionNoticeComponent } from '../shared/retention-notice/retention-notice.component';

const CHART = { width: 600, height: 160 };

/** The interviews of the signed-in user and how the scores develop. */
@Component({
  selector: 'app-progress',
  imports: [DatePipe, RouterLink, SiteHeaderComponent, SiteFooterComponent, RetentionNoticeComponent],
  templateUrl: './progress.component.html',
  styleUrl: './progress.component.css',
})
export class ProgressComponent {
  protected readonly history = httpResource<InterviewSummary[]>(() => '/api/interviews');
  protected readonly interviews = computed(() => (this.history.hasValue() ? this.history.value() : []));
  protected readonly focusLabels = FOCUS_LABELS;
  protected readonly chart = CHART;

  /** Scores from the oldest to the newest interview, placed in the chart. */
  protected readonly points = computed(() => {
    const scores = this.interviews()
      .flatMap(({ evaluation }) => (evaluation ? [evaluation.compositeScore] : []))
      .toReversed();
    const step = CHART.width / Math.max(1, scores.length - 1);
    return scores.map((score, index) => ({ score, x: index * step, y: CHART.height * (1 - score / 100) }));
  });

  protected readonly line = computed(() =>
    this.points()
      .map(({ x, y }) => `${x},${y}`)
      .join(' '),
  );
}
