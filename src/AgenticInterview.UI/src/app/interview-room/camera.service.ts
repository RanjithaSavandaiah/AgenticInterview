import { Injectable, computed, signal } from '@angular/core';

interface FaceDetectorLike {
  detect(source: HTMLVideoElement): Promise<unknown[]>;
}

const DETECTION_INTERVAL_MS = 3_000;

/** Camera and microphone access, and counting faces where the browser supports it. */
@Injectable()
export class CameraService {
  private readonly mediaStream = signal<MediaStream | null>(null);
  private request?: symbol;
  private detectionTimer?: ReturnType<typeof setInterval>;

  readonly stream = this.mediaStream.asReadonly();
  readonly isActive = computed(() => this.mediaStream() !== null);

  /** Returns whether the user granted access. */
  async start(): Promise<boolean> {
    const request = (this.request = Symbol());
    try {
      const stream = await navigator.mediaDevices.getUserMedia({ video: true, audio: true });
      if (this.request === request) {
        this.mediaStream.set(stream);
      } else {
        // The page was left, or access requested again, while the browser was still asking.
        this.release(stream);
      }
      return true;
    } catch {
      return false;
    }
  }

  watchForMultipleFaces(video: HTMLVideoElement, onMultipleFaces: () => void): void {
    const { FaceDetector } = window as unknown as { FaceDetector?: new () => FaceDetectorLike };
    if (!FaceDetector) {
      return;
    }

    const detector = new FaceDetector();
    this.detectionTimer = setInterval(async () => {
      // Single frames can fail, for example while the video is still starting.
      const faces = await detector.detect(video).catch(() => []);
      if (faces.length > 1) {
        onMultipleFaces();
      }
    }, DETECTION_INTERVAL_MS);
  }

  stop(): void {
    this.request = undefined;
    clearInterval(this.detectionTimer);
    this.release(this.mediaStream());
    this.mediaStream.set(null);
  }

  private release(stream: MediaStream | null): void {
    stream?.getTracks().forEach((track) => track.stop());
  }
}
