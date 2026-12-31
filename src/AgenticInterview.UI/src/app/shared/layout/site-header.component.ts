import { Component, inject, linkedSignal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../auth/auth.service';
import { IconComponent } from '../icon/icon.component';

/** Navigation of the public pages. Page-specific links can be projected in front of the standard ones. */
@Component({
  selector: 'app-site-header',
  imports: [RouterLink, IconComponent],
  templateUrl: './site-header.component.html',
  styleUrl: './site-header.component.css',
})
export class SiteHeaderComponent {
  private readonly router = inject(Router);

  protected readonly auth = inject(AuthService);

  /** Only matters on small screens; on large ones the links are always visible. Closes with every navigation. */
  protected readonly isMenuOpen = linkedSignal({ source: this.router.currentNavigation, computation: () => false });

  protected async signOut(): Promise<void> {
    await this.auth.logout();
    await this.router.navigateByUrl('/');
  }
}
