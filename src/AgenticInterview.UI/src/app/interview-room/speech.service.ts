import { Injectable, computed, signal } from '@angular/core';

/** The parts of the Web Speech API that TypeScript does not know yet. */
interface SpeechRecognitionLike {
  continuous: boolean;
  interimResults: boolean;
  lang: string;
  onresult:
    | ((event: {
        resultIndex: number;
        results: ArrayLike<ArrayLike<{ transcript: string }> & { isFinal: boolean }>;
      }) => void)
    | null;
  onerror: ((event: { error: string }) => void) | null;
  onend: (() => void) | null;
  start(): void;
  stop(): void;
}

type RecognitionConstructor = new () => SpeechRecognitionLike;

const SILENCE_MS = 4_500;
const FILLERS = new Set(['ok', 'okay', 'yes', 'yeah', 'um', 'uh', 'hmm', 'sure', 'alright', 'wait', 'so', 'like']);
const NATURAL_VOICES = /natural|jenny|aria|samantha|google us english|google uk english female/i;

/** Speaks for the interviewer and listens to the candidate, but never both at once. */
@Injectable()
export class SpeechService {
  private readonly speaking = signal(false);
  private readonly enabled = signal(false);
  private readonly recognition = this.createRecognition();

  private readonly caption = signal('');

  private onUtterance?: (text: string, seconds: number) => void;
  private transcript = '';
  private startedAt = 0;
  private lastHeardAt = 0;
  private silenceTimer?: ReturnType<typeof setTimeout>;

  readonly isSupported = this.recognition !== null;
  readonly isSpeaking = this.speaking.asReadonly();
  readonly isListening = computed(() => this.enabled() && !this.speaking());

  /** What has been understood so far, so the candidate can see that they are heard. */
  readonly liveCaption = this.caption.asReadonly();

  /** Calls `onUtterance` with each complete answer: after a longer pause, or when `flush` is called. */
  listen(onUtterance: (text: string, seconds: number) => void): void {
    this.onUtterance = onUtterance;
    this.enabled.set(this.isSupported);
    this.resumeRecognition();
  }

  /** `preferredVoice` gives every interviewer a voice of their own, if the browser has several. */
  speak(text: string, preferredVoice?: RegExp): void {
    if (!('speechSynthesis' in window)) {
      return;
    }

    const utterance = new SpeechSynthesisUtterance(text);
    utterance.voice = this.pickVoice(preferredVoice);
    utterance.onend = utterance.onerror = () => this.finishSpeaking(utterance);

    this.current = utterance;
    this.speaking.set(true);
    this.discardTranscript();
    this.recognition?.stop();
    window.speechSynthesis.cancel();
    window.speechSynthesis.speak(utterance);
  }

  /** Hands over what has been said so far without waiting for a pause. */
  flush(): void {
    const text = this.transcript;
    const seconds = Math.max(1, Math.round((this.lastHeardAt - this.startedAt) / 1000));
    this.discardTranscript();
    if (text) {
      this.onUtterance?.(text, seconds);
    }
  }

  stop(): void {
    this.enabled.set(false);
    this.current = null;
    this.speaking.set(false);
    this.discardTranscript();
    this.recognition?.stop();
    window.speechSynthesis?.cancel();
  }

  private current: SpeechSynthesisUtterance | null = null;

  private finishSpeaking(utterance: SpeechSynthesisUtterance): void {
    // Cancelling an utterance also ends it, but by then the next one may already be playing.
    if (this.current === utterance) {
      this.speaking.set(false);
      this.resumeRecognition();
    }
  }

  private createRecognition(): SpeechRecognitionLike | null {
    const globals = window as unknown as Record<string, RecognitionConstructor | undefined>;
    const Recognition = globals['SpeechRecognition'] ?? globals['webkitSpeechRecognition'];
    if (!Recognition) {
      return null;
    }

    const recognition = new Recognition();
    recognition.continuous = true;
    recognition.interimResults = true;
    recognition.lang = 'en-US';
    recognition.onresult = ({ resultIndex, results }) => {
      this.lastHeardAt = Date.now();
      this.startedAt ||= this.lastHeardAt;
      let interim = '';
      for (const result of Array.from(results).slice(resultIndex)) {
        if (result.isFinal) {
          this.append(result[0].transcript.trim());
        } else {
          interim += result[0].transcript;
        }
      }
      this.caption.set(`${this.transcript} ${interim}`.trim());
    };
    recognition.onerror = ({ error }) => {
      if (error === 'not-allowed') {
        this.enabled.set(false);
      }
    };
    // Browsers end recognition on their own after a while.
    recognition.onend = () => this.resumeRecognition();
    return recognition;
  }

  private resumeRecognition(): void {
    if (!this.isListening()) {
      return;
    }
    try {
      this.recognition?.start();
    } catch {
      // It was still running.
    }
  }

  private append(text: string): void {
    if (!text) {
      return;
    }
    this.transcript = `${this.transcript} ${text}`.trim();
    clearTimeout(this.silenceTimer);
    this.silenceTimer = setTimeout(() => {
      // "Okay..." is the start of an answer, not the answer.
      if (!this.isFiller(this.transcript)) {
        this.flush();
      }
    }, SILENCE_MS);
  }

  private isFiller(text: string): boolean {
    const words = text
      .toLowerCase()
      .replace(/[^a-z\s]/g, '')
      .split(/\s+/);
    return words.every((word) => FILLERS.has(word));
  }

  private discardTranscript(): void {
    clearTimeout(this.silenceTimer);
    this.transcript = '';
    this.startedAt = 0;
    this.caption.set('');
  }

  private pickVoice(preferred: RegExp = NATURAL_VOICES): SpeechSynthesisVoice | null {
    const english = window.speechSynthesis.getVoices().filter((voice) => voice.lang.startsWith('en'));
    return (
      [preferred, NATURAL_VOICES].map((names) => english.find((voice) => names.test(voice.name))).find(Boolean) ??
      english[0] ??
      null
    );
  }
}
