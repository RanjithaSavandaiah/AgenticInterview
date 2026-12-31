import { Component, computed, resource, signal } from '@angular/core';
import { IconComponent } from '../shared/icon/icon.component';
import { EMPTY_RUN, watchDemo } from './demo-run';
import { TraceViewComponent } from './trace-view.component';
import { WorkflowMapComponent } from './workflow-map.component';

/** Plays an interview on the server and shows what every part of the system does meanwhile. */
@Component({
  selector: 'app-live-demo',
  imports: [IconComponent, TraceViewComponent, WorkflowMapComponent],
  templateUrl: './live-demo.component.html',
  styleUrl: './live-demo.component.css',
})
export class LiveDemoComponent {
  /** How often the demo was started. Nothing is requested before the first time. */
  private readonly starts = signal(0);

  /** Starting again or leaving the page aborts the running demo, on the server as well. */
  protected readonly demo = resource({
    params: () => this.starts() || undefined,
    stream: ({ abortSignal }) => watchDemo(abortSignal),
  });

  protected readonly run = computed(() => (this.demo.hasValue() ? this.demo.value() : EMPTY_RUN));
  protected readonly isPlaying = computed(() => this.demo.hasValue() && !this.run().isFinished);

  protected play(): void {
    this.starts.update((count) => count + 1);
  }
}
