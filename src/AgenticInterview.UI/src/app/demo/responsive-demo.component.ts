import { Component, signal } from '@angular/core';
import { Span, StepState } from './demo-run';
import { TraceViewComponent } from './trace-view.component';
import { WorkflowMapComponent } from './workflow-map.component';

/** One turn of an interview, frozen, so that only the width of the frame changes. */
const STEPS: Record<string, StepState> = {
  welcome: 'done',
  candidate: 'done',
  'turn-router': 'done',
  'technical-interviewer': 'running',
  'hr-observer': 'running',
  'fact-checker': 'done',
};

const span = (id: string, parentId: string | null, name: string, start: number, duration: number, step = ''): Span => ({
  id,
  parentId,
  name,
  start,
  duration,
  tags: step ? { 'executor.id': step } : {},
});

const SPANS: Span[] = [
  span('1', null, 'executor.process turn-router', 0, 8, 'turn-router'),
  span('2', null, 'executor.process technical-interviewer', 8, 1_345, 'technical-interviewer'),
  span('3', '2', 'invoke_agent Technical Interviewer(technical-interviewer)', 11, 1_021),
  span('4', '3', 'execute_tool search_candidate_resume', 330, 38),
  span('5', '3', 'chat scripted-model', 372, 308),
  span('6', null, 'executor.process fact-checker', 8, 368, 'fact-checker'),
];

/** Shows the components of the live demo in a frame of adjustable width. */
@Component({
  selector: 'app-responsive-demo',
  imports: [TraceViewComponent, WorkflowMapComponent],
  template: `
    <label>
      Width of the frame: {{ width() }} px
      <input
        type="range"
        min="280"
        max="1000"
        step="10"
        [value]="width()"
        (input)="width.set($any($event.target).valueAsNumber)"
      />
    </label>
    <div class="frame" [style.width.px]="width()">
      <app-workflow-map [steps]="steps" />
      <app-trace-view [spans]="spans" />
    </div>
  `,
  styles: `
    :host {
      display: block;
      margin-bottom: 2rem;
    }

    label {
      display: grid;
      gap: 0.5rem;
      max-width: 30rem;
      margin-bottom: 1rem;
    }

    .frame {
      max-width: 100%;
      padding: 1rem;
      border: 2px dashed var(--border);
      border-radius: 12px;
    }
  `,
})
export class ResponsiveDemoComponent {
  protected readonly width = signal(800);
  protected readonly steps = STEPS;
  protected readonly spans = SPANS;
}
