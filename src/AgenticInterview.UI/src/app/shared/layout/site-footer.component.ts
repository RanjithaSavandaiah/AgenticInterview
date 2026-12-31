import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IconComponent } from '../icon/icon.component';

@Component({
  selector: 'app-site-footer',
  imports: [RouterLink, IconComponent],
  templateUrl: './site-footer.component.html',
  styleUrl: './site-footer.component.css',
})
export class SiteFooterComponent {
  protected readonly year = new Date().getFullYear();

  /** Opens the consent dialog of Google again. It only exists where the law asks for consent. */
  protected changeConsent(): void {
    const globals = window as unknown as { googlefc?: { showRevocationMessage?: () => void } };
    if (globals.googlefc?.showRevocationMessage) {
      globals.googlefc.showRevocationMessage();
    } else {
      window.open('https://adssettings.google.com', '_blank', 'noopener');
    }
  }
}
