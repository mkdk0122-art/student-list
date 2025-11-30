import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap, catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { environment } from '../../environments/environments';

export interface User {
  userId: number;
  email: string;
  role: string;
}

export interface LoginResponse {
  token: string;
  role: string;
  email: string;
  userId: number;
  expiresIn?: number;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  role?: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = environment.apiUrl;
  private router = inject(Router);
  
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();
  
  // Store redirect URL after login
  public redirectUrl: string | null = null;

  constructor(private http: HttpClient) {
    this.loadUserFromStorage();
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/auth/login`, credentials)
      .pipe(
        tap(response => {
          this.setSession(response);
          this.currentUserSubject.next({
            userId: response.userId,
            email: response.email,
            role: response.role
          });
        }),
        catchError(error => {
          this.clearSession();
          return throwError(() => error);
        })
      );
  }

  register(email: string, password: string, role: string = 'Student'): Observable<any> {
    return this.http.post(`${this.apiUrl}/auth/register`, { email, password, role });
  }

  registerStaff(email: string, password: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/auth/register/staff`, { email, password });
  }

  logout(): void {
    this.clearSession();
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token) return false;

    // Check if token is expired (basic check)
    return !this.isTokenExpired(token);
  }

  isAdmin(): boolean {
    const user = this.currentUserSubject.value;
    return user?.role === 'Admin';
  }

  isStaff(): boolean {
    const user = this.currentUserSubject.value;
    return user?.role === 'Staff';
  }

  isStudent(): boolean {
    const user = this.currentUserSubject.value;
    return user?.role === 'Student';
  }

  hasRole(role: string | string[]): boolean {
    const user = this.currentUserSubject.value;
    if (!user) return false;

    if (Array.isArray(role)) {
      return role.includes(user.role);
    }
    return user.role === role;
  }

  getCurrentUser(): User | null {
    return this.currentUserSubject.value;
  }

  refreshToken(): Observable<{ token: string }> {
    return this.http.post<{ token: string }>(`${this.apiUrl}/auth/refresh`, {})
      .pipe(
        tap(response => {
          localStorage.setItem('token', response.token);
        })
      );
  }

  private setSession(authResult: LoginResponse): void {
    localStorage.setItem('token', authResult.token);
    localStorage.setItem('user', JSON.stringify({
      userId: authResult.userId,
      email: authResult.email,
      role: authResult.role
    }));

    // Set token expiration if provided
    if (authResult.expiresIn) {
      const expiresAt = Date.now() + (authResult.expiresIn * 1000);
      localStorage.setItem('token_expires', expiresAt.toString());
    }
  }

  private clearSession(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    localStorage.removeItem('token_expires');
    this.currentUserSubject.next(null);
  }

  private loadUserFromStorage(): void {
    const userStr = localStorage.getItem('user');
    const token = this.getToken();
    
    if (userStr && token && !this.isTokenExpired(token)) {
      const user = JSON.parse(userStr);
      this.currentUserSubject.next(user);
    } else {
      this.clearSession();
    }
  }

  private isTokenExpired(token: string): boolean {
    try {
      const expiry = localStorage.getItem('token_expires');
      if (expiry) {
        return Date.now() > parseInt(expiry);
      }

      // Fallback: check token payload
      const payload = JSON.parse(atob(token.split('.')[1]));
      return payload.exp * 1000 < Date.now();
    } catch {
      return true;
    }
  }
}