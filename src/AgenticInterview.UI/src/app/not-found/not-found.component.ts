import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink, SiteHeaderComponent, SiteFooterComponent],
  template: `
    <app-site-header />
    <main>
      <h1>This page does not exist</h1>
      <p>The address may be misspelled, or the page has moved. These pages may help you:</p>
      <ul>
        <li><a routerLink="/guides">Interview guides</a></li>
        <li><a routerLink="/questions">Interview questions with answers</a></li>
        <li><a routerLink="/">Start page</a></li>
      </ul>
    </main>
    <app-site-footer />
  `,
  styles: `
    main {
      max-width: 700px;
      min-height: 60vh;
      margin: 0 auto;
      padding: 8rem 1.25rem 3rem;
      line-height: 1.8;
    }

    a {
      color: #a78bfa;
    }
  `,
})
export class NotFoundComponent {}
