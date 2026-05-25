import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { tap } from 'rxjs';

import { AuthResponse, LoginRequest, RegisterRequest } from './auth.models';
import { JwtStorageService } from './jwt-storage.service';

const apiBaseUrl = 'http://localhost:5104/api';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly jwtStorage = inject(JwtStorageService);
  private readonly currentUser = signal<AuthResponse | null>(null);

  readonly user = this.currentUser.asReadonly();
  readonly isAuthenticated = computed(() => this.jwtStorage.accessToken() !== null);

  login(request: LoginRequest) {
    return this.http.post<AuthResponse>(`${apiBaseUrl}/auth/login`, request).pipe(
      tap((response) => this.storeSession(response))
    );
  }

  register(request: RegisterRequest) {
    return this.http.post<AuthResponse>(`${apiBaseUrl}/auth/register`, request).pipe(
      tap((response) => this.storeSession(response))
    );
  }

  logout(): void {
    this.jwtStorage.clear();
    this.currentUser.set(null);
  }

  private storeSession(response: AuthResponse): void {
    this.jwtStorage.save(response.accessToken);
    this.currentUser.set(response);
  }
}
