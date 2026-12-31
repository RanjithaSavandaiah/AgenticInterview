import { DOCUMENT } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { IconComponent } from '../shared/icon/icon.component';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';

@Component({
  selector: 'app-contact',
  imports: [FormsModule, IconComponent, SiteHeaderComponent, SiteFooterComponent],
  templateUrl: './contact.component.html',
  styleUrl: './contact.component.css',
})
export class ContactComponent {
  private readonly document = inject(DOCUMENT);

  protected readonly name = signal('');
  protected readonly subject = signal('General Inquiry');
  protected readonly message = signal('');
  protected readonly isPrepared = signal(false);

  /** There is no mail backend, so the message is handed to the visitor's own mail program. */
  protected prepareMail(): void {
    const subject = encodeURIComponent(this.subject());
    const body = encodeURIComponent(`${this.message()}\n\n${this.name()}`);
    this.document.defaultView!.open(`mailto:support@agenticinterview.com?subject=${subject}&body=${body}`, '_self');
    this.isPrepared.set(true);
  }
}
