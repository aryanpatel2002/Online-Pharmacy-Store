import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap, catchError, map, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { User } from '../../models/user.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    try {
      const stored = localStorage.getItem('currentUser');
      if (stored) {
        const user = JSON.parse(stored);
        this.currentUserSubject.next(user);
      }
    } catch (error) {
      console.error('Failed to load stored user data');
      localStorage.removeItem('currentUser');
    }
  }

  login(credentials: { email: string; password: string }): Observable<User> {
    return this.http
      .post<any>(`${environment.apiBase}/Auth/login`, credentials)
      .pipe(
        tap((response) => {
          console.log('Backend response:', response);
          const user: User = {
            id: response.id,
            userName: response.userName,
            email: response.email,
            role: response.role,
            token: response.token
          };
          localStorage.setItem('currentUser', JSON.stringify(user));
          localStorage.setItem('token', response.token || '');
          this.currentUserSubject.next(user);
        }),
        map((response) => ({
          id: response.id,
          userName: response.userName,
          email: response.email,
          role: response.role,
          token: response.token
        } as User)),
        catchError((error) => {
          console.error('Login error:', error);
          return throwError(() => error);
        })
      );
  }

  register(payload: any): Observable<any> {
    try {
      return this.http.post(`${environment.apiBase}/Auth/register`, payload);
    } catch (error) {
      throw new Error('Registration failed');
    }
  }

  logout(): void {
    try {
      localStorage.removeItem('currentUser');
      localStorage.removeItem('token');
      this.currentUserSubject.next(null);
    } catch (error) {
      console.error('Logout failed');
    }
  }

  getToken(): string | null {
    try {
      return localStorage.getItem('token');
    } catch (error) {
      return null;
    }
  }

  getUser() {
    return this.currentUserSubject.value;
  }

  testConnection(): Observable<any> {
    console.log('Testing connection to:', `${environment.apiBase}/Auth/test`);
    return this.http.get(`${environment.apiBase}/Auth/test`).pipe(
      tap(response => console.log('Test response:', response)),
      catchError(error => {
        console.error('Test connection failed:', error);
        return throwError(() => error);
      })
    );
  }
}
