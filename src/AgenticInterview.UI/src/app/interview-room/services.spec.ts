import { TestBed } from '@angular/core/testing';
import { CameraService } from './camera.service';
import { ProctoringService } from './proctoring.service';
import { SpeechService } from './speech.service';

const setGlobal = (name: string, value: unknown) =>
  Object.defineProperty(window, name, { value, configurable: true, writable: true });
const removeGlobal = (name: string) => Reflect.deleteProperty(window, name);

describe('SpeechService', () => {
  class FakeRecognition {
    static latest: FakeRecognition;
    onresult!: (event: unknown) => void;
    onerror!: (event: { error: string }) => void;
    onend!: () => void;
    start = vi.fn();
    stop = vi.fn();

    constructor() {
      FakeRecognition.latest = this;
    }

    hear(text: string, isFinal = true) {
      this.onresult({ resultIndex: 0, results: [Object.assign([{ transcript: text }], { isFinal })] });
    }
  }

  class FakeUtterance {
    voice: unknown;
    onend!: () => void;
    onerror!: () => void;
    constructor(readonly text: string) {}
  }

  const synthesis = { speak: vi.fn(), cancel: vi.fn(), getVoices: vi.fn((): object[] => []) };
  const spoken = (index: number): FakeUtterance => synthesis.speak.mock.calls[index][0];
  const create = () => TestBed.configureTestingModule({ providers: [SpeechService] }).inject(SpeechService);

  beforeEach(() => {
    vi.useFakeTimers();
    vi.clearAllMocks();
    setGlobal('SpeechRecognition', FakeRecognition);
    setGlobal('SpeechSynthesisUtterance', FakeUtterance);
    setGlobal('speechSynthesis', synthesis);
  });

  afterEach(() => {
    vi.useRealTimers();
    ['SpeechRecognition', 'webkitSpeechRecognition', 'SpeechSynthesisUtterance', 'speechSynthesis'].forEach(
      removeGlobal,
    );
  });

  it('hands over an answer after a pause', () => {
    const answers: string[] = [];
    const speech = create();
    speech.listen((answer) => answers.push(answer));
    expect(speech.isListening()).toBe(true);

    FakeRecognition.latest.hear('I use');
    vi.advanceTimersByTime(3_000);
    FakeRecognition.latest.hear('C sharp');
    FakeRecognition.latest.hear('ignored interim text', false);
    FakeRecognition.latest.hear('  ');
    vi.advanceTimersByTime(4_499);
    expect(answers).toEqual([]);

    vi.advanceTimersByTime(1);
    expect(answers).toEqual(['I use C sharp']);
  });

  it('measures how long somebody spoke and shows what it understood', () => {
    const answers: [string, number][] = [];
    const speech = create();
    speech.listen((answer, seconds) => answers.push([answer, seconds]));

    FakeRecognition.latest.hear('I would', false);
    expect(speech.liveCaption()).toBe('I would');
    vi.advanceTimersByTime(4_000);
    FakeRecognition.latest.hear('I would add an index');
    vi.advanceTimersByTime(3_000);
    FakeRecognition.latest.hear('and measure', false);
    expect(speech.liveCaption()).toBe('I would add an index and measure');
    speech.flush();

    expect(answers).toEqual([['I would add an index', 7]]);
    expect(speech.liveCaption()).toBe('');
  });

  it('gives interviewers their own voice', () => {
    const daniel = { name: 'Google UK English Male', lang: 'en-GB' };
    synthesis.getVoices.mockReturnValueOnce([{ name: 'Jenny Natural', lang: 'en-US' }, daniel]);

    create().speak('Hello', /english male/i);

    expect(spoken(0).voice).toBe(daniel);
  });

  it('keeps waiting after filler words', () => {
    const answers: string[] = [];
    create().listen((answer) => answers.push(answer));

    FakeRecognition.latest.hear('Okay, um...');
    vi.advanceTimersByTime(10_000);
    expect(answers).toEqual([]);

    FakeRecognition.latest.hear('I would add an index.');
    vi.advanceTimersByTime(10_000);
    expect(answers).toEqual(['Okay, um... I would add an index.']);
  });

  it('can be flushed at once, but never sends nothing', () => {
    const answers: string[] = [];
    const speech = create();
    speech.listen((answer) => answers.push(answer));

    speech.flush();
    FakeRecognition.latest.hear('Done');
    speech.flush();
    vi.advanceTimersByTime(10_000);

    expect(answers).toEqual(['Done']);
  });

  it('drops what it hears before anyone listens', () => {
    const speech = create();
    FakeRecognition.latest.hear('Hello');

    expect(() => speech.flush()).not.toThrow();
  });

  it('does not listen to the interviewer', () => {
    const answers: string[] = [];
    const speech = create();
    speech.listen((answer) => answers.push(answer));
    FakeRecognition.latest.hear('half an answer');

    speech.speak('First question?');
    expect([speech.isSpeaking(), speech.isListening()]).toEqual([true, false]);
    expect(FakeRecognition.latest.stop).toHaveBeenCalled();
    FakeRecognition.latest.onend();
    expect(FakeRecognition.latest.start).toHaveBeenCalledTimes(1);

    speech.speak('Second question?');
    spoken(0).onend();
    expect(speech.isSpeaking()).toBe(true);

    spoken(1).onend();
    expect(speech.isListening()).toBe(true);
    expect(FakeRecognition.latest.start).toHaveBeenCalledTimes(2);
    vi.advanceTimersByTime(10_000);
    expect(answers).toEqual([]);
  });

  it('prefers a natural English voice', () => {
    const [german, plain, natural] = [
      { name: 'Katja', lang: 'de-DE' },
      { name: 'David', lang: 'en-US' },
      { name: 'Jenny Natural', lang: 'en-US' },
    ];
    const speech = create();

    for (const voices of [[german, plain, natural], [german, plain], [german]]) {
      synthesis.getVoices.mockReturnValueOnce(voices);
      speech.speak('Hello');
    }

    expect([spoken(0).voice, spoken(1).voice, spoken(2).voice]).toEqual([natural, plain, null]);
  });

  it('restarts recognition when the browser ends it, unless it was denied', () => {
    const speech = create();
    speech.listen(vi.fn());
    const recognition = FakeRecognition.latest;
    recognition.start.mockImplementationOnce(() => {
      throw new Error('already started');
    });

    recognition.onend();
    recognition.onerror({ error: 'no-speech' });
    recognition.onend();
    expect(recognition.start).toHaveBeenCalledTimes(3);

    recognition.onerror({ error: 'not-allowed' });
    recognition.onend();
    expect(recognition.start).toHaveBeenCalledTimes(3);
    expect(speech.isListening()).toBe(false);
  });

  it('falls silent when stopped', () => {
    const speech = create();
    speech.listen(vi.fn());
    speech.speak('Question?');
    speech.stop();
    spoken(0).onend();

    expect([speech.isSpeaking(), speech.isListening()]).toEqual([false, false]);
    expect(synthesis.cancel).toHaveBeenCalledTimes(2);
  });

  it('uses the prefixed API of Chrome', () => {
    removeGlobal('SpeechRecognition');
    setGlobal('webkitSpeechRecognition', FakeRecognition);

    expect(create().isSupported).toBe(true);
  });

  it('does nothing in browsers without speech support', () => {
    removeGlobal('SpeechRecognition');
    removeGlobal('speechSynthesis');
    const speech = create();

    speech.listen(vi.fn());
    speech.speak('Hello');
    speech.stop();

    expect([speech.isSupported, speech.isListening(), speech.isSpeaking()]).toEqual([false, false, false]);
  });

  it('can speak without being able to listen', () => {
    removeGlobal('SpeechRecognition');
    const speech = create();
    speech.listen(vi.fn());

    speech.speak('Hello');
    spoken(0).onerror();

    expect(speech.isSpeaking()).toBe(false);
  });
});

