import { TestBed } from '@angular/core/testing';
import { FakeApi, FakeHub, interview, message, settle } from '../testing/fakes';
import { InterviewApi } from './interview-api.service';
import { InterviewHub } from './interview-hub.service';
import { InterviewStore } from './interview.store';

describe('InterviewStore', () => {
  let hub: FakeHub;
  let api: FakeApi;
  let store: InstanceType<typeof InterviewStore>;

  beforeEach(() => {
    hub = new FakeHub();
    api = new FakeApi();
    TestBed.configureTestingModule({
      providers: [InterviewStore, { provide: InterviewHub, useValue: hub }, { provide: InterviewApi, useValue: api }],
    });
    store = TestBed.inject(InterviewStore);
  });

  it('starts empty', () => {
    expect(store.status()).toBe('NotStarted');
    expect(store.hasEnded()).toBe(false);
  });

  it('enters an interview and loads what happened so far', async () => {
    api.getMessages.mockResolvedValue([message('Moderator', 'Welcome')]);

    await store.enter('session-1');

    expect(hub.join).toHaveBeenCalledWith('session-1');
    expect(store.isConnected()).toBe(true);
    expect(store.status()).toBe('InProgress');
    expect(store.messages().map(({ content }) => content)).toEqual(['Welcome']);
  });

  it('does not repeat messages that arrive while the history is loading', async () => {
    const greeting = message('Moderator', 'Welcome');
    const question = message('Moderator', 'And you are?');
    api.getMessages.mockImplementation(async () => {
      hub.handlers.messagePosted(greeting);
      hub.handlers.messagePosted(question);
      return [greeting];
    });

    await store.enter('session-1');

    expect(store.messages()).toEqual([greeting, question]);
  });

  it('shows recruiters the current code and summary', async () => {
    api.get.mockResolvedValue(interview({ recruiterView: { candidateCode: 'code', summary: 'summary' } }));

    await store.observe('session-1');
    expect(hub.observe).toHaveBeenCalledWith('session-1');
    expect([store.code(), store.summary()]).toEqual(['code', 'summary']);

    hub.handlers.codeUpdated('new code');
    hub.handlers.summaryUpdated('new summary');
    expect([store.code(), store.summary()]).toEqual(['new code', 'new summary']);
  });

  it('follows strikes and the end of the interview', async () => {
    await store.enter('session-1');

    hub.handlers.strikeRecorded(2, 3);
    expect(store.interview()!.strikeCount).toBe(2);

    const evaluation = { technicalScore: 80, behavioralScore: 80, compositeScore: 80, recommendation: 'Hire' };
    api.get.mockResolvedValue(interview({ status: 'Completed', evaluation }));
    hub.handlers.statusChanged('Completed', null);
    expect(store.hasEnded()).toBe(true);

    await settle();
    expect(store.interview()!.evaluation).toEqual(evaluation);
  });

  it('ignores changes before the interview is loaded', async () => {
    api.get.mockImplementation(async () => {
      hub.handlers.strikeRecorded(1, 3);
      return interview();
    });

    await store.enter('session-1');

    expect(store.interview()!.strikeCount).toBe(0);
  });

  it('subscribes again after a reconnect', async () => {
    await store.enter('session-1');
    hub.handlers.disconnected();
    expect(store.connection()).toBe('disconnected');

    hub.handlers.reconnected();
    await settle();

    expect(hub.join).toHaveBeenCalledTimes(2);
    expect(store.isConnected()).toBe(true);
  });

  it('ignores late answers for an interview that is no longer selected', async () => {
    let answerFirst!: (value: ReturnType<typeof interview>) => void;
    api.get.mockReturnValueOnce(new Promise((resolve) => (answerFirst = resolve)));
    const first = store.observe('session-1');
    await settle();
    const previous = hub.handlers;

    api.get.mockResolvedValue(interview({ sessionId: 'session-2', candidateName: 'Grace' }));
    await store.observe('session-2');
    answerFirst(interview());
    await first;
    previous.messagePosted(message('Candidate', 'Meant for the first interview'));
    previous.disconnected();

    expect(store.interview()!.candidateName).toBe('Grace');
    expect(store.messages()).toEqual([]);
    expect(store.isConnected()).toBe(true);
  });

  it('does not subscribe if another interview was opened while connecting', async () => {
    let connected!: () => void;
    hub.connect.mockReturnValueOnce(new Promise<void>((resolve) => (connected = resolve)));
    const first = store.observe('session-1');
    await store.observe('session-2');
    connected();
    await first;

    expect(hub.observe.mock.calls).toEqual([['session-2']]);
  });

  it('reports a failed connection', async () => {
    hub.connect.mockRejectedValueOnce(new Error('offline'));
    await store.enter('session-1');
    expect(store.connection()).toBe('failed');

    hub.join.mockRejectedValueOnce(new Error('not running'));
    await store.enter('session-1');
    expect(store.connection()).toBe('failed');

    api.get.mockRejectedValueOnce(new Error('not found'));
    await store.enter('session-1');
    expect(store.connection()).toBe('failed');
  });

  it('still shows the result when the interview ended during an interruption', async () => {
    hub.join.mockRejectedValue(new Error('not running'));
    api.get.mockResolvedValue(interview({ status: 'Terminated' }));

    await store.enter('session-1');

    expect(store.isConnected()).toBe(true);
    expect(store.hasEnded()).toBe(true);
  });

  it('forwards actions of the candidate and the recruiter', async () => {
    await store.enter('session-1');

    expect(await store.answer('text')).toBe(true);
    await store.submitCode('code');
    await store.askForHelp('Skip');
    await store.reportViolation('Copy');
    await store.finish();
    await store.terminate('No-show');
    await store.leave();

    expect(hub.answer).toHaveBeenCalledWith('session-1', { id: expect.any(String), text: 'text', spokenSeconds: null });
    expect(hub.submitCode).toHaveBeenCalledWith('session-1', expect.any(String), 'code');
    expect(hub.askForHelp).toHaveBeenCalledWith('session-1', expect.any(String), 'Skip');
    expect(hub.reportViolation).toHaveBeenCalledWith('session-1', 'Copy');
    expect(hub.finish).toHaveBeenCalledWith('session-1');
    expect(api.terminate).toHaveBeenCalledWith('session-1', 'No-show');
    expect(hub.disconnect).toHaveBeenCalled();
  });

  it('does nothing without a running interview', async () => {
    expect(await store.answer('text')).toBe(false);

    api.get.mockResolvedValue(interview({ status: 'Completed' }));
    await store.load('session-1');
    expect(await store.answer('text')).toBe(false);
    expect(hub.answer).not.toHaveBeenCalled();
  });

  it('explains why an action failed until the next one succeeds', async () => {
    await store.enter('session-1');

    hub.answer.mockRejectedValueOnce(new Error("Failed to invoke 'Answer'. HubException: Please wait."));
    expect(await store.answer('text')).toBe(false);
    expect(store.error()).toBe('Please wait.');

    api.terminate.mockRejectedValueOnce('odd');
    await store.terminate('No-show');
    expect(store.error()).toBe('Unknown error');

    await store.answer('text');
    expect(store.error()).toBeNull();
  });

  it('sends an answer again with the same id while the connection is interrupted', async () => {
    await store.enter('session-1');
    vi.useFakeTimers();
    try {
      hub.answer.mockRejectedValueOnce(new Error('Connection lost')).mockRejectedValueOnce(new Error('Not connected'));
      const answered = store.answer('text');
      await vi.runAllTimersAsync();
      expect(await answered).toBe(true);

      const ids = hub.answer.mock.calls.map((call) => (call as unknown as [string, { id: string }])[1].id);
      expect(ids).toHaveLength(3);
      expect(new Set(ids).size).toBe(1);

      hub.answer.mockRejectedValue(new Error('Connection lost'));
      const failed = store.answer('text');
      await vi.runAllTimersAsync();
      expect(await failed).toBe(false);
      expect(hub.answer).toHaveBeenCalledTimes(7);
    } finally {
      vi.useRealTimers();
    }
  });

  it('knows when the interviewer has to answer', async () => {
    await store.enter('session-1');
    expect(store.isThinking()).toBe(false);

    hub.handlers.messagePosted(message('Candidate', 'It depends.'));
    hub.handlers.messagePosted(message('Proctor', 'Warning 1 of 3'));
    expect(store.isThinking()).toBe(true);

    hub.handlers.messagePosted(message('Technical Interviewer', 'On what?'));
    expect(store.isThinking()).toBe(false);
  });
});
