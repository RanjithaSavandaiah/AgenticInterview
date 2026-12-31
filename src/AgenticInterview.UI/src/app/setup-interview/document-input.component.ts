import { Component, computed, input, model, signal } from '@angular/core';
import { IconComponent } from '../shared/icon/icon.component';

const MAX_FILE_SIZE = 5 * 1024 * 1024;

/** Takes a document as a file or as pasted text. Text is turned into a file, so the server has to know only one way. */
@Component({
  selector: 'app-document-input',
  imports: [IconComponent],
  templateUrl: './document-input.component.html',
  styleUrl: './setup-interview.component.css',
})
export class DocumentInputComponent {
  readonly heading = input.required<string>();
  readonly inputId = input.required<string>();
  /** The name of a pasted document. For a job description it becomes the title of the role. */
  readonly defaultName = input.required<string>();
  readonly nameLabel = input<string>();

  readonly document = model<File | null>(null);

  protected readonly isPasting = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly name = signal('');
  protected readonly text = signal('');
  protected readonly selectedName = computed(() => (this.isPasting() ? null : this.document()?.name));

  protected async select(event: Event): Promise<void> {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) {
      return;
    }
    if (file.size > MAX_FILE_SIZE) {
      this.error.set(`"${file.name}" is larger than 5 MB.`);
      return;
    }

    try {
      // Reading the file now reveals a lock by Word before the upload, and keeps later edits out of it.
      this.document.set(new File([await file.arrayBuffer()], file.name));
      this.error.set(null);
    } catch {
      this.error.set(`"${file.name}" cannot be read. Please close it in other programs and select it again.`);
    }
  }

  protected switchTo(isPasting: boolean): void {
    this.isPasting.set(isPasting);
    this.error.set(null);
    this.document.set(null);
    if (isPasting) {
      this.updatePasted();
    }
  }

  protected updatePasted(): void {
    // The name ends up as a file name, where some characters have a meaning.
    const name =
      this.name()
        .replace(/[\\/:*?"<>|]/g, ' ')
        .trim() || this.defaultName();
    this.document.set(this.text().trim() ? new File([this.text()], `${name}.txt`) : null);
  }
}
