import { HttpClient } from '@angular/common/http';
import { isPlatformBrowser } from '@angular/common';
import { PLATFORM_ID, Service, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

export interface User {
  id: string;
  email: string;
  displayName: string;
  role: 'Candidate' | 'Recruiter';
  tier: 'Free' | 'Pro';
  showAds: boolean;
  /** `null` means unlimited. */
  remainingInterviewsToday: number | null;
}

@Service()
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly currentUser = signal<User | null>(null);

  readonly user = this.currentUser.asReadonly();
  readonly isLoggedIn = computed(() => this.currentUser() !== null);
  readonly isRecruiter = computed(() => this.currentUser()?.role === 'Recruiter');
  readonly isFreeUser = computed(() => this.currentUser()?.tier === 'Free');
  readonly isProUser = computed(() => this.currentUser()?.tier === 'Pro');
  readonly showAds = computed(() => this.currentUser()?.showAds ?? true);

  /** Settles once it is known whether the visitor still has a session. Guards wait for it after a reload. */
  readonly ready = isPlatformBrowser(inject(PLATFORM_ID)) ? this.refresh() : Promise.resolve();

  async refresh(): Promise<void> {
    try {
      this.currentUser.set(await firstValueFrom(this.http.get<User | null>('/api/auth/me')));
    } catch {
      this.currentUser.set(null);
    }
  }

  async login(email: string, password: string): Promise<void> {
    this.currentUser.set(await firstValueFrom(this.http.post<User>('/api/auth/login', { email, password })));
  }

  async register(email: string, password: string, displayName: string): Promise<void> {
    this.currentUser.set(
      await firstValueFrom(this.http.post<User>('/api/auth/register', { email, password, displayName })),
    );
  }

  async deleteAccount(password: string): Promise<void> {
    await firstValueFrom(this.http.post('/api/auth/delete-account', { password }));
    this.currentUser.set(null);
  }

  async logout(): Promise<void> {
    await firstValueFrom(this.http.post('/api/auth/logout', null));
    this.currentUser.set(null);
  }
}
