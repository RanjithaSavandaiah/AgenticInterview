import { Component, DOCUMENT, afterNextRender, afterRenderEffect, inject, input, signal } from '@angular/core';
import { AuthService } from '../../auth/auth.service';

const CLIENT = 'ca-pub-1773214213114642';
const SCRIPT = `https://pagead2.googlesyndication.com/pagead/js/adsbygoogle.js?client=${CLIENT}`;

/**
 * An AdSense unit for visitors and free accounts. Google only allows ads next to real content, so it belongs in
 * articles and overviews, but never into forms, the interview room or other tools.
 */
@Component({
  selector: 'app-ad-banner',
  templateUrl: './ad-banner.component.html',
  styleUrl: './ad-banner.component.css',
})
export class AdBannerComponent {
  private readonly document = inject(DOCUMENT);
  private readonly auth = inject(AuthService);

  readonly adSlot = input('4284254117');

  protected readonly client = CLIENT;

  protected readonly isVisible = signal(false);

  constructor() {
    afterNextRender(async () => {
      // Whether somebody pays for not seeing ads is only known once the session has been checked.
      await this.auth.ready;
      this.isVisible.set(this.auth.showAds());
    });

    // The script of Google fails if a request comes before its element is on the page, or after it has gone.
    afterRenderEffect(() => {
      if (this.isVisible()) {
        this.requestAd();
      }
    });
  }

  private requestAd(): void {
    // Loaded with the first ad instead of on every page: tools stay fast and free of advertising scripts.
    if (!this.document.querySelector(`script[src="${SCRIPT}"]`)) {
      const script = this.document.createElement('script');
      script.async = true;
      script.crossOrigin = 'anonymous';
      script.src = SCRIPT;
      this.document.head.append(script);
    }

    const ads = window as unknown as { adsbygoogle?: object[] };
    (ads.adsbygoogle ??= []).push({});
  }
}
