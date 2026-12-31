import { Component } from '@angular/core';

import { RouterLink } from '@angular/router';
import { IconComponent } from '../shared/icon/icon.component';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';

@Component({
  selector: 'app-terms',
  imports: [RouterLink, IconComponent, SiteHeaderComponent, SiteFooterComponent],
  templateUrl: './terms.component.html',
  styleUrl: './terms.component.css',
})
export class TermsComponent {}
