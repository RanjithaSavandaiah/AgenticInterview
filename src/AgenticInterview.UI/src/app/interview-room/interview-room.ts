import { Component, OnInit, OnDestroy, HostListener, inject, effect, computed, ViewChild, ElementRef, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { MonacoEditorModule } from 'ngx-monaco-editor-v2';
import { InterviewStore } from '../state/interview.store';
import { AdBannerComponent } from '../shared/ad-banner/ad-banner.component';
import { IconComponent } from '../shared/icon/icon.component';

declare var window: any;

@Component({
  selector: 'app-interview-room',
  standalone: true,
  imports: [CommonModule, FormsModule, MonacoEditorModule, AdBannerComponent, IconComponent],
  templateUrl: './interview-room.html',
  styleUrls: ['./interview-room.css']
})
export class InterviewRoom implements OnInit, OnDestroy, AfterViewInit {
  editorOptions = {theme: 'vs-dark', language: 'csharp'};
  code: string = 'using System;\n\npublic class Solution {\n    public string ReverseString(string s) {\n        // Your code here\n        return s;\n    }\n}';
  
  isRecording = false;
  textInput = '';
  private route = inject(ActivatedRoute);
  
  sessionId = this.route.snapshot.paramMap.get('sessionId') || crypto.randomUUID();
  hubUrl = '/interviewhub';

  private recognition: any;
  public store = inject(InterviewStore);

  // Only display conversation messages meant for the candidate
  candidateFacingMessages = computed(() => {
    const internalAgents = ['WebSearchAgent', 'Web Searcher', 'HR Observer', 'Evaluator', 'EvaluationAgent', 'Code Execution'];
    return this.store.messages().filter(m => 
      !internalAgents.includes(m.sourceAgent) && 
      !m.content.startsWith('[Fact-Check]') &&
      !m.content.startsWith('[HR Notes]') &&
      !m.content.startsWith('[EVALUATION]')
    );
  });

  private previousMessageCount = 0;

  @ViewChild('candidateVideo') candidateVideo!: ElementRef<HTMLVideoElement>;
  isCameraActive = false;
  isInterviewReady = false;
  mediaStream: MediaStream | null = null;

  private lastMalpracticeReport = 0;
  private readonly MALPRACTICE_COOLDOWN_MS = 5000;
  private speechDebounceTimer: any = null;
  private accumulatedTranscript = '';
  private readonly SPEECH_SILENCE_DELAY_MS = 4500;
  private cachedFemaleVoice: SpeechSynthesisVoice | null = null;
  private boundVisibilityHandler = this.handleVisibilityChange.bind(this);
  private boundVoicesChangedHandler = () => this.resolveFemaleVoice();

  constructor() {
    // Sync local code with store on init
    this.store.setCandidateCode(this.code);

    // Watch for new AI messages and speak them using TTS
    effect(() => {
      const messages = this.store.messages();
      const status = this.store.status();

      // If interview is terminated or completed, cancel speech immediately
      if (status === 'Terminated' || status === 'Completed') {
        if (typeof window !== 'undefined' && 'speechSynthesis' in window) {
          window.speechSynthesis?.cancel?.();
        }
        this.store.setAgentSpeaking(false);
        return;
      }

      if (messages.length > this.previousMessageCount) {
        const newMessage = messages[messages.length - 1];
        
        // Only speak direct questions from Interviewer agents (do NOT speak internal fact-checks or HR notes)
        const interviewerAgents = ['Technical Interviewer', 'Behavioral Interviewer', 'TechnicalInterviewer', 'BehavioralInterviewer', 'Moderator', 'Interviewer'];
        const isInterviewer = interviewerAgents.includes(newMessage.sourceAgent);
        const isInternalNote = newMessage.content.startsWith('[Fact-Check]') || newMessage.content.startsWith('[HR Notes]') || newMessage.content.startsWith('[EVALUATION]');

        if (isInterviewer && !isInternalNote) {
          this.speakMessage(newMessage.content);
        }
      }
      this.previousMessageCount = messages.length;
    });

    // React immediately when session becomes Terminated or Completed
    effect(() => {
      const status = this.store.status();
      if (status === 'Terminated' || status === 'Completed') {
        if (typeof window !== 'undefined' && 'speechSynthesis' in window) {
          window.speechSynthesis?.cancel?.();
        }
        this.store.setAgentSpeaking(false);
        this.isRecording = false;
        if (this.speechDebounceTimer) {
          clearTimeout(this.speechDebounceTimer);
          this.speechDebounceTimer = null;
        }
        this.accumulatedTranscript = '';
        if (this.recognition) {
          try { this.recognition.stop(); } catch(e) {}
        }
        if (this.mediaStream) {
          this.mediaStream.getTracks().forEach(track => track.stop());
        }
        if (this.faceDetectionInterval) {
          clearInterval(this.faceDetectionInterval);
        }
      }
    });

    // Sync microphone listening state with agent speaking state
    effect(() => {
      const agentIsSpeaking = this.store.isAgentSpeaking();
      if (this.recognition) {
        if (agentIsSpeaking) {
          // Pause candidate mic while agent talks
          this.isRecording = false;
          if (this.speechDebounceTimer) {
            clearTimeout(this.speechDebounceTimer);
            this.speechDebounceTimer = null;
          }
          this.accumulatedTranscript = '';
          try { this.recognition.stop(); } catch(e) {}
        } else {
          // Resume candidate mic when agent finishes
          if (this.store.status() !== 'Terminated' && this.store.status() !== 'Completed') {
            this.isRecording = true;
            try { this.recognition.start(); } catch(e) {}
          }
        }
      }
    });
  }

  ngOnInit() {
    document.addEventListener('visibilitychange', this.boundVisibilityHandler);
    if (typeof window !== 'undefined' && 'speechSynthesis' in window) {
      this.resolveFemaleVoice();
      window.speechSynthesis.onvoiceschanged = this.boundVoicesChangedHandler;
    }
  }

  ngAfterViewInit() {
    // Wait for user to grant permissions
  }

  async requestPermissions() {
    try {
      this.mediaStream = await navigator.mediaDevices.getUserMedia({ video: true, audio: true });
      this.isCameraActive = true;
      
      if (this.candidateVideo?.nativeElement) {
        this.candidateVideo.nativeElement.srcObject = this.mediaStream;
        this.candidateVideo.nativeElement.muted = true;
        this.candidateVideo.nativeElement.volume = 0;
      }
    } catch (err) {
      console.error('Failed to get media devices', err);
      alert('Camera and microphone access is required to take this interview.');
    }
  }

  private faceDetectionInterval: any = null;
  private lastFaceReport = 0;

  async startLiveInterview() {
    this.isInterviewReady = true;
    this.setupSpeechRecognition();
    
    // Explicitly start the microphone as soon as the interview starts, 
    // unless the agent immediately begins speaking.
    if (!this.store.isAgentSpeaking() && this.recognition) {
      this.isRecording = true;
      try { this.recognition.start(); } catch(e) {}
    }

    await this.store.startSession('/hrhub', this.sessionId);
    this.store.fetchSessionStatus(this.sessionId);
    this.store.fetchMessages(this.sessionId);

    // Start face detection if the FaceDetector API is available
    this.startFaceDetection();
  }

  ngOnDestroy() {
    if (typeof window !== 'undefined' && 'speechSynthesis' in window) {
      window.speechSynthesis?.cancel?.();
      if (window.speechSynthesis.onvoiceschanged === this.boundVoicesChangedHandler) {
        window.speechSynthesis.onvoiceschanged = null;
      }
    }
    if (this.speechDebounceTimer) {
      clearTimeout(this.speechDebounceTimer);
      this.speechDebounceTimer = null;
    }
    this.accumulatedTranscript = '';
    if (this.recognition) {
      this.recognition.stop();
    }
    if (this.mediaStream) {
      this.mediaStream.getTracks().forEach(track => track.stop());
    }
    if (this.faceDetectionInterval) {
      clearInterval(this.faceDetectionInterval);
    }
    document.removeEventListener('visibilitychange', this.boundVisibilityHandler);
  }

  private async startFaceDetection() {
    // Check if the FaceDetector API is available (Chromium-based browsers only)
    if (!('FaceDetector' in window)) {
      console.warn('FaceDetector API not available. Face detection will be skipped.');
      return;
    }

    try {
      const detector = new (window as any).FaceDetector({ fastMode: true, maxDetectedFaces: 5 });
      
      this.faceDetectionInterval = setInterval(async () => {
        if (!this.candidateVideo?.nativeElement || !this.isCameraActive) return;
        
        const video = this.candidateVideo.nativeElement;
        if (video.readyState < 2) return; // Video not ready yet

        try {
          const faces = await detector.detect(video);
          
          if (faces.length > 1) {
            const now = Date.now();
            // Debounce: only report once every 10 seconds
            if (now - this.lastFaceReport > 10000) {
              this.lastFaceReport = now;
              console.warn(`Multiple faces detected: ${faces.length}`);
              this.reportMalpractice('MULTIPLE_FACES');
            }
          }
        } catch (err) {
          // Ignore intermittent detection frame failure
        }
      }, 3000); // Check every 3 seconds
    } catch (err) {
      console.warn('Failed to initialize FaceDetector:', err);
    }
  }

  setupSpeechRecognition() {
    const SpeechRecognition = (window as any).SpeechRecognition || (window as any).webkitSpeechRecognition;
    
    if (SpeechRecognition) {
      this.recognition = new SpeechRecognition();
      this.recognition.continuous = true;
      this.recognition.interimResults = true;
      this.recognition.lang = 'en-US';

      this.recognition.onresult = (event: any) => {
        for (let i = event.resultIndex; i < event.results.length; ++i) {
          const transcript = event.results[i][0].transcript;
          if (event.results[i].isFinal) {
            const chunk = transcript.trim();
            if (chunk) {
              this.accumulatedTranscript = this.accumulatedTranscript 
                ? `${this.accumulatedTranscript} ${chunk}`
                : chunk;

              // Reset silence debounce timer: wait for candidate to finish speaking
              if (this.speechDebounceTimer) {
                clearTimeout(this.speechDebounceTimer);
              }
              this.speechDebounceTimer = setTimeout(() => {
                this.flushTranscript();
              }, this.SPEECH_SILENCE_DELAY_MS);
            }
          }
        }
      };

      this.recognition.onerror = (event: any) => {
        console.error("Speech recognition error", event.error);
        if (event.error === 'not-allowed') {
          this.isRecording = false;
        }
      };

      this.recognition.onend = () => {
        // Automatically restart if we aren't paused by the agent speaking and not terminated
        if (!this.store.isAgentSpeaking() && this.isInterviewReady && this.isRecording !== false && this.store.status() !== 'Terminated') {
          try { this.recognition.start(); } catch(e) {}
        }
      };
    } else {
      console.warn("Speech recognition not supported in this browser.");
    }
  }

  private flushTranscript() {
    if (this.speechDebounceTimer) {
      clearTimeout(this.speechDebounceTimer);
      this.speechDebounceTimer = null;
    }
    const fullText = this.accumulatedTranscript.trim();
    
    // Ignore pure short filler utterances (e.g. 'okay', 'um', 'uh', 'yeah') so candidate isn't cut off
    const normalized = fullText.toLowerCase().replace(/[^a-z\s]/g, '').trim();
    const fillerPhrases = new Set(['ok', 'okay', 'okay okay', 'yes', 'yeah', 'um', 'uh', 'hmm', 'sure', 'alright', 'wait', 'wait wait', 'so', 'like']);
    
    if (fillerPhrases.has(normalized)) {
      // Keep accumulated text and wait for the candidate to continue speaking their answer
      return;
    }

    this.accumulatedTranscript = '';
    
    if (fullText && this.store.status() !== 'Terminated' && this.store.status() !== 'Completed') {
      this.sendTextTranscript(fullText);
    }
  }

  public forceFlushTranscript() {
    if (this.speechDebounceTimer) {
      clearTimeout(this.speechDebounceTimer);
      this.speechDebounceTimer = null;
    }
    const fullText = this.accumulatedTranscript.trim();
    this.accumulatedTranscript = '';
    if (fullText && this.store.status() !== 'Terminated' && this.store.status() !== 'Completed') {
      this.sendTextTranscript(fullText);
    }
  }

  private sendTextTranscript(text: string) {
    if (text.trim() && this.store.status() !== 'Terminated') {
      this.store.submitAnswer(this.sessionId, text.trim());
    }
  }

  private resolveFemaleVoice(): SpeechSynthesisVoice | null {
    if (this.cachedFemaleVoice) return this.cachedFemaleVoice;

    const voices = window.speechSynthesis?.getVoices?.() || [];
    if (voices.length === 0) return null;

    // Prioritize natural English FEMALE voices
    const preferredFemale = voices.find((v: any) =>
      v.lang?.startsWith('en') && (
        /female|zira|jenny|aria|samantha|victoria|karen|susan|fiona|cora|olivia/i.test(v.name) ||
        (/google/i.test(v.name) && !/male/i.test(v.name) && (/us english/i.test(v.name) || /uk english female/i.test(v.name)))
      )
    ) || voices.find((v: any) =>
      v.lang?.startsWith('en') && /google/i.test(v.name) && !/male|david|mark|george/i.test(v.name)
    ) || voices.find((v: any) =>
      v.lang?.startsWith('en') && !/male|david|mark|george|richard|james/i.test(v.name)
    ) || voices.find((v: any) =>
      v.lang?.startsWith('en')
    ) || voices[0] || null;

    if (preferredFemale) {
      this.cachedFemaleVoice = preferredFemale;
    }
    return preferredFemale;
  }

  speakMessage(text: string) {
    if (typeof window === 'undefined' || !('speechSynthesis' in window)) return;
    if (this.store.status() === 'Terminated' || this.store.status() === 'Completed') {
      window.speechSynthesis?.cancel?.();
      return;
    }

    // Cancel previous speaking to avoid queue build-up
    window.speechSynthesis?.cancel?.();

    const utterance = new SpeechSynthesisUtterance(text);

    // Use consistent female voice
    const voice = this.resolveFemaleVoice();
    if (voice) utterance.voice = voice;

    utterance.rate = 1.0;
    utterance.pitch = 1.0;

    utterance.onstart = () => {
      if (this.store.status() === 'Terminated' || this.store.status() === 'Completed') {
        window.speechSynthesis?.cancel?.();
        this.store.setAgentSpeaking(false);
        return;
      }
      this.store.setAgentSpeaking(true);
    };

    utterance.onend = () => {
      this.store.setAgentSpeaking(false);
    };

    utterance.onerror = (e) => {
      this.store.setAgentSpeaking(false);
    };

    window.speechSynthesis.speak(utterance);
  }

  sendText() {
    if (this.textInput.trim()) {
      this.store.submitAnswer(this.sessionId, this.textInput);
      this.textInput = '';
    }
  }

  evaluateCode() {
    this.store.submitCode(this.sessionId, this.store.candidateCode());
    console.log("Submitting code for evaluation");
  }

  // Proctoring & Malpractice Detection

  handleVisibilityChange() {
    if (document.visibilityState === 'hidden') {
      this.reportMalpractice('TAB_SWITCH');
    }
  }

  @HostListener('window:blur')
  onWindowBlur() {
    this.reportMalpractice('WINDOW_BLUR');
  }

  @HostListener('copy', ['$event'])
  onCopy(event: ClipboardEvent) {
    this.reportMalpractice('COPY_ATTEMPT');
  }

  @HostListener('paste', ['$event'])
  onPaste(event: ClipboardEvent) {
    this.reportMalpractice('PASTE_ATTEMPT');
  }

  private reportMalpractice(type: string) {
    if (this.store.status() === 'Terminated' || this.store.status() === 'Completed') {
      return;
    }

    const now = Date.now();
    // Debounce to prevent multiple strikes firing within milliseconds
    if (now - this.lastMalpracticeReport < this.MALPRACTICE_COOLDOWN_MS) {
      return;
    }

    this.lastMalpracticeReport = now;
    console.warn(`Malpractice detected: ${type}`);
    this.store.reportMalpractice(this.sessionId, type);
  }
}