describe('CameraService', () => {
  const track = { stop: vi.fn() };
  const getUserMedia = vi.fn();
  const create = () => TestBed.configureTestingModule({ providers: [CameraService] }).inject(CameraService);

  beforeEach(() => {
    vi.useFakeTimers();
    vi.clearAllMocks();
    getUserMedia.mockResolvedValue({ getTracks: () => [track] });
    Object.defineProperty(navigator, 'mediaDevices', { value: { getUserMedia }, configurable: true });
  });

  afterEach(() => {
    vi.useRealTimers();
    removeGlobal('FaceDetector');
  });

  it('opens and closes camera and microphone', async () => {
    const camera = create();
    expect(await camera.start()).toBe(true);
    expect(camera.isActive()).toBe(true);

    camera.stop();
    camera.stop();
    expect(track.stop).toHaveBeenCalledTimes(1);
    expect(camera.stream()).toBeNull();
  });

  it('turns a camera off again that opens after the page was left', async () => {
    const camera = create();
    const opening = camera.start();
    camera.stop();
    await opening;

    expect(camera.isActive()).toBe(false);
    expect(track.stop).toHaveBeenCalledTimes(1);
  });

  it('reports a denied permission', async () => {
    getUserMedia.mockRejectedValue(new Error('denied'));
    const camera = create();

    expect(await camera.start()).toBe(false);
    expect(camera.isActive()).toBe(false);
  });

  it('notices more than one face', async () => {
    const detect = vi
      .fn()
      .mockResolvedValueOnce([{}])
      .mockRejectedValueOnce(new Error('frame'))
      .mockResolvedValue([{}, {}]);
    setGlobal(
      'FaceDetector',
      class {
        detect = detect;
      },
    );
    const onMultipleFaces = vi.fn();
    const camera = create();

    camera.watchForMultipleFaces(document.createElement('video'), onMultipleFaces);
    await vi.advanceTimersByTimeAsync(6_000);
    expect(onMultipleFaces).not.toHaveBeenCalled();

    await vi.advanceTimersByTimeAsync(3_000);
    expect(onMultipleFaces).toHaveBeenCalledTimes(1);

    camera.stop();
    await vi.advanceTimersByTimeAsync(9_000);
    expect(detect).toHaveBeenCalledTimes(3);
  });

  it('skips face detection where it is not supported', () => {
    create().watchForMultipleFaces(document.createElement('video'), vi.fn());
    expect(vi.getTimerCount()).toBe(0);
  });
});

