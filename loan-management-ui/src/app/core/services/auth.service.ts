import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { AuthResponse, Profile } from '../models/models';

const API = 'https://localhost:55572/api/auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  currentUser = signal<AuthResponse | null>(this.loadUser());

  constructor(private http: HttpClient) {}

  private loadUser(): AuthResponse | null {
    const raw = localStorage.getItem('lm_user');
    return raw ? JSON.parse(raw) : null;
  }

  register(payload: {
    fullName: string; email: string; password: string;
    phone?: string; address?: string; role: 'Customer' | 'Officer';
  }): Observable<any> {
    return this.http.post(`${API}/register`, payload);
  }

  login(email: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${API}/login`, { email, password }).pipe(
      tap(res => {
        localStorage.setItem('lm_token', res.token);
        localStorage.setItem('lm_user', JSON.stringify(res));
        this.currentUser.set(res);
      })
    );
  }

  logout(): void {
    localStorage.removeItem('lm_token');
    localStorage.removeItem('lm_user');
    this.currentUser.set(null);
  }

  getToken(): string | null {
    return localStorage.getItem('lm_token');
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  getProfile(): Observable<Profile> {
    return this.http.get<Profile>(`${API}/profile`);
  }

  updateProfile(payload: { fullName: string; phone?: string; address?: string }): Observable<any> {
    return this.http.put(`${API}/profile`, payload);
  }

  changePassword(payload: { currentPassword: string; newPassword: string }): Observable<any> {
    return this.http.put(`${API}/change-password`, payload);
  }
}
