import { Injectable, inject } from '@angular/core';
import { ActivatedRouteSnapshot, RouterStateSnapshot, TitleStrategy } from '@angular/router';
import { Seo } from './seo.service';

/** Describes pages with a fixed title. Pages without one, such as guides, describe themselves. */
@Injectable()
export class PageTitleStrategy extends TitleStrategy {
  private readonly seo = inject(Seo);

  override updateTitle(snapshot: RouterStateSnapshot): void {
    const title = this.buildTitle(snapshot);
    if (!title) {
      return;
    }

    let route: ActivatedRouteSnapshot = snapshot.root;
    while (route.firstChild) {
      route = route.firstChild;
    }
    const { description, noIndex } = route.data as { description?: string; noIndex?: boolean };
    this.seo.describe({ title, description: description ?? title, noIndex, path: snapshot.url.split(/[?#]/)[0] });
  }
}
