import {
  Component,
  DestroyRef,
  ElementRef,
  computed,
  effect,
  inject,
  input,
  linkedSignal,
  signal,
  untracked,
  viewChild,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MonacoEditorModule, NGX_MONACO_EDITOR_CONFIG } from 'ngx-monaco-editor-v2';
import { InterviewApi } from '../interview/interview-api.service';
import { HelpRequest, INTERVIEWERS } from '../interview/interview.models';
import { InterviewStore } from '../interview/interview.store';
import { IconComponent } from '../shared/icon/icon.component';
import { CameraService } from './camera.service';
import { EDITOR_LANGUAGES, EditorLanguage } from './editor-languages';
import { ProctoringService } from './proctoring.service';
import { SpeechService } from './speech.service';

@Component({
  selector: 'app-interview-room',
  imports: [FormsModule, RouterLink, MonacoEditorModule, IconComponent],
  providers: [
    InterviewStore,
    SpeechService,
    CameraService,
    ProctoringService,
    { provide: NGX_MONACO_EDITOR_CONFIG, useValue: {} },
  ],
  templateUrl: './interview-room.html',
  styleUrl: './interview-room.css',
})
export class InterviewRoom {
  private readonly proctoring = inject(ProctoringService);
  private readonly api = inject(InterviewApi);

  readonly sessionId = input.required<string>();

  protected readonly store = inject(InterviewStore);
  protected readonly speech = inject(SpeechService);
  protected readonly camera = inject(CameraService);

  protected readonly languages = Object.keys(EDITOR_LANGUAGES) as EditorLanguage[];
  protected readonly language = signal<EditorLanguage>('C#');
  protected readonly editorOptions = computed(() => ({
    theme: 'vs-dark',
    language: EDITOR_LANGUAGES[this.language()].id,
    automaticLayout: true,
  }));

  /** Switching the language replaces the starter code, but never something the candidate has written. */
  protected readonly code = linkedSignal<EditorLanguage, string>({
    source: this.language,
    computation: (language, previous) =>
      previous && previous.value !== EDITOR_LANGUAGES[previous.source].starter
        ? previous.value
        : EDITOR_LANGUAGES[language].starter,
  });
  protected readonly text = signal('');
  protected readonly isStarted = signal(false);
  protected readonly permissionDenied = signal(false);

  protected readonly isPractice = computed(() => this.store.interview()?.configuration.mode === 'Practice');
  /** Practice also works without a camera, for example on a train. */
  protected readonly isReady = computed(() => this.isPractice() || this.camera.isActive());

  protected readonly reportUrl = computed(() => this.api.reportUrl(this.sessionId()));
  protected readonly voiceStatus = computed(() => {
    if (this.speech.isSpeaking()) {
      return 'The interviewer is speaking...';
    }
    return this.speech.isListening() ? 'Listening. Speak your answer...' : 'Microphone off. Type your answer below.';
  });

  private readonly video = viewChild.required<ElementRef<HTMLVideoElement>>('candidateVideo');
  private readonly latestQuestion = computed(() =>
    this.store.messages().findLast((message) => message.speaker in INTERVIEWERS),
  );

  constructor() {
    // An interview that is already over opens directly with its result.
    effect(() => {
      const sessionId = this.sessionId();
      untracked(() => this.store.load(sessionId).catch(() => undefined));
    });

    effect(() => {
      this.video().nativeElement.srcObject = this.camera.stream();
    });

    effect(() => {
      const question = this.latestQuestion();
      if (question && this.isStarted() && !this.store.hasEnded()) {
        untracked(() => this.repeatQuestion());
      }
    });

    effect(() => {
      if (this.store.hasEnded()) {
        untracked(() => this.release());
      }
    });

    inject(DestroyRef).onDestroy(() => {
      this.release();
      void this.store.leave();
    });
  }

  protected async allowAccess(): Promise<void> {
    this.permissionDenied.set(!(await this.camera.start()));
  }

  protected async start(): Promise<void> {
    this.isStarted.set(true);
    await this.store.enter(this.sessionId());
    if (!this.store.isConnected()) {
      this.isStarted.set(false);
      return;
    }

    this.speech.listen((answer, seconds) => void this.store.answer(answer, seconds));
    if (this.isPractice()) {
      return;
    }

    this.proctoring.start((type) => void this.store.reportViolation(type));
    this.camera.watchForMultipleFaces(this.video().nativeElement, () => this.proctoring.notify('MultipleFaces'));
  }

  protected readonly currentInterviewer = computed(() => this.nameOf(this.latestQuestion()?.speaker ?? 'Moderator'));

  protected nameOf(speaker: string): string {
    return INTERVIEWERS[speaker]?.firstName ?? speaker;
  }

  protected repeatQuestion(): void {
    const question = this.latestQuestion()!;
    this.speech.speak(question.content, INTERVIEWERS[question.speaker].voice);
  }

  protected askForHelp(request: HelpRequest): void {
    void this.store.askForHelp(request);
  }

  protected async sendText(): Promise<void> {
    const answer = this.text().trim();
    if (answer && (await this.store.answer(answer))) {
      this.text.set('');
    }
  }

  protected submitCode(): void {
    void this.store.submitCode(this.code());
  }

  private release(): void {
    this.proctoring.stop();
    this.speech.stop();
    this.camera.stop();
  }
}
