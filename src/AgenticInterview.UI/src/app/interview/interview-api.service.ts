import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { ActiveInterview, Interview, InterviewPreferences, TranscriptEntry } from './interview.models';

@Service()
export class InterviewApi {
  private readonly http = inject(HttpClient);

  /** `idempotencyKey` makes it safe to send the same request again after a network failure. */
  async start(
    resume: File,
    jobDescription: File,
    preferences: InterviewPreferences,
    idempotencyKey: string,
  ): Promise<string> {
    const form = new FormData();
    form.append('resume', resume);
    form.append('jobDescription', jobDescription);
    Object.entries(preferences).forEach(([name, value]) => form.append(name, value));

    const headers = { 'X-Idempotency-Key': idempotencyKey };
    const { sessionId } = await firstValueFrom(
      this.http.post<{ sessionId: string }>('/api/interviews', form, { headers }),
    );
    return sessionId;
  }

  get(sessionId: string): Promise<Interview> {
    return firstValueFrom(this.http.get<Interview>(`/api/interviews/${sessionId}`));
  }

  async delete(sessionId: string): Promise<void> {
    await firstValueFrom(this.http.delete(`/api/interviews/${sessionId}`));
  }

  getMessages(sessionId: string): Promise<TranscriptEntry[]> {
    return firstValueFrom(this.http.get<TranscriptEntry[]>(`/api/interviews/${sessionId}/messages`));
  }

  getActive(): Promise<ActiveInterview[]> {
    return firstValueFrom(this.http.get<ActiveInterview[]>('/api/interviews/active'));
  }

  async terminate(sessionId: string, reason: string): Promise<void> {
    await firstValueFrom(this.http.post(`/api/interviews/${sessionId}/terminate`, { reason }));
  }

  reportUrl(sessionId: string): string {
    return `/api/interviews/${sessionId}/report`;
  }
}
