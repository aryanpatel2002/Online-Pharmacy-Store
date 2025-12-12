import { Component, OnInit } from '@angular/core';
import { UserService } from '../../core/services/user';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule],
  selector: 'app-admin-dashboard',
  templateUrl: './admin-dashboard.html',
  styleUrls: ['./admin-dashboard.css']
})
export class AdminDashboardComponent implements OnInit {
  users: any[] = [];
  pharmacists: any[] = [];
  loadingUsers = true;
  loadingPharmacists = true;
  
  newPharmacist = {
    userName: '',
    email: '',
    password: '',
    role: 'Pharmacist'
  };

  constructor(private userSvc: UserService) {}

  ngOnInit() {
    this.loadUsers();
    this.loadPharmacists();
  }

  loadUsers() {
    this.userSvc.getAllUsers().subscribe({
      next: (data: any) => {
        console.log('All users from API:', data);
        this.users = data.filter((u: any) => u.role === 'Customer');
        console.log('Filtered customers:', this.users);
        this.loadingUsers = false;
      },
      error: () => {
        this.loadingUsers = false;
        alert('Failed to load users.');
      }
    });
  }

  loadPharmacists() {
    this.userSvc.getAllUsers().subscribe({
      next: (data: any) => {
        this.pharmacists = data.filter((u: any) => u.role === 'Pharmacist');
        console.log('Pharmacists:', this.pharmacists);
        this.loadingPharmacists = false;
      },
      error: () => {
        this.loadingPharmacists = false;
        alert('Failed to load pharmacists.');
      }
    });
  }





  addPharmacist(event: Event) {
    event.preventDefault();
    
    if (!this.newPharmacist.userName || !this.newPharmacist.email || !this.newPharmacist.password) {
      alert('Please fill all fields.');
      return;
    }
    
    const pharmacistData = {
      username: this.newPharmacist.userName,
      email: this.newPharmacist.email,
      password: this.newPharmacist.password,
      role: 'Pharmacist'
    };
    
    this.userSvc.registerUser(pharmacistData).subscribe({
      next: () => {
        this.newPharmacist = { userName: '', email: '', password: '', role: 'Pharmacist' };
        alert('Pharmacist added successfully.');
        this.loadPharmacists();
      },
      error: () => {
        alert('Failed to add pharmacist.');
      }
    });
  }




}