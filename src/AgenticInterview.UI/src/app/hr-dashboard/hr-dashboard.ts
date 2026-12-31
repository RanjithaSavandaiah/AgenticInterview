import { DatePipe } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { InterviewApi } from '../interview/interview-api.service';
import { ActiveInterview } from '../interview/interview.models';
import { InterviewStore } from '../interview/interview.store';
import { toErrorMessage } from '../shared/http-error';
import { IconComponent } from '../shared/icon/icon.component';

@Component({
  selector: 'app-hr-dashboard',
  imports: [DatePipe, FormsModule, IconComponent],
  providers: [InterviewStore],
  templateUrl: './hr-dashboard.html',
  styleUrl: './hr-dashboard.css',
})
export class HrDashboard {
  private readonly api = inject(InterviewApi);

  protected readonly store = inject(InterviewStore);
  protected readonly interviews = signal<ActiveInterview[]>([]);
  protected readonly loadError = signal<string | null>(null);
  protected readonly terminationReason = signal('');

  constructor() {
    void this.refresh();
    inject(DestroyRef).onDestroy(() => void this.store.leave());
  }

  protected async refresh(): Promise<void> {
    try {
      this.interviews.set(await this.api.getActive());
      this.loadError.set(null);
    } catch (error) {
      this.loadError.set(toErrorMessage(error, 'The interviews could not be loaded.'));
    }
  }

  protected async terminate(): Promise<void> {
    if (await this.store.terminate(this.terminationReason().trim())) {
      this.terminationReason.set('');
      await this.refresh();
    }
  }
}
