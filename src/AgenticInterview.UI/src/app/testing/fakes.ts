import { Interview, TranscriptEntry } from '../interview/interview.models';
import { InterviewHubHandlers } from '../interview/interview-hub.service';
import { User } from '../auth/auth.service';
import { vi } from 'vitest';

export const user = (changes: Partial<User> = {}): User => ({
  id: 'user-1',
  email: 'ada@example.com',
  displayName: 'Ada',
  role: 'Candidate',
  tier: 'Free',
  showAds: true,
  remainingInterviewsToday: 3,
  ...changes,
});

export const interview = (changes: Partial<Interview> = {}): Interview => ({
  sessionId: 'session-1',
  candidateName: 'Ada',
  jobTitle: 'Developer',
  status: 'InProgress',
  strikeCount: 0,
  configuration: {
    focus: 'Mixed',
    level: 'Mid',
    style: 'Friendly',
    length: 'Full',
    mode: 'Exam',
    durationMinutes: 30,
    strikeLimit: 3,
  },
  startedAtUtc: '2026-03-10T09:00:00Z',
  terminationReason: null,
  evaluation: null,
  recruiterView: null,
  ...changes,
});

export const message = (speaker: string, content: string, changes: Partial<TranscriptEntry> = {}): TranscriptEntry => ({
  speaker,
  content,
  occurredAtUtc: '2026-03-10T09:00:00Z',
  audience: 'Everyone',
  ...changes,
});

/** Stands in for the SignalR connection; `handlers` lets a test play the server. */
export class FakeHub {
  handlers!: InterviewHubHandlers;

  readonly connect = vi.fn(async (handlers: InterviewHubHandlers) => {
    this.handlers = handlers;
  });
  readonly disconnect = vi.fn(async () => undefined);
  readonly join = vi.fn(async () => undefined);
  readonly observe = vi.fn(async () => undefined);
  readonly answer = vi.fn(async () => undefined);
  readonly submitCode = vi.fn(async () => undefined);
  readonly askForHelp = vi.fn(async () => undefined);
  readonly reportViolation = vi.fn(async () => undefined);
  readonly finish = vi.fn(async () => undefined);
}

export class FakeApi {
  readonly start = vi.fn(async () => 'session-1');
  readonly get = vi.fn(async () => interview());
  readonly getMessages = vi.fn(async (): Promise<TranscriptEntry[]> => []);
  readonly getActive = vi.fn(async (): Promise<unknown[]> => []);
  readonly terminate = vi.fn(async () => undefined);
  readonly delete = vi.fn(async () => undefined);
  readonly reportUrl = vi.fn((id: string) => `/api/interviews/${id}/report`);
}

/** Lets pending promises and the change detection they trigger complete. */
export const settle = () => new Promise((resolve) => setTimeout(resolve));
