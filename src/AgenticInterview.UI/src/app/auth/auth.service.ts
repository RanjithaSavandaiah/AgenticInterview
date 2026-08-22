import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';

export interface UserInfo {
  id: string;
  email: string;
  displayName: string;
  tier: 'Free' | 'Pro';
  showAds: boolean;
  remainingInterviewsToday: number;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private _user = signal<UserInfo | null>(null);
  private _loading = signal(true);

  /** The current authenticated user, or null if not logged in. */
  user = this._user.asReadonly();
  loading = this._loading.asReadonly();
  isLoggedIn = computed(() => this._user() !== null);
  isFreeUser = computed(() => this._user()?.tier === 'Free');
  isProUser = computed(() => this._user()?.tier === 'Pro');
  showAds = computed(() => this._user()?.showAds ?? true);

  constructor(private http: HttpClient) {
    // Check if user is already logged in (cookie session)
    this.checkSession();
  }

  async checkSession(): Promise<void> {
    this._loading.set(true);
    try {
      const user = await this.http.get<UserInfo>('/api/auth/me').toPromise();
      this._user.set(user ?? null);
    } catch {
      this._user.set(null);
    } finally {
      this._loading.set(false);
    }
  }

  async login(email: string, password: string): Promise<UserInfo> {
    const user = await this.http.post<UserInfo>('/api/auth/login', { email, password }).toPromise();
    this._user.set(user!);
    return user!;
  }

  async register(email: string, password: string, displayName?: string): Promise<UserInfo> {
    const user = await this.http.post<UserInfo>('/api/auth/register', { email, password, displayName }).toPromise();
    this._user.set(user!);
    return user!;
  }

  async logout(): Promise<void> {
    await this.http.post('/api/auth/logout', {}).toPromise();
    this._user.set(null);
  }
}
