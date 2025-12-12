import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Prescription } from '../../models/prescription.model';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private apiUrl = `${environment.apiBase}/Admin`;

  constructor(private http: HttpClient) {}

  getPendingPrescriptions(page: number = 1, pageSize: number = 10): Observable<Prescription[]> {
    return this.http.get<Prescription[]>(`${this.apiUrl}/pending-prescriptions?page=${page}&pageSize=${pageSize}`);
  }

  verifyPrescription(id: number, status: string): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(`${this.apiUrl}/verify/${id}`, { status });
  }
}