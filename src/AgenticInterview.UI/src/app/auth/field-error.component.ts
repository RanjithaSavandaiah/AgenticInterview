import { Component, computed, input } from '@angular/core';
import { FieldTree } from '@angular/forms/signals';

/** Explains what is wrong with a field, but not before the visitor has been there. */
@Component({
  selector: 'app-field-error',
  template: `
    @if (message(); as message) {
      <span class="field-error" role="alert">{{ message }}</span>
    }
  `,
  styleUrl: './auth.css',
})
export class FieldErrorComponent {
  readonly field = input.required<FieldTree<string>>();

  protected readonly message = computed(() => {
    const state = this.field()();
    return state.touched() ? state.errors()[0]?.message : undefined;
  });
}
