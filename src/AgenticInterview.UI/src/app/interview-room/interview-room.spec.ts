import { Component, input, model, signal } from '@angular/core';
import { ComponentFixture, DeferBlockBehavior, TestBed } from '@angular/core/testing';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { By } from '@angular/platform-browser';
import { provideRouter } from '@angular/router';
import { MonacoEditorModule } from 'ngx-monaco-editor-v2';
import { InterviewApi } from '../interview/interview-api.service';
import { InterviewHub } from '../interview/interview-hub.service';
import { FakeApi, FakeHub, interview, message, settle } from '../testing/fakes';
import { CameraService } from './camera.service';
import { InterviewRoom } from './interview-room';
import { ProctoringService } from './proctoring.service';
import { SpeechService } from './speech.service';

@Component({
  selector: 'ngx-monaco-editor',
  template: '',
  providers: [{ provide: NG_VALUE_ACCESSOR, useExisting: FakeEditor, multi: true }],
})
class FakeEditor {
  readonly options = input<unknown>();
  readonly value = model('');
  writeValue = (value: string) => this.value.set(value);
  registerOnChange = () => undefined;
  registerOnTouched = () => undefined;
}

describe('InterviewRoom', () => {
  const speech = {
    isListening: signal(false),
    isSpeaking: signal(false),
    liveCaption: signal(''),
    listen: vi.fn(),
    speak: vi.fn(),
    flush: vi.fn(),
    stop: vi.fn(),
  };
  const camera = {
    stream: signal<MediaStream | null>(null),
    isActive: signal(false),
    start: vi.fn(async () => true),
    stop: vi.fn(),
    watchForMultipleFaces: vi.fn(),
  };
  const proctoring = { start: vi.fn(), stop: vi.fn(), notify: vi.fn() };

  let hub: FakeHub;
  let api: FakeApi;
  let fixture: ComponentFixture<InterviewRoom>;

  const page = () => fixture.nativeElement as HTMLElement;
  const text = () => page().textContent!.replace(/\s+/g, ' ');
  const button = (label: string) =>
    [...page().querySelectorAll('button')].find((candidate) => candidate.textContent!.includes(label))!;
  const refresh = async () => {
    await settle();
    await fixture.whenStable();
  };
  const click = async (label: string) => {
    button(label).click();
    await refresh();
  };

  beforeEach(() => {
    vi.clearAllMocks();
    camera.isActive.set(false);
    speech.isListening.set(false);
    speech.isSpeaking.set(false);
    speech.liveCaption.set('');
    hub = new FakeHub();
    api = new FakeApi();
    api.get.mockResolvedValue(interview({ status: 'NotStarted' }));
  });

  async function open(): Promise<void> {
    TestBed.configureTestingModule({
      deferBlockBehavior: DeferBlockBehavior.Playthrough,
      providers: [
        provideRouter([]),
        { provide: InterviewHub, useValue: hub },
        { provide: InterviewApi, useValue: api },
      ],
    }).overrideComponent(InterviewRoom, {
      remove: { imports: [MonacoEditorModule] },
      add: {
        imports: [FakeEditor],
        providers: [
          { provide: SpeechService, useValue: speech },
          { provide: CameraService, useValue: camera },
          { provide: ProctoringService, useValue: proctoring },
        ],
      },
    });
    fixture = TestBed.createComponent(InterviewRoom);
    fixture.componentRef.setInput('sessionId', 'session-1');
    await refresh();
  }

  async function start(): Promise<void> {
    await open();
    camera.isActive.set(true);
    await refresh();
    api.get.mockResolvedValue(interview());
    await click('Start Interview');
  }

  it('asks for camera and microphone first', async () => {
    await open();
    camera.start.mockResolvedValueOnce(false);
    await click('Allow Access');
    expect(text()).toContain('Access was denied');

    await click('Allow Access');
    expect(text()).not.toContain('Access was denied');
    expect(hub.connect).not.toHaveBeenCalled();
  });

  it('starts listening and proctoring once connected', async () => {
    await start();

    expect(hub.join).toHaveBeenCalledWith('session-1');
    expect(text()).toContain('Ada · Developer · up to 30 min');

    speech.listen.mock.calls[0][0]('spoken answer', 12);
    proctoring.start.mock.calls[0][0]('Paste');
    camera.watchForMultipleFaces.mock.calls[0][1]();
    expect(hub.answer).toHaveBeenCalledWith('session-1', {
      id: expect.any(String),
      text: 'spoken answer',
      spokenSeconds: 12,
    });
    expect(hub.reportViolation).toHaveBeenCalledWith('session-1', 'Paste');
    expect(proctoring.notify).toHaveBeenCalledWith('MultipleFaces');
  });

  it('can be started again after a failed connection', async () => {
    hub.connect.mockRejectedValueOnce(new Error('offline'));
    await start();
    expect(text()).toContain('could not connect');
    expect(proctoring.start).not.toHaveBeenCalled();

    await click('Start Interview');
    expect(proctoring.start).toHaveBeenCalled();
  });

  it('shows the conversation and reads only the interviewers aloud', async () => {
    await start();

    hub.handlers.messagePosted(message('Technical Interviewer', 'What is a struct?'));
    await refresh();
    hub.handlers.messagePosted(message('Candidate', 'A value type.'));
    hub.handlers.messagePosted(message('Proctor', 'Warning 1 of 3'));
    await refresh();

    expect(page().querySelectorAll('.message.agent:not(.thinking)')).toHaveLength(2);
    expect(page().querySelectorAll('.message.candidate')).toHaveLength(1);
    expect(text()).toContain('Maya Technical Interviewer');
    expect(speech.speak.mock.calls).toEqual([['What is a struct?', expect.any(RegExp)]]);

    await click('Repeat');
    expect(speech.speak).toHaveBeenCalledTimes(2);
  });

  it('sends typed answers and keeps them if sending fails', async () => {
    await start();
    const field = page().querySelector<HTMLInputElement>('input[name=answer]')!;
    const submit = async (value: string) => {
      field.value = value;
      field.dispatchEvent(new Event('input'));
      page().querySelector('form')!.dispatchEvent(new Event('submit'));
      await refresh();
    };

    await submit('  ');
    expect(hub.answer).not.toHaveBeenCalled();

    hub.answer.mockRejectedValueOnce(new Error('HubException: Please wait.'));
    await submit('My answer');
    expect(text()).toContain('Please wait.');
    expect(field.value).toBe('My answer');

    await submit(' My answer ');
    expect(hub.answer).toHaveBeenLastCalledWith(
      'session-1',
      expect.objectContaining({ text: 'My answer', spokenSeconds: null }),
    );
    expect(field.value).toBe('');
  });

  it('submits the code from the editor', async () => {
    await start();
    await click('Submit code');

    expect(hub.submitCode).toHaveBeenCalledWith(
      'session-1',
      expect.any(String),
      expect.stringContaining('class Solution'),
    );
  });

  it('switches the language without losing code', async () => {
    await start();
    const editor = fixture.debugElement.query(By.directive(FakeEditor)).componentInstance as FakeEditor;
    const language = page().querySelector<HTMLSelectElement>('#language')!;
    const choose = async (name: string) => {
      language.value = name;
      language.dispatchEvent(new Event('change'));
      await refresh();
    };

    await choose('Python');
    expect(editor.value()).toContain('def solution');
    expect(editor.options()).toMatchObject({ language: 'python' });

    fixture.componentInstance['code'].set('print(42)');
    await choose('Go');
    await click('Submit code');
    expect(hub.submitCode).toHaveBeenCalledWith('session-1', expect.any(String), 'print(42)');
  });

  it('offers help and shows that the interviewer is thinking', async () => {
    await start();
    await click('Give me a hint');
    await click('Rephrase');
    await click('Skip');
    expect(hub.askForHelp.mock.calls.map((call) => (call as unknown[])[2])).toEqual(['Hint', 'Clarification', 'Skip']);

    hub.handlers.messagePosted(message('Candidate', 'It depends.'));
    await refresh();
    expect(text()).toContain('Thinking about your answer');
    expect(button('Skip').disabled).toBe(true);

    speech.liveCaption.set('And also');
    await refresh();
    expect(page().querySelector('.caption')!.textContent).toBe('And also');
  });

  it('lets people practice without camera and proctoring', async () => {
    const practice = { ...interview().configuration, mode: 'Practice' as const };
    api.get.mockResolvedValue(interview({ status: 'NotStarted', configuration: practice }));
    await open();
    expect(text()).toContain('This is practice');

    await click('Start Interview');
    expect(speech.listen).toHaveBeenCalled();
    expect(proctoring.start).not.toHaveBeenCalled();
  });

  it('shows whose turn it is', async () => {
    await start();
    expect(text()).toContain('Type your answer below');

    speech.isListening.set(true);
    await refresh();
    expect(text()).toContain('Speak your answer');
    await click('Done answering');
    expect(speech.flush).toHaveBeenCalled();

    speech.isSpeaking.set(true);
    await refresh();
    expect(text()).toContain('The interviewer is speaking');
  });

  it('shows warnings and a lost connection', async () => {
    await start();
    hub.handlers.strikeRecorded(1, 3);
    hub.handlers.disconnected();
    await refresh();

    expect(text()).toContain('Warnings: 1 of 3');
    expect(text()).toContain('connection was lost');
  });

  it('shows the result and releases the devices', async () => {
    await start();
    await click('Finish interview');
    expect(hub.finish).toHaveBeenCalled();

    const evaluation = { technicalScore: 90, behavioralScore: 80, compositeScore: 87, recommendation: 'Hire.' };
    api.get.mockResolvedValue(interview({ status: 'Completed', evaluation }));
    hub.handlers.statusChanged('Completed', null);
    await refresh();

    expect(text()).toContain('87/100');
    expect(page().querySelector('[href="/interviews/session-1"]')).not.toBeNull();
    expect(page().querySelector('a[download]')!.getAttribute('href')).toBe('/api/interviews/session-1/report');
    expect([speech.stop, camera.stop, proctoring.stop].every((stop) => stop.mock.calls.length > 0)).toBe(true);
  });

  it('opens an interview that is already over with its result', async () => {
    api.get.mockResolvedValue(interview({ status: 'Completed' }));
    await open();
    expect(text()).toContain('evaluation is not available');
  });

  it('explains a termination', async () => {
    api.get.mockResolvedValue(interview({ status: 'Terminated', terminationReason: 'Too many strikes.' }));
    await open();
    expect(page().querySelector('[role=dialog]')!.textContent).toContain('Too many strikes.');
  });

  it('stays usable when the interview cannot be loaded, and disconnects at the end', async () => {
    api.get.mockRejectedValue(new Error('404'));
    await open();
    expect(text()).toContain('Allow Access');

    fixture.destroy();
    expect(hub.disconnect).toHaveBeenCalled();
  });
});
