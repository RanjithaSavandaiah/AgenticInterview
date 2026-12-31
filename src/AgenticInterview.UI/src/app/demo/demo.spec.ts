import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from '../app.routes';
import { Span } from './demo-run';
import { LiveDemoComponent } from './live-demo.component';
import { ResponsiveDemoComponent } from './responsive-demo.component';
import { TraceViewComponent } from './trace-view.component';

const span = (id: string, parentId: string | null, name: string, start: number, changes: Partial<Span> = {}): Span => ({
  id,
  parentId,
  name,
  start,
  duration: 10,
  tags: {},
  ...changes,
});

class FakeEventSource extends EventTarget {
  static latest: FakeEventSource;
  onerror?: () => void;
  readonly close = vi.fn();

  constructor(readonly url: string) {
    super();
    FakeEventSource.latest = this;
  }

  send(type: string, data: object): void {
    this.dispatchEvent(new MessageEvent(type, { data: JSON.stringify(data) }));
  }
}

const text = (root: Element, selector: string) =>
  [...root.querySelectorAll(selector)].map((element) => element.textContent!.replace(/\s+/g, ' ').trim());

describe('Live demo', () => {
  let fixture: ComponentFixture<LiveDemoComponent>;
  let page: HTMLElement;
  const source = () => FakeEventSource.latest;

  async function play(): Promise<void> {
    page.querySelector<HTMLButtonElement>('.play')!.click();
    await fixture.whenStable();
  }

  beforeEach(async () => {
    vi.stubGlobal('EventSource', FakeEventSource);
    fixture = TestBed.createComponent(LiveDemoComponent);
    page = fixture.nativeElement;
    await fixture.whenStable();
  });

  afterEach(() => vi.unstubAllGlobals());

  it('shows what happens inside the interview', async () => {
    expect(text(page, '.controls p')).toEqual(['Takes about 20 seconds.']);
    await play();
    expect(source().url).toBe('/api/demo/interview');

    source().send('stepChanged', { step: 'welcome', isRunning: true });
    source().send('stepChanged', { step: 'welcome', isRunning: false });
    source().send('stepChanged', { step: 'candidate', isRunning: true });
    source().send('messagePosted', { speaker: 'Candidate', content: 'Look at this.', isInternal: false });
    source().send('codeSubmitted', { code: 'return;' });
    source().send('messagePosted', { speaker: 'Fact Checker', content: 'Not true.', isInternal: true });
    source().send('summaryUpdated', { summary: 'Friendly.' });
    source().send('passagesFound', { query: 'kafka', passages: ['Used Kafka.', 'Likes hiking.'] });
    source().send('spanEnded', span('1', null, 'chat scripted-model', 0));
    await fixture.whenStable();

    expect(text(page, 'li[data-state=done]')).toEqual(['Welcome']);
    expect(text(page, 'li[data-state=running]')).toEqual(['Candidate']);
    expect(text(page, 'article')).toEqual([
      'CandidateLook at this.return;',
      'Fact Checkeronly recruiters see thisNot true.',
    ]);
    expect(text(page, '.search li')).toEqual(['Used Kafka.', 'Likes hiking.']);
    expect(text(page, '.notes p')).toEqual(['Friendly.']);
    expect(page.querySelectorAll('.rows button')).toHaveLength(1);
    expect(text(page, '.play')).toEqual(['Start over']);

    const review = {
      number: 2,
      question: 'Why?',
      score: 74,
      feedback: 'Say more.',
      strongerAnswer: 'Because of the load.',
    };
    source().send('interviewEvaluated', {
      technicalScore: 82,
      behavioralScore: 90,
      recommendation: 'Hire.',
      answers: [review],
      practiceTopics: ['Kafka', 'Testing'],
    });
    source().onerror!();
    await fixture.whenStable();

    expect(text(page, '.notes dd')).toEqual(['82', '90']);
    expect(text(page, '.notes')[0]).toContain('Kafka, Testing');
    expect(text(page, '.notes h3')).toEqual(['74/100: Why?']);
    expect(text(page, '.play')).toEqual(['Play again']);
    // Without this, the browser would connect again and start another interview.
    expect(source().close).toHaveBeenCalled();
  });

  it('explains when it is not available', async () => {
    await play();
    source().onerror!();
    await fixture.whenStable();

    expect(text(page, '.error')[0]).toContain('The demo could not be played.');
  });

  it('stops the server when it is started again or the page is left', async () => {
    await play();
    const first = source();
    await play();
    expect(first.close).toHaveBeenCalled();
    expect(source()).not.toBe(first);

    fixture.destroy();
    expect(source().close).toHaveBeenCalled();
  });
});

