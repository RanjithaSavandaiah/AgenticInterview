import { Component } from '@angular/core';

import { RouterLink } from '@angular/router';
import { AdBannerComponent } from '../shared/ad-banner/ad-banner.component';
import { IconComponent } from '../shared/icon/icon.component';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';

@Component({
  selector: 'app-about',
  imports: [AdBannerComponent, RouterLink, IconComponent, SiteHeaderComponent, SiteFooterComponent],
  templateUrl: './about.component.html',
  styleUrl: './about.component.css',
})
export class AboutComponent {}
