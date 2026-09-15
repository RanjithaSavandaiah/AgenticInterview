import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { DomSanitizer, SafeHtml, Title, Meta } from '@angular/platform-browser';
import { IconComponent } from '../shared/icon/icon.component';
import { AdBannerComponent } from '../shared/ad-banner/ad-banner.component';
import { GUIDES, GuideArticle } from './guides-data';

@Component({
  selector: 'app-guide-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, IconComponent, AdBannerComponent],
  templateUrl: './guide-detail.component.html',
  styleUrls: ['./guide-detail.component.css']
})
export class GuideDetailComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private sanitizer = inject(DomSanitizer);
  private titleService = inject(Title);
  private metaService = inject(Meta);

  guide = signal<GuideArticle | null>(null);
  safeContent = signal<SafeHtml>('');

  relatedGuides = computed(() => {
    const current = this.guide();
    if (!current) return [];
    return GUIDES.filter(g => g.slug !== current.slug).slice(0, 2);
  });

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      const slug = params.get('slug');
      const found = GUIDES.find(g => g.slug === slug);
      if (found) {
        this.guide.set(found);
        this.safeContent.set(this.sanitizer.bypassSecurityTrustHtml(found.contentHtml));

        // Update Title & Meta for Googlebot / AdSense Crawler
        this.titleService.setTitle(`${found.title} | Agentic Interview Guides`);
        this.metaService.updateTag({ name: 'description', content: found.summary });
        this.metaService.updateTag({ property: 'og:title', content: found.title });
        this.metaService.updateTag({ property: 'og:description', content: found.summary });

        // Scroll to top on route change
        window.scrollTo({ top: 0, behavior: 'smooth' });
      } else {
        this.router.navigate(['/guides']);
      }
    });
  }
}
