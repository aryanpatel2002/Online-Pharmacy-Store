import { Component, OnInit } from '@angular/core';
import { PrescriptionService } from '../../core/services/prescription';
import { OrderService } from '../../core/services/order';
import { HttpClient } from '@angular/common/http';
import { CommonModule, DatePipe } from '@angular/common';
import { environment } from '../../../environments/environment';
import { forkJoin } from 'rxjs';

@Component({
  standalone: true,
  imports: [CommonModule, DatePipe],
  selector: 'app-pharmacist-dashboard',
  templateUrl: './pharmacist-dashboard.html',
  styleUrls: ['./pharmacist-dashboard.css']
})
export class PharmacistDashboardComponent implements OnInit {
  users: any[] = [];
  loading = true;
  activeTab = 'overview';
  expandedOrders = new Set<number>();

  constructor(
    private presSvc: PrescriptionService, 
    private orderService: OrderService,
    private http: HttpClient
  ) {}

  ngOnInit() {
    this.loadUserData();
  }

  loadUserData() {
    this.loading = true;
    
    this.presSvc.getAll().subscribe({
      next: (prescriptions) => {
        const userMap = new Map();

        prescriptions.forEach(prescription => {
          const userId = prescription.userId.toString();
          if (!userMap.has(userId)) {
            userMap.set(userId, {
              id: userId,
              userName: `Customer ${userId}`,
              email: `customer${userId}@pharmacy.com`,
              prescriptions: [],
              orders: []
            });
          }
          userMap.get(userId).prescriptions.push(prescription);
        });

        const userIds = Array.from(userMap.keys());
        let completedRequests = 0;
        
        if (userIds.length === 0) {
          this.users = [];
          this.loading = false;
          return;
        }
        
        userIds.forEach(userId => {
          this.orderService.getOrdersByUser(parseInt(userId)).subscribe({
            next: (orders) => {
              if (userMap.has(userId)) {
                userMap.get(userId).orders = orders;
              }
              completedRequests++;
              
              if (completedRequests === userIds.length) {
                this.users = Array.from(userMap.values());
                this.loading = false;
                console.log('All users loaded:', this.users);
              }
            },
            error: (error) => {
              console.error(`Error loading orders for user ${userId}:`, error);
              completedRequests++;
              
              if (completedRequests === userIds.length) {
                this.users = Array.from(userMap.values());
                this.loading = false;
                console.log('All users loaded (with some errors):', this.users);
              }
            }
          });
        });
      },
      error: (error) => {
        console.error('Error loading prescriptions:', error);
        this.users = [];
        this.loading = false;
      }
    });
  }
  
  loadFromLocalStorage() {
    console.log('Falling back to localStorage');
    const allUsers: any[] = [];
    const userMap = new Map();
    
    for (let i = 0; i < localStorage.length; i++) {
      const key = localStorage.key(i);
      
      if (key?.startsWith('prescriptions_')) {
        const userId = key.replace('prescriptions_', '');
        const prescriptions = JSON.parse(localStorage.getItem(key) || '[]');
        
        if (!userMap.has(userId)) {
          userMap.set(userId, {
            id: userId,
            userName: `Customer ${userId}`,
            email: `customer${userId}@pharmacy.com`,
            prescriptions: [],
            orders: []
          });
        }
        
        userMap.get(userId).prescriptions = prescriptions;
      }
    }
    
    this.users = Array.from(userMap.values()).filter(user => 
      user.prescriptions.length > 0 || user.orders.length > 0
    );
    
    console.log('Users from localStorage:', this.users);
  }

  verifyPrescription(userId: string, prescriptionId: number) {
    if (!confirm('Verify this prescription?')) return;
    
    this.presSvc.verifyPrescription(prescriptionId).subscribe({
      next: () => {
        this.loadUserData();
      },
      error: (error) => {
        console.error('Error verifying prescription:', error);
      }
    });
  }

  viewPrescription(prescription: any) {
    const fileUrl = this.presSvc.getFileUrl(prescription);
    window.open(fileUrl, '_blank');
  }

  getAllStoredUsers(): any[] {
    const users: any[] = [];
    
    const currentUser = JSON.parse(localStorage.getItem('currentUser') || '{}');
    if (currentUser.id) {
      users.push(currentUser);
    }

    const registeredUsers = JSON.parse(localStorage.getItem('registeredUsers') || '[]');
    users.push(...registeredUsers);

    for (let i = 0; i < localStorage.length; i++) {
      const key = localStorage.key(i);
      if (key?.includes('user') || key?.includes('User') || key?.includes('registration')) {
        try {
          const userData = JSON.parse(localStorage.getItem(key) || '{}');
          if (userData.id || userData.userId) {
            users.push(userData);
          }
        } catch (e) {
        }
      }
    }
    
    return users;
  }

  toggleOrderDetails(orderId: number) {
    if (this.expandedOrders.has(orderId)) {
      this.expandedOrders.delete(orderId);
    } else {
      this.expandedOrders.add(orderId);
    }
  }


}
