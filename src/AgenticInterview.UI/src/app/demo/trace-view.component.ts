import { KeyValuePipe } from '@angular/common';
import { Component, computed, input, linkedSignal, signal } from '@angular/core';
import { Span } from './demo-run';

type SpanKind = 'step' | 'agent' | 'model' | 'tool' | 'internal';

interface Row {
  span: Span;
  kind: SpanKind;
  label: string;
  depth: number;
  /** Position and size of the bar in percent. */
  left: number;
  width: number;
}

const KINDS: Record<string, SpanKind> = {
  'executor.process': 'step',
  invoke_agent: 'agent',
  chat: 'model',
  execute_tool: 'tool',
};

const kindOf = (span: Span) => KINDS[span.name.split(' ')[0]] ?? 'internal';

/** Steps all share one name; the interesting part is which step it was. */
const labelOf = (span: Span) =>
  kindOf(span) === 'step' ? span.tags['executor.id'] : span.name.replace(/^(invoke_agent|execute_tool) |\(.*\)$/g, '');

/** A trace as a waterfall. Children are indented below their parents; bars that overlap ran in parallel. */
@Component({
  selector: 'app-trace-view',
  imports: [KeyValuePipe],
  templateUrl: './trace-view.component.html',
  styleUrl: './trace-view.component.css',
})
export class TraceViewComponent {
  readonly spans = input.required<Span[]>();

  protected readonly showInternal = signal(false);

  protected readonly rows = computed(() => {
    const spans = this.spans();
    const ids = new Set(spans.map((span) => span.id));
    // A span is reported when it ends, so children arrive before their parent and have to wait at the top level.
    const children = Map.groupBy(
      spans.toSorted((a, b) => a.start - b.start),
      ({ parentId }) => (parentId && ids.has(parentId) ? parentId : null),
    );
    const total = Math.max(1, ...spans.map((span) => span.start + span.duration));

    const rowsBelow = (parentId: string | null, depth: number): Row[] =>
      (children.get(parentId) ?? []).flatMap((span) => {
        const kind = kindOf(span);
        if (kind === 'internal' && !this.showInternal()) {
          return rowsBelow(span.id, depth);
        }

        const left = (100 * span.start) / total;
        const width = (100 * span.duration) / total;
        return [{ span, kind, label: labelOf(span), depth, left, width }, ...rowsBelow(span.id, depth + 1)];
      });
    return rowsBelow(null, 0);
  });
  /** Stays selected while more spans arrive, and is cleared as soon as another trace begins. */
  protected readonly selected = linkedSignal<Span[], Span | null>({
    source: this.spans,
    computation: (spans, previous) => spans.find((span) => span === previous?.value) ?? null,
  });
}
