import { ResourceStreamItem, Signal, signal } from '@angular/core';
import { AnswerReview } from '../interview/interview.models';

export interface DemoMessage {
  speaker: string;
  content: string;
  isInternal: boolean;
  code?: string;
}

export interface Span {
  id: string;
  parentId: string | null;
  name: string;
  /** Milliseconds since the start of the demo. */
  start: number;
  duration: number;
  tags: Record<string, string>;
}

/** The payload of each server-sent event, by event name. The server declares the same list as a union type. */
interface DemoEvents {
  stepChanged: { step: string; isRunning: boolean };
  messagePosted: DemoMessage;
  codeSubmitted: { code: string };
  summaryUpdated: { summary: string };
  passagesFound: { query: string; passages: string[] };
  spanEnded: Span;
  interviewEvaluated: {
    technicalScore: number;
    behavioralScore: number;
    recommendation: string;
    answers: AnswerReview[];
    practiceTopics: string[];
  };
}

export type StepState = 'running' | 'done';

/** Everything known about a demo so far. */
export interface DemoRun {
  steps: Record<string, StepState>;
  messages: DemoMessage[];
  summary: string | null;
  search: DemoEvents['passagesFound'] | null;
  spans: Span[];
  result: DemoEvents['interviewEvaluated'] | null;
  isFinished: boolean;
}

export const EMPTY_RUN: DemoRun = {
  steps: {},
  messages: [],
  summary: null,
  search: null,
  spans: [],
  result: null,
  isFinished: false,
};

type Reducers = { [Type in keyof DemoEvents]: (run: DemoRun, event: DemoEvents[Type]) => Partial<DemoRun> };

const reducers: Reducers = {
  stepChanged: ({ steps }, { step, isRunning }) => ({ steps: { ...steps, [step]: isRunning ? 'running' : 'done' } }),
  messagePosted: ({ messages }, message) => ({ messages: [...messages, message] }),
  // Code always belongs to the answer in front of it.
  codeSubmitted: ({ messages }, { code }) => ({ messages: [...messages.slice(0, -1), { ...messages.at(-1)!, code }] }),
  summaryUpdated: (_, { summary }) => ({ summary }),
  passagesFound: (_, search) => ({ search }),
  spanEnded: ({ spans }, span) => ({ spans: [...spans, span] }),
  interviewEvaluated: (_, result) => ({ result }),
};

/** Starts a demo on the server and follows it until it ends or `abort` fires. */
export function watchDemo(abort: AbortSignal): Signal<ResourceStreamItem<DemoRun>> {
  const stream = signal<ResourceStreamItem<DemoRun>>({ value: EMPTY_RUN });
  let run = EMPTY_RUN;
  const publish = (changes: Partial<DemoRun>) => stream.set({ value: (run = { ...run, ...changes }) });

  const source = new EventSource('/api/demo/interview');
  const listen = <Type extends keyof DemoEvents>(type: Type) =>
    source.addEventListener(type, (event: MessageEvent<string>) =>
      publish(reducers[type](run, JSON.parse(event.data) as DemoEvents[Type])),
    );
  (Object.keys(reducers) as (keyof DemoEvents)[]).forEach(listen);

  // An EventSource reports the regular end of a stream as an error as well, and would start another demo.
  source.onerror = () => {
    source.close();
    if (run.result) {
      publish({ isFinished: true });
    } else {
      stream.set({ error: new Error('The demo could not be played.') });
    }
  };
  abort.addEventListener('abort', () => source.close());
  return stream;
}