describe('Trace', () => {
  let fixture: ComponentFixture<TraceViewComponent>;
  let page: HTMLElement;

  async function show(spans: Span[]): Promise<void> {
    fixture.componentRef.setInput('spans', spans);
    await fixture.whenStable();
  }

  beforeEach(() => {
    fixture = TestBed.createComponent(TraceViewComponent);
    page = fixture.nativeElement;
  });

  const labels = () =>
    [...page.querySelectorAll<HTMLElement>('.label')].map(
      (label) => `${label.style.paddingLeft || '0rem'} ${label.textContent}`,
    );

  const spans = [
    span('chat', 'agent', 'chat scripted-model', 6),
    span('agent', 'send', 'invoke_agent Proctor(proctor)', 5, { tags: { 'gen_ai.agent.id': 'proctor' } }),
    span('other', null, 'executor.process b', 2, { tags: { 'executor.id': 'b' } }),
    span('send', 'step', 'message.send', 3),
    span('step', null, 'executor.process a', 1, { tags: { 'executor.id': 'a' }, duration: 19 }),
    span('tool', 'not-reported-yet', 'execute_tool search', 8),
  ];

  it('shows children below their parent and leaves out internal spans', async () => {
    await show(spans);
    expect(labels()).toEqual(['0rem a', '0.75rem Proctor', '1.5rem chat scripted-model', '0rem b', '0rem search']);
    expect(page.querySelector<HTMLElement>('.bar')!.style.width).toBe('95%');

    page.querySelector<HTMLInputElement>('input')!.click();
    await fixture.whenStable();
    expect(labels()).toHaveLength(6);
  });

  it('keeps the selection until another trace begins', async () => {
    await show(spans);
    page.querySelectorAll<HTMLButtonElement>('.rows button')[1].click();
    await show([...spans, span('late', null, 'chat scripted-model', 9)]);
    expect(text(page, '.details')).toEqual(['invoke_agent Proctor(proctor)gen_ai.agent.idproctor']);

    await show([]);
    expect(page.querySelector('.details')).toBeNull();
    expect(page.querySelector('.empty')).not.toBeNull();
  });
});

describe('Responsive demo', () => {
  it('changes the width of the frame', async () => {
    const fixture = TestBed.createComponent(ResponsiveDemoComponent);
    await fixture.whenStable();
    const page: HTMLElement = fixture.nativeElement;

    const slider = page.querySelector<HTMLInputElement>('input[type=range]')!;
    slider.value = '320';
    slider.dispatchEvent(new Event('input'));
    await fixture.whenStable();

    expect(page.querySelector<HTMLElement>('.frame')!.style.width).toBe('320px');
  });
});

describe('Demo chapters', () => {
  const chapter = (id: string, title: string, items: object[] = []) => ({
    id,
    title,
    lead: `About ${title}`,
    notes: 'Say hello.',
    items,
  });
  const chapters = [
    chapter('overview', 'Overview', [
      { name: 'Unions', since: 'C# 15', text: 'One of many.', file: 'src/A.cs', code: ['union A(', 'B);'] },
      { name: 'Classes', text: 'Known.', file: 'src/B.cs', code: ['class B;'] },
    ]),
    chapter('live', 'Live run'),
    chapter('responsive', 'Responsive'),
  ];

  let harness: RouterTestingHarness;
  const page = () => harness.routeNativeElement!;
  const heading = () => page().querySelector('h1')?.textContent;

  async function open(url: string): Promise<void> {
    TestBed.configureTestingModule({
      providers: [provideHttpClientTesting(), provideRouter(routes, withComponentInputBinding())],
    });
    harness = await RouterTestingHarness.create();
    await harness.navigateByUrl(url);
  }

  async function answer(respond: (request: ReturnType<HttpTestingController['expectOne']>) => void): Promise<void> {
    respond(TestBed.inject(HttpTestingController).expectOne('/assets/demo/showcase.json'));
    await harness.fixture.whenStable();
  }

  async function press(key: string, target: EventTarget = document): Promise<void> {
    target.dispatchEvent(new KeyboardEvent('keydown', { key, bubbles: true }));
    await harness.fixture.whenStable();
  }

  it('explain the application with code', async () => {
    await open('/demo');
    await answer((request) => request.flush(chapters));

    expect(TestBed.inject(Router).url).toBe('/demo/overview');
    expect(heading()).toBe('Overview');
    expect(text(page(), '.since')).toEqual(['C# 15']);
    expect(page().querySelector('pre')!.textContent).toBe('union A(\nB);');
    expect(page().querySelector<HTMLAnchorElement>('article a')!.href).toMatch(
      /AgenticInterview\/blob\/main\/src\/A\.cs$/,
    );
  });

  it('can be presented with the arrow keys', async () => {
    await open('/demo/overview');
    await answer((request) => request.flush(chapters));

    await press('ArrowLeft');
    expect(heading()).toBe('Overview');
    await press('ArrowRight');
    expect(heading()).toBe('Live run');
    expect(page().querySelector('app-live-demo')).not.toBeNull();
    await press('ArrowRight');
    expect(heading()).toBe('Responsive');
    await press('ArrowLeft', page().querySelector('input')!);
    expect(heading()).toBe('Responsive');
    await press('ArrowLeft');
    expect(heading()).toBe('Live run');
    await press('a');
    expect(heading()).toBe('Live run');
  });

  it('start at the beginning for an unknown chapter', async () => {
    await open('/demo/unknown');
    await answer((request) => request.flush(chapters));

    expect(heading()).toBe('Overview');
  });

  it('say when they cannot be loaded', async () => {
    await open('/demo/overview');
    await answer((request) => request.error(new ProgressEvent('error')));

    expect(page().querySelector('[role=alert]')!.textContent).toContain('could not be loaded');
  });
});
