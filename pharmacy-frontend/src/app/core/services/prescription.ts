import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Prescription } from '../../models/prescription.model';

@Injectable({ providedIn: 'root' })
export class PrescriptionService {
  constructor(private http: HttpClient) {}

  upload(file: File, userId: number): Observable<any> {
    const form = new FormData();
    form.append('file', file);
    form.append('userId', userId.toString());
    return this.http.post(`${environment.apiBase}/Prescription/upload`, form, {
      responseType: 'text'
    });
  }

  getAll(): Observable<Prescription[]> {
    return this.http.get<Prescription[]>(`${environment.apiBase}/Prescription/all`);
  }

  getByUserId(userId: number): Observable<Prescription[]> {
    return this.http.get<Prescription[]>(`${environment.apiBase}/Prescription/user/${userId}`);
  }

  verifyPrescription(id: number): Observable<{ message: string; prescription: Prescription }> {
    return this.http.post<{ message: string; prescription: Prescription }>(`${environment.apiBase}/Prescription/verify/${id}`, {});
  }

  getPendingPrescriptions(): Observable<Prescription[]> {
    return this.http.get<Prescription[]>(`${environment.apiBase}/Admin/pending-prescriptions`);
  }

  adminVerify(id: number): Observable<any> {
    return this.http.put(`${environment.apiBase}/Admin/verify/${id}`, {});
  }

  getFileUrl(prescription: any): string {
    return `${environment.apiBase.replace('/api', '')}/${prescription.filePath}`;
  }
}
