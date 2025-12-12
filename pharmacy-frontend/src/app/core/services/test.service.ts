import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class TestService {
  constructor(private http: HttpClient) {}

  testConnection(): Observable<any> {
    return this.http.get(`${environment.apiBase}/Auth/test`);
  }

  testAuth(): Observable<any> {
    return this.http.post(`${environment.apiBase}/Auth/login`, {
      email: 'test@test.com',
      password: 'test123'
    });
  }
}