import { Injectable } from '@angular/core';
import { ViolationType } from '../interview/interview.models';

/** Switching tabs fires several events at once; they must count as one strike. */
const COOLDOWN_MS = 5_000;

/** Watches for behavior that is not allowed during an interview. */
@Injectable()
export class ProctoringService {
  private listeners = new AbortController();
  private lastReport = 0;
  private report?: (type: ViolationType) => void;

  start(report: (type: ViolationType) => void): void {
    this.stop();
    this.listeners = new AbortController();
    this.lastReport = 0;
    this.report = report;

    const options = { signal: this.listeners.signal };
    document.addEventListener('visibilitychange', () => document.hidden && this.notify('TabSwitch'), options);
    window.addEventListener('blur', () => this.notify('WindowBlur'), options);
    document.addEventListener('copy', () => this.notify('Copy'), options);
    document.addEventListener('paste', () => this.notify('Paste'), options);
  }

  notify(type: ViolationType): void {
    const now = Date.now();
    if (this.report && now - this.lastReport >= COOLDOWN_MS) {
      this.lastReport = now;
      this.report(type);
    }
  }

  stop(): void {
    this.listeners.abort();
    this.report = undefined;
  }
}
