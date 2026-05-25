import { Injectable, signal } from '@angular/core';

const accessTokenKey = 'gitquest.accessToken';

@Injectable({ providedIn: 'root' })
export class JwtStorageService {
  private readonly token = signal<string | null>(localStorage.getItem(accessTokenKey));

  readonly accessToken = this.token.asReadonly();

  save(accessToken: string): void {
    localStorage.setItem(accessTokenKey, accessToken);
    this.token.set(accessToken);
  }

  clear(): void {
    localStorage.removeItem(accessTokenKey);
    this.token.set(null);
  }
}
