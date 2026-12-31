import { Component, input } from '@angular/core';
import { StepState } from './demo-run';

interface Lane {
  title: string;
  steps: { id: string; label: string; kind: 'human' | 'code' | 'agent' }[];
}

const LANES: Lane[] = [
  {
    title: 'Every turn',
    steps: [
      { id: 'welcome', label: 'Welcome', kind: 'code' },
      { id: 'candidate', label: 'Candidate', kind: 'human' },
      { id: 'turn-router', label: 'Turn router', kind: 'code' },
    ],
  },
  {
    title: 'Asks the next question',
    steps: [
      { id: 'technical-interviewer', label: 'Technical interviewer', kind: 'agent' },
      { id: 'behavioral-interviewer', label: 'Behavioral interviewer', kind: 'agent' },
    ],
  },
  {
    title: 'At the same time, for recruiters',
    steps: [
      { id: 'hr-observer', label: 'HR observer', kind: 'agent' },
      { id: 'fact-checker', label: 'Fact checker', kind: 'agent' },
      { id: 'proctor', label: 'Proctor', kind: 'agent' },
    ],
  },
  {
    title: 'At the end',
    steps: [
      { id: 'farewell', label: 'Farewell', kind: 'agent' },
      { id: 'evaluation', label: 'Evaluation', kind: 'agent' },
    ],
  },
];

/** The interview workflow, with the steps that are running right now lit up. */
@Component({
  selector: 'app-workflow-map',
  template: `
    @for (lane of lanes; track lane.title) {
      <section>
        <h3>{{ lane.title }}</h3>
        <ol>
          @for (step of lane.steps; track step.id) {
            <li [class]="step.kind" [attr.data-state]="steps()[step.id]">{{ step.label }}</li>
          }
        </ol>
      </section>
    }
  `,
  styleUrl: './workflow-map.component.css',
})
export class WorkflowMapComponent {
  readonly steps = input.required<Record<string, StepState>>();

  protected readonly lanes = LANES;
}
