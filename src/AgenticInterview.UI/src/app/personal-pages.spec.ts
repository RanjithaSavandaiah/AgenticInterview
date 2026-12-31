import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { AccountComponent } from './account/account.component';
import { AuthService } from './auth/auth.service';
import { DebriefComponent } from './debrief/debrief.component';
import { Debrief, InterviewSummary } from './interview/interview.models';
import { ProgressComponent } from './progress/progress.component';
import { interview, message, settle, user } from './testing/fakes';

describe('Personal pages', () => {
  const auth = {
    user: signal(user()),
    isLoggedIn: signal(true),
    isRecruiter: signal(false),
    deleteAccount: vi.fn(async (): Promise<void> => undefined),
  };
  let http: HttpTestingController;
  let page: HTMLElement;

  const text = (selector = 'main') => page.querySelector(selector)?.textContent.replace(/\s+/g, ' ').trim();

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClientTesting(), { provide: AuthService, useValue: auth }],
    });
    http = TestBed.inject(HttpTestingController);
    vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
  });

  async function show<T>(fixture: ComponentFixture<T>): Promise<void> {
    page = fixture.nativeElement;
    fixture.detectChanges();
    await settle();
  }

  describe('Feedback', () => {
    let fixture: ComponentFixture<DebriefComponent>;

    const debrief = (changes: Partial<Debrief> = {}): Debrief => ({
      interview: interview({
        status: 'Completed',
        evaluation: { technicalScore: 82, behavioralScore: null, compositeScore: 82, recommendation: 'Solid.' },
      }),
      answers: [
        {
          number: 2,
          question: 'Why Kafka?',
          answer: 'To replay events.',
          score: 74,
          feedback: 'Add a number.',
          quote: 'replay events',
          strongerAnswer: 'We replay a day in ten minutes.',
        },
        {
          number: 3,
          question: 'And?',
          answer: '-',
          score: 10,
          feedback: 'Short.',
          quote: null,
          strongerAnswer: 'More.',
        },
      ],
      learningPoints: [
        { kind: 'PracticeTopic', text: 'Ordering' },
        { kind: 'Strength', text: 'Clear' },
      ],
      delivery: {
        answers: 2,
        averageWordsPerAnswer: 40,
        wordsPerMinute: 130,
        fillerWords: [
          { word: 'um', count: 1 },
          { word: 'basically', count: 4 },
        ],
      },
      agentNotes: [message('Fact Checker', 'Not quite right.')],
      deletedAfterUtc: '2026-04-09T09:00:00Z',
      ...changes,
    });

    async function open(answer: (request: ReturnType<HttpTestingController['expectOne']>) => void): Promise<void> {
      fixture = TestBed.createComponent(DebriefComponent);
      fixture.componentRef.setInput('sessionId', 'session-1');
      await show(fixture);
      answer(http.expectOne('/api/interviews/session-1/debrief'));
      await settle();
      await fixture.whenStable();
    }

    it('explains every answer', async () => {
      await open((request) => request.flush(debrief()));

      expect(text('.scores')).toBe('Overall82Technical82');
      expect([...page.querySelectorAll('.points h2')].map((title) => title.textContent)).toEqual([
        'What went well',
        'What to practice next',
      ]);
      expect(text('article')).toContain('74/100');
      expect(text('blockquote')).toBe('replay events');
      expect(page.querySelectorAll('blockquote')).toHaveLength(1);
      expect(text('.delivery')).toContain('130 words per minute, which is easy to follow');
      expect(text('.delivery')).toContain('"um" 1 time.');
      expect(text('.delivery')).toContain('"basically" 4 times.');
      expect(text('.notes')).toBe('Fact Checker: Not quite right.');
      expect(text()).toContain('until April 9, 2026');
    });

    it.each([
      [90, 'rather slow'],
      [200, 'fast'],
    ])('comments on a pace of %s', async (wordsPerMinute, expected) => {
      await open((request) =>
        request.flush(debrief({ delivery: { answers: 1, averageWordsPerAnswer: 5, wordsPerMinute, fillerWords: [] } })),
      );
      expect(text('.delivery')).toContain(expected);
      expect(text('.delivery')).toContain('No filler words');
    });

    it('copes with an interview that has no result', async () => {
      const empty = { answers: 0, averageWordsPerAnswer: 0, wordsPerMinute: null, fillerWords: [] };
      await open((request) =>
        request.flush(
          debrief({
            interview: interview({ terminationReason: 'Too many strikes.' }),
            answers: [],
            learningPoints: [],
            agentNotes: [],
            delivery: empty,
          }),
        ),
      );
      expect(text()).toContain('Too many strikes.');
      expect(page.querySelector('article')).toBeNull();
    });

    it('says when there is nothing to show', async () => {
      await open((request) => request.flush(null, { status: 409, statusText: 'Conflict' }));
      expect(text('[role=alert]')).toContain('There is no feedback');
    });

    it('can be deleted after a confirmation', async () => {
      const confirm = vi.spyOn(window, 'confirm').mockReturnValueOnce(false).mockReturnValue(true);
      await open((request) => request.flush(debrief()));
      const remove = page.querySelector<HTMLButtonElement>('.actions button')!;

      remove.click();
      http.expectNone({ method: 'DELETE' });

      remove.click();
      http.expectOne({ method: 'DELETE' }).flush(null, { status: 500, statusText: 'Error' });
      await settle();
      await fixture.whenStable();
      expect(text('.error')).toContain('server');

      remove.click();
      http.expectOne({ method: 'DELETE' }).flush(null);
      await settle();
      expect(confirm).toHaveBeenCalledTimes(3);
      expect(TestBed.inject(Router).navigateByUrl).toHaveBeenCalledWith('/progress');
    });
  });

  describe('Progress', () => {
    const summary = (sessionId: string, compositeScore?: number, changes: Partial<InterviewSummary> = {}) => ({
      sessionId,
      jobTitle: 'Developer',
      status: 'Completed',
      focus: 'Coding',
      createdAtUtc: '2026-03-10T09:00:00Z',
      deletedAfterUtc: '2026-04-09T09:00:00Z',
      evaluation: compositeScore === undefined ? null : { compositeScore },
      ...changes,
    });

    async function open(answer: (request: ReturnType<HttpTestingController['expectOne']>) => void): Promise<void> {
      const fixture = TestBed.createComponent(ProgressComponent);
      await show(fixture);
      answer(http.expectOne('/api/interviews'));
      await settle();
      await fixture.whenStable();
    }

    it('shows how the scores develop', async () => {
      await open((request) =>
        request.flush([
          summary('3', 80),
          summary('2'),
          summary('1', 60),
          summary('0', undefined, { status: 'NotStarted' }),
        ]),
      );

      expect(text('figcaption')).toContain('from 60 in the first to 80 in the latest');
      expect(page.querySelector('polyline')!.getAttribute('points')).toBe('0,64 600,31.999999999999993');
      const links = [...page.querySelectorAll('.history a')].map((link) => link.getAttribute('href'));
      expect(links).toEqual(['/interviews/3', '/interviews/2', '/interviews/1', '/interview/0']);
      expect(text('.history')).toContain('No score');
    });

    it('encourages beginners', async () => {
      await open((request) => request.flush([]));
      expect(text('.history')).toContain('You have not taken an interview yet');
      expect(page.querySelector('figure')).toBeNull();
    });

    it('explains an error', async () => {
      await open((request) => request.flush(null, { status: 500, statusText: 'Error' }));
      expect(text('[role=alert]')).toContain('could not be loaded');
      expect(text('.history')).toBe('');
    });
  });

  it('An account can be deleted with the password', async () => {
    const fixture = TestBed.createComponent(AccountComponent);
    await show(fixture);
    expect(text()).toContain('ada@example.com');
    const submit = async (password: string) => {
      const field = page.querySelector<HTMLInputElement>('#password')!;
      field.value = password;
      field.dispatchEvent(new Event('input'));
      page.querySelector('form')!.dispatchEvent(new Event('submit'));
      await settle();
      await fixture.whenStable();
    };

    await submit('');
    expect(text('.field-error')).toContain('enter your password');

    auth.deleteAccount.mockRejectedValueOnce(new Error('wrong'));
    await submit('wrong');
    expect(text('.error-message')).toContain('could not be deleted');

    await submit('secret');
    expect(auth.deleteAccount).toHaveBeenLastCalledWith('secret');
    expect(TestBed.inject(Router).navigateByUrl).toHaveBeenCalledWith('/');
  });
});