describe('ProctoringService', () => {
  let proctoring: ProctoringService;
  const report = vi.fn();

  beforeEach(() => {
    vi.useFakeTimers();
    report.mockClear();
    proctoring = TestBed.configureTestingModule({ providers: [ProctoringService] }).inject(ProctoringService);
  });

  afterEach(() => {
    proctoring.stop();
    vi.useRealTimers();
    Reflect.deleteProperty(document, 'hidden');
  });

  it('reports each kind of violation', () => {
    proctoring.start(report);
    const actions = [
      () => document.dispatchEvent(new Event('copy')),
      () => document.dispatchEvent(new Event('paste')),
      () => window.dispatchEvent(new Event('blur')),
      () => {
        Object.defineProperty(document, 'hidden', { value: true, configurable: true });
        document.dispatchEvent(new Event('visibilitychange'));
      },
    ];

    for (const action of actions) {
      action();
      vi.advanceTimersByTime(5_000);
    }

    expect(report.mock.calls.flat()).toEqual(['Copy', 'Paste', 'WindowBlur', 'TabSwitch']);
  });

  it('counts events that belong together once', () => {
    proctoring.start(report);

    window.dispatchEvent(new Event('blur'));
    document.dispatchEvent(new Event('copy'));

    expect(report).toHaveBeenCalledTimes(1);
  });

  it('ignores coming back to the tab', () => {
    proctoring.start(report);
    document.dispatchEvent(new Event('visibilitychange'));

    expect(report).not.toHaveBeenCalled();
  });

  it('is silent before the start and after the end', () => {
    proctoring.start(report);
    proctoring.stop();
    window.dispatchEvent(new Event('blur'));
    proctoring.notify('MultipleFaces');

    expect(report).not.toHaveBeenCalled();
  });
});
