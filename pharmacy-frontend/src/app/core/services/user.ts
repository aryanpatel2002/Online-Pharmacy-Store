import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { User } from '../../models/user.model';

@Injectable({ providedIn: 'root' })
export class UserService {
  constructor(private http: HttpClient) {}

  getAllUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${environment.apiBase}/User`);
  }

  updateUserRole(id: number, role: string): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(`${environment.apiBase}/User/${id}/role`, { role });
  }

  deleteUser(id: number): Observable<any> {
    return this.http.delete(`${environment.apiBase}/User/${id}`);
  }

  registerUser(userData: any): Observable<any> {
    return this.http.post(`${environment.apiBase}/Auth/register`, userData);
  }
}
