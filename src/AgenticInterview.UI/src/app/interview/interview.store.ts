import { computed, inject } from '@angular/core';
import { patchState, signalStore, withComputed, withMethods, withState } from '@ngrx/signals';
import { InterviewApi } from './interview-api.service';
import { InterviewHub } from './interview-hub.service';
import { HelpRequest, Interview, TranscriptEntry, ViolationType } from './interview.models';

const RETRY_DELAYS_MS = [500, 2_000, 5_000];

export type ConnectionState = 'disconnected' | 'connecting' | 'connected' | 'failed';

interface InterviewState {
  interview: Interview | null;
  messages: TranscriptEntry[];
  code: string;
  summary: string;
  connection: ConnectionState;
  /** Why the last action did not go through. */
  error: string | null;
}

const initialState: InterviewState = {
  interview: null,
  messages: [],
  code: '',
  summary: '',
  connection: 'disconnected',
  error: null,
};

const keyOf = (entry: TranscriptEntry) => `${entry.occurredAtUtc}|${entry.speaker}|${entry.content}`;

/** The interview the user takes part in or observes. Provided per page, so nothing carries over to the next one. */
export const InterviewStore = signalStore(
  withState(initialState),
  withComputed(({ interview, connection }) => ({
    status: computed(() => interview()?.status ?? 'NotStarted'),
    hasEnded: computed(() => ['Completed', 'Terminated'].includes(interview()?.status ?? '')),
    isConnected: computed(() => connection() === 'connected'),
  })),
  withComputed(({ messages, status }) => ({
    /** The interviewer owes the candidate a reply. */
    isThinking: computed(() => {
      const spoken = messages().filter((message) => message.audience === 'Everyone' && message.speaker !== 'Proctor');
      return status() === 'InProgress' && spoken.at(-1)?.speaker === 'Candidate';
    }),
  })),
  withMethods((store, api = inject(InterviewApi), hub = inject(InterviewHub)) => {
    const patchInterview = (changes: Partial<Interview>) =>
      patchState(store, ({ interview }) => ({ interview: interview && { ...interview, ...changes } }));

    // Raised whenever another interview is opened, so that late answers for the previous one can be recognized.
    let generation = 0;

    async function load(sessionId: string): Promise<void> {
      const requestedFor = generation;
      const [interview, history] = await Promise.all([api.get(sessionId), api.getMessages(sessionId)]);
      if (requestedFor !== generation) {
        return;
      }

      patchState(store, ({ messages, code, summary }) => {
        // Messages can arrive over the hub while the history is still loading.
        const known = new Set(history.map(keyOf));
        return {
          interview,
          messages: [...history, ...messages.filter((message) => !known.has(keyOf(message)))],
          code: interview.recruiterView?.candidateCode ?? code,
          summary: interview.recruiterView?.summary ?? summary,
        };
      });
    }

    async function open(sessionId: string, subscribe: () => Promise<void>): Promise<void> {
      const opened = ++generation;
      const ifCurrent =
        <Args extends unknown[]>(handler: (...args: Args) => void) =>
        (...args: Args) => {
          if (opened === generation) {
            handler(...args);
          }
        };
      const setConnection = ifCurrent((connection: ConnectionState) => patchState(store, { connection }));

      const synchronize = async () => {
        // Subscribing fails once an interview is over, but its result can still be shown.
        const isSubscribed = await subscribe().then(
          () => true,
          () => false,
        );
        const isLoaded = await load(sessionId).then(
          () => true,
          () => false,
        );
        setConnection(isLoaded && (isSubscribed || store.hasEnded()) ? 'connected' : 'failed');
      };

      patchState(store, { ...initialState, connection: 'connecting' });
      try {
        await hub.connect({
          messagePosted: ifCurrent((message) =>
            patchState(store, ({ messages }) => ({ messages: [...messages, message] })),
          ),
          statusChanged: ifCurrent((status, terminationReason) => {
            patchInterview({ status, terminationReason });
            void load(sessionId);
          }),
          strikeRecorded: ifCurrent((strikeCount) => patchInterview({ strikeCount })),
          codeUpdated: ifCurrent((code) => patchState(store, { code })),
          summaryUpdated: ifCurrent((summary) => patchState(store, { summary })),
          reconnected: ifCurrent(() => void synchronize()),
          disconnected: () => setConnection('disconnected'),
        });
      } catch {
        setConnection('failed');
        return;
      }
      if (opened === generation) {
        await synchronize();
      }
    }

    async function run(action: (sessionId: string) => Promise<void>): Promise<boolean> {
      const sessionId = store.interview()?.sessionId;
      if (!sessionId || store.hasEnded()) {
        return false;
      }
      try {
        await action(sessionId);
        patchState(store, { error: null });
        return true;
      } catch (error) {
        // SignalR prefixes server messages with "...HubException: ".
        const message = error instanceof Error ? error.message.split('HubException: ').at(-1)! : 'Unknown error';
        patchState(store, { error: message });
        return false;
      }
    }

    /** Sends a reply again if the connection breaks before it is confirmed. Its ID makes that harmless. */
    function deliver(send: (sessionId: string, replyId: string) => Promise<void>): Promise<boolean> {
      const replyId = crypto.randomUUID();
      return run(async (sessionId) => {
        for (const delay of RETRY_DELAYS_MS) {
          try {
            return await send(sessionId, replyId);
          } catch (error) {
            if (String(error).includes('HubException')) {
              throw error;
            }
            await new Promise((resume) => setTimeout(resume, delay));
          }
        }
        return send(sessionId, replyId);
      });
    }

    return {
      /** Shows an interview without connecting to it, for example one that is already over. */
      load,
      enter: (sessionId: string) => open(sessionId, () => hub.join(sessionId)),
      observe: (sessionId: string) => open(sessionId, () => hub.observe(sessionId)),
      leave: () => hub.disconnect(),
      answer: (text: string, spokenSeconds: number | null = null) =>
        deliver((sessionId, id) => hub.answer(sessionId, { id, text, spokenSeconds })),
      submitCode: (code: string) => deliver((sessionId, id) => hub.submitCode(sessionId, id, code)),
      askForHelp: (request: HelpRequest) => deliver((sessionId, id) => hub.askForHelp(sessionId, id, request)),
      reportViolation: (type: ViolationType) => run((id) => hub.reportViolation(id, type)),
      finish: () => run((id) => hub.finish(id)),
      terminate: (reason: string) => run((id) => api.terminate(id, reason)),
    };
  }),
);
