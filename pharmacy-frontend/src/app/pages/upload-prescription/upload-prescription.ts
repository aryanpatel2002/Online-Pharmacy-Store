import { Component } from '@angular/core';
import { PrescriptionService } from '../../core/services/prescription';
import { CommonModule } from '@angular/common';

@Component({
  standalone: true,
  imports : [CommonModule],
  selector: 'app-upload-prescription',
  templateUrl: './upload-prescription.html',
  styleUrls: ['./upload-prescription.css']
})
export class UploadPrescriptionComponent {
  selected: File | null = null;
  uploading = false;

  constructor(private presSvc: PrescriptionService) {}

  onFileChange(e: any) {
    console.log('File selected:', e.target.files[0]);
    this.selected = e.target.files[0];
  }

  upload() {
    console.log('Upload clicked, selected file:', this.selected);
    
    if (!this.selected) return;
    
    const userStr = localStorage.getItem('currentUser');
    console.log('User from localStorage:', userStr);
    
    if (!userStr) return;
    
    const user = JSON.parse(userStr);
    console.log('Parsed user:', user);
    
    if (!user.id) return;
    
    this.uploading = true;
    console.log('Starting upload for user:', user.id, 'file:', this.selected.name);
    
    this.presSvc.upload(this.selected, user.id).subscribe({
      next: (response) => {
        console.log('Upload successful:', response);
        this.uploading = false;
        this.selected = null;
      },
      error: (error) => {
        console.error('Upload failed:', error);
        this.uploading = false;
      }
    });
  }
}
