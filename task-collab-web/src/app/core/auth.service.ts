import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private key = 'tc_token';
  get token(): string | null { return localStorage.getItem(this.key); }
  set token(v: string | null) { v ? localStorage.setItem(this.key, v) : localStorage.removeItem(this.key); }
  isLoggedIn() { return !!this.token; }
  logout() { this.token = null; }
}
