import { Component, Input, OnInit, inject, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../auth/auth.service';

declare var window: any;

@Component({
  selector: 'app-ad-banner',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ad-banner.component.html',
  styleUrls: ['./ad-banner.component.css']
})
export class AdBannerComponent implements OnInit, AfterViewInit {
  /** Your Google AdSense publisher ID */
  @Input() adClient = 'ca-pub-1773214213114642';
  /** The specific ad unit slot ID (Interview_Setup_Banner) */
  @Input() adSlot = '4284254117';
  /** Ad format: 'auto', 'rectangle', 'horizontal' */
  @Input() adFormat = 'auto';

  private auth = inject(AuthService);
  shouldShow = false;

  ngOnInit() {
    // Only show ads to free-tier users and ensure valid numeric adSlot
    if (!this.adSlot || !/^\d+$/.test(this.adSlot)) {
      this.adSlot = '4284254117';
    }
    this.shouldShow = this.auth.showAds();
  }

  ngAfterViewInit() {
    if (!this.shouldShow) return;
    // Push the ad to AdSense for rendering
    try {
      (window.adsbygoogle = window.adsbygoogle || []).push({});
    } catch (e) {
      console.warn('AdSense not loaded:', e);
    }
  }
}
